using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyDeath : EnemyState
    {
        private List<Collider> _colliders;

        protected override void Awake()
        {
            base.Awake();
            _colliders = GetComponentsInChildren<Collider>().ToList();
        }

        public override void Enter()
        {
            base.Enter();
            foreach (var collider in _colliders)
            {
                collider.enabled = false;
            }
        }
    }
}
