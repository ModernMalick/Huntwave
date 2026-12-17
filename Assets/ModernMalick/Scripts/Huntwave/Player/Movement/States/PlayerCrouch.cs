using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerCrouch : PlayerMovementState
    {
        [SerializeField] private float crouchSpeed;

        public override void Enter()
        {
            base.Enter();
            playerPhysics.SetSpeed(crouchSpeed);
            playerHeight.ToggleCrouch(true);
        }
    }
}
