using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Ordered patrol points (this object's children). Each point's forward is where the rifleman looks while waiting there.
    /// </summary>
    public class PatrolRoute : MonoBehaviour
    {
        [SerializeField] private bool pingPong;
        [Tooltip("Seconds to wait at each point; 0 or missing uses the rifleman's random patrol wait.")]
        [SerializeField] private float[] waits;

        private int _direction = 1;

        public int Count => transform.childCount;

        public Vector3 GetPoint(int index) => transform.GetChild(Mathf.Clamp(index, 0, Count - 1)).position;

        public float GetLookYaw(int index) => transform.GetChild(Mathf.Clamp(index, 0, Count - 1)).eulerAngles.y;

        public float GetWait(int index, Vector2 fallback)
        {
            if (waits != null && index < waits.Length && waits[index] > 0f) return waits[index];
            return Random.Range(fallback.x, fallback.y);
        }

        public int Next(int index)
        {
            if (Count <= 1) return 0;
            if (!pingPong) return (index + 1) % Count;
            if (index + _direction >= Count || index + _direction < 0) _direction = -_direction;
            return index + _direction;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f);
            for (var i = 0; i < Count; i++) {
                var p = transform.GetChild(i).position;
                Gizmos.DrawWireSphere(p, 0.3f);
                Gizmos.DrawRay(p, transform.GetChild(i).forward);
                if (i + 1 < Count) Gizmos.DrawLine(p, transform.GetChild(i + 1).position);
                else if (!pingPong && Count > 2) Gizmos.DrawLine(p, transform.GetChild(0).position);
            }
        }
    }
}
