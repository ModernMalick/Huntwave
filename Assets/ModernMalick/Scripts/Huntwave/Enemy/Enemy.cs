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

        public StateMachine StateMachine { get; private set; }
        private EnemyPatrol _patrol;
        private EnemyDeath _death;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            Agent.speed = data.moveSpeed;
            Target = GameObject.FindGameObjectWithTag("Player").transform;
            _healthComponent = GetComponent<HealthComponent>();
            StateMachine = GetComponent<StateMachine>();
            _patrol = GetComponent<EnemyPatrol>();
            _death = GetComponent<EnemyDeath>();
        }

        private void OnEnable() => _healthComponent.OnHealthDepleted += HandleHealthDepleted;

        private void OnDisable() => _healthComponent.OnHealthDepleted -= HandleHealthDepleted;


        private void Start() => StateMachine.ChangeState(_patrol);

        private void HandleHealthDepleted()
        {
            Agent.enabled = false;
            StateMachine.ChangeState(_death);
        }
    }
}
