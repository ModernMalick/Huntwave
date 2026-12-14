using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerFootsteps : MonoBehaviour
    {
        [SerializeField] private PlayerMovementPhysics playerPhysics;
        [SerializeField] private PlayerGround playerGround;
        [SerializeField] private float stepDistance = 2f;
        [SerializeField] private float minSpeed = 0.2f;

        public event Action<Vector3, float> OnFootstepEmitted;

        private float _stepTimer;
        private float _currentFootstepRadius;

        private float CurrentSpeed => playerPhysics.CurrentSpeed;
        private bool IsMoving => playerPhysics.MoveInput != Vector2.zero && CurrentSpeed > minSpeed;
        private bool IsGrounded => playerGround.IsGrounded();

        public void SetFootstepRadius(float radius) => _currentFootstepRadius = radius;

        private void Update()
        {
            if (!IsGrounded || !IsMoving) {
                _stepTimer = 0f;
                return;
            }

            var stepInterval = stepDistance / CurrentSpeed;
            _stepTimer += Time.deltaTime;

            if (!(_stepTimer >= stepInterval)) return;
            _stepTimer -= stepInterval;
            EmitFootstep();
        }

        private void EmitFootstep()
        {
            OnFootstepEmitted?.Invoke(transform.position, _currentFootstepRadius);
            NoiseManager.Instance?.EmitNoise(transform.position, _currentFootstepRadius);
        }
    }
}