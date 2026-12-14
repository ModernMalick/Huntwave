namespace ModernMalick.Huntwave
{
    public class EnemyChase : EnemyState
    {
        protected override bool IsMoving => true;

        public override void PhysicsTick() => agent.SetDestination(detection.LastKnownPosition);
    }
}
