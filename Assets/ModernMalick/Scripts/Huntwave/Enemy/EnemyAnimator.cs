using ModernMalick.Patterns.StateMachine;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Enemy))]
    public class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private float dampTime;

        private Animator _animator;
        private Enemy _enemy;

        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");
        private static readonly int Death = Animator.StringToHash("Death");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _enemy = GetComponent<Enemy>();
        }

        private void Start() => _enemy.StateMachine.OnStateChanged += HandleStateChange;

        private void OnDisable() => _enemy.StateMachine.OnStateChanged -= HandleStateChange;

        private void Update()
        {
            var localVelocity = transform.InverseTransformDirection(_enemy.Agent.velocity.normalized);
            _animator.SetFloat(MoveX, localVelocity.x, dampTime, Time.deltaTime);
            _animator.SetFloat(MoveY, localVelocity.z,  dampTime, Time.deltaTime);
        }

        private void HandleStateChange(State newState)
        {
            if (newState is EnemyDeath) _animator.CrossFade(Death, 0);
        }
    }
}
