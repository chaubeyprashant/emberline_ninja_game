using UnityEngine;
namespace Emberline.Sections
{
    /// <summary>The playable sections: scene, name and what the player is told to do.</summary>
    public static class SectionDefs
    {
        public class Def
        {
            public int id;
            public string title, blurb, scene, objective;
            /// <summary>Set when the card starts a rebuilt mission directly.</summary>
            public string pilot;
            public int pilotId, level;
            /// <summary>Ends with a closing scene and a results card.</summary>
            public bool results, hidden;
            /// <summary>Story beat staged as a cinematic when the mission opens.</summary>
            public string openBeat = "";
            /// <summary>The ending beat plays as a cinematic too.</summary>
            public bool stagedEnd;
        }

        public static readonly Def[] All =
        {
            new() { id = 18, hidden = true, results = true, title = "THE SUPPLY ROUTE", scene = "Side_Supply", openBeat = "supply_open", stagedEnd = true, objective = "FOLLOW THE WAGONS AND BURN ONE" },
            new() { id = 19, hidden = true, results = true, title = "SILENT CARGO", scene = "Side_Cargo", openBeat = "cargo_open", stagedEnd = true, objective = "REACH THE CARGO WITHOUT WAKING THE ROAD" },
            new() { id = 20, hidden = true, results = true, title = "THE BROKEN VILLAGE", scene = "Side_Ashfall", openBeat = "ashfall_open", stagedEnd = true, objective = "SEARCH ASHFALL" },
            new() { id = 21, hidden = true, results = true, title = "THE SURVIVOR", scene = "Side_Survivor", openBeat = "survivor_cellar", stagedEnd = true, objective = "GET OUT AND HOLD THE ROAD" },
            new() { id = 22, hidden = true, results = true, title = "HIDDEN ROAD", scene = "Side_Hidden", openBeat = "road_open", stagedEnd = true, objective = "FOLLOW THE HIDDEN ROAD TO THE TOWER" },
            new() { id = 23, hidden = true, results = true, title = "WATCHFIRE", scene = "Side_Watchfire", openBeat = "watch_open", stagedEnd = true, objective = "TAKE THE WATCHTOWER AND HOLD IT" },
            new() { id = 24, hidden = true, results = true, title = "THE MESSENGER", scene = "Side_Messenger", openBeat = "messenger_open", stagedEnd = true, objective = "RUN THE MESSENGER DOWN" },
            new() { id = 25, hidden = true, results = true, title = "DEAD LETTER", scene = "Side_Letter", openBeat = "letter_open", stagedEnd = true, objective = "FIND THE THREE PIECES OF THE KEY" },
            new() { id = 26, hidden = true, results = true, title = "THE DAUGHTER", scene = "Side_Daughter", openBeat = "daughter_open", stagedEnd = true, objective = "REACH THE ROLLS, THEN GET OUT" },
            new() { id = 27, hidden = true, results = true, title = "THE SECOND LANTERN", scene = "Side_Lantern2", openBeat = "lantern2_open", stagedEnd = true, objective = "LIGHT THE TOWERS AND BREAK THE SQUAD" },
            new() { id = 28, hidden = true, results = true, title = "THE HUNTER", scene = "Side_Hunter", openBeat = "hunter_open", stagedEnd = true, objective = "GET OUT OF ITS GROUND" },
            new() { id = 29, hidden = true, results = true, title = "NO FOOTPRINTS", scene = "Side_Footprints", openBeat = "nofoot_open", stagedEnd = true, objective = "CROSS THE CAMP UNSEEN" },
            new() { id = 30, hidden = true, results = true, title = "BLOOD ON SNOW", scene = "Side_Snow", openBeat = "snow_open", stagedEnd = true, objective = "READ THE CLEARING" },
            new() { id = 31, hidden = true, results = true, title = "THE THREE BLADES", scene = "Side_Blades", openBeat = "blades_open", stagedEnd = true, objective = "DEFEAT THE THREE BLADES" },
            new() { id = 32, hidden = true, results = true, title = "THE SILENT CAMP", scene = "Side_Camp", openBeat = "camp_open", stagedEnd = true, objective = "SET THREE FIRES AND LEAVE" },
            new() { id = 33, hidden = true, results = true, title = "THE BLIND PATH", scene = "Side_Blind", openBeat = "blind_open", stagedEnd = true, objective = "FOLLOW THE THREAD THROUGH THE FOG" },
            new() { id = 34, hidden = true, results = true, title = "THE RED THREAD", scene = "Side_Thread", openBeat = "redthread_open", stagedEnd = true, objective = "FOLLOW THE RED THREAD" },
            new() { id = 35, hidden = true, results = true, title = "THE DECOY", scene = "Side_Decoy", openBeat = "decoy_open", stagedEnd = true, objective = "REACH THE PEN" },
            new() { id = 36, hidden = true, results = true, title = "THE HUNTER'S TRAP", scene = "Side_Trap", openBeat = "trap_open", stagedEnd = true, objective = "SURVIVE UNTIL THERE IS A WAY OUT" },
            new() { id = 37, hidden = true, results = true, title = "PALE SHADE", scene = "Side_Shade", openBeat = "shade_open", stagedEnd = true, objective = "DEFEAT THE PALE SHADE" },
            new() { id = 38, hidden = true, results = true, title = "THE FORTRESS ROAD", scene = "Side_FortressRoad", openBeat = "road31_open", stagedEnd = true, objective = "TAKE THE FORTRESS ROAD" },
            new() { id = 39, hidden = true, results = true, title = "PRISONER WAGONS", scene = "Side_Wagons", openBeat = "wagons_open", stagedEnd = true, objective = "RUN THE WAGONS DOWN" },
            new() { id = 40, hidden = true, results = true, title = "BROKEN CHAINS", scene = "Side_Chains", openBeat = "chains_open", stagedEnd = true, objective = "OPEN BOTH PENS AND BURN THE CAMP" },
            new() { id = 41, hidden = true, results = true, title = "THE EXECUTION GROUND", scene = "Side_Execution", openBeat = "exec_open", stagedEnd = true, objective = "REACH THE PLATFORM IN TIME" },
            new() { id = 42, hidden = true, results = true, title = "GORO'S ARMY", scene = "Side_Army", openBeat = "army_open", stagedEnd = true, objective = "BREAK THE FORMATION" },
            new() { id = 43, hidden = true, results = true, title = "THE BLACKSMITH", scene = "Side_Blacksmith", openBeat = "smith_open", stagedEnd = true, objective = "GET THE SMITH OUT" },
            new() { id = 44, hidden = true, results = true, title = "THE SIEGE", scene = "Side_Siege", openBeat = "siege_open", stagedEnd = true, objective = "HOLD THE THREE GATES" },
            new() { id = 45, hidden = true, results = true, title = "THE HUNTER RETURNS", scene = "Side_GoroHunt", openBeat = "hunt_open", stagedEnd = true, objective = "OUTRUN GORO" },
            new() { id = 46, hidden = true, results = true, title = "THE MOUNTAIN GATE", scene = "Side_Gate", openBeat = "gate_open", stagedEnd = true, objective = "BURN THE GATE AND TAKE IT" },
            new() { id = 47, hidden = true, results = true, title = "GORO'S END", scene = "Side_GoroEnd", openBeat = "goro_open", stagedEnd = true, objective = "END IT" },
            new() { id = 48, hidden = true, results = true, title = "THE DROWNED ROAD", scene = "Side_Drowned", openBeat = "road41_open", stagedEnd = true, objective = "CROSS BEFORE THE TIDE CLOSES" },
            new() { id = 49, hidden = true, results = true, title = "VOICES IN THE FOG", scene = "Side_Voices", openBeat = "fog_open", stagedEnd = true, objective = "FIND THE THREE VOICES" },
            new() { id = 50, hidden = true, results = true, title = "THE SUNKEN CAMP", scene = "Side_Sunken", openBeat = "sunken_open", stagedEnd = true, objective = "SEARCH THE SUNKEN CAMP" },
            new() { id = 51, hidden = true, results = true, title = "MARSH HUNTERS", scene = "Side_Hunters", openBeat = "hunters_open", stagedEnd = true, objective = "SURVIVE THE AMBUSH" },
            new() { id = 52, hidden = true, results = true, title = "THE MISSING PATROL", scene = "Side_Patrol", openBeat = "patrol_open", stagedEnd = true, objective = "FIND THE LOST PATROL" },
            new() { id = 53, hidden = true, results = true, title = "THE REED VILLAGE", scene = "Side_Reeds", openBeat = "reed_open", stagedEnd = true, objective = "EARN THE VILLAGE" },
            new() { id = 54, hidden = true, results = true, title = "THE OLD GUIDE", scene = "Side_Guide", openBeat = "guide_open", stagedEnd = true, objective = "GET NIRE TO THE TEMPLE STAIR" },
            new() { id = 55, hidden = true, results = true, title = "BENEATH THE WATER", scene = "Side_Ruin", openBeat = "ruin_open", stagedEnd = true, objective = "OUTRUN THE FLOOD" },
            new() { id = 56, hidden = true, results = true, title = "THE SEAL CHAMBER", scene = "Side_Chamber", openBeat = "chamber_open", stagedEnd = true, objective = "FIND THE FIRST KEY" },
            new() { id = 57, hidden = true, results = true, title = "THE FIRST KEY", scene = "Side_Key", openBeat = "key_open", stagedEnd = true, objective = "ESCAPE WITH THE KEY" },
            new() { id = 58, hidden = true, results = true, title = "FATHER'S JOURNAL", scene = "Side_Journal", openBeat = "journal_open", stagedEnd = true, objective = "FIND THE TORN PAGES" },
            new() { id = 59, hidden = true, results = true, title = "THE LAST NIGHT", scene = "Side_LastNight", openBeat = "lastnight_open", stagedEnd = true, objective = "WALK YORUNE ONE LAST EVENING" },
            new() { id = 60, hidden = true, results = true, title = "THE BURNING VILLAGE", scene = "Side_Burning", openBeat = "burning_open", stagedEnd = true, objective = "REACH FATHER'S DOOR" },
            new() { id = 61, hidden = true, results = true, title = "THE SWORDMASTER", scene = "Side_Sword", openBeat = "sword_open", stagedEnd = true, objective = "HOLD THE DOOR" },
            new() { id = 62, hidden = true, results = true, title = "MOTHER'S CHOICE", scene = "Side_Mother", openBeat = "mother_open", stagedEnd = true, objective = "LEAD THE LANTERN LINE OUT" },
            new() { id = 63, hidden = true, results = true, title = "AIKO", scene = "Side_Aiko", openBeat = "aiko_open", stagedEnd = true, objective = "ESCAPE AS SHE DID" },
            new() { id = 64, hidden = true, results = true, title = "THE PRISONER", scene = "Side_PrisonWing", openBeat = "prisoner_open", stagedEnd = true, objective = "FIND AIKO'S CELL" },
            new() { id = 65, hidden = true, results = true, title = "THE SECOND KEY", scene = "Side_SecondKey", openBeat = "second_open", stagedEnd = true, objective = "RECOVER THE SECOND KEY" },
            new() { id = 66, hidden = true, results = true, title = "THE DROWNED GUARDIAN", scene = "Side_Guardian", openBeat = "guardian_open", stagedEnd = true, objective = "END ITS WATCH" },
            new() { id = 67, hidden = true, results = true, title = "THE TRUTH BENEATH YORUNE", scene = "Side_Truth", openBeat = "truth_open", stagedEnd = true, objective = "READ WHAT FATHER LEFT" },
            new() { id = 68, hidden = true, results = true, title = "THE BLACK BLADE", scene = "Side_Blade", openBeat = "blade_open", stagedEnd = true, objective = "FOLLOW JIN OVER THE ROOFS" },
            new() { id = 69, hidden = true, results = true, title = "THE PURSUIT", scene = "Side_Pursuit", openBeat = "pursuit_open", stagedEnd = true, objective = "KEEP JIN IN SIGHT" },
            new() { id = 70, hidden = true, results = true, title = "NO HONOR", scene = "Side_NoHonor", openBeat = "nohonor_open", stagedEnd = true, objective = "SURVIVE THE RING" },
            new() { id = 71, hidden = true, results = true, title = "THE FALLEN SOLDIER", scene = "Side_Fallen", openBeat = "fallen_open", stagedEnd = true, objective = "LEARN WHO JIN WAS" },
            new() { id = 72, hidden = true, results = true, title = "KUROGANE'S MEN", scene = "Side_Men", openBeat = "men_open", stagedEnd = true, objective = "BREAK JIN'S UNIT" },
            new() { id = 73, hidden = true, results = true, title = "THE DUELIST", scene = "Side_Duelist", openBeat = "duelist_open", stagedEnd = true, objective = "WIN THE DUEL" },
            new() { id = 74, hidden = true, results = true, title = "THE BROKEN MASK", scene = "Side_Mask", openBeat = "mask_open", stagedEnd = true, objective = "SAVE JIN'S HOUSE" },
            new() { id = 75, hidden = true, results = true, title = "THE CONFESSION", scene = "Side_Confession", openBeat = "confess_refused", stagedEnd = true, objective = "SURVIVE THE MEETING" },
            new() { id = 76, hidden = true, results = true, title = "LAST WARNING", scene = "Side_Warning", openBeat = "warning_nire", stagedEnd = true, objective = "HOLD THE CASTLE STEPS" },
            new() { id = 77, hidden = true, results = true, title = "KUROGANE", scene = "Side_Kurogane", openBeat = "kurogane_open", stagedEnd = true, objective = "THE LAST EXCHANGE" },
            new() { id = 14, hidden = true, results = true, title = "THE BROKEN HOUSE", scene = "Side_Broken", objective = "THE BROKEN HOUSE" },
            new() { id = 15, hidden = true, results = true, title = "FATHER'S MARK", scene = "Side_Mark", objective = "FATHER'S MARK" },
            new() { id = 16, hidden = true, results = true, title = "THE GIRL IN RED", scene = "Side_Red", objective = "THE GIRL IN RED" },
            new() { id = 17, hidden = true, results = true, title = "THE SERPENT", scene = "Side_Serpent", objective = "THE SERPENT" },
            new() { id = 13, hidden = true, results = true, title = "THE HOUSE OF KAWAI", scene = "Side_Kawai",
                blurb = "The old road passes a house the Kurogawa name still opens.", objective = "SEARCH THE HOUSE OF KAWAI" },
            new() { id = 12, hidden = true, results = true, title = "THE TOLL-CAPTAIN", scene = "Side_Toll", openBeat = "toll_open",
                blurb = "Goro keeps a road, and a road can be walked to.", objective = "TAKE THE TOLL ROAD TO ITS CAPTAIN" },
            new() { id = 11, hidden = true, results = true, title = "THE LANTERNS", scene = "Side_Lanterns",
                blurb = "The lights answer each other along the ridge.", objective = "FOLLOW THE LANTERNS" },
            new() { id = 10, hidden = true, results = true, title = "RED THREAD", scene = "Side_RedThread",
                blurb = "The red mark leads out of Yorune.", objective = "FOLLOW THE RED MARK" },
            new() { id = 9, hidden = true, results = true, title = "ASHES", scene = "Side_Ashes",
                blurb = "Renzo comes home to Yorune.", objective = "CROSS WHAT IS LEFT OF YORUNE" },
            new() { id = 6, title = "A · FOREST JOURNEY", scene = "Side_Forest", results = true,
                blurb = "The Silent Forest as one long level: jumps, climbs, a patrol, ambushes and the toll-captain.",
                objective = "CROSS THE SILENT FOREST" },
            new() { id = 7, title = "B · FORTRESS", scene = "Side_Fortress", results = true,
                blurb = "The Silent Gate: slip past patrols, take the high walk, cross the traps.",
                objective = "GET THROUGH THE SILENT GATE" },
            new() { id = 8, title = "C · MOUNTAIN ESCAPE", scene = "Side_Mountain", results = true,
                blurb = "The Avalanche: run the collapsing path with the mountain coming down behind you.",
                objective = "OUTRUN THE AVALANCHE" },
        };

        /// <summary>The side-scrolling level that plays a story mission, or 0 for none yet.</summary>
        public static int ForStory(int levelId)
        {
            var mode = Campaign.GameplayMode.Auto;
            foreach (var m in Emberline.Campaign.Campaign.Missions)
                if (m.id == levelId) { mode = m.mode; break; }
            if (mode == Campaign.GameplayMode.Battle3D) return 0;
            var side = SideLevel(levelId);
            if (side == 0 && mode == Campaign.GameplayMode.SideScroll)
                Debug.LogWarning($"[Sections] mission {levelId} asks for side-scroll but has no level; playing it in 3D");
            return side;
        }

        private static int SideLevel(int levelId) => levelId switch
        {
            1 => 9,    // ASHES
            2 => 10,   // RED THREAD
            3 => 11,   // THE LANTERNS
            5 => 12,   // THE TOLL-CAPTAIN
            6 => 13,   // THE HOUSE OF KAWAI
            7 => 14,   // THE BROKEN HOUSE
            8 => 15,   // FATHER'S MARK
            9 => 16,   // THE GIRL IN RED
            10 => 17,   // THE SERPENT
            4 => 6,    // THE SILENT FOREST
            11 => 18,  // THE SUPPLY ROUTE
            12 => 19,  // SILENT CARGO
            13 => 20,  // THE BROKEN VILLAGE
            14 => 21,  // THE SURVIVOR
            15 => 22,  // HIDDEN ROAD
            16 => 23,  // WATCHFIRE
            17 => 24,  // THE MESSENGER
            18 => 25,  // DEAD LETTER
            19 => 26,  // THE DAUGHTER
            20 => 27,  // THE SECOND LANTERN
            21 => 28,  // THE HUNTER
            22 => 29,  // NO FOOTPRINTS
            23 => 30,  // BLOOD ON SNOW
            24 => 31,  // THE THREE BLADES
            25 => 32,  // THE SILENT CAMP
            26 => 33,  // THE BLIND PATH
            27 => 34,  // THE RED THREAD
            28 => 35,  // THE DECOY
            29 => 36,  // THE HUNTER'S TRAP
            30 => 37,  // PALE SHADE
            31 => 38,  // THE FORTRESS ROAD
            32 => 39,  // PRISONER WAGONS
            33 => 40,  // BROKEN CHAINS
            34 => 41,  // THE EXECUTION GROUND
            35 => 42,  // GORO'S ARMY
            36 => 43,  // THE BLACKSMITH
            37 => 44,  // THE SIEGE
            38 => 45,  // THE HUNTER RETURNS
            39 => 46,  // THE MOUNTAIN GATE
            40 => 47,  // GORO'S END
            41 => 48,  // THE DROWNED ROAD
            42 => 49,  // VOICES IN THE FOG
            43 => 50,  // THE SUNKEN CAMP
            44 => 51,  // MARSH HUNTERS
            45 => 52,  // THE MISSING PATROL
            46 => 53,  // THE REED VILLAGE
            47 => 54,  // THE OLD GUIDE
            48 => 55,  // BENEATH THE WATER
            49 => 56,  // THE SEAL CHAMBER
            50 => 57,  // THE FIRST KEY
            51 => 58,  // FATHER'S JOURNAL
            52 => 59,  // THE LAST NIGHT
            53 => 60,  // THE BURNING VILLAGE
            54 => 61,  // THE SWORDMASTER
            55 => 62,  // MOTHER'S CHOICE
            56 => 63,  // AIKO
            57 => 64,  // THE PRISONER
            58 => 65,  // THE SECOND KEY
            59 => 66,  // THE DROWNED GUARDIAN
            60 => 67,  // THE TRUTH BENEATH YORUNE
            61 => 68,  // THE BLACK BLADE
            62 => 69,  // THE PURSUIT
            63 => 70,  // NO HONOR
            64 => 71,  // THE FALLEN SOLDIER
            65 => 72,  // KUROGANE'S MEN
            66 => 73,  // THE DUELIST
            67 => 74,  // THE BROKEN MASK
            68 => 75,  // THE CONFESSION
            69 => 76,  // LAST WARNING
            70 => 77,  // KUROGANE
            73 => 8,   // THE AVALANCHE
            75 => 7,   // THE SILENT GATE
            _ => 0,
        };

        public static Def Get(int id)
        {
            foreach (var d in All) if (d.id == id) return d;
            return All[0];
        }
    }
}
