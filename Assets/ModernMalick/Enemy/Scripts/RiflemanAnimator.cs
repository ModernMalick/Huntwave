using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Drives the rifleman controller (layers mirror Kevin Iglesias' soldier setup):
    /// 0 Base — 8-way walk/run locomotion, stagger into a stun loop, deaths (full body);
    /// 1 Hold — rifle carry pose on the arms only, so patrol walking keeps its natural torso;
    /// 2 Aim — upper body aim / shouldered wind-up / shots, weighted in while aiming;
    /// 3 Hit — upper body hit reactions, weighted in briefly per flinch.
    /// The spine proxy keeps the masked upper body steady over the legs; IK keeps the left hand on the handguard.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rifleman))]
    public class RiflemanAnimator : MonoBehaviour
    {
        private const int HoldLayer = 1;
        private const int AimLayer = 2;
        private const int HitLayer = 3;

        [SerializeField] private Transform leftHandGrip;
        [SerializeField] private RiflemanSpineProxy spineProxy;
        [SerializeField] private float velocityDampTime = 0.1f;
        [SerializeField] private float headLookWeight = 0.8f;
        [SerializeField] private int deathVariants = 5;
        [SerializeField] private int hitVariants = 5;
        [SerializeField] private float hitDuration = 0.45f;
        [SerializeField, Range(0f, 1f)] private float hitLayerWeight = 0.6f;

        private static readonly int VELOCITY_X = Animator.StringToHash("VelocityX");
        private static readonly int VELOCITY_Z = Animator.StringToHash("VelocityZ");
        private static readonly int AIM = Animator.StringToHash("Aim");
        private static readonly int AIM_PRECISE = Animator.StringToHash("AimPrecise");
        private static readonly int SHOOT = Animator.StringToHash("Shoot");
        private static readonly int LOCOMOTION = Animator.StringToHash("Locomotion");
        private static readonly int STAGGER = Animator.StringToHash("Stagger");

        private Animator _animator;
        private Rifleman _rifleman;
        private NavMeshAgent _agent;
        private RiflemanWeapon _weapon;
        private float _holdWeight = 1f;
        private float _aimWeight;
        private float _hitWeight;
        private float _hitEnd;
        private float _lookWeight;
        private float _gripWeight = 1f;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _rifleman = GetComponent<Rifleman>();
            _agent = GetComponent<NavMeshAgent>();
            _weapon = GetComponent<RiflemanWeapon>();
        }

        private void OnEnable()
        {
            _rifleman.OnModeChanged += HandleModeChanged;
            _rifleman.OnFlinch += HandleFlinch;
            _weapon.OnWindupStarted += HandleWindup;
            _weapon.OnShot += HandleShot;
            _weapon.OnVolleyEnded += HandleVolleyEnded;
        }

        private void OnDisable()
        {
            _rifleman.OnModeChanged -= HandleModeChanged;
            _rifleman.OnFlinch -= HandleFlinch;
            _weapon.OnWindupStarted -= HandleWindup;
            _weapon.OnShot -= HandleShot;
            _weapon.OnVolleyEnded -= HandleVolleyEnded;
        }

        private void Update()
        {
            var alive = _rifleman.IsAlive;
            var stunned = _rifleman.Mode == RiflemanMode.Stagger;
            var local = alive && _agent.enabled ? transform.InverseTransformDirection(_agent.velocity) : Vector3.zero;
            _animator.SetFloat(VELOCITY_X, local.x, velocityDampTime, Time.deltaTime);
            _animator.SetFloat(VELOCITY_Z, local.z, velocityDampTime, Time.deltaTime);

            var fullBody = !alive || stunned;
            var aiming = !fullBody && _rifleman.IsAiming;
            var dt = Time.deltaTime;
            _holdWeight = Mathf.MoveTowards(_holdWeight, fullBody ? 0f : 1f, dt * (fullBody ? 12f : 4f));
            _aimWeight = Mathf.MoveTowards(_aimWeight, aiming ? 1f : 0f, dt * (fullBody ? 12f : 5f));
            // Hit reactions are unarmed clips: blend them in partially so the torso jolts but the rifle stays in both hands.
            _hitWeight = Mathf.MoveTowards(_hitWeight, !fullBody && Time.time < _hitEnd ? hitLayerWeight : 0f, dt * 10f);
            _animator.SetLayerWeight(HoldLayer, _holdWeight);
            _animator.SetLayerWeight(AimLayer, _aimWeight);
            _animator.SetLayerWeight(HitLayer, _hitWeight);

            _lookWeight = Mathf.MoveTowards(_lookWeight, aiming && _rifleman.Perception.HasLastKnown ? 1f : 0f, dt * 3f);
            _gripWeight = Mathf.MoveTowards(_gripWeight, fullBody ? 0f : 1f, dt * 8f);
            if (spineProxy) spineProxy.ProxyWeight = alive ? 1f : 0f;
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (!_rifleman.IsAlive) {
                _animator.SetLookAtWeight(0f);
                _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f);
                _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f);
                return;
            }
            var perception = _rifleman.Perception;
            if (_lookWeight > 0f) {
                var target = perception.CanSeeTarget ? perception.TargetHeadPoint : perception.LastKnownPosition + Vector3.up * 1.5f;
                _animator.SetLookAtWeight(_lookWeight, 0f, headLookWeight, 0f, 0.5f);
                _animator.SetLookAtPosition(target);
            } else {
                _animator.SetLookAtWeight(0f);
            }
            if (leftHandGrip) {
                _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, _gripWeight);
                _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, _gripWeight * 0.5f);
                _animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandGrip.position);
                _animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandGrip.rotation);
            }
        }

        private void HandleModeChanged(RiflemanMode mode)
        {
            switch (mode) {
                case RiflemanMode.Dead:
                    _animator.CrossFade($"Death{Random.Range(1, deathVariants + 1)}", 0.1f, 0);
                    break;
                case RiflemanMode.Stagger:
                    _animator.CrossFade(STAGGER, 0.05f, 0, 0f);
                    break;
                default:
                    if (_animator.GetCurrentAnimatorStateInfo(0).shortNameHash != LOCOMOTION) _animator.CrossFade(LOCOMOTION, 0.3f, 0);
                    break;
            }
        }

        private void HandleFlinch()
        {
            if (!_rifleman.IsAlive) return;
            _hitEnd = Time.time + hitDuration;
            _animator.CrossFade($"Hit{Random.Range(1, hitVariants + 1)}", 0.05f, HitLayer, 0f);
        }

        private void HandleWindup() => _animator.CrossFade(AIM_PRECISE, 0.15f, AimLayer);

        private void HandleShot() => _animator.CrossFade(SHOOT, 0.02f, AimLayer, 0f);

        private void HandleVolleyEnded() => _animator.CrossFade(AIM, 0.3f, AimLayer);
    }
}
