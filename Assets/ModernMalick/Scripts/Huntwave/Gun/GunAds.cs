using System;
using ModernMalick.Core.LeanTween;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class GunAds : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Transform adsRoot;
        [SerializeField] private Transform aimingPoint;
        
        [Header("Parameters")]
        [SerializeField] private float adsDistance = 0.2f;
        [SerializeField] private float adsTweenDuration = 0.1f;
        
        public event Action<bool> OnAdsChanged;
        
        public bool IsAdsActive { get; private set; }
        
        private Camera _playerCamera;
        private Vector3 _hipfireLocalPosition;

        private void Awake()
        {
            _playerCamera = Camera.main;
            _hipfireLocalPosition = adsRoot.localPosition;
        }

        public void ToggleAds(bool active)
        {
            IsAdsActive = active;
            ToggleAdsPosition();
            OnAdsChanged?.Invoke(IsAdsActive);
        }

        private void ToggleAdsPosition()
        {
            if (IsAdsActive) {
                var camTransform = _playerCamera.transform;
                var targetSightWorldPos = camTransform.position + camTransform.forward * adsDistance;
                
                var worldOffset = aimingPoint.position - adsRoot.position;
                var targetModelWorldPos = targetSightWorldPos - worldOffset;
                
                var targetLocalPos = adsRoot.parent != null 
                    ? adsRoot.parent.InverseTransformPoint(targetModelWorldPos) 
                    : targetModelWorldPos;
                
                LeanTween.moveLocal(adsRoot.gameObject, targetLocalPos, adsTweenDuration);
            } else LeanTween.moveLocal(adsRoot.gameObject, _hipfireLocalPosition, adsTweenDuration);
        }
    }
}