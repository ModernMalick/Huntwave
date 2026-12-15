using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Picks firing spots: navmesh points within the range band that have a clear line of fire (an orb-sized sphere
    /// cast from muzzle height to the target) — never "visible but blocked", like seeing through a window over a high sill.
    /// Spots next to solid geometry score a little higher (partial cover), crowded spots are rejected.
    /// </summary>
    public static class RiflemanPositioning
    {
        private const int Samples = 36;
        private const int LevelMask = 1;

        public enum Intent { Engage, Close, Retreat }

        /// <summary>Whether an orb fired from this ground point at fire height reaches the target point unobstructed.</summary>
        public static bool HasFireLine(Vector3 groundPoint, Vector3 target, RiflemanData data)
        {
            var origin = groundPoint + Vector3.up * data.fireHeight;
            var dir = target - origin;
            var distance = dir.magnitude;
            if (distance < 0.01f) return true;
            return !Physics.SphereCast(origin, data.projectileRadius, dir / distance, out _, distance - 0.3f, LevelMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Whether an orb fired from an actual muzzle position reaches the target point unobstructed.</summary>
        public static bool HasFireLineFromMuzzle(Vector3 muzzle, Vector3 target, RiflemanData data)
        {
            var dir = target - muzzle;
            var distance = dir.magnitude;
            if (distance < 0.01f) return true;
            return !Physics.SphereCast(muzzle, data.projectileRadius * 0.8f, dir / distance, out _, distance - 0.3f, LevelMask, QueryTriggerInteraction.Ignore);
        }

        public static bool TryFindSpot(Rifleman owner, Vector3 targetGround, Vector3 targetAim, Intent intent, out Vector3 spot)
        {
            spot = default;
            var data = owner.Data;
            var self = owner.transform.position;
            var (minRange, preferred, maxRange) = intent switch {
                Intent.Close => (data.minRange * 0.6f, data.minRange, data.preferredRange),
                Intent.Retreat => (data.preferredRange, data.maxRange, data.maxRange + 6f),
                _ => (data.minRange, data.preferredRange, data.maxRange)
            };
            var found = false;
            var best = float.NegativeInfinity;

            for (var i = 0; i < Samples; i++) {
                // Half the samples around the target at the preferred range, half around ourselves.
                Vector3 candidate;
                if (i % 2 == 0) {
                    var angle = Random.Range(0f, Mathf.PI * 2f);
                    var radius = Random.Range(minRange, maxRange);
                    candidate = targetGround + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                } else {
                    var offset = Random.insideUnitCircle * data.spotSearchRadius;
                    candidate = self + new Vector3(offset.x, 0f, offset.y);
                }
                if (!NavMesh.SamplePosition(candidate, out var hit, 1.5f, NavMesh.AllAreas)) continue;
                var point = hit.position;
                if (Vector3.Distance(point, self) > data.spotSearchRadius * 1.5f) continue;

                var flat = point - targetGround;
                flat.y = 0f;
                var range = flat.magnitude;
                if (range < minRange || range > maxRange) continue;
                if (IsCrowded(point, owner, data.spotSpacing)) continue;
                if (!HasFireLine(point, targetAim, data)) continue;

                var path = new NavMeshPath();
                if (!NavMesh.CalculatePath(self, point, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) continue;
                var travel = PathLength(path);

                var score = -travel * 0.6f - Mathf.Abs(range - preferred) * 0.5f;
                if (HasNearbyCover(point, targetAim)) score += 2f;
                if (intent == Intent.Retreat) score += range * 0.5f;
                if (score <= best) continue;
                best = score;
                spot = point;
                found = true;
            }
            return found;
        }

        /// <summary>A short side-step perpendicular to the target that keeps the line of fire.</summary>
        public static bool TryFindStrafe(Rifleman owner, Vector3 targetGround, Vector3 targetAim, out Vector3 spot)
        {
            var data = owner.Data;
            var self = owner.transform.position;
            var toTarget = targetGround - self;
            toTarget.y = 0f;
            var side = Vector3.Cross(Vector3.up, toTarget.normalized);
            var sign = Random.value < 0.5f ? -1f : 1f;
            for (var attempt = 0; attempt < 4; attempt++, sign = -sign) {
                var length = Random.Range(data.strafeStep.x, data.strafeStep.y);
                var drift = toTarget.magnitude > data.maxRange ? toTarget.normalized * 1f : toTarget.magnitude < data.minRange ? -toTarget.normalized * 1f : Vector3.zero;
                var candidate = self + side * (sign * length) + drift;
                if (NavMesh.Raycast(self, candidate, out var hit, NavMesh.AllAreas)) candidate = hit.position;
                if ((candidate - self).sqrMagnitude < 0.8f) continue;
                if (IsCrowded(candidate, owner, data.spotSpacing * 0.7f)) continue;
                if (!HasFireLine(candidate, targetAim, data)) continue;
                spot = candidate;
                return true;
            }
            spot = self;
            return false;
        }

        private static bool HasNearbyCover(Vector3 point, Vector3 targetAim)
        {
            var origin = point + Vector3.up * 0.6f;
            var toTarget = targetAim - origin;
            toTarget.y = 0f;
            var dir = toTarget.normalized;
            var side = Vector3.Cross(Vector3.up, dir);
            return Physics.Raycast(origin, side, 1.5f, LevelMask, QueryTriggerInteraction.Ignore)
                   || Physics.Raycast(origin, -side, 1.5f, LevelMask, QueryTriggerInteraction.Ignore)
                   || Physics.Raycast(origin, dir, 1.2f, LevelMask, QueryTriggerInteraction.Ignore);
        }

        private static bool IsCrowded(Vector3 point, Rifleman asking, float spacing)
        {
            foreach (var member in RiflemanSquad.All) {
                if (member == asking || !member.IsAlive) continue;
                var other = member.ClaimedSpot ?? member.transform.position;
                if ((other - point).sqrMagnitude < spacing * spacing) return true;
            }
            return false;
        }

        private static float PathLength(NavMeshPath path)
        {
            var length = 0f;
            for (var i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            return length;
        }
    }
}
