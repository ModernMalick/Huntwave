using UnityEngine;
using UnityEngine.UI;

namespace ModernMalick.UI
{
    public class DynamicProgress : MonoBehaviour
    {
        [SerializeField] private Image image;

        private float _cachedProgress;

        private void OnEnable()
        {
            UpdateProgress(_cachedProgress);
        }

        public void UpdateProgress(float progress)
        {
            if (!gameObject.activeSelf)
            {
                _cachedProgress = progress;
                return;
            }
            
            image.fillAmount = progress;
        }
    }
}