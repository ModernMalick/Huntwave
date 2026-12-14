using UnityEngine;

namespace ModernMalick.Huntwave
{
    [CreateAssetMenu(fileName = "Enemy - ", menuName = "MM/Enemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Health")]
        public int maxHealth = 100;
        public float headshotMultiplier = 4f;

        [Header("Movement")]
        public float moveSpeed = 1.5f;
        public float turnSmoothTime = 0.2f;

        [Header("Roam")]
        public float roamRadius = 10f;
        public float roamDelay = 10f;

        [Header("Detection")]
        public float visionDistance = 20f;
        public float visionAngle = 90f;
        public LayerMask visionMask;

        [Header("Investigate")]
        public float searchDuration = 5f;

        [Header("Alert")]
        public float alertDuration = 0.75f;
        public float alertRadius = 10f;

        [Header("Attack")]
        public float attackRange = 2f;

        [Header("Stagger")]
        public int staggerDamageThreshold = 50;
        public float staggerDuration = 2.5f;
    }
}
