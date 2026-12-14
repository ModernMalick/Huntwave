using UnityEngine;

namespace ModernMalick.Patterns
{
    public class PooledObject : MonoBehaviour
    {
        private ObjectFactory _factory;

        public bool IsInPool { get; internal set; }

        public void Bind(ObjectFactory factory) => _factory = factory;

        private void OnDisable()
        {
            if (_factory && !IsInPool) _factory.ReturnToPool(gameObject);
        }
    }
}
