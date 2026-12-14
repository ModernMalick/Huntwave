using ModernMalick.Core.LeanTween;
using ModernMalick.Core.NaughtyAttributes.Runtime.MetaAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ModernMalick.UI
{
    public class DynamicPanel : MonoBehaviour
    {
        [SerializeField] private Button selectedButton;
        [SerializeField] private float tweenTime = 0.1f;

        [Foldout("Events")] public UnityEvent onOpened;
        [Foldout("Events")] public UnityEvent onClosed;
        
        public void Open()
        {
            selectedButton.Select();
            transform.localScale = Vector3.zero;
            LeanTween.scale(gameObject, Vector3.one, tweenTime)
                .setIgnoreTimeScale(true)
                .setOnComplete(() => onOpened.Invoke());
        }

        public void Close()
        {
            LeanTween.scale(gameObject, Vector3.zero, tweenTime)
                .setIgnoreTimeScale(true)
                .setOnComplete(() =>
                {
                    onClosed.Invoke();
                    gameObject.SetActive(false);
                });
        }
    }
}