using System;
using ModernMalick.Patterns;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class NoiseManager : Singleton<NoiseManager>
    {
        [SerializeField] private float gizmoDuration = 1f;
        
        public event Action<Vector3, float> OnNoiseEmitted;
        
        private Vector3 _noisePosition;
        private float _noiseRadius;
        private float _remainingTime;
        
        private void Update()
        {
            if (_remainingTime > 0f) _remainingTime = Mathf.Max(0f, _remainingTime - Time.deltaTime);
        }

        public void EmitNoise(Vector3 position, float radius)
        {
            OnNoiseEmitted?.Invoke(position, radius);
            _noisePosition = position;
            _noiseRadius = radius;
            _remainingTime = gizmoDuration;
        }
        
        private void OnDrawGizmos()
        {
            if (_remainingTime <= 0f) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_noisePosition, _noiseRadius);
        }
    }
}