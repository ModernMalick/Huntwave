using UnityEngine;
using UnityEngine.InputSystem;

namespace ModernMalick.Settings
{
    public class Input : MonoBehaviour
    {
        [SerializeField] private PlayerInput input;
        
        private const string UIMap = "UI";
        private const string PlayerMap = "Player";

        public void SetActionMap(bool isUI)
        {
            var map  = isUI ? UIMap : PlayerMap;
            input.SwitchCurrentActionMap(map);
        }
    }
}