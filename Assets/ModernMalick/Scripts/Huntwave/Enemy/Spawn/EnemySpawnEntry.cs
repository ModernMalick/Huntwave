using System;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [Serializable]
    public class EnemySpawnEntry
    {
        public Enemy prefab;
        [Min(0f)] public float weight = 1f;
    }
}
