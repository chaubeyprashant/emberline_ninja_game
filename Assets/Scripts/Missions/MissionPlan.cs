using UnityEngine;

namespace Emberline.Missions
{
    /// <summary>
    /// A whole mission plan: a named sequence of stages with its own environment,
    /// enemy mix and rewards. Adding a mission type is authoring an asset — the
    /// director needs no new code.
    /// </summary>
    [CreateAssetMenu(menuName = "Emberline/Mission Plan")]
    public class MissionPlan : ScriptableObject
    {
        [Header("Identity")]
        public int id = 1;
        public string missionName = "MISSION";
        public string missionType = "ASSAULT";
        [TextArea] public string briefing = "";
        [TextArea] public string debrief = "";
        public bool marsh;

        [Header("Environment")]
        [Tooltip("Starts the mission dark — vision ranges drop for everyone.")]
        public bool nightOverride;
        public bool rain;
        public bool snow;
        public bool fog;

        [Tooltip("Apply this lighting/weather theme when the mission starts, so " +
                 "one arena geometry can be a forest, a mountain pass or a snowfield.")]
        public bool applyTheme;
        public Core.EnvThemeId theme = Core.EnvThemeId.Village;

        [Header("Mission Area")]
        [Tooltip("Radius of the playable area in metres. 0 = use the default (60m).")]
        public float missionRadius;
        /// <summary>No standing markers: the player asks for one with TRACK.</summary>
        public bool quietMarkers;

        [Tooltip("If > 0, the area is an ellipse with this Z radius. 0 = same as missionRadius.")]
        public float missionRadiusZ;

        [Tooltip("Shown on the results screen: why the next mission follows this one.")]
        [TextArea] public string nextReason = "";

        [Tooltip("Where this sits in the journey; shown on the briefing.")]
        public string region = "";

        [Header("Flow")]
        public MissionStage[] stages = System.Array.Empty<MissionStage>();

        [Header("Environmental storytelling")]
        [Tooltip("Placed around the arena edge when the mission starts. The world " +
                 "should say what happened here without anyone narrating it.")]
        public DressingKind[] dressing = System.Array.Empty<DressingKind>();

        [Tooltip("Burn the valley's village down for this mission. Yorune has been " +
                 "ash for ten years and the generated village is a living one.")]
        public bool ruinedVillage;

        [Header("Optional objective")]
        [Tooltip("A condition on the whole mission, not a stage you can skip.")]
        public MissionChallenge challenge = MissionChallenge.None;

        [Tooltip("Seconds, for UnderTime.")]
        public float challengeSeconds = 240f;

        [Tooltip("Shards paid for meeting the condition.")]
        public int challengeShards = 2;

        [Header("Reward")]
        public int baseShards = 2;

        /// <summary>Total non-optional beats — used for objective progress text.</summary>
        public int RequiredStages
        {
            get
            {
                var n = 0;
                foreach (var s in stages) if (!s.optional) n++;
                return n;
            }
        }
    }
}
