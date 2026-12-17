using System.Collections;
using System.Collections.Generic;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.UI;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// What sets one enemy apart on the side line, on top of its ordinary brain. Every trick is
    /// announced, has an answer, and waits while the body is busy with a blow.
    /// </summary>
    public class SideTactics : MonoBehaviour
    {
        /// <summary>Assassin: slips jabs and crosses to your back. HeavySamurai: slow, will not flinch,
        /// unblockable endings. Commander: gives orders; strike him mid-order. EliteNinja: smoke and knives.
        /// Perched: shoots from above, and comes down once he is the last one left.</summary>
        public enum Role { None, Assassin, HeavySamurai, Commander, EliteNinja, Perched }

        public Role role;
        public EnemyBrain brain;
        public float sMin, sMax;

        // ---- for the checks
        public static int Flanks, Slips, Orders, OrdersBroken, Vanishes, Knives, Descents;
        public static void ResetCounters() => Flanks = Slips = Orders = OrdersBroken = Vanishes = Knives = Descents = 0;

        private float _cd, _slipCd, _stunned;
        private bool _busy, _bound, _led;
        private int _turn;
        private Vector3 _size;
        private static readonly List<SideTactics> Commanders = new();

        public static void Attach(EnemyBrain b, Role role, float sMin, float sMax)
        {
            if (role == Role.None || b == null) return;
            var t = b.GetComponent<SideTactics>();
            if (t == null) t = b.gameObject.AddComponent<SideTactics>();
            t.role = role; t.brain = b; t.sMin = sMin; t.sMax = sMax;
            t._cd = role == Role.Commander ? 0.8f : role == Role.EliteNinja ? 1.2f : 2.5f; t._slipCd = 0f; t._busy = t._bound = t._led = false; t._turn = 0;
            t.enabled = true;
        }

        private void OnDisable()
        {
            Commanders.Remove(this);
            if (brain != null && (_busy || role == Role.Commander)) { brain.Scripted = false; Show(true); }
            _busy = false;
            StopAllCoroutines();
        }

        private void Bind()
        {
            _bound = true;
            if (role == Role.HeavySamurai)
            {
                brain.WindupScale = 1.35f; brain.Unflinching = true; brain.damage *= 1.25f;
                _size = brain.transform.localScale;
                brain.transform.localScale = _size * 1.12f;
            }
            else if (role == Role.Commander) Commanders.Add(this);
        }

        private void Update()
        {
            if (brain == null) { enabled = false; return; }
            if (brain.Dead)
            {
                if (role == Role.Commander && !_led) { _led = true; Leaderless(); }
                if (role == Role.HeavySamurai) brain.transform.localScale = _size;
                enabled = false;
                return;
            }
            if (!_bound) Bind();
            if (GameManager.CinematicActive || SceneRefs.Motor == null || brain.Unaware) return;
            _slipCd -= Time.deltaTime;
            if (_busy) return;
            if (role == Role.Perched)
            {
                var above = transform.position.y - SceneRefs.Motor.transform.position.y > 1.6f;
                if (!above || Men()) _cd = 2.5f;
                else if ((_cd -= Time.deltaTime) <= 0f && Free()) { _cd = 2.5f; StartCoroutine(Do(Descend())); }
                return;
            }
            var combat = SceneRefs.Motor.GetComponent<Player.CombatController>();
            var gap = Mathf.Abs(PlayerX() - X());
            // He commands from behind his men, and draws only when they are gone or Renzo has reached him.
            if (role == Role.Commander)
            {
                var stand = gap > 3.5f && Free() && Men();   // a startled or staggered man has to recover first
                if (brain.Scripted != stand) brain.Scripted = stand;
                if (stand) Turn();
            }

            // Slip a jab: never his heavy or a counter, and never twice running.
            if ((role == Role.Assassin || role == Role.EliteNinja) && _slipCd <= 0f && combat != null && combat.Jabbing
                && gap < 2.6f && Free() && Level())
            {
                _slipCd = 2.4f;
                if (Random.value < 0.6f) { Slips++; StartCoroutine(Do(Cross(0.24f))); return; }
            }
            if ((_cd -= Time.deltaTime) > 0f) return;
            // The ninja's smoke is also his way out of a beating; never out of a broken guard, or in mid-swing.
            if (role == Role.EliteNinja && _turn % 2 == 0 ? gap > 9f || brain.InWindupOrDash || brain.OpenToPunish : !Free()) return;
            switch (role)
            {
                case Role.Assassin when gap < 6f && Level(): Flanks++; _cd = 4.5f; StartCoroutine(Do(Cross(0.3f))); break;
                case Role.Commander: _cd = 6.5f; StartCoroutine(Do(Order())); break;
                case Role.EliteNinja:
                    _cd = 5f;
                    StartCoroutine(Do(_turn++ % 2 == 0 ? Vanish() : Throw()));
                    break;
            }
        }

        private bool Free() => !brain.InWindupOrDash && !brain.OpenToPunish && !brain.Staggered && !brain.GuardBroken;

        private IEnumerator Do(IEnumerator trick)
        {
            _busy = true;
            brain.Scripted = true;
            yield return trick;
            if (brain != null) brain.Scripted = false;
            Show(true);
            _busy = false;
        }

        /// <summary>A low run past him to his back. No blow in it: the threat is where it ends.</summary>
        private IEnumerator Cross(float seconds)
        {
            var rig = brain.GetComponentInChildren<CharacterRig>();
            var from = X();
            var side = Mathf.Sign(PlayerX() - from);
            var to = PlayerX() + side * 2.3f;
            if (!Stands(to)) to = from - side * 2.6f;   // no room behind him: a step back instead
            if (!Stands(to)) yield break;
            Sfx3D.Cloth(transform.position, 0.8f);
            rig?.PlayOneShot(RigPose.Dash, seconds + 0.1f);
            for (var t = 0f; t < seconds; t += Time.deltaTime)
            {
                if (brain.Dead) yield break;
                var p = transform.position;
                p.x = Mathf.Lerp(from, to, t / seconds);
                transform.position = p;
                if (Mathf.Repeat(t, 0.08f) < Time.deltaTime) rig?.SpawnAfterImage();
                yield return null;
            }
            Turn();
            yield return new WaitForSeconds(0.3f);   // a beat to find him again
        }

        /// <summary>Smoke, then out of it on the other side; the ground glows where he will be.</summary>
        private IEnumerator Vanish()
        {
            var side = Mathf.Sign(PlayerX() - X());
            var to = PlayerX() + side * 2.8f;
            if (!Stands(to)) to = PlayerX() - side * 2.8f;
            if (!Stands(to)) yield break;
            Vanishes++;
            FxPools.Puff(transform.position + Vector3.up, new Color(0.25f, 0.25f, 0.3f), 20);
            Sfx3D.ShadeWhisper();
            Show(false);
            var at = new Vector3(to, transform.position.y, transform.position.z);
            for (var t = 0f; t < 0.75f; t += 0.15f)
            {
                FxPools.Puff(at + Vector3.up * 0.2f, new Color(0.35f, 0.3f, 0.45f), 4);
                yield return new WaitForSeconds(0.15f);
            }
            if (brain.Dead) yield break;
            transform.position = at;
            Turn();
            Show(true);
            FxPools.Puff(at + Vector3.up, new Color(0.25f, 0.25f, 0.3f), 16);
            yield return new WaitForSeconds(0.25f);
        }

        /// <summary>Nobody left to shoot over: he drops to the road, a few steps from Renzo.</summary>
        private IEnumerator Descend()
        {
            var from = transform.position;
            var side = Mathf.Sign(PlayerX() - from.x);
            var found = false; var to = from;
            foreach (var dir in new[] { side, -side })
            {
                for (var d = 1f; d < 12f && !found; d += 0.5f)
                {
                    var x = from.x + dir * d;
                    if (x < sMin + 0.6f || x > sMax - 0.6f || Mathf.Abs(x - PlayerX()) < 2.5f) continue;
                    if (!Physics.Raycast(new Vector3(x, from.y + 0.5f, 0f), Vector3.down, out var hit, 8f, Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore)) continue;
                    if (hit.point.y > SceneRefs.Motor.transform.position.y + 0.8f) continue;
                    to = new Vector3(x, hit.point.y, from.z); found = true;
                }
                if (found) break;
            }
            if (!found) yield break;
            Descents++;
            SectionRuntime.Say("HE IS COMING DOWN");
            Turn();
            for (var t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                if (brain.Dead) yield break;
                var k = t / 0.6f;
                var p = Vector3.Lerp(from, to, k);
                p.y = Mathf.Lerp(from.y, to.y, k * k) + Mathf.Sin(k * Mathf.PI) * 0.8f;
                transform.position = p;
                yield return null;
            }
            transform.position = to;
            FxPools.Puff(to, new Color(0.45f, 0.4f, 0.35f), 10);
            yield return new WaitForSeconds(0.4f);
        }

        /// <summary>Two knives, a beat apart, from wherever he stands.</summary>
        private IEnumerator Throw()
        {
            Turn();
            var rig = brain.GetComponentInChildren<CharacterRig>();
            for (var i = 0; i < 2; i++)
            {
                rig?.PlayOneShot(RigPose.Throw, 0.5f);
                Sfx3D.Creak(transform.position + Vector3.up, 0.5f);
                FxPools.Sparks(transform.position + Vector3.up * 1.4f, new Color(1f, 0.95f, 0.6f), 8);
                yield return new WaitForSeconds(0.5f);
                if (brain.Dead) yield break;
                Knives++;
                var from = transform.position + Vector3.up * 1.2f;
                var aim = SceneRefs.Motor.transform.position + Vector3.up - from; aim.z = 0f;
                Projectile.Spawn(from + aim.normalized * 0.7f, aim, brain.damage * 0.7f, ProjectileKind.EmberBolt, brain);
            }
        }

        /// <summary>He lifts his hand and calls it. Hit him before the hand comes down and nothing happens.</summary>
        private IEnumerator Order()
        {
            var men = new List<EnemyBrain>();
            foreach (var e in EnemyBrain.Active)
                if (e != null && e != brain && !e.Dead && !e.Unaware && Mathf.Abs(e.transform.position.x - X()) < 22f) men.Add(e);
            if (men.Count == 0) { _cd = 2f; yield break; }
            Turn();
            var press = _turn++ % 2 == 0;
            var rig = brain.GetComponentInChildren<CharacterRig>();
            rig?.PlayOneShot(RigPose.Taunt, 1.1f);
            FloatingText.Spawn(transform.position + Vector3.up * 2.7f, press ? "\"TOGETHER!\"" : "\"SHIELDS!\"", new Color(1f, 0.85f, 0.45f), 1.15f);
            Sfx3D.EnemyVoice(transform.position + Vector3.up * 1.4f, Sfx3D.Voice.Alert);
            var hp = brain.Hp;
            for (var t = 0f; t < 1f; t += Time.deltaTime)
            {
                if (brain.Dead) yield break;
                if (brain.Hp < hp - 0.5f)
                {
                    OrdersBroken++;
                    FloatingText.Spawn(transform.position + Vector3.up * 2.7f, "ORDER BROKEN", new Color(0.7f, 0.9f, 1f), 1.1f);
                    foreach (var m in men) if (m != null && !m.Dead) m.Hesitate(1.2f);
                    _cd = 8f;
                    yield break;
                }
                yield return null;
            }
            Orders++;
            if (press)
            {
                // One after the other, never all at once: a rhythm to answer.
                foreach (var m in men)
                {
                    if (m == null || m.Dead) continue;
                    m.PressOn();
                    yield return new WaitForSeconds(0.8f);
                }
                yield break;
            }
            foreach (var m in men) if (!m.Dead && !m.IsRanged) m.ShieldUp = true;
            StartCoroutine(Lower(men, 3f));
        }

        private static IEnumerator Lower(List<EnemyBrain> men, float after)
        {
            yield return new WaitForSeconds(after);
            foreach (var m in men) if (m != null && !m.PatternBoss) m.ShieldUp = false;
        }

        /// <summary>His men lose heart for a moment when he falls.</summary>
        private void Leaderless()
        {
            var any = false;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e == brain || e.Dead || e.IsBossTarget) continue;
                e.ShieldUp = false; e.Hesitate(2.5f); any = true;
            }
            if (any) SectionRuntime.Say("THEIR COMMANDER IS DOWN — PRESS THEM");
        }

        private bool Men()
        {
            foreach (var e in EnemyBrain.Active)
                if (e != null && e != brain && !e.Dead && !e.Unaware && Mathf.Abs(e.transform.position.x - X()) < 22f) return true;
            return false;
        }

        private float X() => transform.position.x;
        private static float PlayerX() => SceneRefs.Motor.transform.position.x;
        private bool Level() => Mathf.Abs(SceneRefs.Motor.transform.position.y - transform.position.y) < 1.2f;

        private void Turn()
        {
            var dx = PlayerX() - X();
            if (Mathf.Abs(dx) > 0.05f) transform.rotation = Quaternion.LookRotation(Vector3.right * Mathf.Sign(dx));
        }

        /// <summary>Solid ground at this height and inside his stretch: nobody slips into a wall or a pit.</summary>
        private bool Stands(float x)
        {
            if (x < sMin + 0.6f || x > sMax - 0.6f) return false;
            var y = transform.position.y;
            if (!Physics.Raycast(new Vector3(x, y + 1.2f, 0f), Vector3.down, out var hit, 2.4f, Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore)) return false;
            if (Mathf.Abs(hit.point.y - y) > 0.4f) return false;
            var from = new Vector3(X(), y + 0.8f, 0f);
            return !Physics.Raycast(from, Vector3.right * Mathf.Sign(x - X()), Mathf.Abs(x - X()), Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
        }

        private void Show(bool on) { foreach (var r in GetComponentsInChildren<Renderer>()) if (r.name != "TellMark") r.enabled = on; }
    }
}
