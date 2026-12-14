using ModernMalick.Core.NaughtyAttributes.Runtime.MetaAttributes;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [CreateAssetMenu(fileName = "Gun - ", menuName = "MM/Gun")]
    public class GunData : ScriptableObject
    {
        [Header("Fire mode")]
        public float fireRate = 1f;
        public GunFireMode fireMode;
        [ShowIf(nameof(fireMode), GunFireMode.Burst)] public int burstCount = 3;
        [ShowIf(nameof(fireMode), GunFireMode.Burst)] public float burstDelay = 0.05f;
        
        [Header("Pellet")]
        public int pelletDamage = 10;
        public int pelletCount = 1;
        public float pelletSpeed = 100;
        
        [Header("Accuracy")]
        public float baseSpread = 1.5f;
        [Range(0, 1)] public float adsSpreadModifier = 0.5f;
        public CameraRecoilData recoilData;
        
        [Header("Magazine")]
        public int magazineSize = 10;
        public float reloadDuration = 1f;
        
        [Header("World")]
        public LayerMask mask;
        public float falloffStartDistance = 10f;
        public float falloffEndDistance = 25f;
        public float maxRange = 50f;
        public float noiseRadius;
    }
}