using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    public class EnemyPatrol : EnemyState
    {
        private Coroutine _patrolRoutine;

        public override void Enter()
        {
            base.Enter();
            _patrolRoutine = StartCoroutine(PatrolRoutine());
        }

        public override void Exit()
        {
            base.Exit();
            if (_patrolRoutine == null) return;
            StopCoroutine(_patrolRoutine);
            _patrolRoutine = null;
        }

        private IEnumerator PatrolRoutine()
        {
            var wait = new WaitForSeconds(enemy.Data.patrolDelay);

            while (true)
            {
                if (TryGetPatrolPoint(out var destination))
                {
                    enemy.Agent.SetDestination(destination);
                    yield return new WaitUntil(() => !enemy.Agent.pathPending && enemy.Agent.remainingDistance <= enemy.Agent.stoppingDistance);
                }

                yield return wait;
            }
        }

        private bool TryGetPatrolPoint(out Vector3 result)
        {
            for (var i = 0; i < 10; i++) {
                var randomOffset = Random.insideUnitSphere * enemy.Data.patrolRadius;
                randomOffset.y = 0f;

                if (!NavMesh.SamplePosition(transform.position + randomOffset, out var hit, 2.5f, NavMesh.AllAreas)) continue;

                var path = new NavMeshPath();
                if (!enemy.Agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete) continue;

                result = hit.position;
                return true;
            }

            result = transform.position;
            return false;
        }
    }
}
