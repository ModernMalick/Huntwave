using ModernMalick.Core.LeanTween;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EquipmentAnimator : MonoBehaviour
    {
        [SerializeField] private Equipment equipment;
        [SerializeField] private float transitionTime = 0.1f;
        [SerializeField] private float hiddenLocalY = -2;
        
        private float _defaultLocalY;

        private void Awake() => _defaultLocalY = transform.localPosition.y;

        private void OnEnable()
        {
            equipment.OnEquip += Equip;
            equipment.OnHolster += Holster;
        }

        private void OnDisable()
        {
            equipment.OnEquip -= Equip;
            equipment.OnHolster -= Holster;
        }

        private void Equip() => LeanTween.moveLocalY(gameObject, _defaultLocalY, transitionTime);
        private void Holster() => LeanTween.moveLocalY(gameObject, hiddenLocalY, transitionTime);
    }
}