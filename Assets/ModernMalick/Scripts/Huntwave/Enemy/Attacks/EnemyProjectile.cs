using ModernMalick.Huntwave.Projectiles;
using ModernMalick.Patterns;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(ObjectFactory))]
    public class EnemyProjectile : AEnemyAttack
    {
        [SerializeField] private Transform projectileOrigin;

        private ObjectFactory _projectileFactory;

        protected override void Awake()
        {
            base.Awake();
            _projectileFactory =  GetComponent<ObjectFactory>();
        }

        protected override void HandleAttackExecuted()
        {
            var projectile = _projectileFactory.GetFromPool().GetComponent<Projectile>();
            projectile.transform.position = projectileOrigin.position;
            var direction = detection.Target.position - projectileOrigin.position;
            projectile.transform.LookAt(detection.Target);
            projectile.FireProjectile(direction);
        }
    }
}
