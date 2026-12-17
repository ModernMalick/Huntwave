using ModernMalick.Patterns.StateMachine;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    public class EnemyState : State
    {
        [SerializeField] protected float crossFadeDuration = 0.1f;

        public Transform Target { get; private set; }
        protected float delay;
        protected Animator animator;

        protected virtual void Awake() => animator = GetComponent<Animator>();
        public void SetTarget(Transform newTarget) => Target = newTarget;
        public void SetDelay(float newDelay) => delay = newDelay;
    }
}
