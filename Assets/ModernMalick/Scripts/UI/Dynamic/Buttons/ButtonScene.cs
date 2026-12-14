using UnityEngine;
using UnityEngine.SceneManagement;

namespace ModernMalick.UI
{
    public class ButtonScene : AButton
    {
        [SerializeField] private string sceneName;
        
        protected override void OnClick()
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}