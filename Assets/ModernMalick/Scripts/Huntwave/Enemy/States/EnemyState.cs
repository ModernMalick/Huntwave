using ModernMalick.Patterns.StateMachine;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyState : State
    {
        protected Enemy enemy;

        private void Awake() => enemy = GetComponent<Enemy>();
    }
}
