using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(PlayerWalk))]
    [RequireComponent(typeof(PlayerSprint))]
    [RequireComponent(typeof(PlayerCrouch))]
    [RequireComponent(typeof(PlayerSlide))]
    [RequireComponent(typeof(PlayerJump))]
    [RequireComponent(typeof(PlayerHeight))]
    public class PlayerMovementController : MonoBehaviour
    {
        [SerializeField] private PlayerGround playerGround;

        private StateMachine _stateMachine;
        private PlayerWalk _walkState;
        private PlayerSprint _sprintState;
        private PlayerCrouch _crouchState;
        private PlayerSlide _slideState;
        private PlayerJump _playerJump;
        private PlayerHeight _playerPhysics;

        private bool _canSprint = true;
        public bool IsJumping { get; private set; }

        private void Awake()
        {
            _stateMachine = GetComponent<StateMachine>();
            _walkState = GetComponent<PlayerWalk>();
            _sprintState = GetComponent<PlayerSprint>();
            _crouchState = GetComponent<PlayerCrouch>();
            _slideState = GetComponent<PlayerSlide>();
            _playerJump = GetComponent<PlayerJump>();
            _playerPhysics = GetComponent<PlayerHeight>();
        }

        private void OnEnable()
        {
            _sprintState.OnStopSprintRequested += ToggleSprint;
            _slideState.OnStopSlideRequested += EndSlide;
            _playerJump.OnJumped += OnJumped;
            playerGround.OnLanded += OnLanded;
        }

        private void OnDisable()
        {
            _sprintState.OnStopSprintRequested -= ToggleSprint;
            _slideState.OnStopSlideRequested -= EndSlide;
            _playerJump.OnJumped -= OnJumped;
            playerGround.OnLanded -= OnLanded;
        }

        private void Start() => _stateMachine.ChangeState(_walkState);

        private void OnSprint(InputValue value) => ToggleSprint();

        private void OnCrouch(InputValue value) => ToggleCrouch();

        private void ToggleSprint()
        {
            if (_sprintState.IsCurrentState) {
                _stateMachine.ChangeState(_walkState);
            } else if (_canSprint) {
                if ((_crouchState.IsCurrentState || _slideState.IsCurrentState) && !_playerPhysics.CanStandUp()) return;
                _stateMachine.ChangeState(_sprintState);
            }
        }

        private void ToggleCrouch()
        {
            if (_sprintState.IsCurrentState) {
                _stateMachine.ChangeState(_slideState);
            } else if (_crouchState.IsCurrentState || _slideState.IsCurrentState) {
                if (_playerPhysics.CanStandUp()) _stateMachine.ChangeState(_walkState);
            } else {
                _stateMachine.ChangeState(_crouchState);
            }
        }

        private void EndSlide() => _stateMachine.ChangeState(_crouchState);

        private void OnJumped()
        {
            IsJumping = true;
            if (_crouchState.IsCurrentState) _stateMachine.ChangeState(_walkState);
        }

        public void SetCanSprint(bool value)
        {
            _canSprint = value;
            if (!_canSprint) StopSprint();
        }

        public void StopSprint()
        {
            if (_sprintState.IsCurrentState) _stateMachine.ChangeState(_walkState);
        }

        private void OnLanded() => IsJumping = false;
    }
}
