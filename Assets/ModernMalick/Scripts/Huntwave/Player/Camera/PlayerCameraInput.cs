using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(PlayerCamera))]
    public class PlayerCameraInput : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        
        private PlayerCamera _playerCamera;
        private Vector2 _currentSensitivity;
        private float _accelerationTimer;

        private void Awake() => _playerCamera = GetComponent<PlayerCamera>();

        private void OnEnable() => playerInput.onControlsChanged += OnControlsChanged;

        private void OnDisable() => playerInput.onControlsChanged -= OnControlsChanged;
        
        private void Start() => UpdateSensitivity();

        private void Update()
        {
            if (!IsGamepad()) return;
            
            if (_playerCamera.LookInput.magnitude > _playerCamera.CameraData.GamepadAccelThreshold)
            {
                _accelerationTimer += Time.deltaTime;
                var rampProgress = Mathf.Clamp01(_accelerationTimer / _playerCamera.CameraData.GamepadAccelDuration);
                var dynamicMultiplier = Mathf.Lerp(1f, _playerCamera.CameraData.GamepadAccelAmount * _playerCamera.CameraData.GamepadAccelScaler, rampProgress);
                _playerCamera.SetYawAcceleration(dynamicMultiplier);
            }
            else
            {
                _accelerationTimer = 0f;
                _playerCamera.SetYawAcceleration(1);
            }
        }

        private void OnControlsChanged(PlayerInput input) => UpdateSensitivity();

        private void UpdateSensitivity()
        {
            if (!_playerCamera) return;
            
            if (_currentSensitivity != Vector2.zero)
            {
                _playerCamera.MultiplySensitivity(new Vector2(1 / _currentSensitivity.x, 1 / _currentSensitivity.y));
            }
            
            _currentSensitivity = IsGamepad() ? _playerCamera.CameraData.GamepadSensitivity * _playerCamera.CameraData.GamepadSensitivityScaler : _playerCamera.CameraData.MouseSensitivity * _playerCamera.CameraData.MouseSensitivityScaler;
            _playerCamera.MultiplySensitivity(_currentSensitivity);
            
            if (IsGamepad()) return;
            _playerCamera.SetYawAcceleration(1);
        }
        
        private bool IsGamepad() => playerInput.currentControlScheme == "Gamepad";
    }
}