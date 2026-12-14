using UnityEngine;

namespace ModernMalick.UI
{
    public class ButtonQuit : AButton
    {
        protected override void OnClick()
        {
            Application.Quit();
        }
    }
}