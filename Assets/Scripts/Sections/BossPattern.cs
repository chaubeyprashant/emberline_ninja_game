using System.Collections;
using System.Collections.Generic;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.UI;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// What makes one side-level boss fight different from another. Attached to a
    /// boss on its entrance; between its own moves the boss fights with its normal
    /// AI, and during a move the AI is paused (Scripted) while this drives it.
    ///
    /// Every move follows the same readable shape: a tell (pose, word, red ground
    /// mark) long enough to answer, the hit, then an opening where the boss takes
    /// extra damage. What differs is the move, the answer and the phase changes:
    ///   Duelist          — iai draw across the line: dodge or jump it, punish the recovery.
    ///   Giant            — ground slam, then shockwaves along the ground: jump them.
    ///   Shadow           — vanishes into decoys, and strikes from behind: find the real one.
    ///   ArcherCommander  — arrow rain on marked ground: stand under cover; hit him while he reloads.
    ///   Hunter           — charges the length of the arena: jump it; he stuns himself on the wall.
    ///   ShieldCommander  — shield up turns front hits: bait the bash, or go behind; it breaks late.
    /// </summary>
    public class BossPattern : MonoBehaviour
    {
        public enum Style { None, Duelist, Giant, Shadow, ArcherCommander, Hunter, ShieldCommander, Warlord }
        /// <summary>What a player should do about the move that is coming.</summary>
        public enum Answer { None, Jump, Dodge, Cover, Strike }

        public Style style;
        public EnemyBrain brain;
        public float sMin, sMax = 9999f;

        public static BossPattern Current { get; private set; }
        /// <summary>Counters for the boss checks.</summary>
        public static int Moves, Hits, Avoided, PhaseChanges, Decoys, Opens;
        public static float MinLead = 99f;

        public Answer Threat { get; private set; }
        public float ThreatAt { get; private set; }
        public bool IsOpen => _openT > 0f;
        public int Phase => _phase;
        /// <summary>Cover spots (x ranges) the arrow rain never lands on.</summary>
        public readonly List<Vector2> Cover = new();

        /// <summary>Damage he takes outside an opening: mashing through his moves is the slow way.</summary>
        private const float Guarded = 0.55f;

        private int _phase = 1;
        private int _shown;   // the last phase whose move he has made
        private float _cd = 2.2f, _openT;
        private bool _busy, _over, _floored;
        private readonly List<GameObject> _marks = new();
        private readonly List<EnemyBrain> _decoys = new();
        private GameObject _ember;

        public static void ResetCounters()
        {
            Moves = Hits = Avoided = PhaseChanges = Decoys = Opens = 0;
            MinLead = 99f;
        }

        public static BossPattern Attach(EnemyBrain boss, Style style, float sMin, float sMax)
        {
            var p = boss.gameObject.GetComponent<BossPattern>() ?? boss.gameObject.AddComponent<BossPattern>();
            boss.PatternBoss = true;
            p._floored = false;
            p.style = style; p.brain = boss; p.sMin = sMin; p.sMax = sMax;
            p._phase = 1; p._shown = 0; p._cd = 1.6f; p._busy = p._over = false; p.enabled = true;
            Current = p;
            p.Opening();
            return p;
        }

        // ------------------------------------------------------------ loop

        private void Update()
        {
            if (brain == null) return;
            if (!_floored)
            {
                // Long enough for all three phases to be seen, whatever body it wears.
                // Applied here, not on attach: a fresh body's Start re-reads its def.
                _floored = true;
                if (brain.maxHp < 600f) { brain.maxHp = 600f; brain.SyncHpToMax(); }
                brain.HitScale = Guarded;
            }
            // Each phase is seen before it can be cut short: no skipping a boss by mashing.
            // One burst may end the phase he has shown, never the next one with it.
            var held = _shown >= _phase ? _phase + 1 : _phase;
            brain.HpFloor = brain.maxHp * (held == 1 ? 0.61f : held == 2 ? 0.31f : held == 3 ? 0.1f : 0f);   // just short of the line: on it, the next phase would begin
            if (brain.Dead) { 
                // Whatever he was in the middle of ends with him.
                if (!_over) { StopAllCoroutines(); StartCoroutine(Defeat()); }
                _over = true; return;
            }
            if (_openT > 0f && (_openT -= Time.deltaTime) <= 0f) brain.HitScale = Guarded;
            if (GameManager.CinematicActive || SceneRefs.Motor == null) return;

            var frac = brain.Hp / Mathf.Max(1f, brain.maxHp);
            var phase = frac > 0.6f ? 1 : frac > 0.3f ? 2 : 3;
            // A new phase shows itself at once, not a few seconds later.
            if (phase > _phase) { _phase = phase; PhaseChanges++; PhaseShift(); _cd = Mathf.Min(_cd, 0.5f); }

            if (_busy || brain.InWindupOrDash) return;
            if ((_cd -= Time.deltaTime) > 0f) return;
            StartCoroutine(Run(Next()));
        }

        private IEnumerator Run(IEnumerator move)
        {
            _busy = true;
            _shown = _phase;
            brain.Scripted = true;
            Moves++;
            yield return move;
            Threat = Answer.None;
            ClearMarks();
            if (brain != null && !brain.Dead) brain.Scripted = false;
            // Faster each phase, never back to back.
            _cd = (style == Style.Shadow ? 3.2f : 2.6f) - _phase * 0.4f + Random.Range(0f, 0.8f);
            _busy = false;
        }

        private IEnumerator Next() => style switch
        {
            Style.Duelist => IaiDraw(),
            Style.Giant => Slam(),
            Style.Shadow => _phase >= 2 && Random.value < 0.5f ? Behind() : Vanish(),
            Style.ArcherCommander => Volley(),
            Style.Hunter => Charge(),
            Style.ShieldCommander => Bash(),
            // The last fight: swordsman, then warlord, then both, with the roof coming in.
            Style.Warlord => _phase == 1 ? IaiDraw() : _phase == 2 ? Slam() : Moves % 2 == 0 ? IaiDraw() : Slam(),
            _ => Wait(1f),
        };

        // ------------------------------------------------------- entrances

        private void Opening()
        {
            switch (style)
            {
                case Style.Duelist: Say("HE BOWS. ONE BLADE EACH."); break;
                case Style.Giant: Say("THE GROUND SHAKES WHEN HE WALKS"); SceneRefs.Rig?.Shake(6f, 0.5f); break;
                case Style.Shadow:
                    Say("WHICH ONE IS REAL?");
                    _ember = Bead(brain.transform, new Vector3(0f, 2.35f, 0f));
                    break;
                case Style.ArcherCommander: Say("ARROWS FROM ABOVE — FIND COVER"); Shelters(); break;
                case Style.Hunter: Say("IT HUNTS IN STRAIGHT LINES"); break;
                case Style.Warlord: Say("THE MAN WHO TAUGHT THE SERPENT"); break;
                case Style.ShieldCommander: Say("HIS SHIELD IS UP — GO ROUND, OR WAIT FOR THE BASH"); brain.ShieldUp = true; break;
            }
            Sfx3D.BossRoar();
        }

        private void PhaseShift()
        {
            Sfx3D.BossRoar();
            SceneRefs.Rig?.Shake(7f, 0.4f);
            switch (style)
            {
                case Style.Duelist: Say(_phase == 2 ? "HE DRAWS FASTER" : "NO MORE BOWING"); break;
                case Style.Giant: Say(_phase == 2 ? "THE SLAMS SEND WAVES" : "HE WILL NOT STOP"); break;
                case Style.Shadow: Say(_phase == 2 ? "MORE SHADOWS — AND ONE AT YOUR BACK" : "THE SHADOWS THIN"); break;
                case Style.ArcherCommander: Say(_phase == 2 ? "THE VOLLEYS THICKEN" : "HE DRAWS A SWORD"); break;
                case Style.Warlord: Say(_phase == 2 ? "HE PUTS THE SWORD ASIDE — THE GROUND IS HIS" : "THE CHAMBER IS COMING DOWN"); break;
                case Style.Hunter: Say(_phase == 2 ? "IT CHARGES BACK" : "IT IS BLEEDING AND ANGRY"); break;
                case Style.ShieldCommander:
                    if (_phase == 3) { brain.ShieldUp = false; Say("THE SHIELD SPLITS — HE IS OPEN"); FxPools.Puff(brain.transform.position + Vector3.up, new Color(0.6f, 0.5f, 0.4f), 18); }
                    else Say("HE RALLIES BEHIND THE SHIELD");
                    break;
            }
            brain.damage *= 1.1f;
        }

        private IEnumerator Defeat()
        {
            Threat = Answer.None;
            ClearMarks();
            foreach (var d in _decoys) if (d != null && !d.Dead) d.TakeHit(99999f, d.transform.position, true);
            if (_ember != null) Destroy(_ember);
            Show(true);
            brain.ShieldUp = false; brain.HitScale = 1f;
            FxPools.DeathBurst(brain.transform.position + Vector3.up, true);
            Sfx3D.BossRoar();
            SceneRefs.Rig?.Shake(9f, 0.6f);
            SideScrollCamera.Focus(brain.transform.position, 1.6f, 5.5f);
            Say(style switch
            {
                Style.Duelist => "HE LOWERS HIS BLADE",
                Style.Giant => "THE GIANT FALLS",
                Style.Shadow => "THE SHADOWS COME APART",
                Style.ArcherCommander => "THE LAST ARROW FALLS",
                Style.Hunter => "THE HUNT IS OVER",
                Style.Warlord => "HE IS ON HIS KNEES",
                Style.ShieldCommander => "HIS SHIELD LIES IN PIECES",
                _ => "IT IS OVER",
            });
            // A short slow beat on the killing blow, in real time.
            var was = Time.timeScale;
            Time.timeScale = 0.35f;
            yield return new WaitForSecondsRealtime(0.9f);
            if (Mathf.Approximately(Time.timeScale, 0.35f)) Time.timeScale = was <= 0f ? 1f : was;
            if (Current == this) Current = null;
        }

        // ------------------------------------------------------------ moves

        /// <summary>Duelist: steps off, sheathes, and draws across the line to Renzo's far side.</summary>
        private IEnumerator IaiDraw()
        {
            var draws = _phase >= 2 ? 2 : 1;
            for (var i = 0; i < draws && !brain.Dead; i++)
            {
                var px = PlayerX();
                var dir = Mathf.Sign(px - X());
                yield return Slide(Clamp(px - dir * 4.5f), 7f);
                Face(dir);
                var lead = _phase == 3 ? 0.65f : 0.85f;
                var end = Clamp(PlayerX() + dir * 1.8f);
                var mark = Mark(Mathf.Min(X(), end), Mathf.Max(X(), end));
                Pose(RigPose.Delayed, lead);
                Telegraph(Answer.Dodge, lead, "◆ DRAW");
                yield return new WaitForSeconds(lead);
                Destroy(mark);
                Pose(RigPose.Dash, 0.25f);
                var from = X();
                var crossed = false;
                yield return Slide(end, 26f, () =>
                {
                    if (crossed) return;
                    var p = PlayerX();
                    if ((p - from) * dir >= 0f && (p - X()) * dir <= 0f && Level()) { crossed = true; Land(brain.damage * 1.6f, false, true); }
                });
                if (!crossed) Avoided++;
                Threat = Answer.None;
            }
            Open(1.8f);
            Pose(RigPose.Taunt, 1.6f);
            yield return new WaitForSeconds(1.8f);
        }

        /// <summary>Giant: a raised slam around him; from phase 2, shockwaves run out along the ground.</summary>
        private IEnumerator Slam()
        {
            yield return Approach(2.5f, 4f);
            var lead = _phase == 3 ? 0.75f : 0.95f;
            var ring = Mark(X() - 3.4f, X() + 3.4f);
            Pose(RigPose.Windup, lead);
            Telegraph(Answer.Jump, lead, "▼ SLAM — JUMP");
            yield return new WaitForSeconds(lead);
            Destroy(ring);
            Pose(RigPose.Cleave, 0.4f);
            Sfx3D.HitCrush();
            SceneRefs.Rig?.Shake(9f, 0.35f);
            FxPools.Puff(brain.transform.position, new Color(0.5f, 0.45f, 0.4f), 22);
            Land(brain.damage * 1.5f, true, Mathf.Abs(PlayerX() - X()) < 3.4f && Grounded());
            if (_phase >= 2)
            {
                // Two waves rolling out from the slam; a jump clears each one.
                var origin = X();
                var hitL = false; var hitR = false; var marks = new[] { Mark(origin - 0.5f, origin), Mark(origin, origin + 0.5f) };
                Telegraph(Answer.Jump, 0.5f, "");
                for (var t = 0f; t < 1.1f; t += Time.deltaTime)
                {
                    var r = 3.4f + t * 9f;
                    marks[0].transform.position = new Vector3(origin - r, Y() + 0.04f, 0f);
                    marks[1].transform.position = new Vector3(origin + r, Y() + 0.04f, 0f);
                    var p = PlayerX();
                    if (!hitL && Mathf.Abs(p - (origin - r)) < 0.6f && Grounded()) { hitL = true; Land(brain.damage * 0.8f, true, true); }
                    if (!hitR && Mathf.Abs(p - (origin + r)) < 0.6f && Grounded()) { hitR = true; Land(brain.damage * 0.8f, true, true); }
                    yield return null;
                }
                foreach (var m in marks) Destroy(m);
            }
            Open(1.4f);
            Pose(RigPose.Hurt, 1.2f);
            yield return new WaitForSeconds(1.4f);
        }

        /// <summary>Shadow: smoke, and two or three of him; only the real one has the ember.</summary>
        private IEnumerator Vanish()
        {
            Telegraph(Answer.Strike, 0.6f, "IT COMES APART");
            Pose(RigPose.Taunt, 0.5f);
            yield return new WaitForSeconds(0.6f);
            FxPools.Puff(brain.transform.position + Vector3.up, new Color(0.15f, 0.15f, 0.2f), 24);
            Sfx3D.ShadeWhisper();
            var px = PlayerX();
            var count = _phase >= 2 ? 3 : 2;
            var spots = new List<float> { Clamp(px - 4f), Clamp(px + 4f), Clamp(px + 6.5f), Clamp(px - 6.5f) };
            var real = Random.Range(0, count + 1);
            for (var i = 0; i <= count; i++)
            {
                if (i == real) { Teleport(spots[i]); continue; }
                if (!Floor(spots[i])) continue;
                var d = SectionRuntime.Spawn(brain.kind, "", new Vector3(spots[i], Y() + 0.05f, 0f), false, true,
                    SideScroll.Rail, sMin, sMax);
                if (d == null) continue;
                d.maxHp = 1f; d.SyncHpToMax(); d.damage = brain.damage * 0.4f;
                _decoys.Add(d);
                Decoys++;
            }
            Threat = Answer.None;
            Open(2.4f);
            yield return new WaitForSeconds(2.4f);
            // Decoys that are left fade after a while: the fight is with him.
            for (var t = 0f; t < 4f && _decoys.Exists(d => d != null && !d.Dead); t += Time.deltaTime) yield return null;
            foreach (var d in _decoys) if (d != null && !d.Dead) { FxPools.Puff(d.transform.position + Vector3.up, new Color(0.15f, 0.15f, 0.2f), 10); d.TakeHit(99999f, d.transform.position, true); }
            _decoys.Clear();
        }

        /// <summary>Shadow, phase 2+: a mark at Renzo's back, then he is there.</summary>
        private IEnumerator Behind()
        {
            FxPools.Puff(brain.transform.position + Vector3.up, new Color(0.15f, 0.15f, 0.2f), 18);
            Show(false);    // gone, until he steps out at Renzo's back
            var motor = SceneRefs.Motor;
            var back = Clamp(PlayerX() - Mathf.Sign(motor.transform.forward.x == 0f ? 1f : motor.transform.forward.x) * 1.6f);
            var mark = Mark(back - 0.8f, back + 0.8f);
            var lead = _phase == 3 ? 0.6f : 0.75f;
            Telegraph(Answer.Dodge, lead, "BEHIND YOU");
            Sfx3D.ShadeWhisper();
            yield return new WaitForSeconds(lead);
            Destroy(mark);
            Teleport(back);
            Show(true);
            Face(Mathf.Sign(PlayerX() - X()));
            Pose(RigPose.Strike2, 0.3f);
            Land(brain.damage * 1.3f, false, Mathf.Abs(PlayerX() - X()) < 2.2f && Level());
            Open(1.2f);
            yield return new WaitForSeconds(1.2f);
        }

        /// <summary>Archer commander: back to his end, arrows onto marked ground; then he reloads.</summary>
        private IEnumerator Volley()
        {
            if (_phase == 3) { yield return Approach(2f, 4f); Open(0.6f); yield break; }   // cornered: sword work, normal AI does the rest
            var far = Mathf.Abs(X() - sMin) > Mathf.Abs(X() - sMax) ? sMin + 2f : sMax - 2f;
            yield return Slide(far, 6f);
            Face(Mathf.Sign(PlayerX() - X()));
            var px = PlayerX();
            var lead = 1.0f;
            var spots = new List<float>();
            var n = _phase == 2 ? 6 : 4;
            for (var i = 0; i < n; i++)
            {
                var x = Clamp(px + (i - n * 0.5f) * 1.9f + Random.Range(-0.3f, 0.3f));
                if (UnderCover(x)) continue;
                spots.Add(x);
                Mark(x - 0.9f, x + 0.9f);
            }
            Pose(RigPose.Throw, lead);
            Telegraph(Answer.Cover, lead, "VOLLEY — GET UNDER COVER");
            yield return new WaitForSeconds(lead);
            ClearMarks();
            var p = PlayerX();
            var hit = !UnderCover(p) && spots.Exists(x => Mathf.Abs(p - x) < 1.1f);
            foreach (var x in spots) FxPools.Sparks(new Vector3(x, Y() + 0.3f, 0f), new Color(0.9f, 0.8f, 0.6f), 6);
            Sfx3D.Whoosh(new Vector3(p, Y() + 2f, 0f), true);
            Land(brain.damage * 1.2f, true, hit);
            Say("HE RELOADS — NOW");
            Open(2.2f);
            Pose(RigPose.Block, 2f);
            yield return new WaitForSeconds(2.2f);
        }

        /// <summary>Hunter: crouch, then the length of the arena in one rush; the wall stuns it.</summary>
        private IEnumerator Charge()
        {
            var runs = _phase >= 2 ? 2 : 1;
            for (var i = 0; i < runs && !brain.Dead; i++)
            {
                var dir = Mathf.Sign(PlayerX() - X());
                if (dir == 0f) dir = 1f;
                var end = dir > 0f ? sMax - 0.5f : sMin + 0.5f;
                Face(dir);
                var lead = _phase == 3 ? 0.6f : 0.75f;
                var mark = Mark(Mathf.Min(X(), end), Mathf.Max(X(), end));
                Pose(RigPose.Charge, lead);
                Telegraph(Answer.Jump, lead, "▶ CHARGE — JUMP IT");
                yield return new WaitForSeconds(lead);
                Destroy(mark);
                var hit = false;
                yield return Slide(end, 15f, () =>
                {
                    if (hit) return;
                    if (Mathf.Abs(PlayerX() - X()) < 0.9f && Level() && Grounded()) { hit = true; Land(brain.damage * 1.4f, true, true); }
                });
                if (!hit) Avoided++;
                Threat = Answer.None;
                Sfx3D.HitCrush();
                SceneRefs.Rig?.Shake(6f, 0.25f);
                Say("IT HIT THE WALL — STRIKE");
                Open(_phase == 3 ? 1.1f : 1.5f);
                Pose(RigPose.Hurt, 1.2f);
                yield return new WaitForSeconds(i < runs - 1 ? 0.9f : 1.5f);
            }
        }

        /// <summary>Shield commander: lowers his stance and bashes forward; after it the shield is down.</summary>
        private IEnumerator Bash()
        {
            yield return Approach(3f, 3.5f);
            var dir = Mathf.Sign(PlayerX() - X());
            Face(dir);
            var lead = _phase == 3 ? 0.6f : 0.8f;
            var end = Clamp(X() + dir * 3.5f);
            var mark = Mark(Mathf.Min(X(), end), Mathf.Max(X(), end));
            Pose(RigPose.Kick, lead);
            Telegraph(Answer.Dodge, lead, "■ BASH");
            yield return new WaitForSeconds(lead);
            Destroy(mark);
            var hit = false;
            yield return Slide(end, 12f, () =>
            {
                if (hit) return;
                if (Mathf.Abs(PlayerX() - X()) < 1.2f && Level()) { hit = true; Land(brain.damage * 1.3f, false, true); }
            });
            if (!hit) Avoided++;
            var guard = brain.ShieldUp;
            brain.ShieldUp = false;
            Say("HIS SHIELD IS DOWN");
            Open(1.6f);
            Pose(RigPose.BlockHit, 1.4f);
            yield return new WaitForSeconds(1.6f);
            if (_phase < 3) brain.ShieldUp = guard;
        }

        private static IEnumerator Wait(float s) { yield return new WaitForSeconds(s); }

        // ----------------------------------------------------------- helpers

        private float X() => brain.transform.position.x;
        private float Y() => brain.transform.position.y;
        private static float PlayerX() => SceneRefs.Motor != null ? SceneRefs.Motor.transform.position.x : 0f;
        private bool Level() => SceneRefs.Motor != null && Mathf.Abs(SceneRefs.Motor.transform.position.y - Y()) < 1.6f;
        private static bool Grounded() => SceneRefs.Motor != null && SceneRefs.Motor.Grounded;
        private float Clamp(float x) => Mathf.Clamp(x, sMin + 0.5f, sMax - 0.5f);
        private bool UnderCover(float x) => Cover.Exists(c => x > c.x && x < c.y);
        private static void Say(string s) { if (!string.IsNullOrEmpty(s)) SectionRuntime.Say(s); }

        private void Telegraph(Answer a, float lead, string text)
        {
            Threat = a;
            ThreatAt = Time.time + lead;
            if (lead > 0.05f) MinLead = Mathf.Min(MinLead, lead);
            if (!string.IsNullOrEmpty(text))
                FloatingText.Spawn(brain.transform.position + Vector3.up * 2.6f, text, new Color(1f, 0.35f, 0.25f), 1.1f);
            Sfx3D.EnemyVoice(brain.transform.position + Vector3.up * 1.4f, Sfx3D.Voice.Attack);
        }

        private void Land(float amount, bool unblockable, bool inZone)
        {
            if (inZone && brain.HitPlayerSpecial(amount, unblockable)) Hits++;
            else Avoided++;
        }

        private void Open(float seconds)
        {
            _openT = seconds;
            Threat = Answer.None;   // the tell is over: now he is the one to hit
            brain.HitScale = 1.6f;
            Opens++;
            FloatingText.Spawn(brain.transform.position + Vector3.up * 2.3f, "OPEN", new Color(1f, 0.85f, 0.3f), 1f);
        }

        private void Pose(RigPose pose, float seconds) => brain.GetComponentInChildren<CharacterRig>()?.PlayOneShot(pose, seconds);

        private void Face(float dir)
        {
            if (dir == 0f) return;
            brain.transform.rotation = Quaternion.LookRotation(new Vector3(dir, 0f, 0f));
        }

        private void Show(bool on)
        {
            foreach (var r in brain.GetComponentsInChildren<Renderer>(true)) r.enabled = on;
        }

        /// <summary>Level floor at x, at his own height: scripted moves never step into a wall or off a drop.</summary>
        private bool Floor(float x)
        {
            var p = brain.transform.position;
            return Physics.Raycast(new Vector3(x, p.y + 1.2f, p.z), Vector3.down, out var h, 2f,
                       Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore)
                   && Mathf.Abs(h.point.y - p.y) < 0.5f;
        }

        private void Teleport(float x)
        {
            if (!Floor(x)) return;
            var p = brain.transform.position;
            brain.transform.position = new Vector3(x, p.y, p.z);
            FxPools.Puff(brain.transform.position + Vector3.up, new Color(0.15f, 0.15f, 0.2f), 14);
        }

        private IEnumerator Approach(float within, float speed)
        {
            for (var t = 0f; t < 2.5f && Mathf.Abs(PlayerX() - X()) > within; t += Time.deltaTime)
            {
                var dir = Mathf.Sign(PlayerX() - X());
                Face(dir);
                if (!Floor(X() + dir * 0.6f)) break;
                brain.transform.position += new Vector3(dir * speed * Time.deltaTime, 0f, 0f);
                var rig = brain.GetComponentInChildren<CharacterRig>();
                if (rig != null) rig.move01 = 0.7f;
                yield return null;
            }
        }

        private IEnumerator Slide(float to, float speed, System.Action each = null)
        {
            to = Clamp(to);
            for (var t = 0f; t < 3f && Mathf.Abs(X() - to) > 0.05f; t += Time.deltaTime)
            {
                var p = brain.transform.position;
                var nx = Mathf.MoveTowards(p.x, to, speed * Time.deltaTime);
                if (!Floor(nx + Mathf.Sign(to - p.x) * 0.4f)) break;
                brain.transform.position = new Vector3(nx, p.y, p.z);
                each?.Invoke();
                yield return null;
            }
        }

        /// <summary>A flat red strip on the ground between x0 and x1.</summary>
        private GameObject Mark(float x0, float x1)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());
            go.name = "BossTell";
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = EnemyBrain.TelegraphRed;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.transform.position = new Vector3((x0 + x1) * 0.5f, Y() + 0.04f, 0f);
            go.transform.localScale = new Vector3(Mathf.Max(0.3f, x1 - x0), 0.04f, 2.4f);
            _marks.Add(go);
            return go;
        }

        private void ClearMarks()
        {
            foreach (var m in _marks) if (m != null) Destroy(m);
            _marks.Clear();
        }

        /// <summary>The real shadow's tell: a small ember over his head the decoys do not have.</summary>
        private static GameObject Bead(Transform on, Vector3 at)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(go.GetComponent<Collider>());
            go.name = "RealEmber";
            go.GetComponent<Renderer>().sharedMaterial = EnemyBrain.TelegraphRed;
            go.transform.SetParent(on, false);
            go.transform.localPosition = at;
            go.transform.localScale = Vector3.one * 0.28f;
            return go;
        }

        /// <summary>Two roofed shelters in the arena: the arrow rain never lands under them.</summary>
        private void Shelters()
        {
            var mid = (sMin + sMax) * 0.5f;
            foreach (var x in new[] { mid - 6f, mid + 3f })
            {
                var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(roof.GetComponent<Collider>());
                roof.name = "Shelter";
                var skin = brain.GetComponentInChildren<Renderer>();
                if (skin != null) roof.GetComponent<Renderer>().sharedMaterial = skin.sharedMaterial;
                roof.transform.position = new Vector3(x, Y() + 2.7f, 0.6f);
                roof.transform.localScale = new Vector3(2.6f, 0.25f, 2.6f);
                foreach (var dx in new[] { -1.15f, 1.15f })
                {
                    var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(post.GetComponent<Collider>());
                    post.GetComponent<Renderer>().sharedMaterial = roof.GetComponent<Renderer>().sharedMaterial;
                    post.transform.position = new Vector3(x + dx, Y() + 1.35f, 1.6f);
                    post.transform.localScale = new Vector3(0.2f, 2.7f, 0.2f);
                }
                Cover.Add(new Vector2(x - 1.2f, x + 1.2f));
            }
        }
    }
}
