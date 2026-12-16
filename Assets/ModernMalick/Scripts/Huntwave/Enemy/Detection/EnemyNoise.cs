using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyNoise : MonoBehaviour
    {
        public event Action<Vector3> OnNoiseHeard;

        private void Start() => NoiseManager.Instance.OnNoiseEmitted += HandleNoiseEmitted;

        private void OnDisable() => NoiseManager.Instance.OnNoiseEmitted -= HandleNoiseEmitted;

        private void HandleNoiseEmitted(Vector3 position, float radius)
        {
            if (Vector3.Distance(position, transform.position) <= radius) OnNoiseHeard?.Invoke(position);
        }
    }
}
