using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyDetection))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(EnemyIdle))]
    [RequireComponent(typeof(EnemyInvestigate))]
    [RequireComponent(typeof(EnemyAlert))]
    [RequireComponent(typeof(EnemyChase))]
    [RequireComponent(typeof(EnemyAttack))]
    [RequireComponent(typeof(EnemyStaggered))]
    [RequireComponent(typeof(EnemyDeath))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData data;

        public EnemyData Data => data;

        private StateMachine _stateMachine;
        private EnemyDetection _detection;
        private HealthComponent _health;
        private EnemyIdle _idleState;
        private EnemyInvestigate _investigateState;
        private EnemyAlert _alertState;
        private EnemyChase _chaseState;
        private EnemyAttack _attackState;
        private EnemyStaggered _staggeredState;
        private EnemyDeath _deathState;
        private EnemyStrafe _strafeState;

        private State _preStaggerState;
        private bool _isAware;

        private bool IsIncapacitated => _staggeredState.IsCurrentState || _deathState.IsCurrentState;
        private bool IsStrafing => _strafeState && _strafeState.IsCurrentState;
        private bool IsBusy => IsIncapacitated || IsStrafing || _alertState.IsCurrentState || _attackState.IsCurrentState;

        private void Awake()
        {
            _stateMachine = GetComponent<StateMachine>();
            _detection = GetComponent<EnemyDetection>();
            _health = GetComponent<HealthComponent>();
            _idleState = GetComponent<EnemyIdle>();
            _investigateState = GetComponent<EnemyInvestigate>();
            _alertState = GetComponent<EnemyAlert>();
            _chaseState = GetComponent<EnemyChase>();
            _attackState = GetComponent<EnemyAttack>();
            _staggeredState = GetComponent<EnemyStaggered>();
            _deathState = GetComponent<EnemyDeath>();
            _strafeState = GetComponent<EnemyStrafe>();
        }

        private void OnEnable()
        {
            _detection.OnTargetSightChanged += HandleTargetSightChanged;
            _detection.OnNoiseHeard += HandleNoiseHeard;
            _health.OnHealthDecreased += HandleDamaged;
            _health.OnHealthDepleted += HandleDied;
            _investigateState.OnSearchEnded += HandleSearchEnded;
            _alertState.OnAlertEnded += HandleAlertEnded;
            _attackState.OnAttackEnded += HandleAttackEnded;
            _staggeredState.OnStaggerEnded += HandleStaggerEnded;
            if (_strafeState) _strafeState.OnStrafeEnded += Pursue;
        }

        private void OnDisable()
        {
            _detection.OnTargetSightChanged -= HandleTargetSightChanged;
            _detection.OnNoiseHeard -= HandleNoiseHeard;
            _health.OnHealthDecreased -= HandleDamaged;
            _health.OnHealthDepleted -= HandleDied;
            _investigateState.OnSearchEnded -= HandleSearchEnded;
            _alertState.OnAlertEnded -= HandleAlertEnded;
            _attackState.OnAttackEnded -= HandleAttackEnded;
            _staggeredState.OnStaggerEnded -= HandleStaggerEnded;
            if (_strafeState) _strafeState.OnStrafeEnded -= Pursue;
        }

        private void Start() => _stateMachine.ChangeState(_idleState);

        private void FixedUpdate()
        {
            if (!_isAware || IsBusy || !_detection.IsTargetInSight || !_attackState.IsTargetInRange) return;
            _stateMachine.ChangeState(_attackState);
        }

        private void HandleTargetSightChanged(bool isTargetInSight)
        {
            if (IsBusy) return;
            Engage();
        }

        private void HandleNoiseHeard(Vector3 position)
        {
            if (IsBusy || _chaseState.IsCurrentState) return;
            Investigate(position);
        }

        private void Engage()
        {
            if (_isAware || !_detection.IsTargetInSight) {
                Pursue();
                return;
            }
            _stateMachine.ChangeState(_alertState);
        }

        private void Pursue()
        {
            if (!_detection.IsTargetInSight) {
                Investigate(_detection.LastKnownPosition);
                return;
            }
            _stateMachine.ChangeState(_attackState.IsTargetInRange ? _attackState : _chaseState);
        }

        private void Investigate(Vector3 position)
        {
            _investigateState.SetSearchPoint(position);
            _stateMachine.ChangeState(_investigateState);
        }

        private void HandleAlertEnded()
        {
            _isAware = true;
            Pursue();
        }

        private void HandleSearchEnded()
        {
            _isAware = false;
            _stateMachine.ChangeState(_idleState);
        }

        private void HandleAttackEnded()
        {
            if (_detection.IsTargetInSight && _strafeState && _strafeState.TryPickStrafePoint()) {
                _stateMachine.ChangeState(_strafeState);
                return;
            }
            if (_detection.IsTargetInSight && _attackState.IsTargetInRange) return;
            Pursue();
        }

        private void HandleDamaged(int damage)
        {
            if (_deathState.IsCurrentState || damage < data.staggerDamageThreshold) return;
            if (!_staggeredState.IsCurrentState) _preStaggerState = _stateMachine.CurrentState;
            _stateMachine.ChangeState(_staggeredState);
        }

        private void HandleStaggerEnded()
        {
            if (_isAware || _detection.IsTargetInSight) {
                Engage();
            } else {
                _stateMachine.ChangeState(_preStaggerState);
            }
        }

        private void HandleDied() => _stateMachine.ChangeState(_deathState);
    }
}
