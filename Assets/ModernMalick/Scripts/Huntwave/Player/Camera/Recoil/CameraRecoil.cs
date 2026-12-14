using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class CameraRecoil
    {
        private float _targetPitch;
        private float _targetYaw;
        private float _returnDelayTimer;
        
        private readonly float _snapSpeed;
        private readonly float _returnSpeed;
        private readonly float _returnDelay;
        
        public float PitchOffset { get; private set; }
        public float YawOffset { get; private set; }

        public CameraRecoil(float snapSpeed, float returnSpeed, float returnDelay)
        {
            _snapSpeed = snapSpeed;
            _returnSpeed = returnSpeed;
            _returnDelay = returnDelay;
        }

        public void Apply(CameraRecoilData recoilData)
        {
            _targetPitch += recoilData.recoilVerticalKick;
            _targetPitch = Mathf.Min(_targetPitch, recoilData.recoilMaxPitch);
            _targetYaw += Random.Range(-recoilData.recoilHorizontalRange, recoilData.recoilHorizontalRange);
            _returnDelayTimer = _returnDelay;
        }
        
        public float ProcessPitchInput(float pitchDelta)
        {
            if (_targetPitch <= 0f || pitchDelta <= 0f) return pitchDelta;
            var recoilConsumed = Mathf.Min(_targetPitch, pitchDelta);
            _targetPitch -= recoilConsumed;
            return pitchDelta - recoilConsumed;
        }

        public void Tick(float deltaTime)
        {
            PitchOffset = Mathf.Lerp(PitchOffset, _targetPitch, _snapSpeed * deltaTime);
            YawOffset = Mathf.Lerp(YawOffset, _targetYaw, _snapSpeed * deltaTime);
            
            if (_returnDelayTimer > 0f) {
                _returnDelayTimer -= deltaTime;
                return;
            }
            
            _targetPitch = Mathf.Lerp(_targetPitch, 0f, _returnSpeed * deltaTime);
            _targetYaw = Mathf.Lerp(_targetYaw, 0f, _returnSpeed * deltaTime);
        }
    }
}