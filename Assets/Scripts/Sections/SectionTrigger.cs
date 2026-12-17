using System;
using System.Collections.Generic;
using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A volume Renzo walks through that changes the section: switch
    /// perspective, bank a checkpoint, say something, finish, or wake an
    /// encounter (which can close a gate until it is cleared).
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class SectionTrigger : MonoBehaviour
    {
        public enum Kind { SideScroll, ThirdPerson, Checkpoint, Exit, Encounter, Banner, Story, Collectible, PursuitStart, PursuitStop }

        [Serializable]
        public struct Spawn
        {
            public EnemyKind kind;
            public string foeDef;
            public Vector3 position;
            public bool unaware;
            public bool alert;
            /// <summary>Health multiplier for a foe who has to last; 0 leaves it alone.</summary>
            public float toughness;
            [Tooltip("Above zero: walks this far either side, unaware, until it notices Renzo.")]
            public float patrol;
            [Tooltip("Above zero: how far a patrolling guard sees ahead (default 8).")]
            public float sight;
            public SideTactics.Role role;
            [Tooltip("Above zero: comes this many seconds after the fight opens, with a warning.")]
            public float after;
        }

        public Kind kind;
        public SectionRail rail;
        public float blendSeconds = 1.2f;
        public Vector3 respawnAt;
        public string banner = "";
        public Spawn[] spawns = Array.Empty<Spawn>();
        [Tooltip("Rail distance the spawned enemies may roam: min and max.")]
        public Vector2 leash = new(0f, 9999f);
        [Tooltip("Barrier that stays until the encounter is cleared.")]
        public GameObject gate;
        public string clearedBanner = "";
        [Tooltip("Story: the beat whose lines are spoken as Renzo passes.")]
        public string beatId = "";
        public Pursuer pursuer;
        [Tooltip("This fight is exactly what is written: no reinforcements.")]
        public bool noReinforce;
        private bool _reinforced;
        [Tooltip("Boss encounter (first spawn): beats spoken as health falls to each fraction; 0 means on death.")]
        public string[] phaseBeats = Array.Empty<string>();
        public float[] phaseAt = Array.Empty<float>();
        private int _phase;
        [Tooltip("Boss: who he calls when the first phase breaks.")]
        public Spawn[] phaseCalls = Array.Empty<Spawn>();
        [Tooltip("Boss: hazards switched on when the second phase breaks, off when he falls.")]
        public GameObject[] phaseHazards = Array.Empty<GameObject>();
        private readonly List<EnemyBrain> _sneak = new();
        [Tooltip("Story: play as a staged scene instead of lines over play.")]
        public bool staged;
        /// <summary>A collectible that is a key piece, not a keepsake.</summary>
        public bool piece;
        /// <summary>Seconds between the first foe's dissolves; 0 for one who stays put.</summary>
        public float blink;
        [Tooltip("Boss: the name story shots use for him, and a scene to open the fight instead of a name card.")]
        public string bossCast = "", introBeat = "";
        /// <summary>The boss fight's own mechanics; None keeps the plain phased fight.</summary>
        public BossPattern.Style bossStyle;
        [Tooltip("A second wave that arrives when the first is down; the gate stays shut for it.")]
        public Spawn[] secondWave = Array.Empty<Spawn>();
        public string waveBanner = "";
        public GameObject[] waveProps = Array.Empty<GameObject>();
        private bool _waved;
        [Tooltip("A duel broken off: at this share of his health he steps back and goes on ahead.")]
        public float yieldAt;
        public string yieldText = "";
        public static int Yields;
        private bool _yielded;
        [Tooltip("Ambush: what they hide in. It shakes for springDelay seconds before they come out.")]
        public GameObject[] hideouts = Array.Empty<GameObject>();
        public float springDelay;
        [Tooltip("Hazards that work only while this fight is on.")]
        public GameObject[] fightHazards = Array.Empty<GameObject>();

        private bool _fired, _cleared;
        private readonly List<EnemyBrain> _group = new();

        private void Reset() => GetComponent<BoxCollider>().isTrigger = true;

        /// <summary>A piece or keepsake already held from before a retry.</summary>
        public void MarkTaken()
        {
            _fired = true;
            if (gate != null) gate.SetActive(false);
            foreach (var lit in waveProps) if (lit != null) lit.SetActive(true);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_fired || other.GetComponentInParent<Player.PlayerLocomotion>() == null) return;
            _fired = true;
            Fire();
        }

        private void Fire()
        {
            switch (kind)
            {
                case Kind.SideScroll: SideScroll.Enter(rail, blendSeconds); break;
                case Kind.ThirdPerson: SideScroll.Exit(blendSeconds); break;
                case Kind.Checkpoint: SectionRuntime.SetCheckpoint(respawnAt); return;
                case Kind.Exit: SectionDirector.Instance?.Complete(banner); return;
                case Kind.Story:
                    SideScrollCamera.Focus(transform.position + Vector3.down * 3.2f, 3.5f);
                    if (!staged || SectionDirector.Instance == null || !SectionDirector.Instance.Stage(beatId))
                        SectionDirector.Instance?.Speak(beatId);
                    break;
                case Kind.Collectible:
                    SectionRuntime.Keep(this);
                    if (piece)
                    {
                        SectionRuntime.TakePiece(banner);
                        foreach (var lit in waveProps) if (lit != null) lit.SetActive(true);
                    }
                    else SectionRuntime.Collect();
                    if (gate != null) gate.SetActive(false);   // the keepsake itself
                    return;
                case Kind.PursuitStart: pursuer?.Begin(); break;
                case Kind.PursuitStop: pursuer?.End(); break;
                case Kind.Encounter:
                    if (springDelay > 0f) StartCoroutine(Spring());
                    else SpawnGroup();
                    foreach (var h in fightHazards) if (h != null) h.SetActive(true);
                    if (blink > 0f && _group.Count > 0)
                    {
                        var shade = gameObject.AddComponent<ShadeBlink>();
                        shade.brain = _group[0]; shade.every = blink; shade.sMin = leash.x; shade.sMax = leash.y;
                    }
                    if (gate != null) gate.SetActive(true);
                    SectionRuntime.Encounters++;
                    if (phaseBeats.Length > 0 && _group.Count > 0) Introduce(_group[0], spawns[0].foeDef);
                    if (bossStyle != BossPattern.Style.None && _group.Count > 0)
                        BossPattern.Attach(_group[0], bossStyle, leash.x, leash.y);
                    break;
            }
            SectionRuntime.Say(banner);
        }

        /// <summary>An ambush gives itself away first: the cover shakes, then they come out of it.</summary>
        private System.Collections.IEnumerator Spring()
        {
            Hazard.Warned(springDelay);
            Hazard.Ambushes++;
            var home = new Vector3[hideouts.Length];
            for (var i = 0; i < hideouts.Length; i++) if (hideouts[i] != null) home[i] = hideouts[i].transform.position;
            Sfx3D.Cloth(transform.position, 0.9f);
            for (var t = 0f; t < springDelay; t += Time.deltaTime)
            {
                for (var i = 0; i < hideouts.Length; i++)
                    if (hideouts[i] != null) hideouts[i].transform.position = home[i] + new Vector3(Mathf.Sin(t * 34f + i) * 0.09f, 0f, 0f);
                yield return null;
            }
            for (var i = 0; i < hideouts.Length; i++)
                if (hideouts[i] != null) { hideouts[i].transform.position = home[i]; UI.FxPools.Puff(home[i] + Vector3.up, new Color(0.3f, 0.42f, 0.25f), 14); }
            SpawnGroup();
        }

        private void SpawnGroup()
        {
            foreach (var s in spawns)
            {
                if (s.after > 0f) { _coming++; StartCoroutine(Late(s)); continue; }
                var b = SectionRuntime.Spawn(s.kind, s.foeDef, s.position, s.unaware, s.alert,
                    SideScroll.Rail != null ? SideScroll.Rail : rail, leash.x, leash.y);
                if (b != null) SideTactics.Attach(b, s.role, leash.x, leash.y);
                if (b != null && s.toughness > 0f) { b.maxHp *= s.toughness; b.SyncHpToMax(); }
                if (b != null) _group.Add(b);
                if (b != null && (s.unaware || s.patrol > 0f)) { _sneak.Add(b); SectionRuntime.Patrols++; }
                if (b != null && s.patrol > 0f)
                    SectionPatrol.Attach(b, SideScroll.Rail != null ? SideScroll.Rail : rail, s.patrol, s.sight);
            }
        }

        private int _coming;

        /// <summary>Someone who arrives once the fight is on: called out, and never right on top of him.</summary>
        private System.Collections.IEnumerator Late(Spawn s)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, s.after - 1f));
            var motor = SceneRefs.Motor;
            SectionRuntime.Say(motor != null && s.position.x < motor.transform.position.x ? "SOMEONE IS BEHIND YOU" : "ANOTHER ONE AHEAD");
            Hazard.Warned(1f);
            for (var t = 0f; t < 1f; t += 0.2f) { UI.FxPools.Puff(s.position, new Color(0.35f, 0.32f, 0.4f), 4); yield return new WaitForSeconds(0.2f); }
            while (motor != null && Mathf.Abs(motor.transform.position.x - s.position.x) < 3f) yield return null;
            var b = SectionRuntime.Spawn(s.kind, s.foeDef, s.position, false, true, SideScroll.Rail != null ? SideScroll.Rail : rail, leash.x, leash.y);
            if (b != null) { if (s.toughness > 0f) { b.maxHp *= s.toughness; b.SyncHpToMax(); } SideTactics.Attach(b, s.role, leash.x, leash.y); _group.Add(b); }
            _coming--;
        }

        /// <summary>A boss gets his entrance: the camera, his name and his line.</summary>
        private void Introduce(EnemyBrain boss, string foeDef)
        {
            SectionDirector.Tag(boss, !string.IsNullOrEmpty(bossCast) ? bossCast : "GORO");
            if (!string.IsNullOrEmpty(introBeat) && SectionDirector.Instance != null
                && SectionDirector.Instance.Stage(introBeat)) return;
            var card = Core.Session.BossCard(boss.kind);
            var def = EnemyDefs.Find(foeDef);
            if (def != null && def.id != "goro" && !string.IsNullOrEmpty(def.bossTitle))
                card = (def.displayName, def.bossTitle, def.bossTaunt);
            if (card.name == null) return;
            Core.EmberInput.ResetHeld();
            UI.BossIntroDirector.Play(SceneRefs.Game, SceneRefs.Rig, boss.transform,
                boss.GetComponentInChildren<CharacterRig>(), card.name, card.title, card.taunt, boss.weapon);
        }

        /// <summary>Patrols that wake before anyone in their group is hurt have seen him.</summary>
        private void Watch()
        {
            if (_sneak.Count == 0) return;
            foreach (var b in _group)
                if (b != null && (b.Dead || b.Hp < b.maxHp - 0.5f)) { _sneak.Clear(); return; }
            foreach (var b in _sneak)
                if (b != null && !b.Unaware) { SectionRuntime.Spotted = true; _sneak.Clear(); return; }
        }

        /// <summary>He has seen enough for now: he breaks off and is waiting further on.</summary>
        private void Yield()
        {
            if (yieldAt <= 0f || _yielded || !_fired || _group.Count == 0 || _group[0] == null) return;
            var boss = _group[0];
            boss.HpFloor = boss.maxHp * yieldAt * 0.98f;
            if (boss.Hp > boss.maxHp * yieldAt) return;
            _yielded = true; Yields++;
            UI.FxPools.Puff(boss.transform.position + Vector3.up, new Color(0.3f, 0.3f, 0.36f), 22);
            Sfx3D.Cloth(boss.transform.position, 1f);
            SectionRuntime.Say(yieldText);
            boss.gameObject.SetActive(false);
        }

        private void Phases()
        {
            if (!_fired || _group.Count == 0 || _phase >= phaseBeats.Length) return;
            var boss = _group[0];
            if (boss == null) return;
            var at = phaseAt[_phase];
            if (at > 0f ? boss.Dead || boss.Hp > boss.maxHp * at : !boss.Dead) return;
            if (boss.Dead) SectionDirector.Instance?.Finish(phaseBeats[_phase]);
            else SectionDirector.Instance?.Speak(phaseBeats[_phase]);
            _phase++;
            if (boss.Dead) { Hazards(false); return; }
            // The fight changes shape, not only its numbers.
            if (_phase == 1 && phaseCalls.Length > 0)
            {
                var along = SideScroll.Rail != null ? SideScroll.Rail : rail;
                foreach (var s in phaseCalls)
                {
                    var b = SectionRuntime.Spawn(s.kind, s.foeDef, s.position, false, true, along, leash.x, leash.y);
                    if (b != null) _group.Add(b);
                }
                SectionRuntime.Say("HE CALLS HIS MEN");
            }
            else if (_phase == 2 && phaseHazards.Length > 0)
            {
                Hazards(true);
                SectionRuntime.Say("HE BRINGS THE ROAD DOWN — WATCH THE GLOW");
            }
            // Each phase he comes on harder.
            boss.damage *= 1.15f;
            boss.Alert();
            Core.Sfx3D.BossRoar();
            Core.SceneRefs.Rig?.Shake(8f, 0.4f);
        }

        private void Hazards(bool on)
        {
            foreach (var h in phaseHazards) if (h != null) h.SetActive(on);
        }

        /// <summary>Once half of them are down, more come from the far end of the stretch.</summary>
        private void Reinforce()
        {
            if (!_fired || _reinforced || noReinforce || kind != Kind.Encounter || _group.Count == 0) return;
            if (leash.y - leash.x < 8f || phaseBeats.Length > 0 || SectionRuntime.Reinforcements == 0) return;
            var alive = 0;
            foreach (var b in _group) if (b != null && !b.Dead && b.isActiveAndEnabled) alive++;
            if (alive > _group.Count / 2) return;
            _reinforced = true;
            var floor = float.MaxValue;
            foreach (var s in spawns) floor = Mathf.Min(floor, s.position.y);
            var along = SideScroll.Rail != null ? SideScroll.Rail : rail;
            for (var i = 0; i < SectionRuntime.Reinforcements; i++)
            {
                var at = along.PointAt(leash.y - 1f - i * 1.6f) + Vector3.up * floor;
                var b = SectionRuntime.Spawn(i == 0 ? EnemyKind.Assassin : EnemyKind.Bandit, "", at, false, true,
                    along, leash.x, leash.y);
                if (b != null) _group.Add(b);
            }
            SectionRuntime.Say("MORE OF THEM");
        }

        private void Update()
        {
            Watch();
            Phases();
            Yield();
            Reinforce();
            if (!_fired || _cleared || _coming > 0 || kind != Kind.Encounter || _group.Count == 0) return;
            foreach (var b in _group)
                if (b != null && !b.Dead && b.isActiveAndEnabled) return;
            if (!_waved && secondWave.Length > 0)
            {
                _waved = true;
                var along = SideScroll.Rail != null ? SideScroll.Rail : rail;
                foreach (var s in secondWave)
                {
                    var b = SectionRuntime.Spawn(s.kind, s.foeDef, s.position, false, true, along, leash.x, leash.y);
                    if (b != null) _group.Add(b);
                }
                foreach (var p in waveProps) if (p != null) p.SetActive(true);
                SectionRuntime.Say(waveBanner);
                return;
            }
            _cleared = true;
            foreach (var h in fightHazards) if (h != null) h.SetActive(false);
            // A gated fight won is never fought twice.
            var won = Core.SceneRefs.Motor;
            if (gate != null && won != null && won.Grounded) SectionRuntime.SetCheckpoint(won.transform.position + Vector3.up * 0.1f, quiet: true);
            if (gate != null) gate.SetActive(false);
            SectionRuntime.Say(string.IsNullOrEmpty(clearedBanner) ? "CLEAR" : clearedBanner);
        }
    }
}
