using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(EnemyVision))]
    [RequireComponent(typeof(EnemyNoise))]
    public class EnemyDetection : MonoBehaviour
    {
        public event Action<float> OnAwarenessChanged;
        public event Action<EnemyAlertState> OnAlertStateChanged;

        public EnemyAlertState CurrentState { get; private set; } = EnemyAlertState.Idle;
        public float Awareness { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }

        private EnemyVision _vision;
        private EnemyNoise _noise;
        private EnemyData _data;
        private Transform _target;

        private void Awake()
        {
            _vision = GetComponent<EnemyVision>();
            _noise = GetComponent<EnemyNoise>();
        }

        private void Start()
        {
            var enemy = GetComponent<Enemy>();
            _data = enemy.Data;
            _target = enemy.Target;
        }

        private void OnEnable() => _noise.OnNoiseHeard += HandleNoiseHeard;

        private void OnDisable() => _noise.OnNoiseHeard -= HandleNoiseHeard;

        private void FixedUpdate()
        {
            if (_vision.IsTargetInSight) LastKnownPosition = _target.position;

            UpdateAwareness(_vision.CurrentZone, Time.fixedDeltaTime);
            UpdateAlertState();
        }

        private void HandleNoiseHeard(Vector3 noisePosition)
        {
            if (CurrentState == EnemyAlertState.Aggro) return;

            LastKnownPosition = noisePosition;
            var dist = Vector3.Distance(transform.position, noisePosition);
            var proximity = 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, _data.peripheralDistance));
            var gain = _data.maxNoiseAwareness * proximity;

            Awareness = Mathf.Clamp01(Awareness + gain);
            UpdateAlertState();
        }

        private void UpdateAwareness(EnemySightZone zone, float dt)
        {
            var delta = zone switch
            {
                EnemySightZone.Focused    => dt / Mathf.Max(0.01f, _data.focusedFillTime),
                EnemySightZone.Peripheral => dt / Mathf.Max(0.01f, _data.peripheralFillTime),
                _                    => -_data.awarenessDecayRate * dt
            };

            Awareness = Mathf.Clamp01(Awareness + delta);
            OnAwarenessChanged?.Invoke(Awareness);
        }

        private void UpdateAlertState()
        {
            var nextState = Awareness >= 1f ? EnemyAlertState.Aggro
                : Awareness >= _data.suspicionThreshold ? EnemyAlertState.Suspicious
                : EnemyAlertState.Idle;

            if (CurrentState == nextState) return;
            CurrentState = nextState;
            OnAlertStateChanged?.Invoke(nextState);

            if (nextState == EnemyAlertState.Aggro) NoiseManager.Instance.EmitNoise(_target.position, _data.alertRadius);
        }

        private void OnDrawGizmosSelected()
        {
            if (!_data) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _data.alertRadius);
        }
    }
}
