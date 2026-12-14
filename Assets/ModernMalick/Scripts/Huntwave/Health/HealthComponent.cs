using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class HealthComponent : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;

        public event Action<int> OnHealthChanged;
        public event Action<float> OnHealthPercentageChanged;
        public event Action<int> OnMaxHealthChanged;
        public event Action<int> OnHealthIncreased;
        public event Action<int> OnHealthDecreased;
        public event Action OnHealthDepleted;

        private int _currentHealth;
        
        public int MaxHealth
        {
            get => maxHealth;
            private set
            {
                maxHealth = value;
                OnMaxHealthChanged?.Invoke(maxHealth);
            }
        }
        
        public int CurrentHealth
        {
            get => _currentHealth;
            private set
            {
                if (_currentHealth <= 0 && value <= 0) return;
                
                var clamped = Mathf.Clamp(value, 0, MaxHealth);
                var delta = clamped - _currentHealth;

                _currentHealth = clamped;
                OnHealthChanged?.Invoke(_currentHealth);
                OnHealthPercentageChanged?.Invoke(HealthPercentage);

                switch (delta)
                {
                    case > 0:
                        OnHealthIncreased?.Invoke(delta);
                        break;
                    case < 0:
                        OnHealthDecreased?.Invoke(-delta);
                        break;
                }

                if (delta == 0 || _currentHealth != 0) return;
                OnHealthDepleted?.Invoke();
            }
        }
        
        public float HealthPercentage => CurrentHealth / (float)maxHealth;

        private void Awake()
        {
            if (MaxHealth != 0) InitHealth(MaxHealth);
        }

        public void InitHealth(int newMaxHealth)
        {
            MaxHealth = newMaxHealth;
            CurrentHealth = newMaxHealth;
        }
        
        public void ModifyHealth(int delta) => CurrentHealth += delta;

        public static bool TryModifyHealth(GameObject other, int delta)
        {
            var health = other.GetComponent<HealthComponent>();
            if (!health) return false;
            health.ModifyHealth(delta);
            return true;
        }
    }
}