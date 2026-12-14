using ModernMalick.Patterns.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(Enemy))]
    [RequireComponent(typeof(StateMachine))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemySteering : MonoBehaviour
    {
        private const float MinFacingSqrDistance = 0.01f;

        private EnemyData _data;
        private StateMachine _stateMachine;
        private NavMeshAgent _agent;
        private float _yawVelocity;

        private void Awake()
        {
            _data = GetComponent<Enemy>().Data;
            _stateMachine = GetComponent<StateMachine>();
            _agent = GetComponent<NavMeshAgent>();
            _agent.updateRotation = false;
            _agent.speed = _data.moveSpeed;
        }

        private void Update()
        {
            var state = _stateMachine.CurrentState as EnemyState;
            if (!_agent.enabled || !state || !TryGetFacingDirection(state, out var direction)) {
                _yawVelocity = 0f;
                return;
            }
            var targetYaw = Quaternion.LookRotation(direction).eulerAngles.y;
            var yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetYaw, ref _yawVelocity, _data.turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            _agent.speed = state.MoveSpeed * Mathf.Clamp01(Vector3.Dot(transform.forward, direction.normalized));
        }

        private bool TryGetFacingDirection(EnemyState state, out Vector3 direction)
        {
            var point = state.FacingPoint is { } facingPoint ? facingPoint
                : _agent.hasPath && !_agent.isStopped && !_agent.pathPending ? _agent.steeringTarget
                : transform.position;
            direction = Vector3.ProjectOnPlane(point - transform.position, Vector3.up);
            return direction.sqrMagnitude > MinFacingSqrDistance;
        }
    }
}
