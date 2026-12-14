using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerJump : MonoBehaviour
    {
        [SerializeField] private PlayerGround playerGround;
        [SerializeField] private float jumpVelocity;

        private Rigidbody _rigidbody;
        
        public event Action OnJumped;

        private void Awake() => _rigidbody = GetComponent<Rigidbody>();

        private void OnJump(InputValue value)
        {
            if (!playerGround.IsGrounded()) return;
            _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, jumpVelocity, _rigidbody.linearVelocity.z);
            OnJumped?.Invoke();
        }
    }
}