using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private PlayerCameraData cameraData;
        [SerializeField] private Transform playerBody;

        [Header("Recoil")] 
        [SerializeField] private float snapSpeed = 20f;
        [SerializeField] private float returnSpeed = 10f;
        [SerializeField] private float returnDelay = 0.15f;
        
        private Vector3 _cameraOffset;
        
        private Vector2 _lookInput;
        
        private float _yaw;
        private float _pitch;

        private Vector2 _currentSensitivityModifier = Vector2.one;
        
        private float _yawAcceleration = 1.0f;
        private CameraRecoil _recoil;
        
        public Vector2 LookInput => _lookInput;
        public PlayerCameraData CameraData => cameraData;
        
        private void Awake()
        {
            _cameraOffset = transform.localPosition - playerBody.localPosition;
            var euler = playerBody.transform.localRotation.eulerAngles;
            _yaw = euler.y;
            _pitch = transform.localRotation.eulerAngles.x;
            _recoil = new CameraRecoil(snapSpeed, returnSpeed, returnDelay);
        }
        
        private void Update() => transform.localPosition = playerBody.localPosition + _cameraOffset;

        private void LateUpdate()
        {
            var deltaTime = Time.deltaTime;

            _yaw += _lookInput.x * cameraData.BaseSensitivity.x * _currentSensitivityModifier.x * _yawAcceleration * deltaTime;
            
            var lookInputY = _lookInput.y * cameraData.BaseSensitivity.y * _currentSensitivityModifier.y * deltaTime;
            var pitchDelta = _recoil.ProcessPitchInput(-lookInputY);
            
            _pitch += pitchDelta;
            _pitch = Mathf.Clamp(_pitch, -cameraData.MaxVerticalAngle, cameraData.MaxVerticalAngle);

            _recoil.Tick(deltaTime);

            var finalPitch = _pitch - _recoil.PitchOffset;
            var finalYaw = _yaw + _recoil.YawOffset;

            transform.localRotation = Quaternion.Euler(finalPitch, finalYaw, 0f);
        }

        private void OnLook(InputValue value)
        {
            var xSign = cameraData.InvertX ? -1 : 1;
            var ySign = cameraData.InvertY ? -1 : 1;
            var rawInput = value.Get<Vector2>();
            _lookInput = new Vector2(rawInput.x * xSign, rawInput.y * ySign);
        }

        public void MultiplySensitivity(Vector2 sensitivity) => _currentSensitivityModifier *= sensitivity;
        public void SetYawAcceleration(float acceleration) => _yawAcceleration = acceleration;
        
        public void ToggleAds(bool adsActive)
        {
            var modifier = adsActive ? CameraData.AdsSensitivityModifier : 1 / CameraData.AdsSensitivityModifier;
            MultiplySensitivity(Vector2.one * modifier);
        }
        
        public void ApplyRecoil(CameraRecoilData recoilData) => _recoil.Apply(recoilData);
    }
}