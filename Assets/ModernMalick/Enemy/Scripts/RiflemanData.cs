using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    [CreateAssetMenu(fileName = "Rifleman - ", menuName = "MM/Rifleman")]
    public class RiflemanData : ScriptableObject
    {
        [Header("Health")]
        public int maxHealth = 150;
        public float headshotMultiplier = 2f;
        [Tooltip("A single hit of at least this much damage staggers. Player melee always staggers.")]
        public int staggerDamage = 75;
        public float staggerDuration = 1.6f;
        public float flinchCooldown = 0.35f;
        [Range(0f, 1f)] public float retreatHealthFraction = 0.3f;

        [Header("Movement (match the clips: walk ~1.4, run ~3.5)")]
        public float patrolSpeed = 1.4f;
        public float combatSpeed = 2.4f;
        public float runSpeed = 3.6f;
        public float patrolTurnSpeed = 240f;
        public float combatTurnSpeed = 480f;

        [Header("Patrol")]
        public Vector2 patrolWait = new(2f, 4f);
        public Vector2 guardLookTime = new(3f, 5f);

        [Header("Vision")]
        public float visionDistance = 30f;
        public float visionAngle = 130f;
        public float peripheralDistance = 8f;
        public float peripheralAngle = 200f;
        public LayerMask visionMask = 9;

        [Header("Awareness")]
        [Tooltip("Seconds to fully spot a standing, still target at 5m or closer.")]
        public float detectTimeNear = 0.5f;
        [Tooltip("Seconds to fully spot a standing, still target at max vision distance.")]
        public float detectTimeFar = 3f;
        public float crouchDetectMultiplier = 0.55f;
        public float movingDetectMultiplier = 1.4f;
        public float peripheralDetectMultiplier = 0.5f;
        public float waryDetectMultiplier = 1.75f;
        [Range(0f, 1f)] public float suspicionThreshold = 0.35f;
        public float awarenessDecayDelay = 1.5f;
        public float awarenessDecayRate = 0.2f;

        [Header("Hearing")]
        [Tooltip("Fraction of the player's footstep noise radius this enemy hears (sprint 20m -> 6m, walk 10m -> 3m, crouch 2.5m -> 0.75m).")]
        public float footstepHearingScale = 0.3f;
        public float gunshotHearingRadius = 25f;
        public float reloadHearingRadius = 15f;
        public float allyGunfireHearingRadius = 15f;

        [Header("Squad")]
        public float calloutRadius = 20f;
        public Vector2 calloutDelay = new(0.4f, 0.8f);
        public float allyDownRadius = 12f;

        [Header("Positioning")]
        public float reactionTime = 0.35f;
        [Tooltip("Firing range band kept from the target.")]
        public float minRange = 7f;
        public float preferredRange = 12f;
        public float maxRange = 20f;
        [Tooltip("How far around itself a new firing spot is searched for.")]
        public float spotSearchRadius = 16f;
        [Tooltip("Minimum spacing between riflemen's firing spots.")]
        public float spotSpacing = 4f;
        [Tooltip("Side-step length taken between volleys.")]
        public Vector2 strafeStep = new(1.5f, 3f);
        public float lostSightTime = 2.5f;
        public float flankDelay = 4f;
        [Range(0f, 1f)] public float pushTargetHealthFraction = 0.4f;
        public float searchDuration = 8f;
        public float searchRadius = 8f;

        [Header("Attack: telegraphed volley of dodgeable orbs")]
        [Tooltip("Charge time before the first orb: the muzzle glows and the laser tracks the target.")]
        public float windupTime = 0.75f;
        [Tooltip("The last part of the wind-up where the laser stops tracking and locks: the moment to dodge.")]
        public float lockTime = 0.2f;
        public int shotsPerVolley = 3;
        public float shotInterval = 0.16f;
        public Vector2 volleyCooldown = new(1.8f, 2.4f);
        [Tooltip("Most riflemen telegraphing or firing at the same time.")]
        public int maxAttackers = 2;
        [Tooltip("Minimum seconds between two riflemen starting a volley.")]
        public float volleyStagger = 0.5f;
        [Tooltip("Seconds an attack token stays taken after a volley, so the next attacker doesn't fire straight away.")]
        public float tokenRecovery = 1f;
        public int projectileDamage = 6;
        public float projectileSpeed = 22f;
        public float projectileRadius = 0.12f;
        public float projectileLifetime = 3f;
        [Tooltip("Height of the muzzle above the feet used when planning firing spots.")]
        public float fireHeight = 1.5f;
        public LayerMask hitMask = 9;
    }
}
