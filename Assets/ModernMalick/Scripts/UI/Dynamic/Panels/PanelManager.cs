using UnityEngine;

namespace ModernMalick.UI
{
    public class PanelManager : MonoBehaviour
    {
        public void OpenPanel(DynamicPanel panel)
        {
            if(panel.isActiveAndEnabled) return;
            panel.gameObject.SetActive(true);
            panel.Open();
        }

        public void ClosePanel(DynamicPanel panel)
        {
            if(!panel.isActiveAndEnabled) return;
            panel.Close();
        }
    }
}