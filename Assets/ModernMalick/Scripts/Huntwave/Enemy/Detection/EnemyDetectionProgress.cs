using ModernMalick.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(DynamicProgress))]
    public class EnemyDetectionProgress : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Image fillBar;
        [SerializeField] private EnemyDetection detection;
        [SerializeField] private HealthComponent health;

        [Header("State Colors")]
        [SerializeField] private Color idleColor = Color.white;
        [SerializeField] private Color suspiciousColor = Color.yellow;
        [SerializeField] private Color aggroColor = Color.red;

        private DynamicProgress _progress;

        private void Awake() => _progress = GetComponent<DynamicProgress>();

        private void Start() => HandleAlertStateChanged(detection.CurrentState);

        private void OnEnable()
        {
            detection.OnAwarenessChanged += _progress.UpdateProgress;
            detection.OnAlertStateChanged += HandleAlertStateChanged;
            health.OnHealthDepleted += HideProgress;
        }

        private void OnDisable()
        {
            detection.OnAwarenessChanged -= _progress.UpdateProgress;
            detection.OnAlertStateChanged -= HandleAlertStateChanged;
            health.OnHealthDepleted -= HideProgress;
        }

        private void HandleAlertStateChanged(EnemyAlertState state)
        {
            fillBar.color = state switch
            {
                EnemyAlertState.Suspicious => suspiciousColor,
                EnemyAlertState.Aggro      => aggroColor,
                _                     => idleColor
            };
        }

        private void HideProgress() => gameObject.SetActive(false);
    }
}
