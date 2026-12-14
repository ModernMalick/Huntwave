using System;
using UnityEngine;

namespace ModernMalick.Patterns.StateMachine
{
    public class StateMachine : MonoBehaviour
    {
        public event Action<State> OnStateChanged;
        
        public State CurrentState { get; private set; }

        private void Update() => CurrentState?.Tick();

        private void FixedUpdate() => CurrentState?.PhysicsTick();
        
        public void ChangeState(State newState)
        {
            if (CurrentState == newState) return;
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}