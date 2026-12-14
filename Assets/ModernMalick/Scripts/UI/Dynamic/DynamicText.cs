using System;
using TMPro;
using UnityEngine;

namespace ModernMalick.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class DynamicText : MonoBehaviour
    {
        [SerializeField] private string format;
        [SerializeField] private string prefix;
        [SerializeField] private string suffix;

        private TextMeshProUGUI _textMesh;
        private string _cachedString;

        private void Awake()
        {
            _textMesh = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(_cachedString)) return;
            SetText(_cachedString);
        }

        public void UpdateText(string value) => SetText(value);

        public void UpdateText(int value) => SetText(value.ToString(format));

        public void UpdateText(float value) => SetText(value.ToString(format));

        public void UpdateText(TimeSpan value) => SetText(value.ToString(format));

        private void SetText(string value)
        {
            if (!gameObject.activeSelf)
            {
                _cachedString = value;
                return;
            }

            if (_textMesh == null)
            {
                _textMesh = GetComponent<TextMeshProUGUI>();
            }
            
            _textMesh.text = $"{prefix}{value}{suffix}";
        }
    }
}