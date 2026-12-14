using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyDetection : MonoBehaviour
    {
        [SerializeField] private Transform eyes;

        public event Action<bool> OnTargetSightChanged;
        public event Action<Vector3> OnNoiseHeard;

        public Transform Target { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public bool IsTargetInSight { get; private set; }

        private EnemyData _data;
        private bool _hasStarted;

        private void Awake()
        {
            _data = GetComponent<Enemy>().Data;
            Target = GameObject.FindGameObjectWithTag("Player").transform;
        }

        private void Start()
        {
            _hasStarted = true;
            SubscribeToNoise();
        }

        private void OnEnable()
        {
            if (_hasStarted) SubscribeToNoise();
        }

        private void OnDisable()
        {
            if (NoiseManager.Instance) NoiseManager.Instance.OnNoiseEmitted -= HandleNoiseEmitted;
        }

        private void FixedUpdate()
        {
            SetTargetInSight(CanSeeTarget());
            if (IsTargetInSight) LastKnownPosition = Target.position;
        }

        private void SubscribeToNoise()
        {
            if (NoiseManager.Instance) NoiseManager.Instance.OnNoiseEmitted += HandleNoiseEmitted;
        }

        private void SetTargetInSight(bool isInSight)
        {
            if (IsTargetInSight == isInSight) return;
            IsTargetInSight = isInSight;
            OnTargetSightChanged?.Invoke(isInSight);
        }

        private bool CanSeeTarget()
        {
            var toTarget = Target.position - eyes.position;
            if (toTarget.magnitude > _data.visionDistance) return false;
            if (Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(toTarget, transform.up)) > _data.visionAngle * 0.5f) return false;
            return Physics.Raycast(eyes.position, toTarget, out var hit, _data.visionDistance, _data.visionMask, QueryTriggerInteraction.Ignore) && hit.transform == Target;
        }

        private void HandleNoiseEmitted(Vector3 position, float radius)
        {
            if (Vector3.Distance(position, transform.position) <= radius) OnNoiseHeard?.Invoke(position);
        }

        private void OnDrawGizmosSelected()
        {
            if (!eyes || !_data) return;
            var halfAngle = _data.visionAngle * 0.5f;
            Gizmos.color = Color.orange;
            Gizmos.DrawRay(eyes.position, transform.forward * _data.visionDistance);
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(eyes.position, Quaternion.AngleAxis(-halfAngle, transform.up) * transform.forward * _data.visionDistance);
            Gizmos.DrawRay(eyes.position, Quaternion.AngleAxis(halfAngle, transform.up) * transform.forward * _data.visionDistance);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _data.alertRadius);
        }
    }
}
