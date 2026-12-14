using System;
using ModernMalick.Timing;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PlayerMovementPhysics))]
    [RequireComponent(typeof(PlayerHeight))]
    [RequireComponent(typeof(PlayerMovementController))]
    public class PlayerClimb : MonoBehaviour
    {
        [SerializeField] private PlayerGround playerGround;
        [SerializeField] private PlayerClimbCollider climbCollider;

        [Header("Metrics")]
        [SerializeField] private float climbSpeed;
        [SerializeField] private float climbDuration;

        private Rigidbody _rigidbody;
        private PlayerMovementPhysics _playerPhysics;
        private PlayerHeight _playerHeight;
        private PlayerMovementController _playerController;
        private bool _isClimbing;
        private Timer _climbTimer;

        public event Action<bool> OnClimbingChanged;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _climbTimer = new Timer(climbDuration);
            _playerPhysics = GetComponent<PlayerMovementPhysics>();
            _playerHeight = GetComponent<PlayerHeight>();
            _playerController = GetComponent<PlayerMovementController>();
        }

        private void OnEnable() => playerGround.OnLanded += _climbTimer.Reset;

        private void OnDisable() => playerGround.OnLanded -= _climbTimer.Reset;

        private void Update() => _climbTimer.Tick(Time.deltaTime);

        private void FixedUpdate()
        {
            var shouldStop = !_playerController.IsJumping || _climbTimer.IsFinished || _playerPhysics.MoveInput.y <= 0 || !_playerHeight.IsStanding;

            if (!shouldStop) {
                if (!_isClimbing) {
                    if (climbCollider.HasColliders) {
                        _isClimbing = true;
                        _climbTimer.Start();
                        OnClimbingChanged?.Invoke(true);
                    } else return;
                } else if (!climbCollider.HasColliders) shouldStop = true;
            }

            if (shouldStop) {
                if (!_isClimbing) return;
                _isClimbing = false;
                _climbTimer.Stop();
                OnClimbingChanged?.Invoke(false);
                return;
            }

            _rigidbody.linearVelocity = new Vector3(0, climbSpeed, 0);
        }
    }
}
