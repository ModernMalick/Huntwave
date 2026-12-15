using System;
using System.Collections.Generic;
using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    public enum NoiseKind { Footstep, Gunshot, Reload }

    /// <summary>
    /// Sight with a gradual awareness meter, plus hearing of the player's footsteps, gunshots and reloads.
    /// </summary>
    [RequireComponent(typeof(Rifleman))]
    public class RiflemanPerception : MonoBehaviour
    {
        [SerializeField] private Transform eyes;

        public event Action<Vector3> OnSuspicious;
        public event Action OnSpotted;
        public event Action<Vector3, NoiseKind> OnHeard;

        public Transform Target { get; private set; }
        public Collider TargetCollider { get; private set; }
        public HealthComponent TargetHealth { get; private set; }
        public Transform Eyes => eyes;

        public bool CanSeeTarget { get; private set; }
        public bool HasLastKnown { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public float LastSeenTime { get; private set; } = float.NegativeInfinity;
        public float Awareness { get; private set; }
        public bool IsWary { get; set; }
        public bool IsAwarenessLocked { get; private set; }
        public Vector3 TargetVelocity { get; private set; }

        public float TargetSpeed => new Vector3(TargetVelocity.x, 0f, TargetVelocity.z).magnitude;
        public bool TargetIsCrouched => TargetCollider && TargetCollider.bounds.size.y < 1.5f;
        public bool TargetIsReloading => Time.time < _targetReloadEnd;
        public float TargetHealthFraction => TargetHealth ? TargetHealth.HealthPercentage : 1f;
        public Vector3 TargetAimPoint => TargetCollider ? TargetCollider.bounds.center + Vector3.up * 0.2f : Target.position;
        public Vector3 TargetHeadPoint => TargetCollider ? new Vector3(TargetAimPoint.x, TargetCollider.bounds.max.y - 0.15f, TargetAimPoint.z) : Target.position;
        public Vector3 TargetGroundPoint => TargetCollider ? new Vector3(TargetCollider.bounds.center.x, TargetCollider.bounds.min.y, TargetCollider.bounds.center.z) : Target.position;
        public float DistanceToTarget => Vector3.Distance(transform.position, TargetGroundPoint);

        private RiflemanData _data;
        private Vector3 _lastTargetPosition;
        private float _targetReloadEnd;
        private bool _wasSuspicious;
        private float _nextHookTime;
        private readonly Dictionary<Gun, Action> _shotHandlers = new();
        private readonly Dictionary<Gun, Action> _reloadHandlers = new();
        private PlayerFootsteps _footsteps;

        private void Awake()
        {
            _data = GetComponent<Rifleman>().Data;
            var player = GameObject.FindGameObjectWithTag("Player");
            if (!player) return;
            Target = player.transform;
            TargetCollider = player.GetComponent<Collider>();
            TargetHealth = player.GetComponent<HealthComponent>();
            _lastTargetPosition = Target.position;
        }

        private void Start()
        {
            if (!Target) return;
            _footsteps = Target.root.GetComponentInChildren<PlayerFootsteps>(true);
            if (_footsteps) _footsteps.OnFootstepEmitted += HandleFootstep;
            HookGuns();
        }

        private void OnDestroy()
        {
            if (_footsteps) _footsteps.OnFootstepEmitted -= HandleFootstep;
            foreach (var pair in _shotHandlers) if (pair.Key) pair.Key.OnShotFired -= pair.Value;
            foreach (var pair in _reloadHandlers) if (pair.Key && pair.Key.Magazine != null) pair.Key.Magazine.ReloadTimer.OnTimerStart -= pair.Value;
            _shotHandlers.Clear();
            _reloadHandlers.Clear();
        }

        private void Update()
        {
            if (!Target) return;
            if (Time.time >= _nextHookTime) HookGuns();

            var dt = Time.deltaTime;
            if (dt > 0f) {
                var velocity = (Target.position - _lastTargetPosition) / dt;
                TargetVelocity = Vector3.Lerp(TargetVelocity, velocity, 1f - Mathf.Exp(-10f * dt));
            }
            _lastTargetPosition = Target.position;

            CanSeeTarget = CheckSight(out var inMainCone, out var distance);
            if (CanSeeTarget) {
                SetLastKnown(TargetGroundPoint);
                LastSeenTime = Time.time;
                RaiseAwareness(DetectionRate(inMainCone, distance) * dt);
            } else if (!IsAwarenessLocked && Time.time - LastSeenTime > _data.awarenessDecayDelay) {
                Awareness = Mathf.Max(0f, Awareness - _data.awarenessDecayRate * dt);
                if (Awareness < _data.suspicionThreshold * 0.5f) _wasSuspicious = false;
            }
        }

        public void SetLastKnown(Vector3 position)
        {
            LastKnownPosition = position;
            HasLastKnown = true;
        }

        public void ClearLastKnown() => HasLastKnown = false;

        public void LockAwareness(bool locked)
        {
            IsAwarenessLocked = locked;
            if (locked) Awareness = 1f;
        }

        /// <summary>Jump to full awareness. With notify off (squad callouts) no spotted event fires, so callouts don't chain across the map.</summary>
        public void ForceAware(bool notify = true)
        {
            var wasSpotted = Awareness >= 1f;
            Awareness = 1f;
            _wasSuspicious = true;
            if (notify && !wasSpotted) OnSpotted?.Invoke();
        }

        public void SetAwareness(float value)
        {
            Awareness = Mathf.Clamp01(value);
            _wasSuspicious = Awareness >= _data.suspicionThreshold;
        }

        public void AddAwareness(float amount, Vector3 source)
        {
            if (Awareness >= 1f) return;
            RaiseAwareness(amount);
            if (Awareness < 1f && Awareness >= _data.suspicionThreshold) OnSuspicious?.Invoke(source);
        }

        /// <summary>Whether a straight line from this point at head height reaches the target, ignoring view cones.</summary>
        public bool HasLineOfSightFrom(Vector3 groundPoint, float height = 1.6f)
        {
            if (!TargetCollider) return false;
            var origin = groundPoint + Vector3.up * height;
            var toTarget = TargetHeadPoint - origin;
            return Physics.Raycast(origin, toTarget, out var hit, toTarget.magnitude + 0.5f, _data.visionMask, QueryTriggerInteraction.Ignore)
                   && hit.collider == TargetCollider;
        }

        private void RaiseAwareness(float amount)
        {
            if (amount <= 0f) return;
            var before = Awareness;
            Awareness = Mathf.Min(1f, Awareness + amount);
            if (!_wasSuspicious && Awareness >= _data.suspicionThreshold && Awareness < 1f) {
                _wasSuspicious = true;
                OnSuspicious?.Invoke(HasLastKnown ? LastKnownPosition : TargetGroundPoint);
            }
            if (before < 1f && Awareness >= 1f) OnSpotted?.Invoke();
        }

        private float DetectionRate(bool inMainCone, float distance)
        {
            var t = Mathf.InverseLerp(5f, _data.visionDistance, distance);
            var rate = 1f / Mathf.Lerp(_data.detectTimeNear, _data.detectTimeFar, t);
            if (!inMainCone) rate *= _data.peripheralDetectMultiplier;
            if (TargetIsCrouched) rate *= _data.crouchDetectMultiplier;
            if (TargetSpeed > 0.5f) rate *= _data.movingDetectMultiplier;
            if (IsWary) rate *= _data.waryDetectMultiplier;
            return rate;
        }

        private bool CheckSight(out bool inMainCone, out float distance)
        {
            inMainCone = false;
            var origin = eyes ? eyes.position : transform.position + Vector3.up * 1.6f;
            var toTarget = TargetAimPoint - origin;
            distance = toTarget.magnitude;
            var flat = Vector3.ProjectOnPlane(toTarget, Vector3.up);
            var angle = Vector3.Angle(transform.forward, flat);
            inMainCone = distance <= _data.visionDistance && angle <= _data.visionAngle * 0.5f;
            var inPeripheral = distance <= _data.peripheralDistance && angle <= _data.peripheralAngle * 0.5f;
            if (!inMainCone && !inPeripheral) return false;
            return RayReachesTarget(origin, TargetAimPoint) || RayReachesTarget(origin, TargetHeadPoint);
        }

        private bool RayReachesTarget(Vector3 origin, Vector3 point)
        {
            var dir = point - origin;
            return Physics.Raycast(origin, dir, out var hit, dir.magnitude + 0.5f, _data.visionMask, QueryTriggerInteraction.Ignore)
                   && hit.collider == TargetCollider;
        }

        private void HookGuns()
        {
            _nextHookTime = Time.time + 1f;
            if (!Target) return;
            foreach (var gun in Target.root.GetComponentsInChildren<Gun>(true)) {
                var captured = gun;
                if (!_shotHandlers.ContainsKey(gun)) {
                    Action onShot = () => HandleGunshot(captured);
                    _shotHandlers[gun] = onShot;
                    gun.OnShotFired += onShot;
                }
                if (gun.Magazine != null && !_reloadHandlers.ContainsKey(gun)) {
                    Action onReload = () => HandleReload(captured);
                    _reloadHandlers[gun] = onReload;
                    gun.Magazine.ReloadTimer.OnTimerStart += onReload;
                }
            }
        }

        private void HandleFootstep(Vector3 position, float radius)
        {
            if (Vector3.Distance(position, transform.position) <= radius * _data.footstepHearingScale) OnHeard?.Invoke(position, NoiseKind.Footstep);
        }

        private void HandleGunshot(Gun gun)
        {
            if (!this || !gun) return;
            if (Vector3.Distance(gun.transform.position, transform.position) <= _data.gunshotHearingRadius) OnHeard?.Invoke(TargetGroundPoint, NoiseKind.Gunshot);
        }

        private void HandleReload(Gun gun)
        {
            if (!this || !gun) return;
            _targetReloadEnd = Time.time + gun.Data.reloadDuration;
            if (Vector3.Distance(gun.transform.position, transform.position) <= _data.reloadHearingRadius) OnHeard?.Invoke(TargetGroundPoint, NoiseKind.Reload);
        }

        private void OnDrawGizmosSelected()
        {
            var data = _data ? _data : GetComponent<Rifleman>()?.Data;
            if (!data) return;
            var origin = eyes ? eyes.position : transform.position + Vector3.up * 1.6f;
            Gizmos.color = Color.yellow;
            var half = data.visionAngle * 0.5f;
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(-half, Vector3.up) * transform.forward * data.visionDistance);
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(half, Vector3.up) * transform.forward * data.visionDistance);
            Gizmos.color = new Color(1f, 0.5f, 0f);
            var peri = data.peripheralAngle * 0.5f;
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(-peri, Vector3.up) * transform.forward * data.peripheralDistance);
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(peri, Vector3.up) * transform.forward * data.peripheralDistance);
            if (HasLastKnown) {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(LastKnownPosition, 0.4f);
            }
        }
    }
}
