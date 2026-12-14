using ModernMalick.UI;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(DynamicProgress))]
    [RequireComponent(typeof(CanvasGroup))]
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private HealthComponent healthComponent;
        [SerializeField] private bool hideUntilDamaged;

        private DynamicProgress _dynamicProgress;
        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _dynamicProgress = GetComponent<DynamicProgress>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _canvasGroup.alpha = hideUntilDamaged ? 0f : 1f;
        }

        private void OnEnable()
        {
            healthComponent.OnHealthPercentageChanged += _dynamicProgress.UpdateProgress;
            healthComponent.OnHealthDecreased += HandleHealthDecreased;
            healthComponent.OnHealthDepleted += HandleHealthDepleted;
        }

        private void OnDisable()
        {
            healthComponent.OnHealthPercentageChanged -= _dynamicProgress.UpdateProgress;
            healthComponent.OnHealthDecreased -= HandleHealthDecreased;
            healthComponent.OnHealthDepleted -= HandleHealthDepleted;
        }

        private void Start() => _dynamicProgress.UpdateProgress(healthComponent.HealthPercentage);

        private void HandleHealthDecreased(int damage) => _canvasGroup.alpha = 1f;
        private void HandleHealthDepleted() => _canvasGroup.alpha = 0f;
    }
}
