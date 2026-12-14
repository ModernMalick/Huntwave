using UnityEngine;

namespace ModernMalick.Settings
{
    public class Pause : MonoBehaviour
    {
        [SerializeField] private bool startPaused;
        
        public bool IsPaused { get; private set; }

        private void Start()
        {
            SetPaused(startPaused);
        }

        public void SetPaused(bool paused)
        {
            Time.timeScale = paused ? 0 : 1;
            IsPaused = paused;
        }
    }
}