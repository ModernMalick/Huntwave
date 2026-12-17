using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerSprint : PlayerMovementState
    {
        [SerializeField] private float sprintSpeed;

        public event Action OnStopSprintRequested;

        public override void Enter()
        {
            base.Enter();
            playerPhysics.SetSpeed(sprintSpeed);
            playerHeight.ToggleCrouch(false);
        }

        public override void Tick() => CheckStopSprint();

        private void CheckStopSprint()
        {
            if (!IsCurrentState || playerPhysics.MoveInput.y > 0) return;
            OnStopSprintRequested?.Invoke();
        }
    }
}
