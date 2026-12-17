using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyChase : EnemyState
    {
        private NavMeshAgent _agent;

        protected override void Awake()
        {
            base.Awake();
            _agent = GetComponent<NavMeshAgent>();
        }

        public override void Enter()
        {
            base.Enter();
            _agent.isStopped = false;
            animator.CrossFade("Locomotion", crossFadeDuration);
        }

        public override void PhysicsTick()
        {
            base.PhysicsTick();
            if (!Target)  return;
            _agent.SetDestination(Target.position);
        }

        public override void Exit()
        {
            _agent.isStopped = true;
            _agent.velocity = Vector2.zero;
        }
    }
}
