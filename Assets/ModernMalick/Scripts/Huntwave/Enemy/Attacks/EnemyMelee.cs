using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{

    public class EnemyMelee : AEnemyAttack
    {
        [SerializeField] private int attackDamage = 10;
        [SerializeField] private float attackImpactTolerance = 0.5f;

        public event Action OnTargetHit;

        protected override void HandleAttackExecuted()
        {
            if (Vector3.Distance(transform.position, detection.Target.position) > data.attackRange + attackImpactTolerance) return;
            HealthComponent.TryModifyHealth(detection.Target.gameObject, -attackDamage);
            OnTargetHit?.Invoke();
        }
    }
}
