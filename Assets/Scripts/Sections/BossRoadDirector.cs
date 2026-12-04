using System.Collections;
using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Section 3: a walk in the third person, then a boss in a space of its own.
    /// Runs in the valley scene (nothing new is loaded). Renzo follows the road
    /// to the convoy camp; at its edge a ring of stone and lanterns closes, the
    /// bounds shrink to the plateau, and the Convoy Captain is introduced by the
    /// existing boss card. Half way down his health he changes (louder, harder),
    /// and his fall is slowed and framed. Dying restarts at the gate, not the road.
    /// </summary>
    public class BossRoadDirector : MonoBehaviour
    {
        private const float ArenaRadius = 15f;
        private const float GateBearing = 311f;
        private enum Beat { Road, Fight, Finale, Done }

        private Beat _beat;
        private GameManager _gm;
        private Vector3 _camp, _gateAt, _start;
        private EnemyBrain _boss;
        private bool _phaseTwo, _tracks;
        private GameObject _gateBlock;

        private void Start()
        {
            _gm = SceneRefs.Game;
            _camp = new Vector3(ZoneTerrain.CampCentre.x, 0f, ZoneTerrain.CampCentre.z);
            _camp.y = Ground.HeightAt(_camp.x, _camp.z);
            // The camp palisade's own gateway (bearing 311, where the road arrives).
            var toVillage = new Vector3(Mathf.Sin(GateBearing * Mathf.Deg2Rad), 0f, Mathf.Cos(GateBearing * Mathf.Deg2Rad));
            _gateAt = Ground.Snap(_camp + toVillage * 9f);
            _start = Ground.Snap(new Vector3(0f, 0f, -3f)) + Vector3.up * 0.2f;
            BuildArena(toVillage);

            // Retrying after a death lands at the gate: the walk is not the challenge.
            if (SectionRuntime.Checkpoint == null) SectionRuntime.Checkpoint = _start;
            SectionRuntime.Place(SectionRuntime.Checkpoint.Value);
            SectionRuntime.Objective = "FOLLOW THE ROAD TO THE CAMP";
            SectionRuntime.Say("THE ROAD NORTH-EAST");
        }

        private void Update()
        {
            var motor = SceneRefs.Motor;
            if (motor == null || _gm == null || _beat == Beat.Done) return;
            var p = motor.transform.position;
            var flat = new Vector2(p.x - _camp.x, p.z - _camp.z).magnitude;

            switch (_beat)
            {
                case Beat.Road:
                    if (!_tracks && flat < 48f)
                    {
                        _tracks = true;
                        SectionRuntime.Say("CONVOY TRACKS — THE CAPTAIN'S CAMP IS AHEAD");
                    }
                    if (flat < ArenaRadius + 5f) BeginFight();
                    break;
                case Beat.Fight:
                    if (_boss == null) break;
                    if (!_phaseTwo && _boss.Hp > 0f && _boss.Hp <= _boss.maxHp * 0.5f) PhaseTwo();
                    if (_boss.Dead) BeginFinale();
                    break;
            }
        }

        private void BeginFight()
        {
            _beat = Beat.Fight;
            SectionRuntime.Checkpoint = _gateAt + Vector3.up * 0.2f;
            // The camp's watchtower stands in its own gateway, so Renzo is carried
            // through it as the boss card starts.
            SectionRuntime.Place(_gateAt + Vector3.up * 0.2f);
            if (_gateBlock != null) _gateBlock.SetActive(true);
            MissionBounds.Unbounded = false;
            var inner = ArenaRadius - 1.5f;
            MissionBounds.Configure(_camp, inner, inner);
            SectionRuntime.Objective = "DEFEAT THE CONVOY CAPTAIN";
            // The named-foe call plays the boss card; the fight starts when it ends.
            _boss = _gm.SpawnNamed(EnemyKind.Samurai, "convoycaptain");
        }

        private void PhaseTwo()
        {
            _phaseTwo = true;
            _boss.damage *= 1.25f;
            _boss.Alert();
            _gm.Announce("THE CAPTAIN DRAWS HIS SECOND BLADE");
            Sfx3D.BossRoar();
            SceneRefs.Rig?.Shake(9f, 0.5f);
        }

        private void BeginFinale()
        {
            _beat = Beat.Finale;
            SectionRuntime.Objective = "THE ROAD IS OPEN";
            var combat = SceneRefs.Motor != null ? SceneRefs.Motor.GetComponent<Player.CombatController>() : null;
            combat?.PlaySlowMo(2.2f);
            SceneRefs.Rig?.PlayExecution(_boss.transform, 2.6f);
            _gm.Announce("THE CONVOY CAPTAIN FALLS");
            Sfx3D.Win();
            StartCoroutine(Leave());
        }

        private IEnumerator Leave()
        {
            yield return new WaitForSecondsRealtime(5f);
            _beat = Beat.Done;
            MissionBounds.Unbounded = false;
            _gm.OpenMenu();
        }

        /// <summary>A ring of pillars and lanterns round the plateau; the gap on the road side closes with a fence.</summary>
        private void BuildArena(Vector3 toVillage)
        {
            var root = new GameObject("CaptainArena").transform;
            var post = Resources.Load<GameObject>("Props/Zone/town_pillar-stone");
            var lamp = Resources.Load<GameObject>("Props/Zone/jp_lantern_stand");
            var fence = Resources.Load<GameObject>("Props/Zone/survival_fence-fortified");
            var gap = Mathf.Atan2(toVillage.z, toVillage.x);
            const int posts = 18;
            for (var i = 0; i < posts; i++)
            {
                var a = i * Mathf.PI * 2f / posts;
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, gap * Mathf.Rad2Deg)) < 26f) continue;
                var at = Ground.Snap(_camp + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * ArenaRadius);
                Place(post, root, at, a, 2.2f);
                var mid = a + Mathf.PI / posts;
                Place(lamp, root, Ground.Snap(_camp + new Vector3(Mathf.Cos(mid), 0f, Mathf.Sin(mid)) * (ArenaRadius - 0.6f)), mid, 1.4f);
            }
            _gateBlock = new GameObject("Gate");
            _gateBlock.transform.SetParent(root, false);
            var side = Vector3.Cross(Vector3.up, toVillage);
            for (var i = -1; i <= 1; i++)
                Place(fence, _gateBlock.transform, Ground.Snap(_camp + toVillage * ArenaRadius + side * (i * 2.4f)), gap + Mathf.PI * 0.5f, 1.6f);
            _gateBlock.SetActive(false);
        }

        private static void Place(GameObject prefab, Transform parent, Vector3 at, float yawRad, float scale)
        {
            if (prefab == null) return;
            var go = Instantiate(prefab, at, Quaternion.Euler(0f, -yawRad * Mathf.Rad2Deg + 90f, 0f), parent);
            go.transform.localScale = Vector3.one * scale;
        }
    }
}
