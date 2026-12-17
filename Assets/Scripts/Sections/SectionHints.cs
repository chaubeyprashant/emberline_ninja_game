using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Notices when Renzo has stopped getting anywhere in a side level and says what the
    /// thing in front of him wants. Also states the objective once play really starts.
    /// </summary>
    public class SectionHints : MonoBehaviour
    {
        /// <summary>Seconds without progress before a hint, and between hints.</summary>
        private const float Patience = 14f, Again = 12f;

        public static int Shown;
        public static string Last = "";

        private float _best = float.MinValue, _stuck, _tick, _open;
        private bool _told;

        private void Update()
        {
            var gm = SceneRefs.Game;
            var motor = SceneRefs.Motor;
            if (gm == null || motor == null || gm.State != GameManager.Phase.Playing
                || GameManager.CinematicActive || SectionRuntime.ShowResults) return;
            if (!_told && (_open += Time.deltaTime) > 2.5f)
            {
                _told = true;
                SectionRuntime.Say(SectionRuntime.Objective);
            }
            var x = motor.transform.position.x;
            if (x > _best + 2f) { _best = x; _stuck = 0f; return; }
            _stuck += Time.deltaTime;
            if (_stuck < Patience || (_tick -= Time.deltaTime) > 0f) return;
            _tick = 0.5f;
            var hint = For(motor.transform.position);
            if (hint == null) return;
            _tick = Again;
            Shown++;
            Last = hint;
            SectionRuntime.Say(hint);
        }

        /// <summary>The hint for where he stands, or null while he is busy fighting.</summary>
        private static string For(Vector3 p)
        {
            var waiting = false;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e.Unaware || !e.isActiveAndEnabled) continue;
                var d = Mathf.Abs(e.transform.position.x - p.x);
                if (d < 7f) return null;
                if (d < 30f) waiting = true;
            }
            foreach (var b in Breakable.Active)
            {
                if (b == null || b.Done) continue;
                var dx = b.transform.position.x - p.x;
                if (dx < -3f || dx > 9f) continue;
                switch (b.kind)
                {
                    case Breakable.Kind.Lever when b.seal != null: return "WATCH THE FLAMES, THEN STRIKE THE STONES IN THAT ORDER";
                    case Breakable.Kind.Lever: return "STRIKE THE LEVER TO OPEN THE GATE";
                    case Breakable.Kind.Barricade: return "STRIKE THE BARRICADE UNTIL IT BREAKS";
                    case Breakable.Kind.Cage: return "STRIKE THE CAGE TO FREE THE PRISONER";
                    case Breakable.Kind.SecretWall: return "THAT WALL IS CRACKED — STRIKE IT, OR JUMP OVER";
                }
            }
            foreach (var l in FindObjectsByType<SectionLock>(FindObjectsSortMode.None))
                if (l.door != null && l.door.activeSelf && Mathf.Abs(l.transform.position.x - p.x) < 9f)
                    return $"{l.missing}: {SectionRuntime.Pieces} OF {SectionRuntime.PiecesNeeded} — LOOK BACK THE WAY YOU CAME";
            if (waiting) return "FINISH THE FIGHT TO OPEN THE WAY";
            const QueryTriggerInteraction solid = QueryTriggerInteraction.Ignore;
            if (Physics.Raycast(p + Vector3.up * 0.6f, Vector3.right, 3f, Player.TraversalProbe.Mask, solid))
                return "JUMP AT THE LEDGE TO CLIMB IT";
            for (var dx = 1.5f; dx <= 4.5f; dx += 1.5f)
                if (!Physics.Raycast(p + new Vector3(dx, 1f, 0f), Vector3.down, 5f, Player.TraversalProbe.Mask, solid))
                    return "RUN AND JUMP THE GAP — OR WAIT FOR THE PLATFORM";
            return "THE WAY IS TO THE RIGHT";
        }
    }
}
