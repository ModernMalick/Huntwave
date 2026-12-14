using ModernMalick.Patterns.StateMachine;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(PlayerMovementPhysics))]
    [RequireComponent(typeof(PlayerHeight))]
    [RequireComponent(typeof(PlayerFootsteps))]
    public abstract class PlayerMovementState : State
    {
        protected PlayerMovementPhysics playerPhysics;
        protected PlayerHeight playerHeight;
        protected PlayerFootsteps playerFootsteps;
        
        protected virtual void Awake()
        {
            playerPhysics = GetComponent<PlayerMovementPhysics>();
            playerHeight = GetComponent<PlayerHeight>();
            playerFootsteps = GetComponent<PlayerFootsteps>();
        }
    }
}