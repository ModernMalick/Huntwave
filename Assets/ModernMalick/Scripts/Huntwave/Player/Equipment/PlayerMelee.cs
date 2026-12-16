using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    public class PlayerMelee : Equipment
    {
        [Header("Melee")]
        [SerializeField] private int damage;

        [Header("Reach")]
        [SerializeField] private Transform origin;
        [SerializeField] private float range;
        [SerializeField] private float radius;
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private float noiseRadius;

        public event Action OnAttackStarted;
        public event Action<RaycastHit> OnAttackImpact;
        public event Action OnAttackEnded;

        private Animator _animator;

        private bool _isAttackPressed;
        private bool _isCharging;
        private bool _isAttacking;

        private static readonly int ATTACK = Animator.StringToHash("Attack");

        private  void Awake() => _animator = GetComponent<Animator>();

        public override void HandleUseInput(bool pressed)
        {
            base.HandleUseInput(pressed);
            if (_isAttacking) return;
            if(!pressed) return;
            StartAttack();
        }

        public void StartAttack()
        {
            if (_isAttacking) return;
            _isAttacking = true;
            OnAttackStarted?.Invoke();
            _animator.SetTrigger(ATTACK);
        }

        private void ExecuteAttack()
        {
            if (!Physics.SphereCast(origin.position, radius, origin.forward, out var hit, range, targetMask, QueryTriggerInteraction.Ignore)) return;
            HealthComponent.TryModifyHealth(hit.collider.gameObject, -damage);
            OnAttackImpact?.Invoke(hit);
            if(hit.collider != null) NoiseManager.Instance.EmitNoise(hit.point, noiseRadius);
        }

        private void EndAttack()
        {
            _isAttacking = false;
            OnAttackEnded?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            if (origin == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin.position, origin.position + origin.forward * range);
            Gizmos.DrawWireSphere(origin.position + origin.forward * range, radius);
        }
    }
}
