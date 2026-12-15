using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave.Rifleman
{
    public enum RiflemanMode { Patrol, Suspicious, Investigate, Combat, Search, Stagger, Dead }

    /// <summary>
    /// Standard rifleman brain. Out of combat: patrol or guard, grow suspicious, investigate.
    /// In combat it always works from a firing spot: a place in its range band with a clear line of fire to the target.
    /// It holds there, telegraphs and fires a volley, side-steps during the cooldown (keeping the line), and moves to a new
    /// spot as soon as the line is lost. It closes in when the target is hurt or reloading, backs off when hurt,
    /// flanks or hunts the last known position when the target hides, then searches.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(RiflemanPerception))]
    [RequireComponent(typeof(RiflemanWeapon))]
    [RequireComponent(typeof(RiflemanHealth))]
    public class Rifleman : MonoBehaviour
    {
        [SerializeField] private RiflemanData data;
        [SerializeField] private PatrolRoute route;
        [Tooltip("Riflemen sharing a non-zero squad id answer each other's callouts from twice as far.")]
        [SerializeField] private int squad;
        [Tooltip("Yaw offsets (degrees) a guard without a route looks between.")]
        [SerializeField] private float[] guardLookAngles = { 0f, -60f, 60f };
        [Tooltip("Log why and when this rifleman enters combat (tuning aid).")]
        [SerializeField] private bool logCombatEntry;

        public event Action<RiflemanMode> OnModeChanged;
        public event Action OnFlinch;

        public RiflemanData Data => data;
        public int Squad => squad;
        public RiflemanMode Mode { get; private set; } = RiflemanMode.Patrol;
        public string Phase { get; private set; } = "";
        public bool IsAlive => Mode != RiflemanMode.Dead;
        public bool IsInCombat => Mode == RiflemanMode.Combat;
        public bool IsAiming { get; private set; }
        public bool IsFlanking { get; private set; }
        public bool IsPushing { get; private set; }
        public float StaggerEndTime { get; private set; }
        public Vector3? ClaimedSpot { get; private set; }
        public Vector3? FacePoint { get; private set; }
        public RiflemanPerception Perception => _perception;
        public RiflemanWeapon Weapon => _weapon;
        public RiflemanHealth Health => _health;

        private NavMeshAgent _agent;
        private RiflemanPerception _perception;
        private RiflemanWeapon _weapon;
        private RiflemanHealth _health;
        private Vector3 _home;
        private Vector3 _homeForward;
        private int _patrolIndex;
        private bool _retreated;
        private bool _alertedByGunfire;
        private float _lastFlinchTime = float.NegativeInfinity;
        private float _pendingCalloutTime = float.PositiveInfinity;
        private Vector3 _pendingCalloutPosition;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _perception = GetComponent<RiflemanPerception>();
            _weapon = GetComponent<RiflemanWeapon>();
            _health = GetComponent<RiflemanHealth>();
            _agent.updateRotation = false;
            _home = transform.position;
            _homeForward = transform.forward;
        }

        private void OnEnable()
        {
            RiflemanSquad.Register(this);
            _perception.OnSuspicious += HandleSuspicious;
            _perception.OnSpotted += HandleSpotted;
            _perception.OnHeard += HandleHeard;
            _health.OnDamaged += HandleDamaged;
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            RiflemanSquad.Unregister(this);
            _perception.OnSuspicious -= HandleSuspicious;
            _perception.OnSpotted -= HandleSpotted;
            _perception.OnHeard -= HandleHeard;
            _health.OnDamaged -= HandleDamaged;
            _health.OnDied -= HandleDied;
        }

        private void Start() => SetMode(RiflemanMode.Patrol, PatrolRoutine());

        private void Update()
        {
            if (!IsAlive) return;
            if (Time.time >= _pendingCalloutTime) {
                _pendingCalloutTime = float.PositiveInfinity;
                if (!IsInCombat && Mode != RiflemanMode.Stagger) {
                    _perception.SetLastKnown(_pendingCalloutPosition);
                    _perception.ForceAware(false);
                    EnterCombat(false);
                }
            }
            UpdateFacing();
        }

        // ---------- Target helpers ----------

        /// <summary>The point to shoot at: chest if an orb can reach it, else head, else null.</summary>
        public Vector3? FireTarget(Vector3 from)
        {
            if (!_perception.CanSeeTarget) return null;
            var chest = _perception.TargetAimPoint;
            if (RiflemanPositioning.HasFireLineFromMuzzle(from, chest, data)) return chest;
            var head = _perception.TargetHeadPoint;
            if (RiflemanPositioning.HasFireLineFromMuzzle(from, head, data)) return head;
            return null;
        }

        private Vector3 MuzzlePosition => _weapon.Muzzle ? _weapon.Muzzle.position : transform.position + Vector3.up * data.fireHeight;

        private bool CanShootNow => FireTarget(MuzzlePosition).HasValue && !_weapon.IsAllyInLineOfFire(_perception.TargetAimPoint);

        private float RangeToTarget => _perception.DistanceToTarget;

        private bool InBand(RiflemanPositioning.Intent intent) => intent switch {
            RiflemanPositioning.Intent.Close => RangeToTarget <= data.preferredRange,
            RiflemanPositioning.Intent.Retreat => RangeToTarget >= data.preferredRange,
            _ => RangeToTarget >= data.minRange * 0.8f && RangeToTarget <= data.maxRange
        };

        // ---------- Events ----------

        public void ReceiveCallout(Vector3 lastKnown)
        {
            if (!IsAlive || IsInCombat || !float.IsPositiveInfinity(_pendingCalloutTime)) return;
            _pendingCalloutPosition = lastKnown;
            _pendingCalloutTime = Time.time + UnityEngine.Random.Range(data.calloutDelay.x, data.calloutDelay.y);
        }

        public void ReceiveAllyDown(Vector3 position)
        {
            if (!IsAlive || IsInCombat || Mode == RiflemanMode.Stagger) return;
            _perception.SetAwareness(Mathf.Max(_perception.Awareness, data.suspicionThreshold));
            SetMode(RiflemanMode.Investigate, InvestigateRoutine(position, true));
        }

        private void HandleSuspicious(Vector3 position)
        {
            if (Mode is RiflemanMode.Patrol or RiflemanMode.Search || (Mode == RiflemanMode.Investigate && !IsAiming))
                SetMode(RiflemanMode.Suspicious, SuspiciousRoutine(position));
        }

        private void HandleSpotted()
        {
            if (Mode is RiflemanMode.Combat or RiflemanMode.Stagger or RiflemanMode.Dead) return;
            EnterCombat(true);
        }

        private void HandleHeard(Vector3 position, NoiseKind kind)
        {
            if (Mode is RiflemanMode.Dead or RiflemanMode.Stagger) return;
            if (IsInCombat) {
                if (!_perception.CanSeeTarget) _perception.SetLastKnown(position);
                return;
            }
            if (kind == NoiseKind.Gunshot) {
                _perception.SetLastKnown(position + UnityEngine.Random.insideUnitSphere.WithY(0f) * 2f);
                _perception.ForceAware();
                return;
            }
            _perception.SetLastKnown(position);
            _perception.AddAwareness(0.4f, position);
            if (Mode is RiflemanMode.Patrol or RiflemanMode.Search) SetMode(RiflemanMode.Suspicious, SuspiciousRoutine(position));
        }

        private void HandleDamaged(int damage, bool headshot, bool melee)
        {
            if (!IsAlive) return;
            if (!IsInCombat) {
                _perception.SetLastKnown(_perception.TargetGroundPoint);
                _perception.LockAwareness(true);
            }
            if (melee || damage >= data.staggerDamage) {
                SetMode(RiflemanMode.Stagger, StaggerRoutine());
                return;
            }
            if (Time.time - _lastFlinchTime >= data.flinchCooldown) {
                _lastFlinchTime = Time.time;
                OnFlinch?.Invoke();
            }
            if (!IsInCombat) {
                EnterCombat(true);
                return;
            }
            if (!_retreated && _health.HealthFraction <= data.retreatHealthFraction) {
                _retreated = true;
                SetMode(RiflemanMode.Combat, CombatRoutine(true));
            }
        }

        private void HandleDied()
        {
            StopAllCoroutines();
            _weapon.Cancel();
            if (_agent.isOnNavMesh) _agent.ResetPath();
            _agent.enabled = false;
            foreach (var col in GetComponentsInChildren<Collider>()) col.enabled = false;
            ClaimedSpot = null;
            IsAiming = false;
            FacePoint = null;
            Mode = RiflemanMode.Dead;
            Phase = "Dead";
            RiflemanSquad.AllyDown(this);
            RiflemanSquad.Unregister(this);
            OnModeChanged?.Invoke(Mode);
        }

        // ---------- Mode control ----------

        private void SetMode(RiflemanMode mode, IEnumerator routine)
        {
            if (!IsAlive) return;
            StopAllCoroutines();
            _weapon.Cancel();
            IsFlanking = false;
            IsPushing = false;
            ClaimedSpot = null;
            FacePoint = null;
            var changed = Mode != mode;
            Mode = mode;
            if (changed) OnModeChanged?.Invoke(mode);
            StartCoroutine(routine);
        }

        private void EnterCombat(bool callout)
        {
            if (logCombatEntry)
                Debug.Log($"[Rifleman] {name} enters combat (from {Mode}/{Phase}, sees={_perception.CanSeeTarget}, " +
                          $"dist={_perception.DistanceToTarget:F1}m, callout={callout})", this);
            _perception.LockAwareness(true);
            _perception.IsWary = true;
            _pendingCalloutTime = float.PositiveInfinity;
            if (callout) RiflemanSquad.Callout(this, _perception.LastKnownPosition);
            SetMode(RiflemanMode.Combat, CombatRoutine(false));
        }

        // ---------- Out of combat ----------

        private IEnumerator PatrolRoutine()
        {
            Phase = "Patrol";
            _perception.LockAwareness(false);
            IsAiming = false;
            if (route && route.Count > 0) {
                while (true) {
                    yield return MoveTo(route.GetPoint(_patrolIndex), data.patrolSpeed, null, 30f);
                    yield return LookAround(route.GetWait(_patrolIndex, data.patrolWait), route.GetLookYaw(_patrolIndex));
                    _patrolIndex = route.Next(_patrolIndex);
                }
            }
            yield return MoveTo(_home, data.patrolSpeed, null, 30f);
            var look = 0;
            while (true) {
                var angle = guardLookAngles.Length > 0 ? guardLookAngles[look % guardLookAngles.Length] : 0f;
                FacePoint = transform.position + Quaternion.AngleAxis(angle, Vector3.up) * _homeForward * 5f;
                yield return new WaitForSeconds(UnityEngine.Random.Range(data.guardLookTime.x, data.guardLookTime.y));
                look++;
            }
        }

        private IEnumerator SuspiciousRoutine(Vector3 position)
        {
            Phase = "Suspicious";
            IsAiming = false;
            Stop();
            FacePoint = position;
            yield return new WaitForSeconds(1.5f + data.reactionTime);
            yield return InvestigateRoutine(position, false);
        }

        private IEnumerator InvestigateRoutine(Vector3 position, bool alerted)
        {
            Phase = "Investigate";
            IsAiming = alerted;
            FacePoint = null;
            var speed = alerted ? data.combatSpeed : data.patrolSpeed;
            if (NavMesh.SamplePosition(position, out var hit, 3f, NavMesh.AllAreas)) yield return MoveTo(hit.position, speed, null, 15f);
            IsAiming = true;
            yield return LookAround(3f, null);
            _perception.IsWary = true;
            SetMode(RiflemanMode.Patrol, PatrolRoutine());
        }

        private IEnumerator StaggerRoutine()
        {
            Phase = "Stagger";
            Stop();
            IsAiming = false;
            StaggerEndTime = Time.time + data.staggerDuration;
            yield return new WaitForSeconds(data.staggerDuration);
            if (_perception.Awareness >= 1f || _perception.HasLastKnown) EnterCombat(false);
            else SetMode(RiflemanMode.Patrol, PatrolRoutine());
        }

        // ---------- Combat ----------

        private IEnumerator CombatRoutine(bool retreat)
        {
            IsAiming = true;
            Phase = "Engage";
            yield return new WaitForSeconds(data.reactionTime * UnityEngine.Random.Range(0.6f, 1.4f));

            while (true) {
                if (!_perception.HasLastKnown) {
                    SetMode(RiflemanMode.Search, SearchRoutine(transform.position));
                    yield break;
                }

                // Target gone for a while: flank or hunt, then search.
                if (!_perception.CanSeeTarget && Time.time - _perception.LastSeenTime > data.lostSightTime) {
                    yield return Hunt();
                    if (!_perception.CanSeeTarget) {
                        SetMode(RiflemanMode.Search, SearchRoutine(_perception.LastKnownPosition));
                        yield break;
                    }
                    continue;
                }

                var intent = retreat ? RiflemanPositioning.Intent.Retreat
                    : ShouldPush() ? RiflemanPositioning.Intent.Close
                    : RiflemanPositioning.Intent.Engage;
                IsPushing = intent == RiflemanPositioning.Intent.Close;

                // Clear line of fire and in the band: hold here and shoot.
                if (CanShootNow && InBand(intent)) {
                    retreat = false;
                    yield return AttackFromHere();
                    continue;
                }

                // Otherwise move to a spot that has a line of fire, attacking as soon as one opens up on the way.
                if (RiflemanPositioning.TryFindSpot(this, _perception.LastKnownPosition, LastKnownAim(), intent, out var spot)) {
                    Phase = intent switch { RiflemanPositioning.Intent.Retreat => "Fall back", RiflemanPositioning.Intent.Close => "Close in", _ => "Reposition" };
                    ClaimedSpot = spot;
                    var far = Vector3.Distance(transform.position, spot) > 6f || retreat;
                    yield return MoveTo(spot, far ? data.runSpeed : data.combatSpeed,
                        () => _weapon.IsReady && CanShootNow && InBand(intent), 8f, keepFacing: true);
                    retreat = false;
                    continue;
                }

                // No spot found: close the distance towards the last known position.
                Phase = "Advance";
                ClaimedSpot = null;
                if (NavMesh.SamplePosition(_perception.LastKnownPosition, out var hit, 3f, NavMesh.AllAreas))
                    yield return MoveTo(hit.position, data.combatSpeed, () => CanShootNow, 2f, keepFacing: true);
                else
                    yield return null;
            }
        }

        /// <summary>Hold position, telegraph and fire one volley, then side-step during the cooldown if the line stays clear.</summary>
        private IEnumerator AttackFromHere()
        {
            Phase = "Hold";
            Stop();
            ClaimedSpot = transform.position;
            var holdUntil = Time.time + 2.5f;
            while (!_weapon.IsReady || !RiflemanSquad.TryTakeAttackToken(this)) {
                if (!CanShootNow) yield break;
                // Waiting a long time for a token: side-step to stay a moving target, then come back to it.
                if (Time.time > holdUntil) {
                    if (RiflemanPositioning.TryFindStrafe(this, _perception.TargetGroundPoint, _perception.TargetAimPoint, out var shuffle)) {
                        Phase = "Shuffle";
                        ClaimedSpot = shuffle;
                        yield return MoveTo(shuffle, data.combatSpeed, null, 2f, keepFacing: true);
                    }
                    yield break;
                }
                yield return null;
            }

            Phase = "Wind-up";
            if (!_alertedByGunfire) {
                // The first volley is loud: nearby riflemen join in. Later volleys don't chain the whole map.
                _alertedByGunfire = true;
                RiflemanSquad.GunfireHeard(this, _perception.LastKnownPosition);
            }
            _weapon.StartAttack(
                () => FireTarget(MuzzlePosition) ?? _perception.TargetAimPoint,
                () => CanShootNow);
            while (_weapon.IsAttacking) {
                FacePoint = _perception.TargetAimPoint;
                yield return null;
            }

            Phase = "Cooldown";
            if (UnityEngine.Random.value < 0.7f && RiflemanPositioning.TryFindStrafe(this, _perception.TargetGroundPoint, _perception.TargetAimPoint, out var step)) {
                ClaimedSpot = step;
                yield return MoveTo(step, data.combatSpeed, null, 2f, keepFacing: true);
            }
        }

        private IEnumerator Hunt()
        {
            ClaimedSpot = null;
            var lastKnown = _perception.LastKnownPosition;
            var unseen = Time.time - _perception.LastSeenTime;
            if (unseen < data.flankDelay) {
                // Hold the angle a moment: the target may peek back out.
                Phase = "Watch";
                FacePoint = lastKnown + Vector3.up * 1.4f;
                Stop();
                var wait = Time.time + (data.flankDelay - unseen);
                while (Time.time < wait && !_perception.CanSeeTarget) yield return null;
                if (_perception.CanSeeTarget) yield break;
            }

            if ((RiflemanSquad.EngagedCount() >= 2 || UnityEngine.Random.value < 0.5f) && RiflemanSquad.TryTakeFlank(this)
                && RiflemanPositioning.TryFindSpot(this, lastKnown, LastKnownAim(), RiflemanPositioning.Intent.Engage, out var flank)) {
                IsFlanking = true;
                Phase = "Flank";
                ClaimedSpot = flank;
                yield return MoveTo(flank, data.runSpeed, () => _perception.CanSeeTarget, 10f, keepFacing: true);
                IsFlanking = false;
                if (_perception.CanSeeTarget) yield break;
            }

            Phase = "Hunt";
            if (NavMesh.SamplePosition(_perception.LastKnownPosition, out var hit, 3f, NavMesh.AllAreas))
                yield return MoveTo(hit.position, data.combatSpeed, () => _perception.CanSeeTarget, 12f, keepFacing: true, faceTowards: hit.position + Vector3.up * 1.4f);
        }

        private IEnumerator SearchRoutine(Vector3 center)
        {
            Phase = "Search";
            IsAiming = true;
            _perception.LockAwareness(false);
            _perception.SetAwareness(data.suspicionThreshold);
            _perception.IsWary = true;
            var end = Time.time + data.searchDuration;
            while (Time.time < end) {
                var offset = UnityEngine.Random.insideUnitCircle * data.searchRadius;
                if (NavMesh.SamplePosition(center + new Vector3(offset.x, 0f, offset.y), out var hit, 2f, NavMesh.AllAreas))
                    yield return MoveTo(hit.position, data.combatSpeed * 0.8f, null, Mathf.Max(0.5f, end - Time.time));
                yield return LookAround(1.5f, null);
            }
            _perception.ClearLastKnown();
            SetMode(RiflemanMode.Patrol, PatrolRoutine());
        }

        // ---------- Helpers ----------

        private Vector3 LastKnownAim() => _perception.CanSeeTarget ? _perception.TargetAimPoint : _perception.LastKnownPosition + Vector3.up * 1.3f;

        private bool ShouldPush()
        {
            if (!_perception.HasLastKnown || !RiflemanSquad.TryTakePush(this)) return false;
            return _perception.TargetIsReloading || _perception.TargetHealthFraction <= data.pushTargetHealthFraction;
        }

        private IEnumerator LookAround(float duration, float? lookYaw)
        {
            Stop();
            var end = Time.time + duration;
            var baseForward = lookYaw is { } yaw ? Quaternion.Euler(0f, yaw, 0f) * Vector3.forward : transform.forward;
            var angles = new[] { 0f, -70f, 70f };
            var i = 0;
            while (Time.time < end) {
                FacePoint = transform.position + Quaternion.AngleAxis(angles[i % angles.Length], Vector3.up) * baseForward * 5f;
                var next = Mathf.Min(end, Time.time + Mathf.Max(0.8f, duration / 3f));
                while (Time.time < next) yield return null;
                i++;
            }
            FacePoint = null;
        }

        private IEnumerator MoveTo(Vector3 destination, float speed, Func<bool> abort, float timeout, bool keepFacing = false, Vector3? faceTowards = null)
        {
            if (!_agent.isOnNavMesh) yield break;
            if (!keepFacing) FacePoint = null;
            _agent.speed = speed;
            _agent.isStopped = false;
            if (!_agent.SetDestination(destination)) yield break;
            var end = Time.time + timeout;
            yield return null;
            while (!HasArrived()) {
                if (keepFacing) FacePoint = faceTowards ?? (_perception.CanSeeTarget ? _perception.TargetAimPoint : _perception.LastKnownPosition + Vector3.up * 1.4f);
                if (abort?.Invoke() == true || Time.time >= end) break;
                yield return null;
            }
            Stop();
        }

        private bool HasArrived() => !_agent.isOnNavMesh || (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.1f);

        private void Stop()
        {
            if (!_agent.isOnNavMesh) return;
            _agent.ResetPath();
            _agent.velocity = Vector3.zero;
        }

        private void UpdateFacing()
        {
            Vector3? point = FacePoint;
            if (IsInCombat && _perception.CanSeeTarget) point = _perception.TargetAimPoint;
            if (point == null && _agent.hasPath && _agent.velocity.sqrMagnitude > 0.04f) point = _agent.steeringTarget;
            if (point == null || Mode == RiflemanMode.Stagger) return;
            var direction = (point.Value - transform.position).WithY(0f);
            if (direction.sqrMagnitude < 0.01f) return;
            var turnSpeed = IsAiming ? data.combatTurnSpeed : data.patrolTurnSpeed;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }
    }

    internal static class VectorExtensions
    {
        public static Vector3 WithY(this Vector3 v, float y) => new(v.x, y, v.z);
    }
}
