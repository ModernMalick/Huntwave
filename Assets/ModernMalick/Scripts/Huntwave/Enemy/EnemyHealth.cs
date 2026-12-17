using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private HealthComponent weakPoint;

        private Enemy _enemy;
        private HealthComponent _health;

        private void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _health = GetComponent<HealthComponent>();
        }

        private void OnEnable() => weakPoint.OnHealthDecreased += HandleWeakpointDamage;
        private void OnDisable() => weakPoint.OnHealthDecreased -= HandleWeakpointDamage;

        private void HandleWeakpointDamage(int damage) =>
            _health.ModifyHealth(Mathf.RoundToInt(-damage * _enemy.Data.weakpointMultiplier));
    }
}
