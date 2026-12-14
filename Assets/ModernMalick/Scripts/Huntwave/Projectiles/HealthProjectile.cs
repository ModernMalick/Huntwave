using UnityEngine;

namespace ModernMalick.Huntwave.Projectiles
{
    [RequireComponent(typeof(Projectile))]
    public class HealthProjectile : MonoBehaviour
    {
        [SerializeField] private int healthDelta;

        private Projectile _projectile;

        private void Awake() => _projectile = GetComponent<Projectile>();

        private void OnEnable() => _projectile.OnCollision += HandleProjectileCollision;

        private void OnDisable() => _projectile.OnCollision -= HandleProjectileCollision;

        private void HandleProjectileCollision(Collision collision) => HealthComponent.TryModifyHealth(collision.gameObject, healthDelta);
    }
}
