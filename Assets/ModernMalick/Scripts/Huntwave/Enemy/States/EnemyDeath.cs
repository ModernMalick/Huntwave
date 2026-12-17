using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyDeath : EnemyState
    {
        private Collider[] _colliders;
        private NavMeshAgent _agent;

        protected override void Awake()
        {
            base.Awake();
            _colliders = GetComponentsInChildren<Collider>();
            _agent = GetComponent<NavMeshAgent>();
        }

        public override void Enter()
        {
            base.Enter();
            animator.CrossFade("Death", crossFadeDuration);
            foreach (var collider in _colliders)
            {
                collider.enabled = false;
            }
            _agent.enabled = false;
        }
    }
}
