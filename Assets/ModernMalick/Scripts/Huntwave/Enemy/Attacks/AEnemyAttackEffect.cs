using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(EnemyAttack))]
    public abstract class AEnemyAttackEffect : MonoBehaviour
    {
        protected EnemyAttack enemyAttack;

        protected virtual void Awake() => enemyAttack = GetComponent<EnemyAttack>();
        private void OnEnable() => enemyAttack.OnAttackExecuted += HandleAttack;
        private void OnDisable() => enemyAttack.OnAttackExecuted -= HandleAttack;

        protected abstract void HandleAttack();
    }
}
