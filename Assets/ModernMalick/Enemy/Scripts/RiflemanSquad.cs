using System.Collections.Generic;
using UnityEngine;

namespace ModernMalick.Huntwave.Rifleman
{
    /// <summary>
    /// Shared state between riflemen: callouts, gunfire, downed allies, the single flanker and claimed cover.
    /// </summary>
    public static class RiflemanSquad
    {
        private static readonly List<Rifleman> Members = new();
        private static Rifleman _flanker;
        private static Rifleman _pusher;

        public static IReadOnlyList<Rifleman> All => Members;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Members.Clear();
            Attackers.Clear();
            _lastVolleyStart = float.NegativeInfinity;
            _flanker = null;
            _pusher = null;
        }

        public static void Register(Rifleman rifleman)
        {
            if (!Members.Contains(rifleman)) Members.Add(rifleman);
        }

        public static void Unregister(Rifleman rifleman)
        {
            Members.Remove(rifleman);
            if (_flanker == rifleman) _flanker = null;
            if (_pusher == rifleman) _pusher = null;
        }

        /// <summary>Squadmates within twice the callout radius and anyone within the callout radius join the fight.</summary>
        public static void Callout(Rifleman caller, Vector3 lastKnown)
        {
            var radius = caller.Data.calloutRadius;
            foreach (var other in Members) {
                if (other == caller || !other.IsAlive) continue;
                var distance = Vector3.Distance(other.transform.position, caller.transform.position);
                var sameSquad = other.Squad == caller.Squad && caller.Squad != 0;
                if (distance <= radius || (sameSquad && distance <= radius * 2f)) other.ReceiveCallout(lastKnown);
            }
        }

        public static void GunfireHeard(Rifleman shooter, Vector3 lastKnown)
        {
            foreach (var other in Members) {
                if (other == shooter || !other.IsAlive || other.IsInCombat) continue;
                if (Vector3.Distance(other.transform.position, shooter.transform.position) <= other.Data.allyGunfireHearingRadius)
                    other.ReceiveCallout(lastKnown);
            }
        }

        public static void AllyDown(Rifleman dead)
        {
            foreach (var other in Members) {
                if (other == dead || !other.IsAlive) continue;
                var eye = other.transform.position + Vector3.up * 1.6f;
                var deadPoint = dead.transform.position + Vector3.up * 1f;
                if (Vector3.Distance(eye, deadPoint) > other.Data.allyDownRadius) continue;
                if (Physics.Linecast(eye, deadPoint, 1, QueryTriggerInteraction.Ignore)) continue;
                other.ReceiveAllyDown(dead.transform.position);
            }
        }

        public static bool TryTakeFlank(Rifleman rifleman)
        {
            if (_flanker && _flanker != rifleman && _flanker.IsAlive && _flanker.IsFlanking) return false;
            _flanker = rifleman;
            return true;
        }

        public static bool TryTakePush(Rifleman rifleman)
        {
            if (_pusher && _pusher != rifleman && _pusher.IsAlive && _pusher.IsPushing) return false;
            _pusher = rifleman;
            return true;
        }

        private static readonly Dictionary<Rifleman, float> Attackers = new();
        private static readonly List<Rifleman> Expired = new();
        private static float _lastVolleyStart = float.NegativeInfinity;

        /// <summary>
        /// Attack tokens: at most maxAttackers riflemen telegraph or fire at once, a token is held for a recovery beat after
        /// the volley, and volley starts are spaced out, so the player always has a readable number of threats to dodge.
        /// </summary>
        public static bool TryTakeAttackToken(Rifleman rifleman)
        {
            Expired.Clear();
            foreach (var (attacker, taken) in Attackers) {
                if (!attacker || !attacker.IsAlive) { Expired.Add(attacker); continue; }
                var d = attacker.Data;
                var hold = d.windupTime + d.shotsPerVolley * d.shotInterval + d.tokenRecovery;
                if (!attacker.Weapon.IsAttacking && Time.time - taken > hold) Expired.Add(attacker);
            }
            foreach (var attacker in Expired) Attackers.Remove(attacker);
            var data = rifleman.Data;
            if (Attackers.Count >= data.maxAttackers || Time.time - _lastVolleyStart < data.volleyStagger) return false;
            Attackers[rifleman] = Time.time;
            _lastVolleyStart = Time.time;
            return true;
        }

        public static int EngagedCount()
        {
            var count = 0;
            foreach (var member in Members) if (member.IsAlive && member.IsInCombat) count++;
            return count;
        }
    }
}
