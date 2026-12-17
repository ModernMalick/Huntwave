using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(EnemyAttack))]
    public abstract class AEnemyAttackEffect : MonoBehaviour
    {
        private EnemyAttack _enemyAttack;

        protected virtual void Awake() => _enemyAttack = GetComponent<EnemyAttack>();
        private void OnEnable() => _enemyAttack.OnAttackExecuted += HandleAttack;
        private void OnDisable() => _enemyAttack.OnAttackExecuted -= HandleAttack;

        protected abstract void HandleAttack();
    }
}
