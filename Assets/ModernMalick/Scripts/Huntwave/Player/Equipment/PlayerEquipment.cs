using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Huntwave
{
    public class PlayerEquipment : MonoBehaviour
    {
        [Header("Arsenal")]
        [SerializeField] private PlayerMelee melee;
        [SerializeField] private Equipment primaryGun;
        [SerializeField] private Equipment secondaryGun;
        
        public event Action<Equipment> OnActiveEquipmentChanged;
        public event Action<bool> OnActiveEquipmentUseChanged;
        public event Action<Equipment> OnPrimaryGunChanged;
        public event Action<Equipment> OnSecondaryGunChanged;
        
        public Equipment ActiveEquipment { get; private set; }
        private Equipment _previousEquipment;
        
        private bool _isQuickMeleeActive;
        private bool _isMeleeButtonAttack;
        private bool _isHolstering;
        private Equipment _lastEquippedGun;

        private bool _canEquip = true;
        
        private void OnEnable() => melee.OnAttackEnded += HandleMeleeEnded;
        private void OnDisable() => melee.OnAttackEnded -= HandleMeleeEnded;

        private void Start()
        {
            if (primaryGun) primaryGun.Holster();
            if (secondaryGun) secondaryGun.Holster();
            Equip(melee);
        }
        
        private void OnSwitchWeapon(InputValue value)
        {
            if (!_canEquip || value.isPressed) return;
            
            if (_isHolstering) {
                _isHolstering = false;
                return;
            }

            if (ActiveEquipment == melee) {
                var targetGun = _lastEquippedGun;
                if (targetGun == null) targetGun = primaryGun;
                if (targetGun == null) targetGun = secondaryGun;
                if (targetGun != null) Equip(targetGun);
            } else {
                if (ActiveEquipment == primaryGun && secondaryGun != null) Equip(secondaryGun);
                else if (ActiveEquipment == secondaryGun && primaryGun != null) Equip(primaryGun);
            }
        }

        private void OnHolster(InputValue value)
        {
            if (ActiveEquipment == melee || !_canEquip) return;
            _isHolstering = true;
            _lastEquippedGun = ActiveEquipment;
            Equip(melee);
        }
        
        private void Equip(Equipment nextEquipment)
        {
            if (ActiveEquipment) ActiveEquipment.Holster();
            ActiveEquipment = nextEquipment;
            ActiveEquipment.Equip();
            OnActiveEquipmentChanged?.Invoke(ActiveEquipment);
        }

        private void OnUse(InputValue value)
        {
            ActiveEquipment.HandleUseInput(value.isPressed);
            OnActiveEquipmentUseChanged?.Invoke(value.isPressed);
        }

        public void OnMelee(InputValue value)
        {
            if (ActiveEquipment != melee) {
                _previousEquipment = ActiveEquipment;
                Equip(melee);
                _isQuickMeleeActive = true;
            }
            melee.StartAttack();
            _isMeleeButtonAttack = true;
            OnActiveEquipmentUseChanged?.Invoke(true);
        }

        private void HandleMeleeEnded()
        {
            if (_isMeleeButtonAttack) {
                _isMeleeButtonAttack = false;
                OnActiveEquipmentUseChanged?.Invoke(false);
            }
            if (!_isQuickMeleeActive) return;
            Equip(_previousEquipment);
            _isQuickMeleeActive = false;
            _previousEquipment = null;
        }

        public void SetCanEquip(bool value) => _canEquip = value;

        public Equipment SwapPrimaryGun(Equipment newGun)
        {
            if (newGun == primaryGun) return newGun;
            var oldGun = primaryGun;
            primaryGun = newGun;
            OnPrimaryGunChanged?.Invoke(primaryGun);
            return oldGun;
        }

        public Equipment SwapSecondaryGun(Equipment newGun)
        {
            if (newGun == primaryGun) return newGun;
            var oldGun = secondaryGun;
            secondaryGun = newGun;
            OnSecondaryGunChanged?.Invoke(secondaryGun);
            return oldGun;
        }
    }
}