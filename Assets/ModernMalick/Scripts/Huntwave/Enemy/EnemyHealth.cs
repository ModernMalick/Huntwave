using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private HealthComponent body;
        [SerializeField] private HealthComponent head;

        private EnemyData _data;

        private void Awake()
        {
            _data = GetComponent<Enemy>().Data;
            body.InitHealth(_data.maxHealth);
            head.InitHealth(_data.maxHealth);
        }

        private void OnEnable() => head.OnHealthDecreased += HandleHeadDamaged;

        private void OnDisable() => head.OnHealthDecreased -= HandleHeadDamaged;

        private void HandleHeadDamaged(int damage) => body.ModifyHealth(Mathf.CeilToInt(-damage * _data.headshotMultiplier));
    }
}
