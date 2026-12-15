using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Kevin Iglesias' spine proxy technique for this rig, plus vertical aim.
    /// KI clips animate an extra 'Rig/B-root/B-spineProxy' transform that is a sibling of the hips and carries the spine's
    /// intended world rotation. When an upper-body layer is mixed over lower-body locomotion, the hips sway from the legs
    /// would otherwise twist the torso; copying the proxy's rotation onto the real spine after animation keeps the upper body
    /// exactly as authored. The rest-pose offset is taken in Awake, before the first animation pass.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class RiflemanSpineProxy : MonoBehaviour
    {
        [SerializeField] private Transform proxy;
        [SerializeField] private Transform spine;
        [SerializeField] private Transform chest;
        [SerializeField] private Rifleman rifleman;
        [Tooltip("How much of the vertical angle to the target the chest bends to (the aim pose is level).")]
        [SerializeField] private float pitchWeight = 0.85f;
        [SerializeField] private float maxPitch = 40f;

        public float ProxyWeight { get; set; } = 1f;

        private Quaternion _offset = Quaternion.identity;
        private float _pitch;

        private void Awake()
        {
            if (proxy && spine) _offset = Quaternion.Inverse(proxy.rotation) * spine.rotation;
        }

        private void LateUpdate()
        {
            if (!proxy || !spine) return;
            if (ProxyWeight > 0f) spine.rotation = Quaternion.Slerp(spine.rotation, proxy.rotation * _offset, ProxyWeight);

            // Bend the chest up or down towards the target while aiming.
            var target = 0f;
            if (rifleman && rifleman.IsAlive && rifleman.IsAiming && rifleman.Mode != RiflemanMode.Stagger && rifleman.Perception.HasLastKnown) {
                var perception = rifleman.Perception;
                var aim = perception.CanSeeTarget ? perception.TargetAimPoint : perception.LastKnownPosition + Vector3.up * 1.3f;
                var from = chest ? chest.position : transform.position + Vector3.up * 1.3f;
                var to = aim - from;
                var flat = new Vector2(to.x, to.z).magnitude;
                target = Mathf.Clamp(-Mathf.Atan2(to.y, flat) * Mathf.Rad2Deg * pitchWeight, -maxPitch, maxPitch);
            }
            _pitch = Mathf.MoveTowards(_pitch, target, 120f * Time.deltaTime);
            if (chest && Mathf.Abs(_pitch) > 0.01f) chest.rotation = Quaternion.AngleAxis(_pitch, rifleman.transform.right) * chest.rotation;
        }
    }
}
