using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(PlayerHeight))]
    public class PlayerWalk : PlayerMovementState
    {
        [SerializeField] private float walkSpeed;
        [SerializeField] private float walkNoiseRadius;
        
        public override void Enter()
        {
            base.Enter();
            playerPhysics.SetSpeed(walkSpeed);
            playerHeight.ToggleCrouch(false);
            playerFootsteps.SetFootstepRadius(walkNoiseRadius);
        }
    }
}