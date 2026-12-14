using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public abstract class Equipment : MonoBehaviour
    {
        public event Action OnEquip;
        public event Action OnHolster;
        public event Action<bool> OnUseChanged;

        public bool IsEquipped { get; private set; }
        
        public virtual void Equip()
        {
            IsEquipped = true;
            OnEquip?.Invoke();
        }

        public virtual void Holster()
        {
            IsEquipped = false;
            OnHolster?.Invoke();
        }

        public virtual void HandleUseInput(bool use) => OnUseChanged?.Invoke(use);
    }
}