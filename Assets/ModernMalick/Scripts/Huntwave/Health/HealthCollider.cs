using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class HealthCollider : MonoBehaviour
    {
        [SerializeField] private int healthDelta;

        private void OnCollisionEnter(Collision collision) => HealthComponent.TryModifyHealth(collision.gameObject, healthDelta);
    }
}