using UnityEngine;

namespace ModernMalick.Huntwave
{
    [CreateAssetMenu(fileName = "Enemy - ", menuName = "MM/Enemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Health")]
        public int health = 100;
        public float weakpointMultiplier = 2;

        [Header("Stats")]
        public float walkSpeed;
        public float attackDelay;

        [Header("Range")]
        public float maxRange;
        public float minRange;

        [Header("Strafe")]
        public float minStrafe;
        public float maxStrafe;
    }
}
