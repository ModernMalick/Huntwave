using System;
using System.Collections;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    public class EnemyInvestigate : EnemyState
    {
        public event Action OnSearchStarted;
        public event Action OnSearchEnded;

        private WaitForSeconds _searchWait;
        private Vector3 _searchPoint;

        protected override bool IsMoving => true;

        protected override void Awake()
        {
            base.Awake();
            _searchWait = new WaitForSeconds(data.searchDuration);
        }

        public override void Enter()
        {
            base.Enter();
            StartCoroutine(Investigate());
        }

        public void SetSearchPoint(Vector3 point)
        {
            _searchPoint = point;
            if (!IsCurrentState) return;
            StopAllCoroutines();
            StartCoroutine(Investigate());
        }

        private IEnumerator Investigate()
        {
            yield return MoveTo(_searchPoint);
            OnSearchStarted?.Invoke();
            yield return _searchWait;
            OnSearchEnded?.Invoke();
        }
    }
}
