using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private float dampTime;

        private Animator _animator;
        private NavMeshAgent _agent;

        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            var localVelocity = transform.InverseTransformDirection(_agent.velocity.normalized);
            _animator.SetFloat(MoveX, localVelocity.x, dampTime, Time.deltaTime);
            _animator.SetFloat(MoveY, localVelocity.z,  dampTime, Time.deltaTime);
        }
    }
}
