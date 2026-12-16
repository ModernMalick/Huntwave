using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private HealthComponent weakpoint;

        private Enemy _enemy;
        private HealthComponent _health;

        private void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _health = GetComponent<HealthComponent>();
            _health.InitHealth(_enemy.Data.health);
        }

        private void OnEnable() => weakpoint.OnHealthDecreased += HandleWeakpointDamage;

        private void OnDisable() => weakpoint.OnHealthDecreased -= HandleWeakpointDamage;

        private void HandleWeakpointDamage(int delta) => _health.ModifyHealth(Mathf.RoundToInt(-delta * _enemy.Data.weakpointMultiplier));
    }
}
