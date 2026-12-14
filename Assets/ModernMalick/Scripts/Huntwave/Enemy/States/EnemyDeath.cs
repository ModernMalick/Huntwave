using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyDeath : EnemyState
    {
        private Collider[] _colliders;

        protected override void Awake()
        {
            base.Awake();
            _colliders = GetComponentsInChildren<Collider>(true);
        }

        public override void Enter()
        {
            base.Enter();
            agent.enabled = false;
            foreach (var collider in _colliders) collider.enabled = false;
        }
    }
}
