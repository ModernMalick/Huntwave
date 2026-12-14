using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(PlayerEquipment))]
    public class PlayerEquipmentMovement : MonoBehaviour
    {
        [SerializeField] private PlayerMovementController playerMovement;
        [SerializeField] private PlayerClimb playerClimb;
        
        private PlayerEquipment _playerEquipment;

        private void Awake() => _playerEquipment = GetComponent<PlayerEquipment>();

        private void OnEnable()
        {
            _playerEquipment.OnActiveEquipmentUseChanged += HandleEquipmentUse;
            playerClimb.OnClimbingChanged += HandleClimbChanged;
        }

        private void OnDisable()
        {
            _playerEquipment.OnActiveEquipmentUseChanged -= HandleEquipmentUse;
            playerClimb.OnClimbingChanged -= HandleClimbChanged;
        }

        private void HandleEquipmentUse(bool isUsing) => playerMovement.SetCanSprint(!isUsing);
        
        private void HandleClimbChanged(bool isClimbing)
        {
            _playerEquipment.SetCanEquip(!isClimbing);
            if (isClimbing) {
                _playerEquipment.ActiveEquipment.Holster();
            } else {
                _playerEquipment.ActiveEquipment.Equip();
            }
        }
    }
}