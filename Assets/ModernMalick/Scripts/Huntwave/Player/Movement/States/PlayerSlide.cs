using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class PlayerSlide : PlayerMovementState
    {
        [SerializeField] private float startSpeed;
        [SerializeField] private float endSpeed;
        [SerializeField] private float duration;

        public event Action OnStopSlideRequested;
        
        private float elapsedTime;
        
        public override void Enter()
        {
            base.Enter();
            elapsedTime = 0f;
            playerPhysics.SetSpeed(startSpeed);
            playerHeight.ToggleCrouch(true);
        }

        public override void Tick()
        {
            elapsedTime += Time.deltaTime;
            var t = Mathf.Clamp01(elapsedTime / duration);
            var currentSpeed = Mathf.Lerp(startSpeed, endSpeed, t);
            
            playerPhysics.SetSpeed(currentSpeed);

            if (elapsedTime < duration && playerPhysics.MoveInput.y > 0) return;
            OnStopSlideRequested?.Invoke();
        }
    }
}