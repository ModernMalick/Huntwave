using System;

namespace ModernMalick.Huntwave
{
    public class EnemyAttack : EnemyState
    {
        public event Action OnAttackExecuted;
        public event Action OnAttackEnded;

        public override void Enter()
        {
            base.Enter();
            Invoke(nameof(StartAttack), delay);
        }

        private void StartAttack() => animator.CrossFade("Attack", crossFadeDuration);
        private void ExecuteAttack() => OnAttackExecuted?.Invoke();
        private void EndAttack() => OnAttackEnded?.Invoke();
    }
}
