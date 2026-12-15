using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Floating awareness marker: a yellow "?" that fills in while suspicious, a red "!" in combat.
    /// </summary>
    public class RiflemanIndicator : MonoBehaviour
    {
        [SerializeField] private Rifleman rifleman;
        [SerializeField] private TextMesh text;
        [SerializeField] private Color suspiciousColor = new(1f, 0.85f, 0.1f);
        [SerializeField] private Color combatColor = new(1f, 0.15f, 0.1f);
        [SerializeField] private float popDuration = 0.25f;

        private Camera _camera;
        private float _popTime;
        private bool _wasCombat;

        private void Start()
        {
            _camera = Camera.main;
            if (text) text.text = "";
        }

        private void LateUpdate()
        {
            if (!rifleman || !text) return;
            if (!rifleman.IsAlive) {
                text.text = "";
                return;
            }
            var awareness = rifleman.Perception.Awareness;
            var combat = rifleman.IsInCombat;
            if (combat && !_wasCombat) _popTime = Time.time;
            _wasCombat = combat;

            if (rifleman.Mode == RiflemanMode.Stagger) {
                text.text = "";
            } else if (combat) {
                // The "!" only pops on entering combat; afterwards the health bar carries the read.
                text.text = Time.time - _popTime < 1.5f ? "!" : "";
                text.color = combatColor;
            } else if (awareness >= 0.05f && rifleman.Mode != RiflemanMode.Patrol || awareness >= rifleman.Data.suspicionThreshold * 0.5f) {
                text.text = "?";
                var c = suspiciousColor;
                c.a = Mathf.Lerp(0.35f, 1f, awareness);
                text.color = c;
            } else {
                text.text = "";
            }

            // The text shader ignores depth, so hide the marker when level geometry is between it and the camera.
            if (!_camera) _camera = Camera.main;
            if (text.text.Length > 0 && _camera && Physics.Linecast(_camera.transform.position, transform.position, 1, QueryTriggerInteraction.Ignore))
                text.text = "";

            var pop = Mathf.Clamp01((Time.time - _popTime) / popDuration);
            transform.localScale = Vector3.one * (combat ? Mathf.Lerp(1.8f, 1f, pop) : 1f);
            if (!_camera) _camera = Camera.main;
            if (_camera) transform.rotation = Quaternion.LookRotation(transform.position - _camera.transform.position);
        }
    }
}
