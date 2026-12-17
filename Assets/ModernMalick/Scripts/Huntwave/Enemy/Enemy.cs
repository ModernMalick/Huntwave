using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(EnemyChase))]
    [RequireComponent(typeof(EnemyAttack))]
    [RequireComponent(typeof(EnemyDeath))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private Transform eyes;
        [SerializeField] private float dampTime = 0.1f;

        public EnemyData Data => data;

        private NavMeshAgent _agent;
        private HealthComponent _healthComponent;
        private Animator _animator;
        private StateMachine _stateMachine;
        private EnemyChase _chaseState;
        private EnemyAttack _attackState;
        private EnemyDeath _deathState;
        private Transform _target;

        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _healthComponent = GetComponent<HealthComponent>();
            _animator = GetComponent<Animator>();
            _stateMachine = GetComponent<StateMachine>();
            _chaseState = GetComponent<EnemyChase>();
            _attackState = GetComponent<EnemyAttack>();
            _deathState = GetComponent<EnemyDeath>();
            _target = GameObject.FindGameObjectWithTag("Player").transform;
        }

        private void OnEnable()
        {
            _healthComponent.OnHealthDepleted += HandleDeath;
            _attackState.OnAttackEnded += HandleAttackEnded;
        }

        private void OnDisable()
        {
            _healthComponent.OnHealthDepleted -= HandleDeath;
            _attackState.OnAttackEnded -= HandleAttackEnded;
        }

        private void Start()
        {
            _agent.updateRotation = false;
            _agent.speed = data.walkSpeed;
            _chaseState.SetTarget(_target);
            _attackState.SetTarget(_target);
            _attackState.SetDelay(data.attackDelay);
            _stateMachine.ChangeState(_chaseState);
        }

        private void Update()
        {
            if (_deathState.IsCurrentState) return;

            var lookTarget = new Vector3(_target.position.x, transform.position.y, _target.position.z);
            transform.LookAt(lookTarget);

            var localVelocity = transform.InverseTransformDirection(_agent.velocity).normalized;
            _animator.SetFloat(MoveX, localVelocity.x, dampTime, Time.deltaTime);
            _animator.SetFloat(MoveY, localVelocity.z, dampTime, Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (_deathState.IsCurrentState) return;

            if (_chaseState.IsCurrentState && IsInRange() && IsTargetInSight()) {
                _stateMachine.ChangeState(_attackState);
            }
        }

        private bool IsInRange() => Vector3.Distance(transform.position, _target.position) <= data.maxRange;

        private bool IsTargetInSight()
        {
            Physics.Raycast(eyes.position, _target.position - eyes.position, out var hit);
            return hit.transform == _target;
        }

        private void HandleAttackEnded()
        {
            if (_deathState.IsCurrentState) return;
            _stateMachine.ChangeState(_chaseState);
        }

        private void HandleDeath()
        {
            _attackState.CancelInvoke();
            _stateMachine.ChangeState(_deathState);
        }
    }
}
