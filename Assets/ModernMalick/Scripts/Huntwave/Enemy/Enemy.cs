using System;
using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(EnemyPatrol))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData data;

        public EnemyData Data => data;
        public Transform Target { get; private set; }
        public NavMeshAgent Agent { get; private set; }

        private StateMachine _stateMachine;
        private EnemyPatrol _patrol;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            Agent.speed = data.moveSpeed;
            Target = GameObject.FindGameObjectWithTag("Player").transform;
            _stateMachine = GetComponent<StateMachine>();
            _patrol = GetComponent<EnemyPatrol>();
        }

        private void Start() => _stateMachine.ChangeState(_patrol);
    }
}
