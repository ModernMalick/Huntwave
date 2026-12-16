using UnityEngine;

namespace ModernMalick.Huntwave
{
    [CreateAssetMenu(fileName = "Enemy - ", menuName = "MM/Enemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Focused Vision")]
        public float focusedDistance = 35f;
        public float focusedAngle = 90f;
        public float focusedFillTime = 0.3f;

        [Header("Peripheral Vision")]
        public float peripheralDistance = 75f;
        public float peripheralAngle = 170f;
        public float peripheralFillTime = 2.0f;

        [Header("Awareness")]
        public float maxNoiseAwareness = 0.75f;
        [Range(0f, 1f)] public float suspicionThreshold = 0.3f;
        public float awarenessDecayRate = 0.25f;
        public LayerMask visionMask;
        public float alertRadius = 15f;

        [Header("Movement")]
        public float moveSpeed;

        [Header("Patrol")]
        public float patrolRadius = 10f;
        public float patrolDelay = 2.5f;

        [Header("Health")]
        public int health = 100;
        public float weakpointMultiplier = 2;
    }
}
