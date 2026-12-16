using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(EnemyPatrol))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(EnemyDeath))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData data;

        public EnemyData Data => data;
        public Transform Target { get; private set; }
        public NavMeshAgent Agent { get; private set; }
        private HealthComponent _healthComponent;

        private StateMachine _stateMachine;
        private EnemyPatrol _patrol;
        private EnemyDeath _death;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            Agent.speed = data.moveSpeed;
            Target = GameObject.FindGameObjectWithTag("Player").transform;
            _healthComponent = GetComponent<HealthComponent>();
            _stateMachine = GetComponent<StateMachine>();
            _patrol = GetComponent<EnemyPatrol>();
            _death = GetComponent<EnemyDeath>();
        }

        private void OnEnable() => _healthComponent.OnHealthDepleted += HandleHealthDepleted;

        private void OnDisable() => _healthComponent.OnHealthDepleted -= HandleHealthDepleted;


        private void Start() => _stateMachine.ChangeState(_patrol);

        private void HandleHealthDepleted()
        {
            Agent.enabled = false;
            _stateMachine.ChangeState(_death);
        }
    }
}
