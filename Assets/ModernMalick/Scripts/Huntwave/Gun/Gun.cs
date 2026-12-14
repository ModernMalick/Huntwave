using System;
using System.Collections;
using ModernMalick.Patterns;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(GunMagazine))]
    [RequireComponent(typeof(GunAds))]
    [RequireComponent(typeof(ObjectFactory))]
    public class Gun : Equipment
    {
        [Header("Gun")]
        [SerializeField] private GunData data;
        [SerializeField] private Transform pelletOrigin;

        public event Action OnShotFired;
        public event Action<RaycastHit> OnHit;
        public event Action<bool> OnAdsChanged;

        public GunData Data => data;
        public GunMagazine Magazine { get; private set; }
        public GunAds Ads { get; private set; }

        private ObjectFactory _pelletFactory;
        private Camera _playerCamera;

        private float _lastAttackTime;
        private bool _isAttackPressed;

        private Coroutine _burstCoroutine;

        private void Awake()
        {
            _pelletFactory = GetComponent<ObjectFactory>();
            _playerCamera = Camera.main;

            Magazine = GetComponent<GunMagazine>();
            Magazine.SetData(data);

            Ads = GetComponent<GunAds>();

            _lastAttackTime = Time.time - 1 / data.fireRate;
        }

        private void OnDisable()
        {
            if (_burstCoroutine == null) return;
            StopCoroutine(_burstCoroutine);
            _burstCoroutine = null;
        }

        private void Update()
        {
            if (!_isAttackPressed) return;
            TryShoot();
            if(data.fireMode == GunFireMode.Auto) return;
            _isAttackPressed = false;
        }

        private bool CanShoot() => Time.time > _lastAttackTime + 1f / data.fireRate;

        public override void Holster()
        {
            base.Holster();
            if (!Ads.IsAdsActive) return;
            Ads.ToggleAds(false);
            OnAdsChanged?.Invoke(false);
        }

        public override void HandleUseInput(bool pressed)
        {
            base.HandleUseInput(pressed);
            _isAttackPressed = pressed;
        }

        private void TryShoot()
        {
            if (Magazine.IsReloading || !CanShoot()) return;

            if (!Magazine.HasAmmo) {
                Magazine.TryReload();
                return;
            }

            if (data.fireMode == GunFireMode.Burst) {
                _burstCoroutine = StartCoroutine(ExecuteBurstRoutine());
            } else {
                Magazine.ConsumeAmmo();
                Shoot();
                _lastAttackTime = Time.time;
            }
        }

        private void Shoot()
        {
            var currentSpreadAngle = data.baseSpread;

            if (Ads.IsAdsActive) currentSpreadAngle *= data.adsSpreadModifier;

            for (var i = 0; i < data.pelletCount; i++) {
                var spread = Random.insideUnitCircle * Mathf.Tan(currentSpreadAngle * Mathf.Deg2Rad);
                var direction = (_playerCamera.transform.forward +
                                 _playerCamera.transform.right * spread.x +
                                 _playerCamera.transform.up * spread.y).normalized;

                var rayOrigin = _playerCamera.transform.position;
                var start = pelletOrigin.position;
                var end = rayOrigin + direction * data.maxRange;

                var hasHit = Physics.Raycast(rayOrigin, direction, out var hit, data.maxRange, data.mask);
                if (hasHit) end = hit.point;

                var pellet = _pelletFactory.GetFromPool();
                pellet.transform.position = start;
                pellet.transform.rotation = Quaternion.LookRotation(end - start);

                StartCoroutine(PelletMovementRoutine(pellet, start, end, hasHit ? hit : default));
            }

            _lastAttackTime = Time.time;
            OnShotFired?.Invoke();
        }

        private void OnReload(InputValue value)
        {
            if (!IsEquipped) return;
            Magazine.TryReload();
        }

        private void OnAds(InputValue value)
        {
            if (!IsEquipped) return;
            Ads.ToggleAds(value.isPressed);
            OnAdsChanged?.Invoke(value.isPressed);
        }

        private IEnumerator PelletMovementRoutine(GameObject pellet, Vector3 start, Vector3 end, RaycastHit hit)
        {
            var distance = Vector3.Distance(start, end);
            var duration = distance / data.pelletSpeed;
            var elapsed = 0f;

            while (elapsed < duration) {
                if (pellet == null) yield break;
                pellet.transform.position = Vector3.Lerp(start, end, elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            if (pellet == null) yield break;
            pellet.transform.position = end;

            if (hit.collider != null) {
                OnHit?.Invoke(hit);
                var finalDamage = data.pelletDamage;
                if (distance > data.falloffStartDistance) {
                    var t = Mathf.Clamp01((distance - data.falloffStartDistance) / (data.falloffEndDistance - data.falloffStartDistance));
                    finalDamage = (int) Mathf.Lerp(data.pelletDamage, data.pelletDamage * 0.5f, t);
                }
                HealthComponent.TryModifyHealth(hit.collider.gameObject, -finalDamage);
            }

            _pelletFactory.ReturnToPool(pellet);
        }

        private IEnumerator ExecuteBurstRoutine()
        {
            var shotsToFire = Mathf.Min(data.burstCount, Magazine.CurrentMagazine);

            for (var i = 0; i < shotsToFire; i++) {
                if (!Magazine.HasAmmo) break;

                Magazine.ConsumeAmmo();
                Shoot();

                if (i < shotsToFire - 1) {
                    yield return new WaitForSeconds(data.burstDelay);
                }
            }

            _lastAttackTime = Time.time;
            _burstCoroutine = null;
        }
    }
}
