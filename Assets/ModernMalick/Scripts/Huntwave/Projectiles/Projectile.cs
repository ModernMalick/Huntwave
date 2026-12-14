using System;
using UnityEngine;

namespace ModernMalick.Huntwave.Projectiles
{
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float projectileSpeed;
        [SerializeField] private float maxDuration;

        public event Action<Collision> OnCollision;

        private Rigidbody _rb;
        private bool _collided;

        private void Awake() => _rb = GetComponent<Rigidbody>();

        private void OnEnable()
        {
            _rb.linearVelocity = Vector3.zero;
            _collided = false;
        }

        private void OnDisable() => CancelInvoke();

        public void FireProjectile(Vector3 direction)
        {
            _rb.linearVelocity = direction.normalized * projectileSpeed;
            Invoke(nameof(OnMaxDurationReached), maxDuration);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_collided) return;
            _collided = true;
            OnCollision?.Invoke(collision);
            gameObject.SetActive(false);
        }

        private void OnMaxDurationReached()
        {
            if (_collided) return;
            gameObject.SetActive(false);
        }
    }
}
