using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Readable combat feedback: a world-space health bar with a trailing damage chip (shown once the rifleman is hurt or
    /// fighting), a white hit flash on the body, and a stun read while staggered (yellow body pulse, orbiting stars and a
    /// draining stun bar under the health bar).
    /// </summary>
    public class RiflemanFeedback : MonoBehaviour
    {
        [SerializeField] private Rifleman rifleman;
        [SerializeField] private Transform bar;
        [SerializeField] private Transform healthFill;
        [SerializeField] private Transform chipFill;
        [SerializeField] private Transform stunBar;
        [SerializeField] private Transform stunFill;
        [SerializeField] private Transform stars;
        [SerializeField] private Renderer[] bodyRenderers;
        [SerializeField] private float barWidth = 0.9f;
        [SerializeField] private float chipDelay = 0.35f;
        [SerializeField] private float chipSpeed = 1.2f;
        [SerializeField] private float flashDuration = 0.09f;
        [SerializeField] private Color flashColor = new(3f, 3f, 3f);
        [SerializeField] private Color stunColor = new(1.6f, 1.3f, 0.2f);
        [SerializeField] private float starsSpin = 420f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private Camera _camera;
        private MaterialPropertyBlock _block;
        private Color[] _baseColors;
        private float _shown;
        private float _chip = 1f;
        private float _lastHitTime = float.NegativeInfinity;
        private float _visibleUntil;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            _baseColors = new Color[bodyRenderers.Length];
            for (var i = 0; i < bodyRenderers.Length; i++) {
                var mat = bodyRenderers[i] ? bodyRenderers[i].sharedMaterial : null;
                _baseColors[i] = mat && mat.HasProperty(BaseColor) ? mat.GetColor(BaseColor) : Color.white;
            }
        }

        private void OnEnable() => GetComponent<RiflemanHealth>().OnDamaged += HandleDamaged;
        private void OnDisable() => GetComponent<RiflemanHealth>().OnDamaged -= HandleDamaged;

        private void Start()
        {
            _camera = Camera.main;
            SetBar(healthFill, 1f, 0.002f);
            SetBar(chipFill, 1f, 0f);
            bar.gameObject.SetActive(false);
            stunBar.gameObject.SetActive(false);
            stars.gameObject.SetActive(false);
        }

        private void HandleDamaged(int damage, bool headshot, bool melee)
        {
            _lastHitTime = Time.time;
            _visibleUntil = Time.time + 6f;
        }

        private void LateUpdate()
        {
            var alive = rifleman.IsAlive;
            var health = alive ? rifleman.Health.HealthFraction : 0f;

            // Health bar: visible once hurt or in combat, fades out after death.
            var visible = alive && (rifleman.IsInCombat || health < 0.999f || Time.time < _visibleUntil);
            bar.gameObject.SetActive(visible);
            if (visible) {
                _shown = health;
                if (Time.time - _lastHitTime > chipDelay) _chip = Mathf.MoveTowards(_chip, _shown, chipSpeed * Time.deltaTime);
                _chip = Mathf.Max(_chip, _shown);
                SetBar(healthFill, _shown, 0.002f);
                SetBar(chipFill, _chip, 0f);
            }

            // Stun read.
            var stunned = alive && rifleman.Mode == RiflemanMode.Stagger;
            stunBar.gameObject.SetActive(stunned);
            stars.gameObject.SetActive(stunned);
            var stunLeft = 0f;
            if (stunned) {
                stunLeft = Mathf.Clamp01((rifleman.StaggerEndTime - Time.time) / Mathf.Max(0.01f, rifleman.Data.staggerDuration));
                SetBar(stunFill, stunLeft, 0.002f);
                stars.Rotate(Vector3.up, starsSpin * Time.deltaTime, Space.World);
            }

            // Body tint: hit flash wins, then a stun pulse.
            var flash = alive ? 1f - Mathf.Clamp01((Time.time - _lastHitTime) / flashDuration) : 0f;
            var pulse = stunned ? 0.35f + 0.35f * Mathf.Sin(Time.time * 18f) : 0f;
            for (var i = 0; i < bodyRenderers.Length; i++) {
                if (!bodyRenderers[i]) continue;
                var color = Color.Lerp(_baseColors[i], stunColor, Mathf.Max(0f, pulse));
                color = Color.Lerp(color, flashColor, flash);
                bodyRenderers[i].GetPropertyBlock(_block);
                _block.SetColor(BaseColor, color);
                bodyRenderers[i].SetPropertyBlock(_block);
            }

            if (!_camera) _camera = Camera.main;
            if (_camera) {
                var facing = Quaternion.LookRotation(bar.position - _camera.transform.position);
                bar.rotation = facing;
                stunBar.rotation = facing;
            }
        }

        /// <summary>Scales a left-anchored fill quad.</summary>
        private void SetBar(Transform fill, float fraction, float depth)
        {
            if (!fill) return;
            fraction = Mathf.Clamp01(fraction);
            var scale = fill.localScale;
            scale.x = barWidth * fraction;
            fill.localScale = scale;
            fill.localPosition = new Vector3(-barWidth * 0.5f + scale.x * 0.5f, fill.localPosition.y, -0.002f - depth);
        }
    }
}
