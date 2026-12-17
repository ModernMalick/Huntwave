using UnityEngine;
using UnityEngine.Pool;

namespace ModernMalick.Patterns
{
    public class ObjectFactory : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int defaultCapacity = 10;
        [SerializeField] private int maxSize = 50;

        private IObjectPool<GameObject> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<GameObject>(
                CreateInstance,
                OnGetFromPool,
                OnReturnToPool,
                OnDestroyInstance,
                true,
                defaultCapacity,
                maxSize
            );
        }

        private GameObject CreateInstance()
        {
            var instance = Instantiate(prefab);
            var pooledObject = instance.GetComponent<PooledObject>();
            if (pooledObject == null) {
                pooledObject = instance.AddComponent<PooledObject>();
            }
            pooledObject.Bind(this);
            return instance;
        }

        private static void OnGetFromPool(GameObject instance)
        {
            instance.GetComponent<PooledObject>().IsInPool = false;
            instance.SetActive(true);
        }

        private static void OnReturnToPool(GameObject instance)
        {
            instance.GetComponent<PooledObject>().IsInPool = true;
            instance.SetActive(false);
        }

        private void OnDestroyInstance(GameObject instance) => DestroyImmediate(instance);

        public GameObject GetFromPool() => _pool.Get();

        public void ReturnToPool(GameObject instance)
        {
            if (!instance.GetComponent<PooledObject>().IsInPool) _pool.Release(instance);
        }
    }
}
