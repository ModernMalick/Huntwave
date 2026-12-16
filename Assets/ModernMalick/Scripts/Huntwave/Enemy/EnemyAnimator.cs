using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(StateMachine))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private float dampTime;

        private Animator _animator;
        private NavMeshAgent _agent;
        private StateMachine _stateMachine;

        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");
        private static readonly int Death = Animator.StringToHash("Death");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _agent = GetComponent<NavMeshAgent>();
            _stateMachine = GetComponent<StateMachine>();
        }

        private void OnEnable()
        {
            _stateMachine.OnStateChanged += HandleStateChange;
        }

        private void OnDisable()
        {
            _stateMachine.OnStateChanged += HandleStateChange;
        }

        private void Update()
        {
            var localVelocity = transform.InverseTransformDirection(_agent.velocity.normalized);
            _animator.SetFloat(MoveX, localVelocity.x, dampTime, Time.deltaTime);
            _animator.SetFloat(MoveY, localVelocity.z,  dampTime, Time.deltaTime);
        }

        private void HandleStateChange(State newState)
        {
            if (newState is EnemyDeath) _animator.CrossFade(Death, 0);
        }
    }
}
