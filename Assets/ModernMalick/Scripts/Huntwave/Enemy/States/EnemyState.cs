using System.Collections;
using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyDetection))]
    public abstract class EnemyState : State
    {
        protected EnemyData data;
        protected NavMeshAgent agent;
        protected EnemyDetection detection;

        public virtual Vector3? FacingPoint => null;

        public virtual float MoveSpeed => data.moveSpeed;

        protected virtual bool IsMoving => false;

        protected bool HasReachedDestination => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

        protected virtual void Awake()
        {
            data = GetComponent<Enemy>().Data;
            agent = GetComponent<NavMeshAgent>();
            detection = GetComponent<EnemyDetection>();
        }

        public override void Enter()
        {
            base.Enter();
            if (agent.isOnNavMesh) agent.isStopped = !IsMoving;
        }

        public override void Exit()
        {
            StopAllCoroutines();
            CancelInvoke();
            base.Exit();
        }

        protected IEnumerator MoveTo(Vector3 destination)
        {
            if (!agent.SetDestination(destination)) yield break;
            yield return null;
            while (!HasReachedDestination) yield return null;
        }
    }
}
