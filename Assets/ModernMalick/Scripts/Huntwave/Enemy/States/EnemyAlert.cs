using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyAlert : EnemyState
    {
        public event Action OnAlertEnded;

        public override Vector3? FacingPoint => detection.LastKnownPosition;

        public override void Enter()
        {
            base.Enter();
            Invoke(nameof(RaiseAlert), data.alertDuration);
        }

        private void RaiseAlert()
        {
            if (NoiseManager.Instance) NoiseManager.Instance.EmitNoise(transform.position, data.alertRadius);
            OnAlertEnded?.Invoke();
        }
    }
}
