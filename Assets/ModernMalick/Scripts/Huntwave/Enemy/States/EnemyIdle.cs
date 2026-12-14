using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    public class EnemyIdle : EnemyState
    {
        private const float RoamSampleDistance = 2f;
        private const int RoamSampleAttempts = 10;

        private WaitForSeconds _roamWait;

        protected override bool IsMoving => true;

        protected override void Awake()
        {
            base.Awake();
            _roamWait = new WaitForSeconds(data.roamDelay);
        }

        public override void Enter()
        {
            base.Enter();
            StartCoroutine(Roam());
        }

        private IEnumerator Roam()
        {
            while (true) {
                if (TryGetRoamPoint(out var point)) yield return MoveTo(point);
                yield return _roamWait;
            }
        }

        private bool TryGetRoamPoint(out Vector3 point)
        {
            for (var i = 0; i < RoamSampleAttempts; i++) {
                var offset = Random.insideUnitSphere * data.roamRadius;
                offset.y = 0f;
                if (!NavMesh.SamplePosition(transform.position + offset, out var hit, RoamSampleDistance, NavMesh.AllAreas)) continue;
                point = hit.position;
                return true;
            }
            point = transform.position;
            return false;
        }
    }
}
