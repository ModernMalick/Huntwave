using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Test-only loot marker: touching it collects it once and greys out its marker.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class LootPoint : MonoBehaviour
    {
        [SerializeField] private Renderer marker;
        [SerializeField] private Material collectedMaterial;

        public static int CollectedCount { get; private set; }

        private bool _collected;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => CollectedCount = 0;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (_collected || !other.CompareTag("Player")) return;
            _collected = true;
            CollectedCount++;
            if (marker && collectedMaterial) marker.sharedMaterial = collectedMaterial;
            Debug.Log($"[Loot] Collected {name} ({CollectedCount})");
        }
    }
}
