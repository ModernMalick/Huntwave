using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyVision : MonoBehaviour
    {
        [SerializeField] private Transform eyes;

        public event Action<EnemySightZone> OnSightZoneChanged;
        public event Action<bool> OnTargetSightChanged;

        public EnemySightZone CurrentZone { get; private set; } = EnemySightZone.None;
        public bool IsTargetInSight { get; private set; }

        private EnemyData _data;
        private Transform _target;
        private Collider _targetCollider;

        private void Start()
        {
            var enemy = GetComponent<Enemy>();
            _data = enemy.Data;
            _target = enemy.Target;
            _targetCollider = _target.GetComponentInChildren<Collider>();
        }

        private void FixedUpdate()
        {
            var zone = EvaluateSightZone();
            SetTargetInSight(zone != EnemySightZone.None);
            SetSightZone(zone);
        }

        private EnemySightZone EvaluateSightZone()
        {
            var targetPoint = _targetCollider ? _targetCollider.bounds.center : _target.position;
            var toTarget = targetPoint - eyes.position;
            var distSqr = toTarget.sqrMagnitude;
            var maxDistSqr = _data.peripheralDistance * _data.peripheralDistance;

            if (distSqr > maxDistSqr) return EnemySightZone.None;

            var angle = Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(toTarget, transform.up));
            if (angle > _data.peripheralAngle * 0.5f
                || !Physics.Raycast(eyes.position, toTarget.normalized, out var hit, _data.peripheralDistance, _data.visionMask, QueryTriggerInteraction.Ignore)
                || !hit.transform.IsChildOf(_target)) return EnemySightZone.None;

            var inFocused = distSqr <= _data.focusedDistance * _data.focusedDistance
                            && angle <= _data.focusedAngle * 0.5f;

            return inFocused ? EnemySightZone.Focused : EnemySightZone.Peripheral;
        }

        private void SetSightZone(EnemySightZone zone)
        {
            if (CurrentZone == zone) return;
            CurrentZone = zone;
            OnSightZoneChanged?.Invoke(zone);
        }

        private void SetTargetInSight(bool isInSight)
        {
            if (IsTargetInSight == isInSight) return;
            IsTargetInSight = isInSight;
            OnTargetSightChanged?.Invoke(isInSight);
        }

        private void OnDrawGizmosSelected()
        {
            if (!eyes || !_data) return;

            DrawCone(_data.peripheralAngle, _data.peripheralDistance, Color.yellow);
            DrawCone(_data.focusedAngle, _data.focusedDistance, new Color(1f, 0.5f, 0f));
        }

        private void DrawCone(float angle, float distance, Color color)
        {
            Gizmos.color = color;
            var half = angle * 0.5f;
            Gizmos.DrawRay(eyes.position, Quaternion.AngleAxis(-half, transform.up) * transform.forward * distance);
            Gizmos.DrawRay(eyes.position, Quaternion.AngleAxis(half, transform.up) * transform.forward * distance);
        }
    }
}
