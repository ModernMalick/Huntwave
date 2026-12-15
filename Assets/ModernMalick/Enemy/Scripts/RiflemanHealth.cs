using System;
using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Routes head hits (multiplied) into the body pool, reports damage and detects player melee hits.
    /// </summary>
    [RequireComponent(typeof(Rifleman))]
    public class RiflemanHealth : MonoBehaviour
    {
        private const int HeadPool = 100000;

        [SerializeField] private HealthComponent body;
        [SerializeField] private HealthComponent head;

        /// <summary>Damage dealt, whether it was a headshot, whether it came from a melee hit.</summary>
        public event Action<int, bool, bool> OnDamaged;
        public event Action OnDied;

        public float HealthFraction => body ? body.HealthPercentage : 0f;
        public bool IsDead { get; private set; }

        private RiflemanData _data;
        private PlayerMelee _melee;
        private bool _routingHead;
        private bool _meleeHitPending;

        private void Awake() => _data = GetComponent<Rifleman>().Data;

        private void Start()
        {
            body.InitHealth(_data.maxHealth);
            head.InitHealth(HeadPool);
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player) _melee = player.transform.root.GetComponentInChildren<PlayerMelee>(true);
            if (_melee) _melee.OnAttackImpact += HandleMeleeImpact;
        }

        private void OnEnable()
        {
            body.OnHealthDecreased += HandleBodyDamaged;
            body.OnHealthDepleted += HandleDepleted;
            head.OnHealthDecreased += HandleHeadDamaged;
        }

        private void OnDisable()
        {
            body.OnHealthDecreased -= HandleBodyDamaged;
            body.OnHealthDepleted -= HandleDepleted;
            head.OnHealthDecreased -= HandleHeadDamaged;
        }

        private void OnDestroy()
        {
            if (_melee) _melee.OnAttackImpact -= HandleMeleeImpact;
        }

        // Melee raises its impact event after applying damage, so a hit on us is flagged and reported right away.
        private void HandleMeleeImpact(RaycastHit hit)
        {
            if (IsDead || !hit.collider || !hit.collider.transform.IsChildOf(transform)) return;
            _meleeHitPending = true;
            OnDamaged?.Invoke(0, false, true);
            _meleeHitPending = false;
        }

        private void HandleHeadDamaged(int damage)
        {
            if (IsDead) return;
            head.ModifyHealth(damage);
            _routingHead = true;
            body.ModifyHealth(-Mathf.CeilToInt(damage * _data.headshotMultiplier));
            _routingHead = false;
        }

        private void HandleBodyDamaged(int damage)
        {
            if (IsDead || _meleeHitPending) return;
            OnDamaged?.Invoke(damage, _routingHead, false);
        }

        private void HandleDepleted()
        {
            if (IsDead) return;
            IsDead = true;
            OnDied?.Invoke();
        }
    }
}
