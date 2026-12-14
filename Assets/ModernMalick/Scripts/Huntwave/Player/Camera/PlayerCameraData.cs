using UnityEngine;

namespace ModernMalick.Huntwave
{
    [CreateAssetMenu(fileName = "Player Camera", menuName = "MM/Player Camera")]
    public class PlayerCameraData : ScriptableObject
    {
        [field: SerializeField] public float MaxVerticalAngle { get; private set; } = 45f;
        
        [field: Header("General Sensitivity")]
        [field: SerializeField] public Vector2 BaseSensitivity { get; private set; } = new(0.7f, 1f);
        [field: SerializeField, Range(0, 1)] public float AdsSensitivityModifier { get; private set; } = 0.5f;
        
        [field: Header("Mouse Sensitivity")]
        [field: SerializeField] public float MouseSensitivityScaler { get; private set; } = 20f;
        [field: SerializeField] public Vector2 MouseSensitivity { get; private set; } = new(0.5f, 0.5f);
        
        [field: Header("Gamepad Sensitivity")]
        [field: SerializeField] public float GamepadSensitivityScaler { get; private set; } = 300f;
        [field: SerializeField] public Vector2 GamepadSensitivity { get; private set; } = new(0.5f, 0.5f);
        
        [field: Header("Gamepad Acceleration")]
        [field: SerializeField, Range(0,1)] public float GamepadAccelThreshold { get; private set; } = 0.99f;
        [field: SerializeField] public float GamepadAccelScaler { get; private set; } = 5f;
        [field: SerializeField] public float GamepadAccelAmount { get; private set; } = 0.5f;
        [field: SerializeField] public float GamepadAccelDuration { get; private set; } = 0.2f;
        
        [field: Header("Axis Directions")]
        [field: SerializeField] public bool InvertX { get; private set; } = false;
        [field: SerializeField] public bool InvertY { get; private set; } = false;
    }
}