using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace ModernMalick.Huntwave
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Population")]
        [SerializeField, Min(0)] private int totalCount = 20;
        [SerializeField] private List<EnemySpawnEntry> types = new();

        [Header("Placement")]
        [SerializeField, Min(0f)] private float minDistanceFromPlayer = 25f;
        [SerializeField, Min(1)] private int attemptsPerEnemy = 30;

        public event Action<Enemy> OnEnemySpawned;

        public IReadOnlyList<Enemy> Enemies => _enemies;

        private readonly List<Enemy> _enemies = new();
        private Transform _player;
        private NavMeshTriangulation _navMesh;
        private float[] _cumulativeAreas;

        private float TotalWeight => types.Where(t => t.prefab).Sum(t => t.weight);

        private void Awake() => _player = GameObject.FindGameObjectWithTag("Player").transform;

        private void Start() => SpawnAll();

        private void SpawnAll()
        {
            if (TotalWeight <= 0f) return;
            CacheNavMesh();
            if (_cumulativeAreas.Length == 0) return;
            for (var i = 0; i < totalCount; i++) {
                if (TryGetSpawnPoint(out var point)) Spawn(PickType(), point);
            }
        }

        private void Spawn(Enemy prefab, Vector3 point)
        {
            var enemy = Instantiate(prefab, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            _enemies.Add(enemy);
            OnEnemySpawned?.Invoke(enemy);
        }

        private Enemy PickType()
        {
            var roll = Random.Range(0f, TotalWeight);
            foreach (var entry in types.Where(t => t.prefab)) {
                if (roll < entry.weight) return entry.prefab;
                roll -= entry.weight;
            }
            return types.Last(t => t.prefab).prefab;
        }

        private bool TryGetSpawnPoint(out Vector3 point)
        {
            for (var i = 0; i < attemptsPerEnemy; i++) {
                if (!NavMesh.SamplePosition(RandomPointOnNavMesh(), out var hit, 0.5f, NavMesh.AllAreas)) continue;
                if (Vector3.Distance(hit.position, _player.position) < minDistanceFromPlayer) continue;
                point = hit.position;
                return true;
            }
            point = default;
            return false;
        }

        private void CacheNavMesh()
        {
            _navMesh = NavMesh.CalculateTriangulation();
            _cumulativeAreas = new float[_navMesh.indices.Length / 3];
            var total = 0f;
            for (var i = 0; i < _cumulativeAreas.Length; i++) {
                var (a, b, c) = Triangle(i);
                total += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
                _cumulativeAreas[i] = total;
            }
        }

        private Vector3 RandomPointOnNavMesh()
        {
            var roll = Random.Range(0f, _cumulativeAreas[_cumulativeAreas.Length - 1]);
            var index = Array.BinarySearch(_cumulativeAreas, roll);
            if (index < 0) index = Mathf.Min(~index, _cumulativeAreas.Length - 1);
            var (a, b, c) = Triangle(index);
            var u = Random.value;
            var v = Random.value;
            if (u + v > 1f) {
                u = 1f - u;
                v = 1f - v;
            }
            return a + (b - a) * u + (c - a) * v;
        }

        private (Vector3, Vector3, Vector3) Triangle(int index) =>
            (_navMesh.vertices[_navMesh.indices[index * 3]], _navMesh.vertices[_navMesh.indices[index * 3 + 1]], _navMesh.vertices[_navMesh.indices[index * 3 + 2]]);

        private void OnDrawGizmosSelected()
        {
            if (!_player) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_player.position, minDistanceFromPlayer);
        }
    }
}
