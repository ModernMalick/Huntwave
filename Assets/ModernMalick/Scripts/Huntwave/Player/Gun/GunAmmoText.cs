using ModernMalick.UI;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class GunAmmoText : MonoBehaviour
    {
        [SerializeField] private PlayerEquipment playerEquipment;
        [SerializeField] private DynamicText ammoText;
        [SerializeField] private DynamicProgress reloadProgress;

        private Gun _activeGun;
        
        private void OnEnable() => playerEquipment.OnActiveEquipmentChanged += HandleActiveEquipmentChanged;
        private void OnDisable()
        {
            playerEquipment.OnActiveEquipmentChanged -= HandleActiveEquipmentChanged;
            UnsubscribeGun();
        }
        
        private void HandleActiveEquipmentChanged(Equipment newEquipment)
        {
            UnsubscribeGun();
            
            if (newEquipment is not Gun gun)
            {
                _activeGun = null;
                ammoText.gameObject.SetActive(false);
                reloadProgress.gameObject.SetActive(false);
                return;
            }
            
            _activeGun = gun;
            ammoText.gameObject.SetActive(true);
            reloadProgress.gameObject.SetActive(true);
            _activeGun.Magazine.OnMagazineAmmoChanged += HandleAmmoChanged;
            _activeGun.Magazine.ReloadTimer.OnTimerStart += HandleReloadStarted;
            _activeGun.Magazine.ReloadTimer.OnTimerProgressChanged += reloadProgress.UpdateProgress;
            _activeGun.Magazine.ReloadTimer.OnTimerComplete += HandleReloadEnded;
        }

        private void HandleAmmoChanged(int currentAmmo) => ammoText.UpdateText($"{currentAmmo} / {_activeGun.Data.magazineSize}");
        private void HandleReloadStarted() => reloadProgress.gameObject.SetActive(true);
        private void HandleReloadEnded() => reloadProgress.gameObject.SetActive(false);

        private void UnsubscribeGun()
        {
            if (_activeGun == null) return;
            _activeGun.Magazine.OnMagazineAmmoChanged -= HandleAmmoChanged;
            _activeGun.Magazine.ReloadTimer.OnTimerStart -= HandleReloadStarted;
            _activeGun.Magazine.ReloadTimer.OnTimerProgressChanged -= reloadProgress.UpdateProgress;
            _activeGun.Magazine.ReloadTimer.OnTimerComplete -= HandleReloadEnded;
        }
    }
}