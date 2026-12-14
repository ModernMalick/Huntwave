using System;
using UnityEngine;

namespace ModernMalick.Patterns.StateMachine
{
    public abstract class State : MonoBehaviour
    {
        public bool IsCurrentState { get; private set; }
        
        public event Action OnStateEnter;
        public event Action OnStateExit;

        public virtual void Enter()
        {
            IsCurrentState = true;
            OnStateEnter?.Invoke();
        }

        public virtual void Tick() { }
        public virtual void PhysicsTick() { }
        public virtual void Exit()
        {
            IsCurrentState = false;
            OnStateExit?.Invoke();
        }
    }
}