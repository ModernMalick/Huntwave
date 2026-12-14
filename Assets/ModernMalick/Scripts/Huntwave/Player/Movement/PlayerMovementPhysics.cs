using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovementPhysics : MonoBehaviour
    {
        private Rigidbody _rigidbody;
        private Transform _cameraTransform;
        
        private float _currentSpeed;
        private float _currentSpeedMultiplier = 1;
        public float CurrentSpeed => _currentSpeed * _currentSpeedMultiplier;
        public Vector2 MoveInput { get; private set; }

        private void Awake()
        {
            _cameraTransform = Camera.main?.transform;
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            var targetVelocity = GetWorldInput() * _currentSpeed * _currentSpeedMultiplier;
            _rigidbody.linearVelocity = new Vector3(targetVelocity.x, _rigidbody.linearVelocity.y, targetVelocity.z);
        }
        
        public void SetSpeed(float speed) =>  _currentSpeed = speed;
        public void MultiplySpeed(float multiplier) => _currentSpeedMultiplier *= multiplier;
        
        private void OnMove(InputValue value) => MoveInput = value.Get<Vector2>();
        
        private Vector3 GetWorldInput()
        {
            var input = new Vector3(MoveInput.x, 0f, MoveInput.y);
            
            var camForward = _cameraTransform.forward;
            var camRight = _cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            
            return camForward * input.z + camRight * input.x;
        }
    }
}