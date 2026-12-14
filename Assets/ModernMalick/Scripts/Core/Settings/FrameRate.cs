using UnityEngine;

namespace ModernMalick.Settings
{
    public class FrameRate : MonoBehaviour
    {
        [SerializeField] private int fpsTarget;
        [SerializeField] private bool vSync;

        private void Awake()
        {
            Application.targetFrameRate = fpsTarget;
            QualitySettings.vSyncCount = vSync ? 1 : 0;
        }
    }
}