using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    public class EnemyStrafe : EnemyState
    {
        [SerializeField, Range(0f, 1f)] private float strafeChance = 1f;
        [SerializeField] private float minDistance = 2f;
        [SerializeField] private float maxDistance = 4f;
        [SerializeField] private float strafeSpeed = 1.4f;
        [SerializeField] private float maxDuration = 3f;

        public event Action OnStrafeEnded;

        private Vector3 _strafePoint;
        public override Vector3? FacingPoint => detection.LastKnownPosition;
        public override float MoveSpeed => strafeSpeed;
        protected override bool IsMoving => true;

        public override void Enter()
        {
            base.Enter();
            StartCoroutine(Strafe());
        }

        public bool TryPickStrafePoint() => UnityEngine.Random.value <= strafeChance && TryGetStrafePoint(out _strafePoint);

        private IEnumerator Strafe()
        {
            if (!agent.SetDestination(_strafePoint)) {
                OnStrafeEnded?.Invoke();
                yield break;
            }
            var giveUpTime = Time.time + maxDuration;
            yield return null;
            while (!HasReachedDestination && Time.time < giveUpTime) yield return null;
            OnStrafeEnded?.Invoke();
        }

        private bool TryGetStrafePoint(out Vector3 point)
        {
            var position = transform.position;
            var offset = Vector3.ProjectOnPlane(position - detection.LastKnownPosition, Vector3.up);
            var center = position - offset;
            var radius = offset.magnitude;
            point = position;
            if (radius < minDistance) return false;

            var angle = UnityEngine.Random.Range(minDistance, maxDistance) / radius * Mathf.Rad2Deg;
            var side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            for (var attempt = 0; attempt < 2; attempt++, side = -side) {
                var candidate = center + Quaternion.AngleAxis(angle * side, Vector3.up) * offset;
                if (NavMesh.Raycast(position, candidate, out var hit, NavMesh.AllAreas)) candidate = hit.position;
                if ((candidate - position).sqrMagnitude < minDistance * minDistance) continue;
                point = candidate;
                return true;
            }
            return false;
        }

        private void OnValidate() => maxDistance = Mathf.Max(minDistance, maxDistance);
    }
}
