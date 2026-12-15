using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(PlayerEquipment))]
    public class PlayerGun : MonoBehaviour
    {
        [SerializeField] private PlayerCamera playerCamera;
        [SerializeField] private GameObject crosshair;

        [Header("Movement")] [SerializeField] private PlayerMovementController playerMovementController;
        [SerializeField] private PlayerMovementPhysics playerMovementPhysics;
        [SerializeField, Range(0,1)] private float adsSpeedMultiplier;

        private PlayerEquipment _playerEquipment;
        private Gun _activeGun;
        private float _currentMultiplier;

        private void Awake() => _playerEquipment = GetComponent<PlayerEquipment>();
        private void OnEnable() => _playerEquipment.OnActiveEquipmentChanged += HandleActiveEquipmentChanged;
        private void OnDisable()
        {
            _playerEquipment.OnActiveEquipmentChanged -= HandleActiveEquipmentChanged;
            UnsubscribeGun();
        }

        private void HandleActiveEquipmentChanged(Equipment newEquipment)
        {
            UnsubscribeGun();

            if (newEquipment is not Gun gun)
            {
                _activeGun = null;
                return;
            }

            _activeGun = gun;
            _activeGun.OnShotFired += HandleGunShot;
            _activeGun.OnAdsChanged += playerCamera.ToggleAds;
            _activeGun.OnAdsChanged += HandleAds;
        }

        private void HandleGunShot()
        {
            playerCamera.ApplyRecoil(_activeGun.Data.recoilData);
            NoiseManager.Instance.EmitNoise(playerCamera.transform.position, _activeGun.Data.noiseRadius);
        }

        private void HandleAds(bool adsActive)
        {
            var newMultiplier = adsActive ? adsSpeedMultiplier : 1 / adsSpeedMultiplier;
            if (Mathf.Approximately(newMultiplier, _currentMultiplier)) return;
            _currentMultiplier = newMultiplier;
            playerMovementController.SetCanSprint(!adsActive);
            playerMovementPhysics.MultiplySpeed(_currentMultiplier);
            crosshair.SetActive(!adsActive);
        }

        private void UnsubscribeGun()
        {
            if (_activeGun == null) return;
            _activeGun.OnShotFired -= HandleGunShot;
            _activeGun.OnAdsChanged -= playerCamera.ToggleAds;
            _activeGun.OnAdsChanged -= HandleAds;
        }
    }
}
