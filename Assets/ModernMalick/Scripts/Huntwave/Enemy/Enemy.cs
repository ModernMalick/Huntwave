using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData data;

        public EnemyData Data => data;
        public Transform Target { get; private set; }

        private void Awake() => Target = GameObject.FindGameObjectWithTag("Player").transform;
    }
}
