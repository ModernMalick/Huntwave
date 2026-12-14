using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerSprint : PlayerMovementState
    {
        [SerializeField] private float sprintSpeed;
        [SerializeField] private float sprintNoiseRadius;
        
        public event Action OnStopSprintRequested;
        
        public override void Enter()
        {
            base.Enter();
            playerPhysics.SetSpeed(sprintSpeed);
            playerHeight.ToggleCrouch(false);
            playerFootsteps.SetFootstepRadius(sprintNoiseRadius);
        }

        public override void Tick() => CheckStopSprint();
        
        private void CheckStopSprint()
        {
            if (!IsCurrentState || playerPhysics.MoveInput.y > 0) return;
            OnStopSprintRequested?.Invoke();
        }
    }
}