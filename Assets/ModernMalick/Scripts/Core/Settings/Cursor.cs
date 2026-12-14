using UnityEngine;

namespace ModernMalick.Settings
{
    public class Cursor : MonoBehaviour
    {
        [SerializeField] private bool startHidden = true;

        private void Start()
        {
            if (startHidden)
            {
                HideCursor();
            }
            else
            {
                ShowCursor();
            }
        }

        public void ShowCursor()
        {
            UnityEngine.Cursor.visible = true;
            UnityEngine.Cursor.lockState = CursorLockMode.Confined;
        }

        public void HideCursor()
        {
            UnityEngine.Cursor.visible = false;
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        }
    }
}