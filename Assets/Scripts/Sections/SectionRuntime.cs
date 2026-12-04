using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// The shared services a section needs: where Renzo comes back to after a
    /// fall, spawning an enemy onto a platform, and one line of text on screen.
    /// Static so triggers, hazards and the directors do not need to find each other.
    /// </summary>
    public static class SectionRuntime
    {
        public static SectionDefs.Def Current { get; private set; }
        public static string Objective = "";

        /// <summary>
        /// Last checkpoint. It survives a retry within a launch, so dying at the
        /// moving platform does not mean walking the whole trail again.
        /// </summary>
        public static Vector3? Checkpoint;

        /// <summary>How many times a fall or hazard sent Renzo back (read by the checks).</summary>
        public static int Respawns;
        public static int Collected, Collectibles, Encounters;
        /// <summary>The completion card is due (the HUD draws it).</summary>
        public static bool ShowResults;
        /// <summary>Index of the story mission being played as a level; -1 from the test menu.</summary>
        public static int StoryIndex = -1;

        /// <summary>Patrols met, and whether one of them saw Renzo before he struck.</summary>
        public static int Patrols;
        public static bool Spotted;
        /// <summary>The ratings lines for the completion card.</summary>
        public static string Report = "";

        /// <summary>
        /// Three stars: clear it, never fall, find every keepsake. Unseen is a bonus
        /// where there are patrols. Each bonus pays once per mission, and every third
        /// mission with all its keepsakes pays again. Returns the stars.
        /// </summary>
        public static int Rate(int levelId)
        {
            var noFall = Respawns == 0;
            var allKept = Collected >= Collectibles;
            var unseen = Patrols > 0 && !Spotted;
            var stars = 1 + (noFall ? 1 : 0) + (allKept ? 1 : 0);
            var lines = $"STARS {stars}/3:   cleared   ·   no falls {(noFall ? "YES" : "no")}   ·   all keepsakes {(allKept ? "YES" : "no")}";
            if (Patrols > 0) lines += $"\nBONUS   unseen {(unseen ? "YES" : "no")}";
            if (levelId >= 0)
            {
                var key = "side_bonus_" + levelId;
                var had = PlayerPrefs.GetInt(key, 0);
                var now = had | (noFall ? 1 : 0) | (allKept && Collectibles > 0 ? 2 : 0) | (unseen ? 4 : 0);
                var fresh = now & ~had;
                var shards = ((fresh & 1) != 0 ? 2 : 0) + ((fresh & 2) != 0 ? 2 : 0) + ((fresh & 4) != 0 ? 3 : 0);
                if ((fresh & 2) != 0)
                {
                    var sets = PlayerPrefs.GetInt("side_keepsake_sets", 0) + 1;
                    PlayerPrefs.SetInt("side_keepsake_sets", sets);
                    if (sets % 3 == 0) { shards += 5; lines += "\nKEEPSAKE COLLECTION REWARD"; }
                }
                PlayerPrefs.SetInt(key, now);
                if (shards > 0) { SkillTree.Shards += shards; lines += $"\nNEW BONUS REWARD   +{shards} SHARDS"; }
            }
            Report = lines;
            return stars;
        }

        // Side-scrolling levels meet enemies a few at a time, so each one is tougher
        // than in the valley, and the traps follow the difficulty setting too.
        public const float EnemyHpScale = 1.75f, EnemyDamageScale = 2.1f;
        public static float TrapScale => Difficulty.Now.EnemyDamage * 1.5f;

        /// <summary>Extra enemies that arrive once half an encounter is down.</summary>
        public static int Reinforcements => Difficulty.Now.Level switch
        {
            DifficultyLevel.Easy => 0, DifficultyLevel.Medium => 1, _ => 2,
        };

        /// <summary>Key pieces held, and how many the level hides.</summary>
        public static int Pieces, PiecesNeeded;

        public static void TakePiece(string label)
        {
            Pieces++;
            Say($"{(string.IsNullOrEmpty(label) ? "KEY PIECE" : label)} {Pieces} / {PiecesNeeded}");
            Sfx3D.Confirm();
        }

        public static void Collect()
        {
            Collected++;
            Say($"KEEPSAKE {Collected} / {Collectibles}");
            Sfx3D.Confirm();
        }

        /// <summary>Called from the menu: a fresh start.</summary>
        public static void Launch(int id, int storyIndex = -1)
        {
            StoryIndex = storyIndex;
            Session.SectionId = id;
            Checkpoint = null;
            Respawns = 0;
            Spotted = false;
            SectionDirector.StagedScenes = 0;
        }

        /// <summary>Called by the game manager once the scene is up.</summary>
        public static void Begin(GameManager gm, SectionDefs.Def def)
        {
            Current = def;
            Collected = 0;
            Encounters = 0;
            Patrols = 0;
            ShowResults = false;
            Collectibles = 0;
            Pieces = PiecesNeeded = 0;
            Runner.Escapes = 0;
            Deadline.Missed = 0;
            foreach (var t in Object.FindObjectsByType<SectionTrigger>(FindObjectsSortMode.None))
            {
                if (t.kind != SectionTrigger.Kind.Collectible) continue;
                if (t.piece) PiecesNeeded++; else Collectibles++;
            }
            Objective = def.objective;
            MissionBounds.Unbounded = def.id != 3;
            if (def.id == 3 && Object.FindFirstObjectByType<BossRoadDirector>() == null)
                new GameObject("BossRoad").AddComponent<BossRoadDirector>();
        }

        public static void Say(string text)
        {
            if (!string.IsNullOrEmpty(text)) SceneRefs.Game?.Announce(text);
        }

        public static void SetCheckpoint(Vector3 where)
        {
            Checkpoint = where;
            Say("CHECKPOINT");
        }

        /// <summary>Stands Renzo at a point with no fall speed and no carried run.</summary>
        public static void Place(Vector3 where)
        {
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var cc = motor.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            motor.transform.position = where;
            motor.ResetMotion();
            if (cc != null) cc.enabled = true;
        }

        /// <summary>A fall or a hazard sends Renzo back to the last checkpoint, a little worse for it.</summary>
        public static void Respawn(float damage = 12f)
        {
            if (Checkpoint == null) return;
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            Respawns++;
            Place(Checkpoint.Value);
            var hp = motor.GetComponent<Health>();
            if (hp != null && !hp.Dead)
            {
                hp.InvulnerableTimer = 0f;
                hp.Damage(damage * TrapScale, motor.transform.position + Vector3.up);
                hp.InvulnerableTimer = 1.5f;
            }
        }

        /// <summary>
        /// Puts an enemy at an exact position (platforms, not just the floor) and
        /// binds it to the rail and to the stretch it guards.
        /// </summary>
        public static EnemyBrain Spawn(EnemyKind kind, string foeDef, Vector3 at, bool unaware, bool alert,
            SectionRail rail, float sMin, float sMax)
        {
            var gm = SceneRefs.Game;
            if (gm == null) return null;
            var prefab = gm.PrefabFor(kind, string.IsNullOrEmpty(foeDef) ? null : foeDef);
            if (prefab == null) return null;
            var go = EnemyPool.Spawn(prefab, at, Quaternion.Euler(0f, 90f, 0f));
            var brain = go != null ? go.GetComponent<EnemyBrain>() : null;
            if (brain == null) return null;
            if (!string.IsNullOrEmpty(foeDef))
            {
                var def = EnemyDefs.Find(foeDef);
                if (def != null) brain.SetDef(def);
            }
            Difficulty.ApplyTo(brain);
            brain.maxHp *= EnemyHpScale;
            brain.damage *= EnemyDamageScale;
            brain.SyncHpToMax();
            if (unaware) brain.SetUnaware(true);
            if (alert) brain.Alert();
            if (rail != null)
            {
                var bound = go.GetComponent<SectionBound>();
                if (bound == null) bound = go.AddComponent<SectionBound>();
                bound.rail = rail; bound.sMin = sMin; bound.sMax = sMax; bound.enabled = true;
            }
            return brain;
        }
    }
}
