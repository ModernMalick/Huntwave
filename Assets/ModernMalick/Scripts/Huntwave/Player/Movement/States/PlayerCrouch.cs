using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerCrouch : PlayerMovementState
    {
        [SerializeField] private float crouchSpeed;
        [SerializeField] private float crouchNoiseRadius;

        public override void Enter()
        {
            base.Enter();
            playerPhysics.SetSpeed(crouchSpeed);
            playerHeight.ToggleCrouch(true);
            playerFootsteps.SetFootstepRadius(crouchNoiseRadius);
        }
    }
}