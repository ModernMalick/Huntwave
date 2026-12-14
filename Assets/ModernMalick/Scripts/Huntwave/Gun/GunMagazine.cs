using System;
using ModernMalick.Timing;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class GunMagazine : MonoBehaviour
    {
        public event Action<int> OnMagazineAmmoChanged;
        
        private int _currentMagazine;
        public int CurrentMagazine
        {
            get => _currentMagazine;
            private set
            {
                _currentMagazine = value;
                OnMagazineAmmoChanged?.Invoke(value);
            }
        }
        
        public bool IsReloading { get; private set; }
        public Timer ReloadTimer { get; private set; }

        private GunData _gunData;
        
        private void Awake() => ReloadTimer ??= new Timer(0);
        private void Start() => CurrentMagazine = _gunData.magazineSize;
        private void OnEnable() => ReloadTimer.OnTimerComplete += OnReloadComplete;
        private void OnDisable() => ReloadTimer.OnTimerComplete -= OnReloadComplete;
        private void Update() => ReloadTimer.Tick(Time.deltaTime);
        
        public void SetData(GunData data)
        {
            _gunData = data;
            ReloadTimer ??= new Timer(0);
            ReloadTimer.SetDuration(_gunData.reloadDuration);
        }

        public bool HasAmmo => CurrentMagazine > 0;
        public void ConsumeAmmo() => CurrentMagazine--;
        
        public void TryReload()
        {
            if (IsReloading || CurrentMagazine == _gunData.magazineSize) return;
            IsReloading = true;
            ReloadTimer.Start();
        }

        private void OnReloadComplete()
        {
            CurrentMagazine = _gunData.magazineSize;
            IsReloading = false;
        }
    }
}