using ModernMalick.Patterns.StateMachine;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    public class EnemyState : State
    {
        [SerializeField] protected float crossFadeDuration = 0.1f;

        protected float delay;
        protected Animator animator;

        protected virtual void Awake() => animator = GetComponent<Animator>();
        public void SetData(float newDelay) => delay = newDelay;
    }
}
