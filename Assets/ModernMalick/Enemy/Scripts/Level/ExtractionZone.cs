using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Test-only extraction: stand inside for the countdown to extract. Leaving resets it. Logs the result.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ExtractionZone : MonoBehaviour
    {
        [SerializeField] private float extractDuration = 5f;

        private float _progress;
        private bool _inside;
        private bool _extracted;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) _inside = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            _inside = false;
            if (!_extracted && _progress > 0f) Debug.Log("[Extraction] Interrupted");
            _progress = 0f;
        }

        private void Update()
        {
            if (!_inside || _extracted) return;
            _progress += Time.deltaTime;
            if (_progress < extractDuration) return;
            _extracted = true;
            Debug.Log($"[Extraction] Extracted with {LootPoint.CollectedCount} loot after {Time.timeSinceLevelLoad:F0}s");
        }

        private void OnGUI()
        {
            if (!_inside && !_extracted) return;
            var label = _extracted ? "EXTRACTED" : $"EXTRACTING {extractDuration - _progress:F1}s";
            GUI.Label(new Rect(Screen.width * 0.5f - 100f, Screen.height * 0.3f, 200f, 30f), label, new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 });
        }
    }
}
