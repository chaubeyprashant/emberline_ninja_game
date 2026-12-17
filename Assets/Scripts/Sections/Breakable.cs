using System.Collections;
using System.Collections.Generic;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.UI;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// One reusable component for everything in a side level that a strike can
    /// break or use: doors and barricades, powder barrels, supply crates,
    /// watchtowers, prisoner cages, levers and cracked walls hiding a room.
    /// Strikes reach it through <c>CombatController.SwingEnvironment</c>, the
    /// same path as the arena lantern posts, so no new button is needed.
    /// Debris is animated by hand; nothing here adds rigidbodies.
    /// </summary>
    public class Breakable : MonoBehaviour
    {
        public enum Kind { Barricade, Barrel, Crate, Tower, Cage, Lever, SecretWall }

        public static readonly List<Breakable> Active = new();
        /// <summary>Counters for the level checks: what broke, what a blast reached.</summary>
        public static int Broken, Blasts, BlastHits, Levers, Secrets, TowersDown, Freed;

        public Kind kind;
        public float hp = 30f;
        /// <summary>Solid until broken: a door, a deck, a gate's bars.</summary>
        public Collider blocker;
        /// <summary>Everything that disappears into debris.</summary>
        public GameObject visual;
        /// <summary>A lever's handle, a cage's prisoner.</summary>
        public Transform part;
        /// <summary>What a lever opens.</summary>
        public GameObject gate;
        /// <summary>Counts toward the level's pieces (sabotage, rescue).</summary>
        public bool piece;
        public string label = "";
        public float blastRadius = 3.4f, blastDamage = 60f;
        /// <summary>Height of a tower's deck: whoever stands on it comes down with it.</summary>
        public float deckY;

        /// <summary>One of a set of seal stones: a strike lights it, nothing breaks.</summary>
        [System.NonSerialized] public SealStones seal;
        [System.NonSerialized] public int index;
        public void Settle() => Done = true;

        public bool Done { get; private set; }
        private float _shake;
        private Vector3 _home;

        public static void ResetCounters() => Broken = Blasts = BlastHits = Levers = Secrets = TowersDown = Freed = 0;

        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);
        private void Start() { if (visual != null) _home = visual.transform.localPosition; }

        private void Update()
        {
            if (_shake <= 0f || visual == null) return;
            _shake = Mathf.Max(0f, _shake - Time.deltaTime * 5f);
            visual.transform.localPosition = _home + new Vector3(Mathf.Sin(Time.time * 70f) * 0.06f * _shake, 0f, 0f);
        }

        /// <summary>A strike, a kunai or a blast. Levers are used, everything else takes damage.</summary>
        public void Hit(float amount, Vector3 from)
        {
            if (Done) return;
            if (seal != null) { seal.Touch(index); return; }
            var at = transform.position + Vector3.up * 1.1f;
            if (kind == Kind.Lever) { StartCoroutine(Pull()); return; }
            hp -= amount;
            _shake = 1f;
            Sfx3D.ImpactAt(at, Sfx3D.ImpactKind.Heavy, 0.6f);
            FxPools.Sparks(at, new Color(0.85f, 0.65f, 0.4f), 5);
            if (hp <= 0f) Break(from);
        }

        /// <summary>Already broken before a retry: gone, without the noise.</summary>
        public void Restore()
        {
            if (kind == Kind.SecretWall) Secrets++;
            if (kind == Kind.Cage) Freed++;
            if (Done) return;
            Done = true;
            if (blocker != null) blocker.enabled = false;
            if (visual != null) visual.SetActive(false);
            if (part != null) part.gameObject.SetActive(false);
        }

        private void Break(Vector3 from)
        {
            Done = true;
            Broken++;
            var at = transform.position + Vector3.up * 1.1f;
            if (blocker != null) blocker.enabled = false;
            Sfx3D.ImpactAt(at, Sfx3D.ImpactKind.Heavy, 1.3f);
            FxPools.Puff(at, new Color(0.55f, 0.5f, 0.45f), 16);
            if (visual != null) StartCoroutine(Debris(from));
            switch (kind)
            {
                case Kind.Barrel: Explode(at); break;
                case Kind.Tower: Topple(); break;
                case Kind.Cage: Freed++; if (part != null) StartCoroutine(Leave(part)); break;
                case Kind.SecretWall: Secrets++; SectionRuntime.Say("A HIDDEN ROOM"); break;
            }
            if (piece || kind == Kind.SecretWall) SectionRuntime.Keep(this);
            if (piece) SectionRuntime.TakePiece(label);
            else if (!string.IsNullOrEmpty(label) && kind != Kind.SecretWall) SectionRuntime.Say(label);
            // Anyone close enough to hear it comes looking.
            foreach (var e in EnemyBrain.Active)
                if (e != null && !e.Dead && (e.transform.position - transform.position).sqrMagnitude < 81f) e.Alert();
        }

        private void Explode(Vector3 at)
        {
            Blasts++;
            FxPools.Nova(at);
            FxPools.Embers(at, 26);
            Sfx3D.HitCrush();
            SceneRefs.Rig?.Shake(6f, 0.3f);
            var r2 = blastRadius * blastRadius;
            // Copy: a blast can break another barrel, which walks the list again.
            foreach (var e in new List<EnemyBrain>(EnemyBrain.Active))
            {
                if (e == null || e.Dead || (e.transform.position - transform.position).sqrMagnitude > r2) continue;
                e.TakeHit(blastDamage, transform.position, crush: true);
                BlastHits++;
            }
            var motor = SceneRefs.Motor;
            if (motor != null && (motor.transform.position - transform.position).sqrMagnitude < r2)
                motor.GetComponent<Health>()?.Damage(blastDamage * 0.35f, transform.position);
            foreach (var b in new List<Breakable>(Active))
                if (b != this && !b.Done && b.kind != Kind.Lever && (b.transform.position - transform.position).sqrMagnitude < r2)
                    b.Hit(blastDamage, transform.position);
        }

        private void Topple()
        {
            TowersDown++;
            SceneRefs.Rig?.Shake(5f, 0.35f);
            foreach (var e in new List<EnemyBrain>(EnemyBrain.Active))
            {
                if (e == null || e.Dead) continue;
                var p = e.transform.position;
                if (p.y > deckY - 0.8f && Mathf.Abs(p.x - transform.position.x) < 3.4f)
                    e.TakeHit(e.maxHp * 3f, transform.position, crush: true);
            }
        }

        private IEnumerator Pull()
        {
            Done = true;
            Levers++;
            Sfx3D.Creak(transform.position, 0.8f);
            SectionRuntime.Say(string.IsNullOrEmpty(label) ? "THE GATE OPENS" : label);
            var from = part != null ? part.localRotation : Quaternion.identity;
            var to = from * Quaternion.Euler(0f, 0f, -70f);
            var start = gate != null ? gate.transform.position : Vector3.zero;
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                if (part != null) part.localRotation = Quaternion.Slerp(from, to, Mathf.Min(1f, t * 3f));
                if (gate != null) gate.transform.position = start + Vector3.down * (4.6f * t * t);
                yield return null;
            }
            Sfx3D.ImpactAt(start, Sfx3D.ImpactKind.Heavy, 0.8f);
            if (gate != null) gate.SetActive(false);
        }

        /// <summary>The visual breaks into a handful of chunks thrown away from the hit.</summary>
        private IEnumerator Debris(Vector3 from)
        {
            var bounds = new Bounds(transform.position + Vector3.up, Vector3.one);
            var mat = (Material)null;
            foreach (var r in visual.GetComponentsInChildren<Renderer>())
            {
                bounds.Encapsulate(r.bounds);
                if (mat == null) mat = r.sharedMaterial;
            }
            visual.SetActive(false);
            var away = Mathf.Sign(transform.position.x - from.x);
            if (away == 0f) away = 1f;
            const int n = 7;
            var chunks = new Transform[n];
            var vel = new Vector3[n];
            for (var i = 0; i < n; i++)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(c.GetComponent<Collider>());
                if (mat != null) c.GetComponent<Renderer>().sharedMaterial = mat;
                c.transform.position = bounds.center + new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.6f, 0.8f), 0f) * Mathf.Max(1f, bounds.extents.y);
                c.transform.localScale = Vector3.one * Random.Range(0.2f, 0.45f);
                chunks[i] = c.transform;
                vel[i] = new Vector3(away * Random.Range(1.5f, 5f), Random.Range(3f, 7f), Random.Range(-0.6f, 0.6f));
            }
            var floor = transform.position.y + 0.1f;
            for (var t = 0f; t < 1.3f; t += Time.deltaTime)
            {
                for (var i = 0; i < n; i++)
                {
                    vel[i].y -= 18f * Time.deltaTime;
                    var p = chunks[i].position + vel[i] * Time.deltaTime;
                    if (p.y < floor) { p.y = floor; vel[i] *= 0.4f; vel[i].y = Mathf.Abs(vel[i].y); }
                    chunks[i].position = p;
                    chunks[i].Rotate(vel[i] * 40f * Time.deltaTime);
                    if (t > 0.9f) chunks[i].localScale *= 0.9f;
                }
                yield return null;
            }
            foreach (var c in chunks) Destroy(c.gameObject);
        }

        /// <summary>A freed prisoner walks off the way Renzo came and is gone.</summary>
        private static IEnumerator Leave(Transform who)
        {
            yield return new WaitForSeconds(0.6f);
            for (var t = 0f; t < 1.6f && who != null; t += Time.deltaTime)
            {
                who.position += Vector3.left * 2.6f * Time.deltaTime;
                yield return null;
            }
            if (who != null) who.gameObject.SetActive(false);
        }
    }
}
