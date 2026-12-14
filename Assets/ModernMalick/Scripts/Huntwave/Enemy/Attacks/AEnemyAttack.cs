using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    [RequireComponent(typeof(EnemyAttack))]
    [RequireComponent(typeof(EnemyDetection))]
    public abstract class AEnemyAttack : MonoBehaviour
    {
        protected EnemyData data;
        protected EnemyAttack attack;
        protected EnemyDetection detection;

        protected virtual void Awake()
        {
            data = GetComponent<Enemy>().Data;
            attack = GetComponent<EnemyAttack>();
            detection = GetComponent<EnemyDetection>();
        }

        protected virtual void OnEnable() => attack.OnAttackExecuted += HandleAttackExecuted;

        protected virtual void OnDisable() => attack.OnAttackExecuted -= HandleAttackExecuted;

        protected abstract void HandleAttackExecuted();
    }
}
