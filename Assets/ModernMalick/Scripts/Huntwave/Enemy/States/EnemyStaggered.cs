using System;

namespace ModernMalick.Huntwave
{
    public class EnemyStaggered : EnemyState
    {
        public event Action OnStaggerEnded;

        public override void Enter()
        {
            base.Enter();
            Invoke(nameof(EndStagger), data.staggerDuration);
        }

        private void EndStagger() => OnStaggerEnded?.Invoke();
    }
}
