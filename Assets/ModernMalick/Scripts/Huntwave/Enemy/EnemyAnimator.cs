using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private float crossfadeTime = 0.25f;
        [SerializeField] private  float speedDampTime = 0.25f;

        private const string LocomotionState = "Locomotion";
        private const string AlertState = "Alert";
        private const string StrafeState = "Strafe";
        private const string AttackState = "Attack";
        private const string StaggeredState = "Staggered";
        private const string DeathState = "Death";
        private static readonly int SPEED = Animator.StringToHash("Speed");
        private static readonly int VELOCITY_X = Animator.StringToHash("VelocityX");
        private static readonly int VELOCITY_Z = Animator.StringToHash("VelocityZ");

        private Animator _animator;
        private StateMachine _stateMachine;
        private NavMeshAgent _agent;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _stateMachine = GetComponent<StateMachine>();
            _agent = GetComponent<NavMeshAgent>();
        }

        private void OnEnable() => _stateMachine.OnStateChanged += HandleStateChanged;

        private void OnDisable() => _stateMachine.OnStateChanged -= HandleStateChanged;

        private void FixedUpdate()
        {
            var velocity = _agent.velocity;
            var localVelocity = transform.InverseTransformDirection(velocity);
            _animator.SetFloat(SPEED, velocity.magnitude, speedDampTime, Time.deltaTime);
            _animator.SetFloat(VELOCITY_X, localVelocity.x, speedDampTime, Time.deltaTime);
            _animator.SetFloat(VELOCITY_Z, localVelocity.z, speedDampTime, Time.deltaTime);
        }

        private void HandleStateChanged(State state) => _animator.CrossFade(GetAnimatorState(state), crossfadeTime);

        private static string GetAnimatorState(State state) => state switch
        {
            EnemyAlert => AlertState,
            EnemyStrafe => StrafeState,
            EnemyAttack => AttackState,
            EnemyStaggered => StaggeredState,
            EnemyDeath => DeathState,
            _ => LocomotionState
        };
    }
}
