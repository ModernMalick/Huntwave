using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyAttack : EnemyState
    {
        public event Action OnAttackExecuted;
        public event Action OnAttackEnded;

        public bool IsTargetInRange => Vector3.Distance(transform.position, detection.LastKnownPosition) < data.attackRange;

        public override Vector3? FacingPoint => detection.LastKnownPosition;

        private void ExecuteAttack()
        {
            if (IsCurrentState) OnAttackExecuted?.Invoke();
        }

        private void EndAttack()
        {
            if (IsCurrentState) OnAttackEnded?.Invoke();
        }
    }
}
