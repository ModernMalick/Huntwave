using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Telegraphed volley weapon: a wind-up where the muzzle charges and a laser tracks the target, a short lock where the
    /// laser freezes (the dodge window), then a volley of slow, visible orbs fired straight at the locked point, then a cooldown.
    /// No deliberate misses: orbs go exactly where the laser pointed, so moving out of the line dodges them.
    /// </summary>
    [RequireComponent(typeof(Rifleman))]
    public class RiflemanWeapon : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private LineRenderer laser;
        [SerializeField] private Transform chargeOrb;
        [SerializeField] private Light muzzleFlash;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float chargeOrbMaxScale = 0.22f;
        [SerializeField] private LayerMask allyMask = 1 << 7;

        public event Action OnWindupStarted;
        public event Action OnShot;
        public event Action OnVolleyEnded;

        public bool IsAttacking { get; private set; }
        public bool IsWindingUp { get; private set; }
        public bool IsLocked { get; private set; }
        public bool IsReady => !IsAttacking && Time.time >= _readyTime;
        public float CooldownRemaining => Mathf.Max(0f, _readyTime - Time.time);
        public Transform Muzzle => muzzle;

        /// <summary>Tuning stats across all riflemen: orbs that hit something with health vs. level geometry.</summary>
        public static int OrbsOnTarget, OrbsOnLevel;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStats() => OrbsOnTarget = OrbsOnLevel = 0;

        private RiflemanData _data;
        private Coroutine _routine;
        private float _readyTime;
        private readonly List<Orb> _orbs = new();
        private readonly Stack<GameObject> _pool = new();
        private Transform _poolRoot;

        private class Orb
        {
            public GameObject Go;
            public TrailRenderer Trail;
            public Vector3 Position;
            public Vector3 Velocity;
            public float DieTime;
        }

        private void Awake()
        {
            _data = GetComponent<Rifleman>().Data;
            SetTelegraph(false, 0f);
        }

        private void OnDisable() => Cancel();

        private void OnDestroy()
        {
            if (_poolRoot) Destroy(_poolRoot.gameObject);
        }

        private void Update() => StepOrbs(Time.deltaTime);

        /// <summary>
        /// Start a wind-up and volley. aimPoint gives the current target point; canFire says whether the line of fire is clear.
        /// The attack cancels itself if the line stays blocked during the wind-up.
        /// </summary>
        public void StartAttack(Func<Vector3> aimPoint, Func<bool> canFire)
        {
            if (!IsReady) return;
            _routine = StartCoroutine(AttackRoutine(aimPoint, canFire));
        }

        public void Cancel()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = null;
            if (IsAttacking) _readyTime = Mathf.Max(_readyTime, Time.time + 0.6f);
            IsAttacking = false;
            IsWindingUp = false;
            IsLocked = false;
            SetTelegraph(false, 0f);
            if (muzzleFlash) muzzleFlash.enabled = false;
        }

        /// <summary>Whether another rifleman stands between the muzzle and the point.</summary>
        public bool IsAllyInLineOfFire(Vector3 point)
        {
            if (!muzzle) return false;
            var dir = point - muzzle.position;
            foreach (var hit in Physics.SphereCastAll(muzzle.position, _data.projectileRadius, dir, dir.magnitude, allyMask, QueryTriggerInteraction.Ignore))
                if (!hit.collider.transform.IsChildOf(transform)) return true;
            return false;
        }

        private IEnumerator AttackRoutine(Func<Vector3> aimPoint, Func<bool> canFire)
        {
            IsAttacking = true;
            IsWindingUp = true;
            OnWindupStarted?.Invoke();

            var start = Time.time;
            var lockAt = start + Mathf.Max(0f, _data.windupTime - _data.lockTime);
            var end = start + _data.windupTime;
            var target = aimPoint();
            var blockedFor = 0f;
            while (Time.time < end) {
                if (!IsLocked && Time.time >= lockAt) IsLocked = true;
                if (!IsLocked) target = aimPoint();
                blockedFor = canFire() ? 0f : blockedFor + Time.deltaTime;
                if (blockedFor > 0.25f) {
                    Cancel();
                    yield break;
                }
                SetTelegraph(true, Mathf.InverseLerp(start, end, Time.time), target);
                yield return null;
            }
            IsWindingUp = false;
            IsLocked = false;
            SetTelegraph(false, 0f);

            for (var i = 0; i < _data.shotsPerVolley; i++) {
                Fire(target);
                if (i < _data.shotsPerVolley - 1) yield return new WaitForSeconds(_data.shotInterval);
            }

            _readyTime = Time.time + UnityEngine.Random.Range(_data.volleyCooldown.x, _data.volleyCooldown.y);
            IsAttacking = false;
            _routine = null;
            OnVolleyEnded?.Invoke();
        }

        private void SetTelegraph(bool on, float charge, Vector3 target = default)
        {
            if (chargeOrb) {
                chargeOrb.gameObject.SetActive(on);
                chargeOrb.localScale = Vector3.one * (chargeOrbMaxScale * Mathf.SmoothStep(0.15f, 1f, charge));
            }
            if (!laser) return;
            laser.enabled = on;
            if (!on || !muzzle) return;
            laser.SetPosition(0, muzzle.position);
            laser.SetPosition(1, target);
            var width = IsLocked ? 0.045f : Mathf.Lerp(0.006f, 0.02f, charge);
            laser.startWidth = width;
            laser.endWidth = width;
            var color = IsLocked ? new Color(1f, 0.95f, 0.6f) : new Color(1f, 0.2f, 0.1f);
            laser.startColor = color;
            laser.endColor = color;
        }

        private void Fire(Vector3 target)
        {
            if (!muzzle) return;
            var origin = muzzle.position;
            var direction = (target - origin).normalized;
            var go = GetOrb();
            go.transform.position = origin;
            var trail = go.GetComponent<TrailRenderer>();
            if (trail) trail.Clear();
            _orbs.Add(new Orb { Go = go, Trail = trail, Position = origin, Velocity = direction * _data.projectileSpeed, DieTime = Time.time + _data.projectileLifetime });
            if (muzzleFlash) StartCoroutine(FlashRoutine());
            OnShot?.Invoke();
        }

        private IEnumerator FlashRoutine()
        {
            muzzleFlash.enabled = true;
            yield return new WaitForSeconds(0.05f);
            muzzleFlash.enabled = false;
        }

        private void StepOrbs(float dt)
        {
            for (var i = _orbs.Count - 1; i >= 0; i--) {
                var orb = _orbs[i];
                var step = orb.Velocity * dt;
                var done = Time.time >= orb.DieTime;
                if (!done && Physics.SphereCast(orb.Position, _data.projectileRadius, step.normalized, out var hit, step.magnitude, _data.hitMask, QueryTriggerInteraction.Ignore)) {
                    if (HealthComponent.TryModifyHealth(hit.collider.gameObject, -_data.projectileDamage)) OrbsOnTarget++;
                    else OrbsOnLevel++;
                    orb.Position = hit.point;
                    done = true;
                } else {
                    orb.Position += step;
                }
                orb.Go.transform.position = orb.Position;
                if (!done) continue;
                ReturnOrb(orb.Go);
                _orbs.RemoveAt(i);
            }
        }

        private GameObject GetOrb()
        {
            if (!_poolRoot) _poolRoot = new GameObject($"{name} Orbs").transform;
            var go = _pool.Count > 0 ? _pool.Pop() : Instantiate(projectilePrefab, _poolRoot);
            go.SetActive(true);
            return go;
        }

        private void ReturnOrb(GameObject go)
        {
            go.SetActive(false);
            _pool.Push(go);
        }
    }
}
