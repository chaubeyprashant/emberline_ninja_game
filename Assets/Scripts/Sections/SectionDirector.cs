using System.Collections;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// One per side-scroll scene. Puts Renzo at the start (or at the last
    /// checkpoint after a retry), starts the section in side-scroll, and ends it
    /// when an exit trigger asks: banner, a moment, then back to the menu.
    /// Section progress is never written to the story save.
    /// </summary>
    public class SectionDirector : MonoBehaviour
    {
        public static SectionDirector Instance { get; private set; }

        public Vector3 spawn;
        public SectionRail startRail;
        public bool startSideScroll = true;
        public float spawnYaw = 90f;

        public string outroBeat = "";

        private bool _done;
        private Coroutine _speaking;

        public void Speak(string beatId)
        {
            var beat = Resources.Load<Story.StoryBeat>("Story/" + beatId);
            if (beat == null) return;
            if (_speaking != null) StopCoroutine(_speaking);
            _speaking = StartCoroutine(Missions.MissionDirector.Lines(beat));
        }

        private void Awake()
        {
            Instance = this;
            SideScroll.Reset();   // nothing carried over from the last scene
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start()
        {
            var at = SectionRuntime.Checkpoint ?? spawn;
            if (SectionRuntime.Checkpoint == null) SectionRuntime.Checkpoint = spawn;
            SectionRuntime.Place(at);
            Core.SceneRefs.Motor?.SetFacing(Quaternion.Euler(0f, spawnYaw, 0f) * Vector3.forward);
            if (startSideScroll && startRail != null)
            {
                SideScroll.Enter(startRail, 0.01f);
                SideScroll.Weight = 1f;   // already in the picture on the first frame
            }
            if (at == spawn) StartCoroutine(Opening());
        }

        private IEnumerator Opening()
        {
            // The game manager may start after this: wait until play, then ask which section it is.
            while (Core.SceneRefs.Game == null || Core.SceneRefs.Game.State != GameManager.Phase.Playing) yield return null;
            var open = SectionRuntime.Current != null ? SectionRuntime.Current.openBeat : "";
            if (!string.IsNullOrEmpty(open)) Stage(open);
        }

        /// <summary>Tags an actor so a story shot can frame it by name.</summary>
        public static void Tag(Component actor, string castName)
        {
            if (actor == null) return;
            var m = actor.GetComponent<Story.CastMember>();
            if (m == null) m = actor.gameObject.AddComponent<Story.CastMember>();
            m.castName = castName;
        }

        /// <summary>
        /// Plays a beat as a staged scene: letterbox, shots on the people speaking,
        /// no harm while it runs. False when there is no such beat.
        /// </summary>
        public bool Stage(string beatId)
        {
            var beat = Resources.Load<Story.StoryBeat>("Story/" + beatId);
            if (beat == null) return false;
            if (_speaking != null) StopCoroutine(_speaking);
            var motor = Core.SceneRefs.Motor;
            Tag(motor, "RENZO");
            var hp = motor != null ? motor.GetComponent<Core.Health>() : null;
            if (hp != null) hp.InvulnerableTimer = Mathf.Max(hp.InvulnerableTimer, beat.Duration + 3f);
            Core.EmberInput.ResetHeld();
            StagedScenes++;
            Story.CastStandIn.EnsureFor(beat);   // anyone the scene lacks stands in for the shot
            Story.CinematicDirector.Play(beat, Core.SceneRefs.Game, Core.SceneRefs.Rig, Story.CastStandIn.ReleaseAll);
            return true;
        }

        /// <summary>Scenes staged since launch (read by the checks).</summary>
        public static int StagedScenes;

        /// <summary>The blow that ends a boss: a moment of slow motion, then his last words as a scene.</summary>
        public void Finish(string beatId) => StartCoroutine(Finisher(beatId));

        private IEnumerator Finisher(string beatId)
        {
            Core.SceneRefs.Rig?.Shake(12f, 0.5f);
            if (Time.timeScale > 0f)
            {
                Time.timeScale = 0.3f;
                yield return new WaitForSecondsRealtime(1.1f);
                if (Time.timeScale > 0f) Time.timeScale = 1f;
            }
            if (!Stage(beatId)) Speak(beatId);
        }

        public void Complete(string banner)
        {
            if (_done) return;
            _done = true;
            SaveStory();
            SectionRuntime.Objective = "SECTION COMPLETE";
            SectionRuntime.Say(banner);
            Core.Sfx3D.Win();
            StartCoroutine(Leave());
        }

        /// <summary>A story mission won as a level counts exactly as it did in the valley.</summary>
        private static void SaveStory()
        {
            var i = SectionRuntime.StoryIndex;
            if (i < 0 || i >= Core.Session.Story.Length) { SectionRuntime.Rate(-1); return; }
            var level = Core.Session.Story[i];
            var stars = SectionRuntime.Rate(level.id);
            Core.Session.SaveStars(level.id, stars);
            Core.Session.StoryUnlocked = level.id + 1;
            Core.SkillTree.Shards += stars == 3 ? 3 : stars == 2 ? 2 : 1;
            Core.MonetizationManager.Instance.OnMissionComplete();
        }

        private IEnumerator Leave()
        {
            if (SectionRuntime.Current != null && SectionRuntime.Current.results)
            {
                // The ending: no more harm, the camera closes on Renzo, his
                // last lines play, then the results.
                var motor = Core.SceneRefs.Motor;
                var hp = motor != null ? motor.GetComponent<Core.Health>() : null;
                if (hp != null) hp.InvulnerableTimer = 999f;
                Core.EmberInput.ResetHeld();
                if (motor != null) SideScrollCamera.Focus(motor.transform.position, 30f, 6f);
                var beat = Resources.Load<Story.StoryBeat>("Story/" + outroBeat);
                if (beat != null && SectionRuntime.Current.stagedEnd && Stage(outroBeat))
                {
                    while (Story.CinematicDirector.Active != null) yield return null;
                }
                else if (beat != null)
                {
                    if (_speaking != null) StopCoroutine(_speaking);
                    yield return Missions.MissionDirector.Lines(beat);
                }
                else yield return new WaitForSeconds(3f);
                SectionRuntime.ShowResults = true;
                yield break;
            }
            yield return new WaitForSecondsRealtime(3f);
            // The pilot's arrival leads straight into the mission.
            if (SectionRuntime.Current != null && SectionRuntime.Current.id == 4) Core.SceneRefs.Game?.LaunchPilot();
            else Core.SceneRefs.Game?.OpenMenu();
        }
    }
}
