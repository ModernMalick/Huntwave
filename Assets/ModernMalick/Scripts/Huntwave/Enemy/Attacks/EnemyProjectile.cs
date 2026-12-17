using ModernMalick.Huntwave.Projectiles;
using ModernMalick.Patterns;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(ObjectFactory))]
    public class EnemyProjectile : AEnemyAttackEffect
    {
        [SerializeField] private Transform projectileOrigin;

        private ObjectFactory _projectileFactory;

        protected override void Awake()
        {
            base.Awake();
            _projectileFactory = GetComponent<ObjectFactory>();
        }

        protected override void HandleAttack()
        {
            var projectile = _projectileFactory.GetFromPool().GetComponent<Projectile>();
            projectile.transform.position = projectileOrigin.position;
            projectile.FireProjectile(enemyAttack.Target.position - projectile.transform.position);
        }
    }
}
