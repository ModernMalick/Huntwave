using System;
using UnityEngine;

namespace ModernMalick.Timing
{
    public class Timer
    {
        public float Duration { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }
        public float Progress => Duration > 0 ? 1f - (TimeRemaining / Duration) : 1f;
        public bool IsFinished => TimeRemaining <= 0;

        public event Action OnTimerStart;
        public event Action<float> OnTimeRemainingChanged;
        public event Action<float> OnTimerProgressChanged;
        public event Action OnTimerStop;
        public event Action OnTimerComplete;

        public Timer(float duration)
        {
            Duration = duration;
            TimeRemaining = duration;
        }

        public void Start()
        {
            TimeRemaining = Duration;
            IsRunning = true;
            OnTimerStart?.Invoke();
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;
            OnTimerStop?.Invoke();
        }

        public void Resume()
        {
            if (TimeRemaining <= 0) return;
            IsRunning = true;
        }

        public void Reset() => TimeRemaining = Duration;

        public void Pause() => IsRunning = false;

        public void Tick(float deltaTime)
        {
            if (!IsRunning) return;
            TimeRemaining -= deltaTime;
            OnTimeRemainingChanged?.Invoke(TimeRemaining);
            OnTimerProgressChanged?.Invoke(Progress);

            if (TimeRemaining > 0f) return;
            TimeRemaining = 0f;
            IsRunning = false;
            OnTimerComplete?.Invoke();
        }

        public void SetDuration(float duration)
        {
            Duration = duration;
            TimeRemaining = Mathf.Clamp(TimeRemaining, 0f, duration);
        }
    }
}