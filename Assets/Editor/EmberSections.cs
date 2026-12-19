using System.Collections.Generic;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.Sections;
using UnityEditor;
using UnityEngine;

namespace Emberline.EditorTools
{
    /// <summary>
    /// Builds the two side-scrolling prototype scenes (the third prototype runs
    /// in the valley scene, see <see cref="BossRoadDirector"/>). Everything is
    /// laid out along a straight rail on +X: a layout is a list of slabs, ramps,
    /// hazards, triggers and props, and the builder keeps the three things that
    /// must agree in step: the colliders Renzo stands on, the floor spans the
    /// enemies read, and the gaps the jumps are checked against.
    ///
    /// <para>
    /// Jump numbers (PlayerLocomotion: 9.5 m/s up, gravity 25, run 6.5 m/s):
    /// about 4.9 m of distance and 1.8 m of height. Every gap here is 3.2 m or
    /// less and every step up is 1.4 m or less; taller faces (2.5 to 3.6 m) are
    /// grabs the traversal motor already performs.
    /// </para>
    /// </summary>
    public static class EmberSections
    {
        public const string SideAshes = "Assets/Scenes/Side_Ashes.unity";
        public const string SideRedThread = "Assets/Scenes/Side_RedThread.unity";
        public const string SideLanterns = "Assets/Scenes/Side_Lanterns.unity";
        public const string SideToll = "Assets/Scenes/Side_Toll.unity";
        public const string SideKawai = "Assets/Scenes/Side_Kawai.unity";
        public const string SideBroken = "Assets/Scenes/Side_Broken.unity";
        public const string SideMark = "Assets/Scenes/Side_Mark.unity";
        public const string SideRed = "Assets/Scenes/Side_Red.unity";
        public const string SideSerpent = "Assets/Scenes/Side_Serpent.unity";
        public const string SideSupply = "Assets/Scenes/Side_Supply.unity";
        public const string SideCargo = "Assets/Scenes/Side_Cargo.unity";
        public const string SideAshfall = "Assets/Scenes/Side_Ashfall.unity";
        public const string SideSurvivor = "Assets/Scenes/Side_Survivor.unity";
        public const string SideHidden = "Assets/Scenes/Side_Hidden.unity";
        public const string SideWatchfire = "Assets/Scenes/Side_Watchfire.unity";
        public const string SideMessenger = "Assets/Scenes/Side_Messenger.unity";
        public const string SideLetter = "Assets/Scenes/Side_Letter.unity";
        public const string SideDaughter = "Assets/Scenes/Side_Daughter.unity";
        public const string SideLantern2 = "Assets/Scenes/Side_Lantern2.unity";
        public const string SideHunter = "Assets/Scenes/Side_Hunter.unity";
        public const string SideFootprints = "Assets/Scenes/Side_Footprints.unity";
        public const string SideSnow = "Assets/Scenes/Side_Snow.unity";
        public const string SideBlades = "Assets/Scenes/Side_Blades.unity";
        public const string SideCamp = "Assets/Scenes/Side_Camp.unity";
        public const string SideBlind = "Assets/Scenes/Side_Blind.unity";
        public const string SideThread = "Assets/Scenes/Side_Thread.unity";
        public const string SideDecoy = "Assets/Scenes/Side_Decoy.unity";
        public const string SideTrap = "Assets/Scenes/Side_Trap.unity";
        public const string SideShade = "Assets/Scenes/Side_Shade.unity";
        public const string SideFortressRoad = "Assets/Scenes/Side_FortressRoad.unity";
        public const string SideWagons = "Assets/Scenes/Side_Wagons.unity";
        public const string SideChains = "Assets/Scenes/Side_Chains.unity";
        public const string SideExecution = "Assets/Scenes/Side_Execution.unity";
        public const string SideArmy = "Assets/Scenes/Side_Army.unity";
        public const string SideBlacksmith = "Assets/Scenes/Side_Blacksmith.unity";
        public const string SideSiege = "Assets/Scenes/Side_Siege.unity";
        public const string SideGoroHunt = "Assets/Scenes/Side_GoroHunt.unity";
        public const string SideGate = "Assets/Scenes/Side_Gate.unity";
        public const string SideGoroEnd = "Assets/Scenes/Side_GoroEnd.unity";
        public const string SideDrowned = "Assets/Scenes/Side_Drowned.unity";
        public const string SideVoices = "Assets/Scenes/Side_Voices.unity";
        public const string SideSunken = "Assets/Scenes/Side_Sunken.unity";
        public const string SideHunters = "Assets/Scenes/Side_Hunters.unity";
        public const string SidePatrol = "Assets/Scenes/Side_Patrol.unity";
        public const string SideReeds = "Assets/Scenes/Side_Reeds.unity";
        public const string SideGuide = "Assets/Scenes/Side_Guide.unity";
        public const string SideRuin = "Assets/Scenes/Side_Ruin.unity";
        public const string SideChamber = "Assets/Scenes/Side_Chamber.unity";
        public const string SideKey = "Assets/Scenes/Side_Key.unity";
        public const string SideJournal = "Assets/Scenes/Side_Journal.unity";
        public const string SideLastNight = "Assets/Scenes/Side_LastNight.unity";
        public const string SideBurning = "Assets/Scenes/Side_Burning.unity";
        public const string SideSword = "Assets/Scenes/Side_Sword.unity";
        public const string SideMother = "Assets/Scenes/Side_Mother.unity";
        public const string SideAiko = "Assets/Scenes/Side_Aiko.unity";
        public const string SidePrisonWing = "Assets/Scenes/Side_PrisonWing.unity";
        public const string SideSecondKey = "Assets/Scenes/Side_SecondKey.unity";
        public const string SideGuardian = "Assets/Scenes/Side_Guardian.unity";
        public const string SideTruth = "Assets/Scenes/Side_Truth.unity";
        public const string SideBlade = "Assets/Scenes/Side_Blade.unity";
        public const string SidePursuit = "Assets/Scenes/Side_Pursuit.unity";
        public const string SideNoHonor = "Assets/Scenes/Side_NoHonor.unity";
        public const string SideFallen = "Assets/Scenes/Side_Fallen.unity";
        public const string SideMen = "Assets/Scenes/Side_Men.unity";
        public const string SideDuelist = "Assets/Scenes/Side_Duelist.unity";
        public const string SideMask = "Assets/Scenes/Side_Mask.unity";
        public const string SideConfession = "Assets/Scenes/Side_Confession.unity";
        public const string SideWarning = "Assets/Scenes/Side_Warning.unity";
        public const string SideKurogane = "Assets/Scenes/Side_Kurogane.unity";
        public const string SideMountainRoad = "Assets/Scenes/Side_MountainRoad.unity";
        public const string SideFrozenCamp = "Assets/Scenes/Side_FrozenCamp.unity";
        public const string SideOuterWall = "Assets/Scenes/Side_OuterWall.unity";
        public const string SidePrisonTower = "Assets/Scenes/Side_PrisonTower.unity";
        public const string SideEmptyCell = "Assets/Scenes/Side_EmptyCell.unity";
        public const string SideIronGuard = "Assets/Scenes/Side_IronGuard.unity";
        public const string SideInnerGate = "Assets/Scenes/Side_InnerGate.unity";
        public const string SideWarlordsHall = "Assets/Scenes/Side_WarlordsHall.unity";
        public const string SideYouCame = "Assets/Scenes/Side_YouCame.unity";
        public const string SideLongNight = "Assets/Scenes/Side_LongNight.unity";
        public const string SideAikoEscape = "Assets/Scenes/Side_AikoEscape.unity";
        public const string SideTheBetrayal = "Assets/Scenes/Side_TheBetrayal.unity";
        public const string SideSealsDoor = "Assets/Scenes/Side_SealsDoor.unity";
        public const string SideFathersFinalMessage = "Assets/Scenes/Side_FathersFinalMessage.unity";
        public const string SideMeaningOfTheSeal = "Assets/Scenes/Side_MeaningOfTheSeal.unity";
        public const string SideKagehirasTruth = "Assets/Scenes/Side_KagehirasTruth.unity";
        public const string SideFinalMarch = "Assets/Scenes/Side_FinalMarch.unity";
        public const string SideDoorOpens = "Assets/Scenes/Side_DoorOpens.unity";
        public const string SideBurningFortress = "Assets/Scenes/Side_BurningFortress.unity";
        public const string SideLastArmy = "Assets/Scenes/Side_LastArmy.unity";
        public const string SideSummitRoad = "Assets/Scenes/Side_SummitRoad.unity";
        public const string SideFinalGuard = "Assets/Scenes/Side_FinalGuard.unity";
        public const string SideSerpentsShadow = "Assets/Scenes/Side_SerpentsShadow.unity";
        public const string SideNoWayBack = "Assets/Scenes/Side_NoWayBack.unity";
        public const string SideFatherAndSon = "Assets/Scenes/Side_FatherAndSon.unity";
        public const string SideBlackSeal = "Assets/Scenes/Side_BlackSeal.unity";
        public const string SideKagachiEnd = "Assets/Scenes/Side_KagachiEnd.unity";
        public const string SideEmberlineDawn = "Assets/Scenes/Side_EmberlineDawn.unity";
        public const string SideSquads = "Assets/Scenes/Side_Squads.unity";
        public const string SideHazards = "Assets/Scenes/Side_Hazards.unity";
        public const string SideTrial = "Assets/Scenes/Side_Trial.unity";
        public const string SideProving = "Assets/Scenes/Side_Proving.unity";
        public const string SideForest = "Assets/Scenes/Side_Forest.unity";
        public const string SideFortress = "Assets/Scenes/Side_Fortress.unity";
        public const string SideMountain = "Assets/Scenes/Side_Mountain.unity";

        private const float MaxGap = 3.4f, MaxStep = 1.45f;

        /// <summary>Scenes to rebuild when only some levels changed; null rebuilds them all.</summary>
        private static HashSet<string> _only;

        /// <summary>Batch mode: rebuild only the scenes named after -scenes (comma-separated, e.g. Side_Red,Side_Snow).</summary>
        public static void BuildSome()
        {
            var a = System.Environment.GetCommandLineArgs();
            var i = System.Array.IndexOf(a, "-scenes");
            _only = i >= 0 && i + 1 < a.Length ? new HashSet<string>(a[i + 1].Split(',')) : null;
            EmberCharacterFactory.EnsureGait();
            try { BuildAll(); } finally { _only = null; }
        }

        private static void Build(string path, EnvThemeId theme, System.Func<Transform, Vector3> level)
        {
            if (_only != null && !_only.Contains(System.IO.Path.GetFileNameWithoutExtension(path))) return;
            EmberlineBootstrap.BuildSectionScene(path, theme, level);
        }

        [MenuItem("Emberline/Build Sections")]
        public static void BuildAll()
        {
            Build(SideAshes, EnvThemeId.BurningVillage, Ashes);
            Build(SideRedThread, EnvThemeId.Village, RedThread);
            Build(SideLanterns, EnvThemeId.RainyBattlefield, Lanterns);
            Build(SideToll, EnvThemeId.Forest, TollRoad);
            Build(SideKawai, EnvThemeId.Temple, HouseOfKawai);
            Build(SideBroken, EnvThemeId.Village, BrokenHouse);
            Build(SideMark, EnvThemeId.Mountain, FathersMark);
            Build(SideRed, EnvThemeId.Bamboo, GirlInRed);
            Build(SideSerpent, EnvThemeId.Castle, Serpent);
            Build(SideSupply, EnvThemeId.Village, SupplyRoute);
            Build(SideCargo, EnvThemeId.Graveyard, SilentCargo);
            Build(SideAshfall, EnvThemeId.BurningVillage, Ashfall);
            Build(SideSurvivor, EnvThemeId.Village, Survivor);
            Build(SideHidden, EnvThemeId.Forest, HiddenRoad);
            Build(SideWatchfire, EnvThemeId.Castle, Watchfire);
            Build(SideMessenger, EnvThemeId.Forest, Messenger);
            Build(SideLetter, EnvThemeId.Village, DeadLetter);
            Build(SideDaughter, EnvThemeId.Castle, Daughter);
            Build(SideLantern2, EnvThemeId.Castle, SecondLantern);
            Build(SideHunter, EnvThemeId.Forest, TheHunter);
            Build(SideFootprints, EnvThemeId.Bamboo, NoFootprints);
            Build(SideSnow, EnvThemeId.Mountain, BloodOnSnow);
            Build(SideBlades, EnvThemeId.Forest, ThreeBlades);
            Build(SideCamp, EnvThemeId.Bamboo, SilentCamp);
            Build(SideBlind, EnvThemeId.Forest, BlindPath);
            Build(SideThread, EnvThemeId.Bamboo, TheRedThread);
            Build(SideDecoy, EnvThemeId.Forest, Decoy);
            Build(SideTrap, EnvThemeId.Forest, HuntersTrap);
            Build(SideShade, EnvThemeId.Graveyard, PaleShade);
            Build(SideFortressRoad, EnvThemeId.Castle, FortressRoad);
            Build(SideWagons, EnvThemeId.RainyBattlefield, PrisonerWagons);
            Build(SideChains, EnvThemeId.Fortress, BrokenChains);
            Build(SideExecution, EnvThemeId.Fortress, ExecutionGround);
            Build(SideArmy, EnvThemeId.RainyBattlefield, GorosArmy);
            Build(SideBlacksmith, EnvThemeId.Village, Blacksmith);
            Build(SideSiege, EnvThemeId.BurningVillage, Siege);
            Build(SideGoroHunt, EnvThemeId.Mountain, HunterReturns);
            Build(SideGate, EnvThemeId.Fortress, MountainGate);
            Build(SideGoroEnd, EnvThemeId.Fortress, GorosEnd);
            Build(SideDrowned, EnvThemeId.Graveyard, DrownedRoad);
            Build(SideVoices, EnvThemeId.Graveyard, VoicesInTheFog);
            Build(SideSunken, EnvThemeId.Graveyard, SunkenCamp);
            Build(SideHunters, EnvThemeId.Graveyard, MarshHunters);
            Build(SidePatrol, EnvThemeId.Graveyard, MissingPatrol);
            Build(SideReeds, EnvThemeId.Village, ReedVillage);
            Build(SideGuide, EnvThemeId.Graveyard, OldGuide);
            Build(SideRuin, EnvThemeId.Temple, BeneathTheWater);
            Build(SideChamber, EnvThemeId.Temple, SealChamber);
            Build(SideKey, EnvThemeId.Temple, FirstKey);
            Build(SideJournal, EnvThemeId.Temple, FathersJournal);
            Build(SideLastNight, EnvThemeId.VillageDawn, TheLastNight);
            Build(SideBurning, EnvThemeId.BurningVillage, BurningYorune);
            Build(SideSword, EnvThemeId.BurningVillage, TheSwordmaster);
            Build(SideMother, EnvThemeId.BurningVillage, MothersChoice);
            Build(SideAiko, EnvThemeId.BurningVillage, AikosEscape);
            Build(SidePrisonWing, EnvThemeId.Temple, ThePrisoner);
            Build(SideSecondKey, EnvThemeId.Temple, TheSecondKey);
            Build(SideGuardian, EnvThemeId.Temple, TheDrownedGuardian);
            Build(SideTruth, EnvThemeId.Temple, TruthBeneath);
            Build(SideBlade, EnvThemeId.RainyBattlefield, TheBlackBlade);
            Build(SidePursuit, EnvThemeId.RainyBattlefield, ThePursuit);
            Build(SideNoHonor, EnvThemeId.Castle, NoHonor);
            Build(SideFallen, EnvThemeId.Village, TheFallenSoldier);
            Build(SideMen, EnvThemeId.Castle, KuroganesMen);
            Build(SideDuelist, EnvThemeId.Village, TheDuelist);
            Build(SideMask, EnvThemeId.Village, TheBrokenMask);
            Build(SideConfession, EnvThemeId.RainyBattlefield, TheConfession);
            Build(SideWarning, EnvThemeId.Castle, LastWarning);
            Build(SideKurogane, EnvThemeId.RainyBattlefield, KuroganeDuel);
            Build(SideMountainRoad, EnvThemeId.Mountain, MountainRoad);
            Build(SideFrozenCamp, EnvThemeId.Mountain, FrozenCamp);
            Build(SideOuterWall, EnvThemeId.Fortress, OuterWall);
            Build(SidePrisonTower, EnvThemeId.Fortress, PrisonTower);
            Build(SideEmptyCell, EnvThemeId.Fortress, EmptyCell);
            Build(SideIronGuard, EnvThemeId.Fortress, IronGuard);
            Build(SideInnerGate, EnvThemeId.Fortress, InnerGate);
            Build(SideWarlordsHall, EnvThemeId.Castle, WarlordsHall);
            Build(SideYouCame, EnvThemeId.Castle, YouCame);
            Build(SideLongNight, EnvThemeId.Castle, LongNight);
            Build(SideAikoEscape, EnvThemeId.Fortress, AikoEscape);
            Build(SideTheBetrayal, EnvThemeId.Fortress, TheBetrayal);
            Build(SideSealsDoor, EnvThemeId.Temple, SealsDoor);
            Build(SideFathersFinalMessage, EnvThemeId.Temple, FathersFinalMessage);
            Build(SideMeaningOfTheSeal, EnvThemeId.Temple, MeaningOfTheSeal);
            Build(SideKagehirasTruth, EnvThemeId.Fortress, KagehirasTruth);
            Build(SideFinalMarch, EnvThemeId.Fortress, FinalMarch);
            Build(SideDoorOpens, EnvThemeId.Temple, DoorOpens);
            Build(SideBurningFortress, EnvThemeId.BurningVillage, BurningFortress);
            Build(SideLastArmy, EnvThemeId.Mountain, LastArmy);
            Build(SideSummitRoad, EnvThemeId.Mountain, SummitRoad);
            Build(SideFinalGuard, EnvThemeId.Fortress, FinalGuard);
            Build(SideSerpentsShadow, EnvThemeId.Graveyard, SerpentsShadow);
            Build(SideNoWayBack, EnvThemeId.Mountain, NoWayBack);
            Build(SideFatherAndSon, EnvThemeId.Temple, FatherAndSon);
            Build(SideBlackSeal, EnvThemeId.Temple, BlackSeal);
            Build(SideKagachiEnd, EnvThemeId.Temple, KagachiEnd);
            Build(SideEmberlineDawn, EnvThemeId.VillageDawn, EmberlineDawn);
            Build(SideProving, EnvThemeId.Fortress, ProvingGround);
            Build(SideTrial, EnvThemeId.Village, CombatTrial);
            Build(SideHazards, EnvThemeId.Mountain, HazardTrial);
            Build(SideSquads, EnvThemeId.Fortress, SquadTrial);
            Build(SideForest, EnvThemeId.VillageDawn, ForestJourney);
            Build(SideFortress, EnvThemeId.Castle, FortressInfiltration);
            Build(SideMountain, EnvThemeId.Mountain, MountainEscape);

            // Development builds carry the sections; the store bundle lists its
            // scenes explicitly and does not.
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var p in new[] { SideSquads, SideHazards, SideTrial, SideSummitRoad, SideFinalGuard, SideSerpentsShadow, SideNoWayBack, SideFatherAndSon, SideBlackSeal, SideKagachiEnd, SideEmberlineDawn, SideAikoEscape, SideTheBetrayal, SideSealsDoor, SideFathersFinalMessage, SideMeaningOfTheSeal, SideKagehirasTruth, SideFinalMarch, SideDoorOpens, SideBurningFortress, SideLastArmy, SideMountainRoad, SideFrozenCamp, SideOuterWall, SidePrisonTower, SideEmptyCell, SideIronGuard, SideInnerGate, SideWarlordsHall, SideYouCame, SideLongNight, SideAshes, SideRedThread, SideLanterns, SideToll, SideKawai, SideBroken, SideMark, SideRed, SideSerpent, SideSupply, SideCargo, SideAshfall, SideSurvivor, SideHidden, SideWatchfire, SideMessenger, SideLetter, SideDaughter, SideLantern2, SideHunter, SideFootprints, SideSnow, SideBlades, SideCamp, SideBlind, SideThread, SideDecoy, SideTrap, SideShade, SideFortressRoad, SideWagons, SideChains, SideExecution, SideArmy, SideBlacksmith, SideSiege, SideGoroHunt, SideGate, SideGoroEnd, SideDrowned, SideVoices, SideSunken, SideHunters, SidePatrol, SideReeds, SideGuide, SideRuin, SideChamber, SideKey, SideJournal, SideLastNight, SideBurning, SideSword, SideMother, SideAiko, SidePrisonWing, SideSecondKey, SideGuardian, SideTruth, SideBlade, SidePursuit, SideNoHonor, SideFallen, SideMen, SideDuelist, SideMask, SideConfession, SideWarning, SideKurogane, SideProving, SideForest, SideFortress, SideMountain })
                if (!list.Exists(s => s.path == p)) list.Add(new EditorBuildSettingsScene(p, true));
            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[Sections] levels built");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // ================================================================ helpers

        private sealed class W
        {
            public readonly Transform Root;
            public readonly SectionRail Rail;
            public readonly List<SectionFloor.Span> Spans = new();
            public readonly List<(float x0, float x1, float top)> Ground = new();   // where props may stand
            public readonly List<(float x0, float x1, float top)> Walk = new();     // everything walkable, for the jump check
            private readonly float _length;
            private readonly string _top, _body;

            public W(Transform root, float length, string topMat, string bodyMat)
            {
                Root = root;
                _length = length;
                _top = topMat;
                _body = bodyMat;
                var rail = new GameObject("Rail");
                rail.transform.SetParent(root, false);
                Rail = rail.AddComponent<SectionRail>();
                Rail.points = new[] { Vector3.zero, new Vector3(length, 0f, 0f) };
            }

            public static Material Mat(string n) =>
                AssetDatabase.LoadAssetAtPath<Material>($"Assets/Prefabs/EnvMaterials/{n}.mat");

            public GameObject Box(string name, Vector3 center, Vector3 size, string mat, bool collide = true,
                Transform parent = null)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(parent != null ? parent : Root, false);
                go.transform.position = center;
                go.transform.localScale = size;
                go.GetComponent<MeshRenderer>().sharedMaterial = Mat(mat);
                if (!collide) Object.DestroyImmediate(go.GetComponent<Collider>());
                return go;
            }

            /// <summary>Flat ground between x0 and x1 with its top at y.</summary>
            /// <summary>Height of the road being built: pits are measured from it and high ground goes down to the valley.</summary>
            public float Base;

            public void Slab(float x0, float x1, float top, string topMat = null, string bodyMat = null)
            {
                if (Base > 0.5f) Box("Cliff", new Vector3((x0 + x1) * 0.5f, (top - 4.2f - 2f) * 0.5f, 0.1f), new Vector3(x1 - x0, Mathf.Max(0.2f, top - 2.2f), 5.8f), bodyMat ?? _body, collide: false);
                var len = x1 - x0;
                var cx = (x0 + x1) * 0.5f;
                Box("Ground", new Vector3(cx, top - 2.1f, 0f), new Vector3(len, 4.2f, 6f), bodyMat ?? _body);
                Box("GroundCap", new Vector3(cx, top - 0.1f, 0f), new Vector3(len + 0.1f, 0.2f, 6.2f), topMat ?? _top,
                    collide: false);
                Spans.Add(new SectionFloor.Span { s0 = Mathf.Max(0f, x0), s1 = x1, y0 = top, y1 = top });
                Ground.Add((x0, x1, top));
                Walk.Add((x0, x1, top));
            }

            /// <summary>A sloped walkway; the box is tilted so its top runs from y0 to y1.</summary>
            public void Ramp(float x0, float x1, float y0, float y1, string mat = null)
            {
                var dx = x1 - x0;
                var dy = y1 - y0;
                var len = Mathf.Sqrt(dx * dx + dy * dy);
                var ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                var thick = 2f;
                var mid = new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f);
                var n = new Vector3(-Mathf.Sin(ang * Mathf.Deg2Rad), Mathf.Cos(ang * Mathf.Deg2Rad), 0f);
                var go = Box("Ramp", mid - n * (thick * 0.5f), new Vector3(len, thick, 6f), mat ?? _body);
                go.transform.rotation = Quaternion.Euler(0f, 0f, ang);
                Spans.Add(new SectionFloor.Span { s0 = Mathf.Max(0f, x0), s1 = x1, y0 = y0, y1 = y1 });
                Walk.Add((x0, x1, Mathf.Max(y0, y1)));
            }

            /// <summary>A raised platform on posts; passable underneath.</summary>
            public void Platform(float x0, float x1, float top, string mat = "Env_wood", string post = "Env_woodDark")
            {
                var len = x1 - x0;
                OneWay(Box("Platform", new Vector3((x0 + x1) * 0.5f, top - 0.3f, 0f), new Vector3(len, 0.6f, 5f), mat), top);
                Box("PostA", new Vector3(x0 + 0.35f, (top - 0.6f) * 0.5f, 0f), new Vector3(0.5f, top - 0.6f, 0.5f), post,
                    collide: false);
                Box("PostB", new Vector3(x1 - 0.35f, (top - 0.6f) * 0.5f, 0f), new Vector3(0.5f, top - 0.6f, 0.5f), post,
                    collide: false);
                Spans.Add(new SectionFloor.Span { s0 = x0, s1 = x1, y0 = top, y1 = top });
            }

            internal static void OneWay(GameObject ledge, float top)
            {
                var way = ledge.AddComponent<OneWayPlatform>();
                way.solid = ledge.GetComponent<Collider>();
                way.top = top;
            }

            public GameObject Prop(string prefab, Vector3 pos, float yaw = 0f, float scale = 1f)
            {
                var src = Resources.Load<GameObject>("Props/Zone/" + prefab);
                if (src == null) { Debug.LogWarning($"[Sections] missing prop {prefab}"); return null; }
                var go = (GameObject)PrefabUtility.InstantiatePrefab(src, Root);
                go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
                go.transform.localScale = Vector3.one * scale;
                foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                return go;
            }

            public SectionTrigger Trigger(string name, SectionTrigger.Kind kind, float x, float y, float width,
                float height = 7f)
            {
                var go = new GameObject(name);
                go.transform.SetParent(Root, false);
                go.transform.position = new Vector3(x, y + height * 0.5f, 0f);
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(width, height, 8f);
                var t = go.AddComponent<SectionTrigger>();
                t.kind = kind;
                t.rail = Rail;
                return t;
            }

            public void Checkpoint(float x, float groundTop) =>
                Trigger($"Checkpoint_{x:0}", SectionTrigger.Kind.Checkpoint, x, groundTop, 1.5f)
                    .respawnAt = new Vector3(x, groundTop + 0.15f, 0f);

            public void Say(float x, float top, string text) =>
                Trigger($"Say_{x:0}", SectionTrigger.Kind.Banner, x, top, 1.5f).banner = text;

            public void Pit(float x0, float x1)
            {
                var go = new GameObject("Pit");
                go.transform.SetParent(Root, false);
                go.transform.position = new Vector3((x0 + x1) * 0.5f, Base - 8f, 0f);
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(x1 - x0 + 3f, 3f, 14f);
                go.AddComponent<KillZone>();
                // What the pit looks like: dark earth far below.
                Box("PitFloor", new Vector3((x0 + x1) * 0.5f, -12f, 0f), new Vector3(x1 - x0 + 14f, 1f, 16f),
                    "Env_dirtDark", collide: false);
            }

            public void Exit(float x, float top, string banner)
            {
                Trigger("Exit", SectionTrigger.Kind.Exit, x, top, 3f).banner = banner;
                Prop("jpk_torii", new Vector3(x + 1f, top, 0f), 90f, 1.2f);
            }

            /// <summary>Checks the layout against what a jump can do. Fails the build on an unfair one.</summary>
            public void Validate(string section)
            {
                Walk.Sort((a, b) => a.x0.CompareTo(b.x0));
                var reach = Walk[0].x1;
                for (var i = 1; i < Walk.Count; i++)
                {
                    var gap = Walk[i].x0 - reach;
                    var step = Walk[i].top - Walk[i - 1].top;
                    if (gap > MaxGap)
                        Debug.LogError($"[Sections] {section}: gap {gap:0.0} m at x={reach:0} is wider than a jump");
                    if (gap > 0.01f && step > MaxStep)
                        Debug.LogError($"[Sections] {section}: step {step:0.0} m at x={Walk[i].x0:0} is higher than a jump");
                    reach = Mathf.Max(reach, Walk[i].x1);
                }
                Debug.Log($"[Sections] {section}: layout checked, {Walk.Count} walkable stretches");
            }

            /// <summary>
            /// Every archer's ledge can be climbed to: two thin shelves, then the ledge
            /// itself. All of them can be walked under.
            /// </summary>
            private void ArcherSteps()
            {
                var done = new System.Collections.Generic.HashSet<float>();
                foreach (var t in Root.GetComponentsInChildren<SectionTrigger>(true))
                    foreach (var s in t.spawns)
                    {
                        if (s.kind != Emberline.Enemies.EnemyKind.Ranged) continue;
                        var p = s.position;
                        var at = Spans.FindIndex(q => p.x >= q.s0 && p.x <= q.s1 && Mathf.Abs(q.y0 - p.y) < 0.3f);
                        if (at < 0) continue;
                        var left = Spans[at].s0;
                        var top = Spans[at].y0;
                        var ground = float.MinValue;
                        foreach (var q in Spans)
                            if (left - 4f >= q.s0 && left - 4f <= q.s1 && q.y0 < top - 2f) ground = Mathf.Max(ground, q.y0);
                        var rise = top - ground;
                        if (rise < 2.6f || rise > 4.2f || !done.Add(left)) continue;
                        if (Spans.Exists(q => q.s1 > left - 3.5f && q.s0 < left - 0.2f && q.y0 > ground + 1.6f && q.y0 < top - 0.5f))
                            continue; // there is a way up already
                        var low = ground + rise / 3f;
                        var high = ground + rise * 2f / 3f;
                        OneWay(Box("Shelf", new Vector3(left - 4.4f, low - 0.15f, 0f), new Vector3(1.8f, 0.3f, 3.5f), "Env_wood"), low);
                        Spans.Add(new SectionFloor.Span { s0 = left - 5.3f, s1 = left - 3.5f, y0 = low, y1 = low });
                        OneWay(Box("Shelf", new Vector3(left - 1.7f, high - 0.15f, 0f), new Vector3(2.4f, 0.3f, 3.5f), "Env_wood"), high);
                        Spans.Add(new SectionFloor.Span { s0 = left - 2.9f, s1 = left - 0.5f, y0 = high, y1 = high });
                    }
            }

            public void Finish(Vector3 spawn, SectionFloor floor, SectionDirector dir)
            {
                ArcherSteps();
                floor.rail = Rail;
                floor.spans = Spans.ToArray();
                dir.spawn = spawn;
                dir.startRail = Rail;
            }
        }

        // ---- hazards -------------------------------------------------------

        private static void Blade(W w, float x, float floorY, float phase)
        {
            const float pivot = 4.2f, length = 3.8f;
            var mount = w.Box("BladeBeam", new Vector3(x, floorY + pivot + 0.25f, 0f), new Vector3(0.5f, 0.5f, 5f), "Env_woodDark",
                collide: false);
            var arm = new GameObject("BladeArm");
            arm.transform.SetParent(w.Root, false);
            arm.transform.position = new Vector3(x, floorY + pivot, 0f);
            var rope = w.Box("Chain", arm.transform.position + Vector3.down * (length * 0.5f), new Vector3(0.12f, length, 0.12f),
                "Env_stoneDark", collide: false, parent: arm.transform);
            var blade = w.Box("Blade", arm.transform.position + Vector3.down * (length - 0.2f), new Vector3(0.5f, 1.3f, 1.5f),
                "Env_colorRed", collide: false, parent: arm.transform);
            var sw = arm.AddComponent<SwingBlade>();
            sw.period = 4.5f; sw.amplitude = 50f; sw.length = length; sw.phase = phase; sw.damage = 14f;
            _ = mount; _ = rope; _ = blade;
        }

        /// <summary>An existing model under a pivot, centred on it and scaled so its longest side is this many metres.</summary>
        private static GameObject Fitted(string prop, Transform under, float size)
        {
            var src = Resources.Load<GameObject>("Props/Zone/" + prop);
            if (src == null) { Debug.LogWarning($"[Sections] missing prop {prop}"); return null; }
            var go = Object.Instantiate(src, under);
            go.name = prop;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            var b = Bounds(go);
            var k = size / Mathf.Max(0.01f, Mathf.Max(b.size.x, b.size.y, b.size.z));
            go.transform.localScale = Vector3.one * k;
            b = Bounds(go);
            go.transform.position += under.position - b.center;
            return go;
        }

        /// <summary>Of these models, the one nearest to as high as it is wide: a boulder, not a slab.</summary>
        private static string Roundest(params string[] props)
        {
            if (_boulder != null) return _boulder;
            var best = -1f;
            foreach (var n in props)
            {
                var src = Resources.Load<GameObject>("Props/Zone/" + n);
                if (src == null) continue;
                var go = Object.Instantiate(src);
                var s = Bounds(go).size;
                Object.DestroyImmediate(go);
                var round = Mathf.Min(s.x, s.y, s.z) / Mathf.Max(0.01f, Mathf.Max(s.x, s.y, s.z));
                if (round > best) { best = round; _boulder = n; }
            }
            Debug.Log($"[Sections] boulder: {_boulder} ({best:0.00})");
            return _boulder;
        }

        private static string _boulder;

        private static Bounds Bounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(go.transform.position, Vector3.one);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        /// <summary>A hazard as a prefab in Resources/Props/Hazards: made once, then placed wherever a level wants it.</summary>
        private static GameObject HazardPrefab(string name, System.Func<GameObject> make, Transform root, Vector3 at)
        {
            const string dir = "Assets/Resources/Props/Hazards";
            var path = $"{dir}/{name}.prefab";
            if (!_hazards.Contains(name))
            {
                System.IO.Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
                var made = make();
                PrefabUtility.SaveAsPrefabAsset(made, path);
                Object.DestroyImmediate(made);
                _hazards.Add(name);
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path), root);
            go.transform.position = at;
            return go;
        }

        private static readonly System.Collections.Generic.HashSet<string> _hazards = new();

        private static GameObject Primitive(PrimitiveType type, string name, Transform under, Vector3 at, Vector3 size, string mat, bool collide = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(under, false);
            go.transform.localPosition = at;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = W.Mat(mat);
            if (!collide) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject MakeLog()
        {
            var go = new GameObject("RollingLog");
            var log = new GameObject("Log");
            log.transform.SetParent(go.transform, false);
            log.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            // The model lies along one axis; stand that axis on the pivot's y so rolling is a turn about it.
            var model = Fitted("log_large", log.transform, 3.4f);
            if (model != null)
            {
                var s = Bounds(model).size;
                var turn = s.x >= s.y && s.x >= s.z ? Quaternion.Euler(0f, 0f, 90f) : s.z >= s.y ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.identity;
                model.transform.localPosition = turn * model.transform.localPosition;
                model.transform.localRotation = turn * model.transform.localRotation;
            }
            log.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var r = go.AddComponent<RollingLog>();
            r.log = log.transform;
            return go;
        }

        /// <summary>One span of a rope bridge: planks on two ropes, that go when the span before them goes.</summary>
        private static GameObject MakeSpan()
        {
            var go = new GameObject("BridgeSpan");
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(3f, 0.5f, 4f);
            box.center = new Vector3(0f, -0.25f, 0f);
            for (var i = 0; i < 5; i++)
                Primitive(PrimitiveType.Cube, "Plank", go.transform, new Vector3(-1.2f + i * 0.6f, -0.08f - (i % 2) * 0.03f, 0f),
                    new Vector3(0.52f, 0.14f, 3.4f + (i % 3) * 0.2f), i % 2 == 0 ? "Env_wood" : "Env_woodDark");
            foreach (var z in new[] { -1.6f, 1.6f })
            {
                Primitive(PrimitiveType.Cube, "Rope", go.transform, new Vector3(0f, 0.75f, z), new Vector3(3f, 0.07f, 0.07f), "Env_woodBark");
                Primitive(PrimitiveType.Cube, "Post", go.transform, new Vector3(-1.4f, 0.35f, z), new Vector3(0.12f, 0.9f, 0.12f), "Env_woodDark");
            }
            var cp = go.AddComponent<CollapsePlatform>();
            cp.solid = box; cp.delay = 0.95f; cp.lag = 0.5f;
            cp.renderers = go.GetComponentsInChildren<Renderer>();
            return go;
        }

        private static GameObject MakeThicket()
        {
            var go = new GameObject("AmbushThicket");
            foreach (var (prop, x, z, size) in new[] { ("plant_bushLarge", -0.7f, 1.7f, 2f), ("grass_leafsLarge", 0.5f, 1.4f, 1.8f), ("plant_bushDetailed", 0.9f, 2.1f, 1.9f) })
            {
                var pivot = new GameObject("Bush");
                pivot.transform.SetParent(go.transform, false);
                pivot.transform.localPosition = new Vector3(x, size * 0.32f, z);
                var bush = Fitted(prop, pivot.transform, size);
                if (bush == null) continue;
                foreach (var r in bush.GetComponentsInChildren<Renderer>())
                    r.sharedMaterials = System.Array.ConvertAll(r.sharedMaterials, _ => W.Mat("Env_leafsGreen"));
            }
            return go;
        }

        private static GameObject MakeFire()
        {
            var go = new GameObject("FireBed");
            var flames = new System.Collections.Generic.List<GameObject>();
            for (var k = 0; k < 5; k++)
            {
                var pivot = new GameObject("Flame").transform;
                pivot.SetParent(go.transform, false);
                pivot.localPosition = new Vector3(-1f + k * 0.5f, 0f, -0.6f + (k % 3) * 0.6f);
                var h = 1.1f + (k * 7 % 4) * 0.22f;
                var f = Primitive(PrimitiveType.Cube, "FlameBody", pivot, new Vector3(0f, h * 0.45f, 0f), new Vector3(0.4f, h, 0.4f), k % 2 == 0 ? "Env_colorRed" : "Env_colorYellow");
                f.transform.localRotation = Quaternion.Euler(0f, 45f, (k % 2 == 0 ? 9f : -9f));
                flames.Add(pivot.gameObject);
            }
            var wood = new GameObject("Wood");
            wood.transform.SetParent(go.transform, false);
            wood.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            Fitted("survival_resource-wood", wood.transform, 1.8f);
            var v = go.AddComponent<FireVent>();
            v.flames = flames.ToArray(); v.off = 0f; v.on = 10f; v.width = 2.4f; v.height = 1.3f;
            return go;
        }

        private static GameObject Rock(W w, float x, float floorY, float phase)
        {
            var go = new GameObject("FallingRock");
            go.transform.SetParent(w.Root, false);
            go.transform.position = new Vector3(x, floorY, 0f);
            var rock = new GameObject("Rock");
            rock.transform.SetParent(go.transform, false);
            Fitted(Roundest("rock_largeB", "rock_largeC", "rock_largeD", "rock_largeE", "rock_largeF", "rock_smallA", "rock_smallC", "stone_largeA", "stone_largeC"), rock.transform, 2f);
            var marker = new GameObject("Marker");
            marker.transform.SetParent(go.transform, false);
            marker.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.transform.SetParent(marker.transform, false);
            disc.transform.localScale = new Vector3(1f, 0.02f, 1f);
            disc.GetComponent<MeshRenderer>().sharedMaterial = W.Mat("Env_colorRed");
            Object.DestroyImmediate(disc.GetComponent<Collider>());
            var fr = go.AddComponent<FallingRock>();
            fr.rock = rock.transform; fr.marker = marker.transform; fr.groundY = floorY; fr.phase = phase;
            return go;
        }

        private static void Planks(W w, float x0, float x1, float top)
        {
            var go = w.Box("CollapsingPlank", new Vector3((x0 + x1) * 0.5f, top - 0.3f, 0f), new Vector3(x1 - x0, 0.6f, 4.5f), "Env_woodBark");
            var cp = go.AddComponent<CollapsePlatform>();
            cp.solid = go.GetComponent<Collider>();
            cp.renderers = go.GetComponentsInChildren<Renderer>();
            w.Spans.Add(new SectionFloor.Span { s0 = x0, s1 = x1, y0 = top, y1 = top });
            w.Walk.Add((x0, x1, top));
        }

        private static void Shuttle(W w, Vector3 a, Vector3 b)
        {
            var go = w.Box("MovingPlatform", a, new Vector3(5f, 0.6f, 4.5f), "Env_jpk_Timber");
            go.transform.position = a - Vector3.up * 0.3f;
            var mp = go.AddComponent<MovingPlatform>();
            mp.a = a - Vector3.up * 0.3f; mp.b = b - Vector3.up * 0.3f;
            mp.top = go.GetComponent<Collider>();
            // For the jump check: the platform at each end of its run.
            w.Walk.Add((a.x - 2.5f, a.x + 2.5f, a.y));
            w.Walk.Add((b.x - 2.5f, b.x + 2.5f, b.y));
        }

        // ============================================================ 2.5D depth bands

        /// <summary>
        /// What a setting is dressed with, band by band. Every entry is an existing model in
        /// Resources/Props/Zone; a kit is data, so settings share models and differ in mix.
        /// </summary>
        internal sealed class Scenery
        {
            public string[] far = { "rock_largeA", "rock_tallC", "stone_tallE", "stone_largeA" };
            public string[] distant = System.Array.Empty<string>();
            public string[] midBuildings = System.Array.Empty<string>();
            public string[] midTrees = { "qn_pine_4", "qn_pine_5" };
            public string[] foreTall = { "qn_pine_1", "qn_pine_3" };
            public string[] foreLow = { "grass_large", "plant_bushSmall", "rock_smallA", "stump_round", "plant_bush" };
            public float farScale = 75f, distantScale = 2.6f, buildingScale = 1.9f;
            public float buildingEvery = 9f, treeEvery = 2.6f, foreTallEvery = 26f;

            public static readonly Scenery Village = new()
            {
                distant = new[] { "jpk_yagura", "jpk_kura", "jpk_gate" },
                midBuildings = new[] { "jpk_minka_s", "jpk_minka_m", "jpk_minka_l", "jpk_kura", "jpk_minka_s_lit", "town_stall-red", "town_stall-green", "jpk_toro" },
                midTrees = new[] { "qn_sakura_2", "qn_maple_3", "qn_broad_3", "qn_matsu_1" },
                foreTall = new[] { "qn_matsu_2", "qn_broad_1" },
            };

            public static readonly Scenery Fortress = new()
            {
                distant = new[] { "jpk_yagura", "jpk_gate", "jpk_yagura" },
                midBuildings = new[] { "jpk_kura", "jpk_minka_m", "jpk_gate", "jpk_kura", "jpk_minka_l" },
                midTrees = new[] { "qn_pine_4", "qn_matsu_3" },
                foreTall = new[] { "qn_pine_2" },
                buildingScale = 1.7f, buildingEvery = 9f,
            };
        }

        /// <summary>
        /// Lays the four scenery bands (see DepthLayer for the z ranges and rules). The
        /// gameplay band is never touched: only the builder's own platforms collide.
        /// </summary>
        private static void Layers(W w, float length, int seed, Scenery k)
        {
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            Transform Band(DepthLayer.Band b)
            {
                var go = new GameObject("Layer_" + b);
                go.transform.SetParent(w.Root, false);
                go.AddComponent<DepthLayer>().band = b;
                go.isStatic = true;
                return go.transform;
            }
            void Put(Transform band, string model, Vector3 at, float yaw, float scale)
            {
                var go = w.Prop(model, at, yaw, scale);
                if (go == null) return;
                go.transform.SetParent(band, true);
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = true;
            }

            // Far: a mountain line, one peak per ~40 m, staggered in depth so it never reads as a row.
            var far = Band(DepthLayer.Band.Far);
            for (var x = -60f; x < length + 80f; x += 30f + R() * 20f)
                Put(far, k.far[rnd.Next(k.far.Length)], new Vector3(x, -8f, Mathf.Lerp(100f, 140f, R())), R() * 360f, k.farScale * Mathf.Lerp(0.75f, 1.3f, R()));

            // Distant: a few structures across the valley.
            if (k.distant.Length > 0)
            {
                var dist = Band(DepthLayer.Band.Distant);
                for (var x = 10f + R() * 30f; x < length; x += 45f + R() * 40f)
                    Put(dist, k.distant[rnd.Next(k.distant.Length)], new Vector3(x, -3f, Mathf.Lerp(50f, 70f, R())), 180f + (R() - 0.5f) * 30f, k.distantScale);
            }

            // Mid: buildings set back from the path, trees between them; nothing closer than z 8.
            var mid = Band(DepthLayer.Band.Mid);
            if (k.midBuildings.Length > 0)
                for (var x = 6f + R() * 8f; x < length - 4f; x += k.buildingEvery + R() * k.buildingEvery)
                    Put(mid, k.midBuildings[rnd.Next(k.midBuildings.Length)], new Vector3(x, -1.2f, Mathf.Lerp(11f, 22f, R())), 180f + (R() - 0.5f) * 20f, k.buildingScale);
            for (var x = -12f; x < length + 20f; x += k.treeEvery + R() * k.treeEvery)
                Put(mid, k.midTrees[rnd.Next(k.midTrees.Length)], new Vector3(x, -1.2f, Mathf.Lerp(8f, 34f, R())), R() * 360f, Mathf.Lerp(3f, 5.2f, R()));

            // Foreground: the existing low dressing, plus an occasional tall trunk that hides as he passes.
            var fore = Band(DepthLayer.Band.Foreground);
            var before = w.Root.childCount;
            Foreground(w, length, seed + 1);
            for (var i = w.Root.childCount - 1; i >= before; i--) w.Root.GetChild(i).SetParent(fore, true);
            foreach (var g in w.Ground)
                for (var x = g.x0 + 4f + R() * k.foreTallEvery; x < g.x1 - 4f; x += k.foreTallEvery + R() * k.foreTallEvery)
                    Put(fore, k.foreTall[rnd.Next(k.foreTall.Length)], new Vector3(x, g.top - 0.4f, Mathf.Lerp(-5.5f, -6.8f, R())), R() * 360f, Mathf.Lerp(2.6f, 3.4f, R()));
        }

        private static void Backdrop(W w, float length, float seed, string[] trees, float density, float zNear, float zFar,
            float baseY)
        {
            var rnd = new System.Random((int)seed);
            for (var x = -12f; x < length + 20f; x += density)
            {
                var z = Mathf.Lerp(zNear, zFar, (float)rnd.NextDouble());
                var sc = Mathf.Lerp(3f, 5.2f, (float)rnd.NextDouble());
                w.Prop(trees[rnd.Next(trees.Length)], new Vector3(x + (float)rnd.NextDouble() * density, baseY, z),
                    (float)rnd.NextDouble() * 360f, sc);
            }
        }

        private static void Foreground(W w, float length, float seed)
        {
            var rnd = new System.Random((int)seed);
            string[] face = { "rock_smallFlatA", "rock_smallFlatB", "rock_smallA", "rock_smallC" };
            foreach (var g in w.Ground)
                for (var x = g.x0 + 0.6f; x < g.x1 - 0.4f; x += 1.3f + (float)rnd.NextDouble() * 1.4f)
                    w.Prop(face[rnd.Next(face.Length)], new Vector3(x, g.top - 0.7f - (float)rnd.NextDouble() * 2.2f, -3.05f),
                        (float)rnd.NextDouble() * 360f, 1.4f + (float)rnd.NextDouble() * 1.2f);
            string[] low = { "grass_large", "plant_bushSmall", "flower_yellowA", "rock_smallA", "stump_round", "plant_bush" };
            foreach (var g in w.Ground)
            {
                for (var x = g.x0 + 1f; x < g.x1 - 1f; x += 2.5f + (float)rnd.NextDouble() * 3f)
                    w.Prop(low[rnd.Next(low.Length)], new Vector3(x, g.top, -3.4f - (float)rnd.NextDouble() * 1.5f),
                        (float)rnd.NextDouble() * 360f, 1.2f + (float)rnd.NextDouble() * 0.6f);
            }
        }

        private static void Hills(W w, float length, string[] rocks, float y)
        {
            for (var x = -20f; x < length + 40f; x += 26f)
                w.Prop(rocks[(int)(Mathf.Abs(x) / 26f) % rocks.Length], new Vector3(x, y, 62f), x * 3f, 11f);
        }

        // ============================================================ forest trail

        // ============================================================ long levels

        private static void Story(W w, float x, float top, string beat) =>
            w.Trigger($"Story_{x:0}", SectionTrigger.Kind.Story, x, top, 1.5f).beatId = beat;

        private static void Keepsake(W w, float x, float y)
        {
            var gem = w.Box("Keepsake", new Vector3(x, y + 0.9f, 0f), new Vector3(0.35f, 0.35f, 0.35f), "Env_colorYellow", collide: false);
            gem.transform.rotation = Quaternion.Euler(45f, 45f, 0f);
            w.Trigger($"Take_{x:0}", SectionTrigger.Kind.Collectible, x, y, 1.4f, 2.2f).gate = gem;
        }

        private static SectionTrigger Meet(W w, string name, float x, float top, float min, float max, string banner,
            params SectionTrigger.Spawn[] spawns)
        {
            var t = w.Trigger(name, SectionTrigger.Kind.Encounter, x, top, 1.5f);
            t.banner = banner;
            t.leash = new Vector2(min, max);
            t.spawns = spawns;
            return t;
        }

        private static SectionTrigger.Spawn Foe(EnemyKind kind, float x, float y, float patrol = 0f, string def = "") =>
            new() { kind = kind, position = new Vector3(x, y + 0.05f, 0f), alert = patrol <= 0f, patrol = patrol, foeDef = def };

        private static GameObject Gates(W w, Transform root, float back, float front, float top, string mat)
        {
            var g = new GameObject("Gates");
            g.transform.SetParent(root, false);
            w.Box("Back", new Vector3(back, top + 2.2f, 0f), new Vector3(0.8f, 4.4f, 6f), mat, parent: g.transform);
            w.Box("Front", new Vector3(front, top + 2.2f, 0f), new Vector3(0.8f, 4.4f, 6f), mat, parent: g.transform);
            g.SetActive(false);
            return g;
        }

        private static (W, SectionFloor, SectionDirector) Level(Transform root, float length, string top, string body)
        {
            var w = new W(root, length, top, body);
            var floor = root.gameObject.AddComponent<SectionFloor>();
            var dir = root.gameObject.AddComponent<SectionDirector>();
            w.Box("Abyss", new Vector3(length * 0.5f, -14f, 20f), new Vector3(length + 300f, 1f, 160f), "Env_dirtDark", collide: false);
            // The level has two ends: nobody walks off either.
            w.Box("EndWest", new Vector3(-0.6f, 8f, 0f), new Vector3(1f, 30f, 8f), body).GetComponent<MeshRenderer>().enabled = false;
            w.Box("EndEast", new Vector3(length + 0.6f, 8f, 0f), new Vector3(1f, 30f, 8f), body).GetComponent<MeshRenderer>().enabled = false;
            return (w, floor, dir);
        }

        private static Vector3 End(W w, SectionFloor floor, SectionDirector dir, float top, string outro, string name)
        {
            var spawn = new Vector3(3f, top + 0.15f, 0f);
            w.Finish(spawn, floor, dir);
            dir.outroBeat = outro;
            w.Validate(name);
            return spawn;
        }

        /// <summary>Mission 1 as a level: home, the house, the tracks, the one who waited, the map.</summary>
        private static Vector3 Ashes(Transform root)
        {
            const float L = 204f;
            var (w, floor, dir) = Level(root, L, "Env_dirtDark", "Env_stoneDark");
            // 1. The road into Yorune. No enemy: only the village.
            w.Slab(-6f, 34f, 0f);
            Story(w, 8f, 0f, "ashes_return");
            w.Prop("town_cart", new Vector3(18f, 0f, -3.1f), 40f, 1.8f);
            // 2. Fallen roofs: the first jumps.
            w.Pit(34f, 37f);
            w.Slab(37f, 41f, 0f);
            w.Pit(41f, 44f);
            w.Slab(44f, 48f, 0f);
            w.Slab(48f, 53f, 1.3f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(53f, 62f, 2.6f, "Env_woodBarkDark", "Env_woodDark");
            w.Pit(62f, 76f);
            Planks(w, 64f, 68f, 2.4f); Planks(w, 69f, 73.4f, 2f);
            // 3. The Kurogawa house.
            w.Slab(75.6f, 108f, 1.4f);
            w.Prop("jpk_hokora", new Vector3(84f, 1.4f, 2.6f), 180f, 1.6f);
            Story(w, 86f, 1.4f, "ashes_bracelet");
            Keepsake(w, 96f, 1.4f);
            w.Say(101f, 1.4f, "THESE TRACKS ARE FRESH");
            // 4. The one who waited.
            w.Ramp(108f, 116f, 1.4f, 0f);
            w.Slab(116f, 146f, 0f);
            var wait = Meet(w, "Assassin", 119f, 0f, 118f, 144f, "HE WAS WAITING", Foe(EnemyKind.Assassin, 134f, 0f));
            wait.gate = Gates(w, root, 117f, 146f, 0f, "Env_woodBarkDark");
            wait.noReinforce = true;
            Story(w, 147.5f, 0f, "ashes_map");
            // 5. Out along the red road, which is not empty.
            w.Pit(150f, 153f);
            w.Slab(146f, 150f, 0f);
            w.Slab(153f, L, 0f);
            Meet(w, "Scout", 154.5f, 0f, 154f, 163f, "ONE STAYED BEHIND", Foe(EnemyKind.Bandit, 161f, 0f));
            Rock(w, 164f, 0f, 0.4f);
            Meet(w, "Road", 166f, 0f, 164f, 188f, "THE ROAD IS WATCHED",
                Foe(EnemyKind.Bandit, 178f, 0f, 5f), Foe(EnemyKind.Bandit, 185f, 0f, 3f));
            w.Exit(194f, 0f, "THE RED ROAD");
            foreach (var (x, y) in new[] { (32f, 0f), (46f, 0f), (60f, 2.6f), (78f, 1.4f), (106f, 1.4f), (115f, 0f), (154f, 0f) })
                w.Checkpoint(x, y);
            for (var x = 6f; x < L; x += 11f)
                w.Prop(x % 22f < 11f ? "town_wall-broken" : "town_wall-wood-broken", new Vector3(x, x > 76f && x < 108f ? 1.4f : 0f, 3.2f), 0f, 2.6f);
            foreach (var x in new[] { 22f, 44f, 92f, 128f, 172f })
                w.Prop(x % 2f == 0f ? "jpk_minka_m" : "jpk_minka_l", new Vector3(x, 0f, 10f), 180f, 1.4f);
            Backdrop(w, L, 53, new[] { "qn_pine_5", "qn_matsu_3", "qn_broad_3" }, 7f, 15f, 36f, -0.1f);
            w.Box("Yards", new Vector3(L * 0.5f, -0.6f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_dirt", collide: false);
            Hills(w, L, new[] { "rock_largeB", "rock_tallC" }, -6f);
            Foreground(w, L, 31);
            return End(w, floor, dir, 0f, "", "Ashes");
        }

        /// <summary>Mission 2 as a level: the trail, their camp, the patrol, the lookout, the talk, the map.</summary>
        // A forest trail, read and followed: two camps slipped past, a river, logs on the hill.
        private static Vector3 RedThread(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Beat("thread_open").Note("BOOTS. GOING OUT, NOT IN.")
            .Sneak("THREE OF THEM — CROUCH TO SLIP CLOSE", true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Note("THE FIRE IS STILL WARM. THEY WILL BE BACK.")
            .Rise(2, "Env_grass", "Env_dirt").Gap().Drop(2, "Env_grass", "Env_dirt").Road(5f)
            .Ferry().Beat("thread_lanterns")
            .Logs(1)
            .Sneak("TWO OF THEM, TALKING", false, EnemyKind.Bandit, EnemyKind.Bandit).Beat("thread_kurogawa")
            .RopeBridge(4).Gap()
            .Ridge("A LOOKOUT IN THE TREES", 1)
            .Fight("THE WATCH POST WAKES", true, false, false, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Note("THEIR MAP IS YOURS")
            .Landmarks(30f, 34f, 2.2f, "survival_tent", "survival_campfire-pit", "survival_tent-canvas", "town_cart")
            .End("thread_map", "RedThread", 61, "qn_maple_3", "qn_broad_3", "qn_matsu_2", "qn_maple_3");

        /// <summary>Mission 3 as a level: the signal line, the officer's post, the orders, the way out.</summary>
        // A climb: the signal lights go up the ridge, and so does he. Then down it, fast.
        private static Vector3 Lanterns(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Beat("lanterns_open").Beat("lanterns_signal")
            .Rise(3, lamp: "jp_lantern_stand")
            .Ridge("THE FIRST LIGHT IS WATCHED", 1)
            .Rise(2, lamp: "jp_lantern_stand").Note("EACH LIGHT ANSWERS THE NEXT ONE UP")
            .Sneak("TWO ON THE PATH — CROUCH TO SLIP CLOSE", false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Gap().Rise(3, keep: true, lamp: "jp_lantern_stand")
            .Beat("lanterns_overheard").Rocks()
            .Fight("THREE ON THE POST", true, false, false, EnemyKind.PikeGuard, EnemyKind.Bandit, EnemyKind.Bandit)
            .Beat("lanterns_officer").Note("PRIORITY: KUROGAWA. REPORT IF HE APPEARS.")
            .Timed(30f, j => j.Drop(3).Road(5f).RopeBridge(4).Drop(3).Gap(), say: new[] {
                "THEY KNOW — GET OFF THE RIDGE", "THE LIGHTS ARE PASSING THE WORD", "THEY ARE CLOSING THE ROAD", "THE RIDGE IS SHUT" })
            .Drop(2).Road(6f)
            .Fight("ONE WAITED AT THE BOTTOM", true, false, false, EnemyKind.Assassin)
            .End("lanterns_document", "Lanterns", 83, "qn_pine_5", "qn_matsu_3", "qn_pine_2");

        /// <summary>Mission 5 as a level: the toll road, the checkpoint, the ledger, and Goro in three phases.</summary>
        // A road somebody owns: his gate, his tower, his powder, and then the man himself.
        private static Vector3 TollRoad(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Beat("toll_open").Note("THE SAME MARK AS THE TOKEN. THIS ROAD IS HIS.")
            .Gap().Barricade("HIS GATE — SMASH THROUGH IT").Gap()
            .Tower("HIS TOWER — BRING IT DOWN", 1)
            .Sneak("THEY HOLD THE ROAD — CROUCH TO SLIP CLOSE", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Rise(3, "Env_wood", "Env_woodDark").Gap().Note("YORUNE, SEARCH COMPLETE. KUROGAWA, UNRESOLVED.")
            .Drop(3, "Env_wood", "Env_woodDark").Road(4f).Secret()
            .Powder("HIS POWDER — USE IT", EnemyKind.RaiderAxe, EnemyKind.Bandit)
            .Note("A KUROGAWA... REFUSED... FATHER.").Blades()
            .Beat("toll_confront").Goro()
            .Note("\"THE KUROGAWA HAS RETURNED.\" NO NAME UNDER IT.")
            .Landmarks(22f, 21f, 2.6f, "jpk_saku", "jpk_yagura", "castle_wall-narrow-wood", "jpk_gate", "jpk_kura")
            .End("toll_end", "Toll", 97, "qn_pine_1", "qn_pine_4", "qn_matsu_3");

        /// <summary>Mission 6 as a level: the old road, the house floor by floor, what he hid, the search party.</summary>
        // Inside a house: room after room, up to the loft where he hid things, and back down into company.
        private static Vector3 HouseOfKawai(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Beat("kawai_open")
            .Fight("SOMEBODY IS WATCHING THE HOUSE", false, true, false, EnemyKind.Bandit, EnemyKind.RogueNinja).Gap()
            .Landmarks(12f, 17f, 2.2f, "jpk_minka_m", "jpk_kura", "jpk_minka_l")
            .Room("AN OLD LEDGER: FORTY NAMES, AND WHERE EACH WAS SENT", 22f, null, false)
            .Room("MEDICINE. CHILDREN'S CLOTHES. NOT HIS SIZE.", 34f, "ONE WAS LEFT TO SEARCH", true, EnemyKind.RaiderAxe)
            .Rise(3, "Env_wood", "Env_woodDark")
            .Room("OUR CREST, AND ONE CUT BESIDE IT", 20f, null, false).Beat("kawai_father")
            .Gap().Secret().Gap().Blades()
            .Drop(3, "Env_wood", "Env_woodDark").Road(5f)
            .Note("THE LOCK IS FORCED. THIS WEEK. THEY WERE HERE.").Beat("kawai_thread").Beat("kawai_letter")
            .Room(null, 34f, "THEY CAME BACK", true, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Gap().Note("AN OLD MAP: ONE PLACE HE NEVER TOLD ANYONE")
            .End("kawai_end", "Kawai", 67, "qn_sakura_2", "qn_matsu_1", "qn_broad_3");

        // ------------------------------------------------------------ composer

        /// <summary>
        /// A level written as its journey, left to right: each call lays the next
        /// stretch and puts a checkpoint ahead of anything that can cost one.
        /// </summary>
        private sealed class Journey
        {
            private readonly W _w;
            private readonly Transform _root;
            private readonly SectionFloor _floor;
            private readonly SectionDirector _dir;
            private float _x = -6f;
            private float Y;

            private Scenery _layers;

            /// <summary>Dress this level in 2.5D depth bands (far, distant, mid, foreground) from a scenery kit.</summary>
            public Journey Layered(Scenery kit) { _layers = kit; return this; }

            public Journey(Transform root, string top, string body)
            {
                _root = root;
                _w = new W(root, 700f, top, body);
                _floor = root.gameObject.AddComponent<SectionFloor>();
                _dir = root.gameObject.AddComponent<SectionDirector>();
                Road(26f);
            }

            public Journey Road(float length) { _w.Slab(_x, _x + length, Y); _x += length; return this; }
            private void Mark() => _w.Checkpoint(Mathf.Max(1f, _x - 1.5f), Y);
            public Journey Beat(string beat) { Road(9f); Story(_w, _x - 7f, Y, beat); return this; }
            public Journey Note(string text) { Road(8f); _w.Say(_x - 6f, Y, text); return this; }
            public Journey Gap() { Mark(); _w.Pit(_x, _x + 3.2f); _x += 3.2f; return Road(7f); }

            public Journey Bridge()
            {
                Mark();
                _w.Pit(_x, _x + 14f);
                Planks(_w, _x + 2f, _x + 6f, Y);
                Planks(_w, _x + 7f, _x + 11.4f, Y);
                _x += 14f;
                return Road(8f);
            }

            public Journey Climb(string beat = null, bool keep = false)
            {
                Mark();
                _w.Slab(_x, _x + 5f, Y + 1.3f, "Env_stone", "Env_stoneDark");
                _w.Slab(_x + 5f, _x + 10f, Y + 2.6f, "Env_stone", "Env_stoneDark");
                _w.Slab(_x + 10f, _x + 22f, Y + 5.2f, "Env_stone", "Env_stoneDark");
                if (beat != null) Story(_w, _x + 14f, Y + 5.2f, beat);
                if (keep) Keepsake(_w, _x + 19f, Y + 5.2f);
                _x += 22f;
                _w.Ramp(_x, _x + 11f, Y + 5.2f, Y);
                _x += 11f;
                return Road(7f);
            }

            public Journey Blades() { Mark(); Road(11f); Blade(_w, _x - 6f, Y, 0f); return this; }
            public Journey Rocks() { Mark(); Road(11f); Rock(_w, _x - 6f, Y, _x % 3f); return this; }

            public Journey Fight(string banner, bool gate, bool patrol, bool archer, params EnemyKind[] foes)
            {
                Mark();
                var s = _x;
                Road(30f);
                var spawns = new SectionTrigger.Spawn[foes.Length];
                for (var i = 0; i < foes.Length; i++) spawns[i] = Foe(foes[i], s + 14f + i * 5f, Y, patrol ? 4f : 0f);
                var t = Meet(_w, $"Fight_{s:0}", s + 3f, Y, s + 4f, s + 28f, banner, spawns);
                if (gate) { t.gate = Gates(_w, _root, s + 1.2f, s + 29f, Y, "Env_woodDark"); t.clearedBanner = "THE WAY IS OPEN"; }
                else if (_walking) { RoadBar(t, s + 29f); t.clearedBanner = "THE WAY IS OPEN"; }
                if (archer)
                {
                    _w.Platform(s + 18f, s + 24f, Y + 3.4f);
                    Meet(_w, $"Roof_{s:0}", s + 3.5f, Y, s + 18.4f, s + 23.6f, "", Foe(EnemyKind.Ranged, s + 21f, Y + 3.4f));
                }
                return Road(4f);
            }

            // ---- pieces for mission signatures

            private static GameObject[] Props(System.Collections.Generic.List<GameObject> l) => l.ToArray();

            /// <summary>A staged scene in the middle of the road.</summary>
            public Journey Scene(string beat)
            {
                Road(9f);
                var t = _w.Trigger($"Scene_{_x:0}", SectionTrigger.Kind.Story, _x - 7f, Y, 1.5f);
                t.beatId = beat; t.staged = true;
                return this;
            }

            /// <summary>Walkers who have not seen him: strike first, or take the ledges over their heads.</summary>
            public Journey Sneak(string banner, bool highRoad, params EnemyKind[] foes)
            {
                Mark();
                var s = _x;
                Road(34f);
                var spawns = new SectionTrigger.Spawn[foes.Length];
                for (var i = 0; i < foes.Length; i++) spawns[i] = Foe(foes[i], s + 17f + i * 7f, Y, 4f);
                Meet(_w, $"Sneak_{s:0}", s + 3f, Y, s + 8f, s + 32f, banner, spawns);
                if (highRoad)
                {
                    _w.Platform(s + 6f, s + 9f, Y + 1.35f); _w.Platform(s + 10.5f, s + 13f, Y + 2.6f);
                    _w.Platform(s + 15f, s + 30f, Y + 3.6f);
                    Keepsake(_w, s + 27f, Y + 3.6f);
                }
                return Road(4f);
            }

            /// <summary>Archers on ledges above the road.</summary>
            public Journey Ridge(string banner, int archers)
            {
                Mark();
                var s = _x;
                Road(12f + archers * 11f);
                for (var i = 0; i < archers; i++)
                {
                    var at = s + 12f + i * 11f;
                    _w.Platform(at - 3f, at + 3f, Y + 3.6f);
                    Meet(_w, $"Ridge_{at:0}", s + 3f + i * 0.4f, Y, at - 2.6f, at + 2.6f, i == 0 ? banner : "",
                        Foe(EnemyKind.Ranged, at, Y + 3.6f));
                }
                return Road(4f);
            }

            /// <summary>A lift of planks over a drop too wide to jump.</summary>
            public Journey Ferry()
            {
                Mark();
                Road(4f);
                _w.Pit(_x, _x + 13.8f);
                Shuttle(_w, new Vector3(_x + 2.8f, Y, 0f), new Vector3(_x + 11f, Y, 0f));
                _x += 13.8f;
                return Road(8f);
            }

            /// <summary>Run: a front of fire and falling roof comes down the road behind him.</summary>
            public Journey Chase(string shout, bool pale = false, string hunter = null, System.Action<Journey> road = null)
            {
                var front = new GameObject(hunter ?? (pale ? "PaleHunter" : "FireFront"));
                front.transform.SetParent(_root, false);
                var chase = front.AddComponent<Pursuer>();
                chase.rail = _w.Rail; chase.speed = 3.9f; chase.headStart = 17f;
                chase.caughtText = hunter != null ? $"{hunter} HAS YOU" : pale ? "IT TOUCHES YOU" : "THE FIRE TAKES YOU";
                var src = hunter != null ? Resources.Load<GameObject>("Prefabs/Cast/" + hunter) : null;
                if (src != null)
                {
                    // The man himself, not a wall of flame. Not a cast member: the scenes make their own.
                    var man = Object.Instantiate(src, front.transform);
                    man.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    var member = man.GetComponentInChildren<Story.CastMember>();
                    if (member != null) Object.DestroyImmediate(member);
                    foreach (var c in man.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                }
                var rnd = new System.Random(14);
                for (var i = 0; i < (src != null ? 0 : 30); i++)
                {
                    var f = _w.Box("Flame", Vector3.zero, new Vector3(0.7f, 1.4f + (float)rnd.NextDouble() * 2.6f, 0.7f),
                        pale ? (i % 3 == 0 ? "Env_stone" : "Env_stoneDark") : i % 3 == 0 ? "Env_colorYellow" : "Env_colorRed",
                        collide: false, parent: front.transform);
                    f.transform.localPosition = new Vector3(-(float)rnd.NextDouble() * 6f, (float)rnd.NextDouble() * 3f, (float)rnd.NextDouble() * 7f - 2f);
                    f.transform.localRotation = Quaternion.Euler(rnd.Next(-20, 20), rnd.Next(360), rnd.Next(-20, 20));
                }
                front.SetActive(false);
                Mark();
                Road(14f);
                _w.Trigger($"Chase_{_x:0}", SectionTrigger.Kind.PursuitStart, _x - 9f, Y, 1.5f).pursuer = chase;
                _w.Say(_x - 8f, Y, shout);
                if (road != null) { Road(6f); road(this); Road(8f); }
                else { Road(10f); Gap(); Bridge(); Gap(); Road(12f); }
                _w.Trigger($"ChaseEnd_{_x:0}", SectionTrigger.Kind.PursuitStop, _x - 4f, Y, 1.5f).pursuer = chase;
                return Road(4f);
            }

            /// <summary>Hold the ground through two waves; the second arrives with its own set dressing.</summary>
            public Journey Hold(string banner, string waveBanner, bool fire, EnemyKind[] first, EnemyKind[] second,
                bool beacon = false)
            {
                Mark();
                var s = _x;
                Road(34f);
                var a = new SectionTrigger.Spawn[first.Length];
                for (var i = 0; i < first.Length; i++) a[i] = Foe(first[i], s + 15f + i * 6f, Y);
                var t = Meet(_w, $"Hold_{s:0}", s + 3f, Y, s + 4f, s + 32f, banner, a);
                t.gate = Gates(_w, _root, s + 1.2f, s + 33f, Y, "Env_woodDark");
                t.clearedBanner = "THE ROAD IS HELD";
                t.noReinforce = true;
                t.secondWave = new SectionTrigger.Spawn[second.Length];
                for (var i = 0; i < second.Length; i++) t.secondWave[i] = Foe(second[i], s + 28f - i * 3f, Y);
                t.waveBanner = waveBanner;
                if (fire)
                {
                    var blaze = new System.Collections.Generic.List<GameObject>();
                    for (var i = 0; i < 9; i++)
                    {
                        var f = _w.Box("WagonFire", new Vector3(s + 17f + i * 0.45f, Y + 0.8f + i % 3 * 0.35f, 2.6f),
                            new Vector3(0.45f, 1.1f + i % 2 * 0.8f, 0.45f), i % 3 == 0 ? "Env_colorYellow" : "Env_colorRed", collide: false);
                        f.SetActive(false);
                        blaze.Add(f);
                    }
                    if (beacon) Beacon(s + 19f, blaze); else _w.Prop("town_cart", new Vector3(s + 19f, Y, 3f), 90f, 2.4f);
                    t.waveProps = Props(blaze);
                }
                return Road(4f);
            }

            /// <summary>A named fight: his entrance, men called at half strength, falling hazards near the end.</summary>
            public Journey Boss(EnemyKind kind, string def, string cast, string banner, string introBeat, bool hazards,
                float toughness = 0f, string midBeat = "", float blink = 0f, bool duel = false,
                BossPattern.Style style = BossPattern.Style.None)
            {
                Mark();
                var s = _x;
                Road(32f);
                var foe = Foe(kind, s + 22f, Y, 0f, def);
                foe.toughness = toughness;
                var t = Meet(_w, $"Boss_{s:0}", s + 3f, Y, s + 4f, s + 30f, banner, foe);
                t.gate = Gates(_w, _root, s + 1.2f, s + 31f, Y, "Env_woodDark");
                t.clearedBanner = "IT IS OVER";
                t.bossCast = cast; t.introBeat = introBeat;
                t.phaseBeats = new[] { "", midBeat, "" };
                t.blink = blink;
                t.phaseAt = new[] { 0.6f, 0.3f, 0f };
                // A duel on agreed terms: nobody is called in at half strength.
                t.phaseCalls = duel || style != BossPattern.Style.None ? System.Array.Empty<SectionTrigger.Spawn>() : new[] { Foe(EnemyKind.Bandit, s + 27f, Y) };
                t.bossStyle = style;
                if (hazards && (style == BossPattern.Style.None || style == BossPattern.Style.Warlord))
                {
                    var drops = new System.Collections.Generic.List<GameObject>();
                    for (var i = 0; i < 3; i++)
                    {
                        var d = Rock(_w, s + 9f + i * 7f, Y, i * 1.6f);
                        d.SetActive(false);
                        drops.Add(d);
                    }
                    t.phaseHazards = Props(drops);
                }
                return Road(4f);
            }

            /// <summary>A signal tower behind the road; its fire joins <paramref name="flames"/>.</summary>
            private void Beacon(float x, System.Collections.Generic.List<GameObject> flames)
            {
                foreach (var dx in new[] { -1.3f, 1.3f })
                    _w.Box("TowerLeg", new Vector3(x + dx, Y + 4f, 4.5f), new Vector3(0.45f, 8f, 0.45f), "Env_woodDark", collide: false);
                _w.Box("TowerDeck", new Vector3(x, Y + 8f, 4.5f), new Vector3(4f, 0.4f, 2f), "Env_wood", collide: false);
                for (var i = 0; i < 6; i++)
                {
                    var f = _w.Box("BeaconFire", new Vector3(x - 1f + i * 0.4f, Y + 8.9f + i % 3 * 0.3f, 4.5f),
                        new Vector3(0.4f, 1.3f + i % 2 * 0.9f, 0.4f), i % 3 == 0 ? "Env_colorYellow" : "Env_colorRed", collide: false);
                    f.SetActive(false);
                    flames.Add(f);
                }
            }

            /// <summary>A stretch where a messenger runs ahead and must not be lost.</summary>
            public Journey Pursuit(System.Action<Journey> road, bool wagon = false)
            {
                Mark();
                var runner = new GameObject($"Runner_{_x:0}");
                runner.transform.SetParent(_root, false);
                var r = runner.AddComponent<Runner>();
                r.from = _x + 6f;
                if (wagon)
                {
                    r.mount = _w.Prop("town_cart", new Vector3(r.from, Y, 0.9f), 90f, 2.4f);
                    if (r.mount != null) r.mount.SetActive(false);
                    r.startText = "THE WAGON IS MOVING — DO NOT LOSE IT"; r.awayText = "THE WAGON IS GETTING AWAY";
                }
                Road(10f);
                road(this);
                Road(8f);
                r.to = _x;
                return this;
            }

            /// <summary>A guarded piece of a key: the fight bars the way, the piece lies behind it.</summary>
            public Journey Piece(string banner, params EnemyKind[] foes) => Clue(null, banner, foes);

            /// <summary>A piece that goes by another name.</summary>
            public Journey Clue(string label, string banner, params EnemyKind[] foes)
            {
                Fight(banner, true, true, false, foes);
                Road(8f);
                var gem = _w.Box("KeyPiece", new Vector3(_x - 5f, Y + 0.9f, 0f), new Vector3(0.5f, 0.5f, 0.15f), "Env_colorRed", collide: false);
                var t = _w.Trigger($"Piece_{_x:0}", SectionTrigger.Kind.Collectible, _x - 5f, Y, 1.4f, 6f);
                t.gate = gem; t.piece = true;
                if (label != null) t.banner = label;
                return this;
            }

            /// <summary>The way that only the whole key opens.</summary>
            public Journey Barred(string missing = null, string opened = null)
            {
                Road(14f);
                var host = new GameObject($"Lock_{_x:0}");
                host.transform.SetParent(_root, false);
                host.transform.position = new Vector3(_x - 5f, Y, 0f);
                var bar = host.AddComponent<SectionLock>();
                if (missing != null) bar.missing = missing;
                if (opened != null) bar.opened = opened;
                bar.door = _w.Box("LockedDoor", new Vector3(_x - 5f, Y + 3f, 0f),
                    new Vector3(0.9f, 6f, 6f), "Env_woodDark", parent: host.transform);
                return this;
            }

            /// <summary>Slip up on sleepers and set one of the camp's fires behind them.</summary>
            public Journey FirePoint(string banner, params EnemyKind[] foes)
            {
                Sneak(banner, true, foes);
                Road(8f);
                var torch = _w.Box("Tinder", new Vector3(_x - 5f, Y + 0.6f, 0f), new Vector3(0.7f, 0.7f, 0.7f), "Env_woodDark", collide: false);
                var flames = new System.Collections.Generic.List<GameObject>();
                for (var i = 0; i < 6; i++)
                {
                    var f = _w.Box("CampFire", new Vector3(_x - 6.5f + i * 0.5f, Y + 0.8f + i % 3 * 0.4f, 2.8f),
                        new Vector3(0.45f, 1.2f + i % 2 * 0.9f, 0.45f), i % 3 == 0 ? "Env_colorYellow" : "Env_colorRed", collide: false);
                    f.SetActive(false);
                    flames.Add(f);
                }
                var t = _w.Trigger($"Fire_{_x:0}", SectionTrigger.Kind.Collectible, _x - 5f, Y, 1.4f, 6f);
                t.gate = torch; t.piece = true; t.banner = "FIRE SET"; t.waveProps = Props(flames);
                return this;
            }

            /// <summary>A stretch that must be crossed before an unseen clock runs out.</summary>
            public Journey Timed(float seconds, System.Action<Journey> road, bool tide = false, string[] say = null)
            {
                Mark();
                var clock = new GameObject($"Deadline_{_x:0}");
                clock.transform.SetParent(_root, false);
                var d = clock.AddComponent<Deadline>();
                d.from = _x + 2f; d.seconds = seconds;
                if (say != null) { d.startText = say[0]; d.midText = say[1]; d.lastText = say[2]; d.lateText = say[3]; }
                Road(8f);
                road(this);
                d.to = _x;
                if (tide)
                {
                    // Dark water under the road that climbs over it as the tide closes.
                    var sheet = _w.Box("Tide", new Vector3((d.from + d.to) * 0.5f, Y - 2.6f, 1f),
                        new Vector3(d.to - d.from + 8f, 0.3f, 9f), "Env_stoneDark", collide: false);
                    d.water = sheet.transform;
                    d.startText = "THE TIDE IS COMING IN — CROSS"; d.midText = "KNEE DEEP BEHIND YOU";
                    d.lastText = "THE ROAD IS ALMOST GONE"; d.lateText = "THE WATER TAKES YOU";
                }
                return Road(4f);
            }

            private bool _walking;

            /// <summary>The road ahead stays shut until this fight is won.</summary>
            private void RoadBar(SectionTrigger t, float x)
            {
                t.gate = _w.Box("RoadBar", new Vector3(x, Y + 2.2f, 0f), new Vector3(0.8f, 4.4f, 6f), "Env_woodDark", parent: _root);
                t.gate.SetActive(false);
            }

            /// <summary>Walk someone slower out over a stretch; the bar at its end waits for him.</summary>
            public Journey Walk(string who, System.Action<Journey> road)
            {
                Mark();
                var host = new GameObject($"Escort_{_x:0}");
                host.transform.SetParent(_root, false);
                var w = host.AddComponent<Escort>();
                w.who = who; w.from = _x + 6f;
                Road(10f);
                _walking = true;
                road(this);
                _walking = false;
                Road(12f);
                w.to = _x;
                w.door = _w.Box("EscortBar", new Vector3(_x - 5f, Y + 3f, 0f), new Vector3(0.9f, 6f, 6f), "Env_woodDark", parent: host.transform);
                return Road(4f);
            }

            /// <summary>Shield bearers in front, the rest behind them: go over, round, or through with a heavy.</summary>
            public Journey ShieldWall(string banner, params EnemyKind[] behind)
            {
                Mark();
                var s = _x;
                Road(32f);
                var spawns = new SectionTrigger.Spawn[2 + behind.Length];
                spawns[0] = Foe(EnemyKind.PikeGuard, s + 14f, Y, 0f, "shieldbearer");
                spawns[1] = Foe(EnemyKind.PikeGuard, s + 16f, Y, 0f, "shieldbearer");
                for (var i = 0; i < behind.Length; i++) spawns[2 + i] = Foe(behind[i], s + 21f + i * 3f, Y);
                var t = Meet(_w, $"Shields_{s:0}", s + 3f, Y, s + 4f, s + 30f, banner, spawns);
                t.gate = Gates(_w, _root, s + 1.2f, s + 31f, Y, "Env_woodDark");
                t.clearedBanner = "THE WALL IS BROKEN";
                _w.Say(s + 6f, Y, "SHIELDS: JUMP BEHIND, CLEAVE, OR BREAK THEIR GUARD");
                return Road(4f);
            }

            private SectionTrigger.Spawn Man(EnemyKind kind, float dx, SideTactics.Role role = SideTactics.Role.None, float up = 0f, float after = 0f, string def = "")
            {
                var f = Foe(kind, _x + dx, Y + up, 0f, def);
                f.role = role; f.after = after;
                return f;
            }

            /// <summary>A shut-in fight written man by man. The perch, when there is one, is over the middle.</summary>
            private Journey Squad(string banner, string hint, bool perch, params SectionTrigger.Spawn[] men)
            {
                Mark();
                var s = _x;
                Road(34f);
                if (perch) _w.Platform(s + 23f, s + 28f, Y + 3.2f);
                var t = Meet(_w, $"Squad_{s:0}", s + 5f, Y, s + 2f, s + 32f, banner, men);
                t.gate = Gates(_w, _root, s + 1.2f, s + 33f, Y, "Env_woodDark");
                t.clearedBanner = "THE WAY IS OPEN"; t.noReinforce = true;
                if (hint != null) _w.Say(s + 2.5f, Y, hint);
                return Road(4f);
            }

            public Journey ShieldAlone() => Squad("A SHIELD", "SHIELD: DODGE THROUGH AND STRIKE HIS BACK", false, Man(EnemyKind.PikeGuard, 17f, def: "shieldbearer"));
            public Journey AssassinAlone() => Squad("A KNIFE", "HE SLIPS LIGHT STRIKES — WAIT FOR HIS ATTACK", false, Man(EnemyKind.Assassin, 17f, SideTactics.Role.Assassin));
            public Journey HeavyAlone() => Squad("THE IRON SAMURAI", "SLOW AND UNSHAKEN — PARRY HIM OR STEP OUT", false, Man(EnemyKind.Samurai, 18f, SideTactics.Role.HeavySamurai));
            public Journey NinjaAlone() => Squad("ONE OF KAGEHIRA'S OWN", "WATCH THE GROUND WHEN HE VANISHES", false, Man(EnemyKind.RogueNinja, 18f, SideTactics.Role.EliteNinja));

            /// <summary>Bow above, shield ahead, knife behind: three problems with three different answers.</summary>
            public Journey Pincer() => Squad("BOW ABOVE, SHIELD AHEAD", "BLOCK THE ARROW ON THE FLASH AND IT GOES BACK", true,
                Man(EnemyKind.PikeGuard, 17f, def: "shieldbearer"), Man(EnemyKind.Ranged, 25.5f, SideTactics.Role.Perched, up: 3.2f),
                Man(EnemyKind.Assassin, 3.5f, SideTactics.Role.Assassin, after: 5f));

            /// <summary>A man who makes the others better. Break his orders, or take him first.</summary>
            public Journey Command() => Squad("HE GIVES THE ORDERS", "STRIKE THE COMMANDER WHILE HIS HAND IS UP", false,
                Man(EnemyKind.PikeGuard, 14f), Man(EnemyKind.Bandit, 17f), Man(EnemyKind.EliteWarrior, 25f, SideTactics.Role.Commander));

            /// <summary>The slow one you must not block, and the quick one you want to.</summary>
            public Journey HammerAndKnife() => Squad("THE HAMMER AND THE KNIFE", null, false,
                Man(EnemyKind.Samurai, 17f, SideTactics.Role.HeavySamurai), Man(EnemyKind.Assassin, 24f, SideTactics.Role.Assassin, after: 4f));

            /// <summary>An empty flat stretch for the AI checks; it must sit just before End (the check finds it by length).</summary>
            public Journey Yard(float length) => Road(length);

            // ---- interactive pieces (Breakable / FireVent): strike to break or use

            private Breakable Breaker(Breakable.Kind kind, float x, float y, float hp, string label, out Transform visual)
            {
                var host = new GameObject($"{kind}_{x:0}");
                host.transform.SetParent(_root, false);
                host.transform.position = new Vector3(x, y, 0f);
                var b = host.AddComponent<Breakable>();
                b.kind = kind; b.hp = hp; b.label = label;
                var v = new GameObject("Visual");
                v.transform.SetParent(host.transform, false);
                b.visual = v;
                visual = v.transform;
                return b;
            }

            private void Dress(string prop, Transform under, Vector3 at, float yaw, float scale)
            {
                var go = _w.Prop(prop, at, yaw, scale);
                if (go != null) go.transform.SetParent(under, true);
            }

            /// <summary>A door or barricade across the road: it holds until it is struck down.</summary>
            public Journey Barricade(string banner = null, float hp = 30f)
            {
                Mark();
                Road(12f);
                var x = _x - 5f;
                var b = Breaker(Breakable.Kind.Barricade, x, Y, hp, "", out var v);
                var wall = _w.Box("Barricade", new Vector3(x, Y + 2.2f, 0f), new Vector3(0.7f, 4.4f, 6f), "Env_woodDark", parent: v);
                b.blocker = wall.GetComponent<Collider>();
                Dress("survival_fence-fortified", v, new Vector3(x - 0.5f, Y, 0f), 90f, 1.6f);
                _w.Say(x - 7f, Y, banner ?? "BARRED — STRIKE IT DOWN");
                return Road(4f);
            }

            private void Barrel(float x)
            {
                var b = Breaker(Breakable.Kind.Barrel, x, Y, 8f, "", out var v);
                var go = _w.Prop("jp_barrel_a", new Vector3(x, Y, 0.6f), 0f, 1.3f);
                if (go != null) go.transform.SetParent(v, true);
                else _w.Box("Barrel", new Vector3(x, Y + 0.6f, 0.6f), new Vector3(0.9f, 1.2f, 0.9f), "Env_colorRed", collide: false, parent: v);
                _w.Box("PowderMark", new Vector3(x, Y + 0.7f, 0.1f), new Vector3(0.5f, 0.12f, 0.05f), "Env_colorRed", collide: false, parent: v);
            }

            /// <summary>A fight among powder barrels: one strike near them takes the whole group with it.</summary>
            public Journey Powder(string banner, params EnemyKind[] foes)
            {
                var s = _x;
                Fight(banner, false, false, false, foes);
                Barrel(s + 13f); Barrel(s + 19f); Barrel(s + 24f);
                return this;
            }

            /// <summary>Enemy supplies after a fight: break every crate (they count as the level's pieces).</summary>
            public Journey Supplies(string banner, int crates, params EnemyKind[] foes)
            {
                Fight(banner, true, false, false, foes);
                Road(4f + crates * 3f);
                for (var i = 0; i < crates; i++)
                {
                    var x = _x - 3f - i * 3f;
                    var b = Breaker(Breakable.Kind.Crate, x, Y, 14f, "SUPPLIES WRECKED", out var v);
                    b.piece = true;
                    _w.Box("Crate", new Vector3(x, Y + 0.6f, 0.5f), new Vector3(1.2f, 1.2f, 1.2f), "Env_jpk_Timber", collide: false, parent: v);
                    _w.Box("Strap", new Vector3(x, Y + 0.6f, -0.12f), new Vector3(1.25f, 0.18f, 0.05f), "Env_woodDark", collide: false, parent: v);
                }
                return Road(4f);
            }

            /// <summary>A watchtower with archers on its deck; strike the legs and the deck comes down with them.</summary>
            public Journey Tower(string banner, int archers = 2)
            {
                Mark();
                var s = _x;
                Road(30f);
                var x = s + 17f; var deck = Y + 4.2f;
                var b = Breaker(Breakable.Kind.Tower, x, Y, 30f, "THE TOWER IS DOWN", out var v);
                b.deckY = deck;
                foreach (var dx in new[] { -1.6f, 1.6f })
                    _w.Box("TowerLeg", new Vector3(x + dx, Y + 2.1f, 1.2f), new Vector3(0.45f, 4.2f, 0.45f), "Env_woodDark", collide: false, parent: v);
                _w.Box("TowerBrace", new Vector3(x, Y + 2f, 1.2f), new Vector3(3.6f, 0.25f, 0.25f), "Env_woodDark", collide: false, parent: v);
                var top = _w.Box("TowerDeck", new Vector3(x, deck - 0.3f, 0f), new Vector3(4.4f, 0.6f, 4f), "Env_wood", parent: v);
                W.OneWay(top, deck);
                _w.Box("TowerRail", new Vector3(x, deck + 0.5f, 1.6f), new Vector3(4.4f, 1f, 0.2f), "Env_woodDark", collide: false, parent: v);
                _w.Spans.Add(new SectionFloor.Span { s0 = x - 2.2f, s1 = x + 2.2f, y0 = deck, y1 = deck });
                var foes = new SectionTrigger.Spawn[archers];
                for (var i = 0; i < archers; i++) foes[i] = Foe(EnemyKind.Ranged, x - 1f + i * 2f, deck);
                Meet(_w, $"Tower_{s:0}", s + 3f, Y, x - 2f, x + 2f, banner, foes);
                _w.Say(x - 6f, Y, "STRIKE THE LEGS");
                return Road(4f);
            }

            /// <summary>A guarded cage: clear the guards, break the lock, and the prisoner walks free (a piece).</summary>
            public Journey Cage(string label, string banner, params EnemyKind[] foes)
            {
                Fight(banner, true, false, false, foes);
                Road(8f);
                var x = _x - 4f;
                var b = Breaker(Breakable.Kind.Cage, x, Y, 16f, label, out var v);
                b.piece = true;
                for (var i = 0; i < 6; i++)
                    _w.Box("Bar", new Vector3(x - 1.1f + i * 0.44f, Y + 1.2f, 1.2f), new Vector3(0.12f, 2.4f, 0.12f), "Env_stoneDark", collide: false, parent: v);
                _w.Box("CageTop", new Vector3(x, Y + 2.45f, 1.6f), new Vector3(2.6f, 0.2f, 1.2f), "Env_woodDark", collide: false, parent: v);
                var src = Resources.Load<GameObject>("Prefabs/Cast/TOKU");
                if (src != null)
                {
                    var who = (GameObject)PrefabUtility.InstantiatePrefab(src, _root);
                    who.transform.SetPositionAndRotation(new Vector3(x, Y, 1.7f), Quaternion.Euler(0f, 180f, 0f));
                    foreach (var c in who.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                    b.part = who.transform;
                }
                return Road(4f);
            }

            /// <summary>A shut gate and the lever that lifts it: strike the lever to open the way.</summary>
            public Journey LeverGate(string banner = "STRIKE THE LEVER")
            {
                Mark();
                Road(16f);
                var gx = _x - 4f; var lx = gx - 5f;
                var gate = _w.Box("LeverGate", new Vector3(gx, Y + 2.4f, 0f), new Vector3(0.6f, 4.8f, 6f), "Env_stoneDark");
                for (var i = 0; i < 4; i++)
                    _w.Box("GateBand", new Vector3(gx - 0.32f, Y + 0.6f + i * 1.2f, 0f), new Vector3(0.05f, 0.18f, 5.8f), "Env_woodDark", collide: false, parent: gate.transform);
                var b = Breaker(Breakable.Kind.Lever, lx, Y, 1f, "THE GATE LIFTS", out var v);
                b.gate = gate;
                _w.Box("LeverPost", new Vector3(lx, Y + 0.55f, 0.9f), new Vector3(0.5f, 1.1f, 0.5f), "Env_stoneDark", collide: false, parent: v);
                var pivot = new GameObject("Handle").transform;
                pivot.SetParent(b.transform, false);
                pivot.position = new Vector3(lx, Y + 1.1f, 0.9f);
                pivot.localRotation = Quaternion.Euler(0f, 0f, 35f);
                _w.Box("Grip", pivot.position + Vector3.up * 0.55f, new Vector3(0.16f, 1.1f, 0.16f), "Env_colorRed", collide: false, parent: pivot);
                b.part = pivot;
                b.visual = null;   // a lever is used, not broken
                _w.Say(lx - 6f, Y, banner);
                return Road(4f);
            }

            /// <summary>A cracked wall at road level hides a small room with a keepsake; the roof above is the way round.</summary>
            public Journey Secret()
            {
                Mark();
                var s = _x;
                Road(24f);
                var x = s + 9f;
                _w.Platform(s + 3f, s + 6f, Y + 1.35f);
                var roof = _w.Box("SecretRoof", new Vector3(x + 3.8f, Y + 2.6f - 0.3f, 0f), new Vector3(8f, 0.6f, 6f), "Env_stone");
                W.OneWay(roof, Y + 2.6f);
                _w.Spans.Add(new SectionFloor.Span { s0 = x - 0.2f, s1 = x + 7.8f, y0 = Y + 2.6f, y1 = Y + 2.6f });
                var b = Breaker(Breakable.Kind.SecretWall, x, Y, 12f, "", out var v);
                var wall = _w.Box("CrackedWall", new Vector3(x, Y + 1.15f, 0f), new Vector3(0.6f, 2.3f, 6f), "Env_stone", parent: v);
                b.blocker = wall.GetComponent<Collider>();
                _w.Box("Crack", new Vector3(x - 0.32f, Y + 1.2f, 0f), new Vector3(0.04f, 1.5f, 0.12f), "Env_stoneDark", collide: false, parent: v);
                _w.Box("Crack2", new Vector3(x - 0.32f, Y + 1.5f, 0.25f), new Vector3(0.04f, 0.12f, 0.6f), "Env_stoneDark", collide: false, parent: v);
                Keepsake(_w, x + 4f, Y);
                return Road(4f);
            }

            // ---- the shape of the land

            /// <summary>Up, and it stays up: ledges to jump, each a little higher.</summary>
            public Journey Rise(int steps, string mat = "Env_stone", string body = "Env_stoneDark", bool keep = false, string lamp = null)
            {
                Mark();
                for (var i = 0; i < steps; i++)
                {
                    Y += 1.35f; _w.Base = Y;
                    var len = i == steps - 1 ? 9f : 4.6f + (_x + i) % 1.5f;
                    _w.Slab(_x, _x + len, Y, mat, body);
                    if (lamp != null && i % 2 == 0) _w.Prop(lamp, new Vector3(_x + 1.4f, Y, 2.3f), 0f, 2.2f);
                    _x += len;
                }
                if (keep) Keepsake(_w, _x - 4f, Y);
                Mark();
                return this;
            }

            /// <summary>Down again, ledge by ledge.</summary>
            public Journey Drop(int steps, string mat = "Env_stone", string body = "Env_stoneDark")
            {
                Mark();
                for (var i = 0; i < steps; i++)
                {
                    Y = Mathf.Max(0f, Y - 1.35f); if (Y < 0.2f) Y = 0f; _w.Base = Y;
                    var len = 5f + (_x + i) % 1.5f;
                    _w.Slab(_x, _x + len, Y, mat, body);
                    _x += len;
                }
                return this;
            }

            /// <summary>Indoors: plaster and posts behind him, lit paper windows, a beam overhead. With foes it is a fight.</summary>
            public Journey Room(string say, float length, string banner, bool gate, params EnemyKind[] foes)
            {
                var s = _x;
                if (foes.Length > 0) Fight(banner, gate, false, false, foes); else { Mark(); Road(length); }
                var e = _x;
                if (say != null) _w.Say(s + 5f, Y, say);
                _w.Box("RoomFloor", new Vector3((s + e) * 0.5f, Y + 0.02f, 0f), new Vector3(e - s, 0.06f, 6.1f), "Env_wood", collide: false);
                _w.Box("RoomWall", new Vector3((s + e) * 0.5f, Y + 3f, 3.3f), new Vector3(e - s, 6f, 0.3f), "Env_jpk_Plaster", collide: false);
                _w.Box("RoomSill", new Vector3((s + e) * 0.5f, Y + 0.5f, 3.1f), new Vector3(e - s, 1f, 0.2f), "Env_jpk_TimberDark", collide: false);
                _w.Box("RoomBeam", new Vector3((s + e) * 0.5f, Y + 5.8f, 2.4f), new Vector3(e - s + 1f, 0.6f, 2f), "Env_jpk_TimberDark", collide: false);
                var n = 0;
                string[] stuff = { "jp_tansu", "jp_ricebale_stack", "jp_barrel_a", "jp_basket_tall", "jp_tub_a", "jp_ricebag" };
                for (var x = s + 0.4f; x < e; x += 4.2f, n++)
                {
                    _w.Box("RoomPost", new Vector3(x, Y + 3f, 3f), new Vector3(0.35f, 6f, 0.35f), "Env_jpk_Timber", collide: false);
                    if (x + 3.5f > e) break;
                    if (n % 2 == 0) _w.Box("Window", new Vector3(x + 2.1f, Y + 3.1f, 3.1f), new Vector3(2.4f, 1.8f, 0.1f), "Env_jpk_Glow", collide: false);
                    else _w.Prop(stuff[(n / 2 + (int)s) % stuff.Length], new Vector3(x + 2.1f, Y, 2.3f), 180f, 1.8f);
                }
                return this;
            }

            private readonly List<(float x0, float x1, float y)> _banks = new();

            /// <summary>Land behind every long high stretch so far, with trees on it: without it the scenery stands in the
            /// valley, hidden by the road. Call before Landmarks, which then stand on it.</summary>
            public Journey Banks(string mat, params string[] trees)
            {
                foreach (var (x0, x1, top) in _w.Ground.ToArray())
                {
                    if (top < 1.2f || x1 - x0 < 5f) continue;
                    var y = top - 0.5f;
                    _w.Box("Bank", new Vector3((x0 + x1) * 0.5f, (y - 1.4f) * 0.5f, 9.2f), new Vector3(x1 - x0, y + 1.4f, 12f), mat, collide: false);
                    _banks.Add((x0, x1, y));
                    for (var x = x0 + 2f; x < x1 - 1f; x += 4.5f + (x * 5f) % 3f)
                        _w.Prop(trees[(int)(x * 3f) % trees.Length], new Vector3(x, y, 9f + (x * 11f) % 5f), (x * 47f) % 360f, 1.6f + (x * 3f) % 0.9f);
                }
                return this;
            }

            /// <summary>Buildings and camp pieces behind the road, from here to wherever the level is when it is called.</summary>
            public Journey Landmarks(float from, float every, float scale, params string[] props)
            {
                var i = 0;
                for (var x = from; x < _x; x += every + (x * 7f) % 5f, i++)
                {
                    var y = -1.2f;
                    foreach (var b in _banks) if (x >= b.x0 && x <= b.x1) y = b.y;
                    _w.Prop(props[i % props.Length], new Vector3(x, y, 8f + x * 3f % 4f), 180f + (x * 13f) % 30f - 15f, scale);
                }
                return this;
            }

            /// <summary>Over the roofs: each its own height, with a drop between.</summary>
            public Journey Roofs(int count, bool keep = false, string top = "Env_jpk_Tile", string body = "Env_jpk_Plaster", string eave = "Env_jpk_TimberDark")
            {
                Mark();
                float[] up = { 1.35f, 2.2f, 1.2f, 2.5f, 1.6f };
                var pick = (int)(_x * 3f) % up.Length;
                for (var i = 0; i < count; i++)
                {
                    var h = Y + (i == 0 ? 1.35f : up[(pick + i) % up.Length]);
                    var len = 5.4f + (_x + i * 2f) % 2.4f;
                    _w.Slab(_x, _x + len, h, top, body);
                    _w.Box("Eave", new Vector3(_x + len * 0.5f, h - 0.32f, 0f), new Vector3(len + 0.5f, 0.24f, 6.6f), eave, collide: false);
                    if (keep && i == count - 1) Keepsake(_w, _x + len * 0.5f, h);
                    _x += len;
                    if (i < count - 1) { _w.Pit(_x, _x + 2.5f); _x += 2.5f; }
                }
                return Road(7f);
            }

            /// <summary>Water across the road, and stones to cross it by: near ones, far ones, one a little high.</summary>
            public Journey Stream(int stones, string stone = "Env_stone", string water = "Env_jpk_Cloth")
            {
                Mark();
                var s = _x;
                _x += 2.4f;
                for (var i = 0; i < stones; i++)
                {
                    var len = 1.9f + (_x * 3f) % 1.1f;
                    // Off the low stone the leap is a short one: he lands late on it.
                    var low = i % 3 == 2 && i % 2 == 0 ? 0.7f : 0f;
                    len += low;
                    _w.Slab(_x, _x + len, Y + (i % 3 == 1 ? 0.35f : i % 3 == 2 ? -0.25f : 0f), stone, "Env_stoneDark");
                    _x += len + (i % 2 == 0 ? 2.8f : 2.2f) - low;
                }
                _w.Pit(s, _x);
                _w.Box("Water", new Vector3((s + _x) * 0.5f, Y - 1.5f, 1.5f), new Vector3(_x - s, 0.1f, 9f), water, collide: false);
                return Road(8f);
            }

            /// <summary>Uneven ground: field walls, drifts, ledges. Each number is a height above the road.</summary>
            public Journey Terraces(string top, string body, bool keep, params float[] heights)
            {
                Mark();
                var high = 0;
                for (var i = 0; i < heights.Length; i++) if (heights[i] > heights[high]) high = i;
                for (var i = 0; i < heights.Length; i++)
                {
                    var len = 5f + (_x * 2f + i) % 2.6f;
                    _w.Slab(_x, _x + len, Y + heights[i], top, body);
                    if (keep && i == high) Keepsake(_w, _x + len * 0.5f, Y + heights[i]);
                    _x += len;
                }
                return Road(7f);
            }

            /// <summary>Plank walks on posts over black water, a step between each.</summary>
            public Journey Stilts(int decks, bool keep = false, string water = "Env_jpk_Cloth")
            {
                Mark();
                var s = _x;
                _x += 2f;
                for (var i = 0; i < decks; i++)
                {
                    var len = 5.5f + (_x * 3f) % 2.5f;
                    var top = Y + (i % 3 == 1 ? 0.6f : i % 3 == 2 ? 0.2f : 0f);
                    _w.Box("Deck", new Vector3(_x + len * 0.5f, top - 0.25f, 0f), new Vector3(len, 0.5f, 4.6f), "Env_wood");
                    foreach (var at in new[] { 0.4f, len - 0.4f })
                        _w.Box("Stilt", new Vector3(_x + at, top - 2.6f, 0.6f), new Vector3(0.35f, 4.4f, 0.35f), "Env_woodDark", collide: false);
                    _w.Box("Rail", new Vector3(_x + len * 0.5f, top + 0.8f, 2.2f), new Vector3(len, 0.12f, 0.12f), "Env_woodDark", collide: false);
                    _w.Spans.Add(new SectionFloor.Span { s0 = _x, s1 = _x + len, y0 = top, y1 = top });
                    _w.Ground.Add((_x, _x + len, top));
                    _w.Walk.Add((_x, _x + len, top));
                    if (keep && i == decks - 1) Keepsake(_w, _x + len * 0.5f, top);
                    _x += len + 2.2f;
                }
                _w.Pit(s, _x);
                _w.Box("Water", new Vector3((s + _x) * 0.5f, Y - 1.7f, 1.5f), new Vector3(_x - s, 0.1f, 9f), water, collide: false);
                return Road(8f);
            }

            /// <summary>Broken pillars over a drop: short landings, uneven heights.</summary>
            public Journey Pillars(int count, string mat = "Env_stone")
            {
                Mark();
                var len = count * 5f + 2.6f;
                _w.Pit(_x, _x + len);
                for (var i = 0; i < count; i++)
                {
                    var x = _x + 2.6f + i * 5f;
                    _w.Slab(x, x + 2.4f, Y + (i % 3 == 1 ? 0.5f : i % 3 == 2 ? -0.35f : 0f), mat, "Env_stoneDark");
                }
                _x += len;
                return Road(8f);
            }

            /// <summary>Through the rock: wall behind, roof above, a stone lamp here and there.</summary>
            public Journey Cave(string say, float length)
            {
                Mark();
                var s = _x;
                Road(length);
                var mid = s + length * 0.5f;
                _w.Box("CaveWall", new Vector3(mid, Y + 3f, 3.6f), new Vector3(length, 7f, 0.8f), "Env_stoneDark", collide: false);
                _w.Box("CaveRoof", new Vector3(mid, Y + 6.6f, 1.6f), new Vector3(length + 1f, 1.6f, 4.6f), "Env_stoneDark", collide: false);
                for (var x = s + 1.5f; x < s + length - 1f; x += 2.3f + (x * 5f) % 1.6f)
                {
                    var h = 0.9f + (x * 7f) % 1.5f;
                    _w.Box("Stalactite", new Vector3(x, Y + 5.9f - h * 0.5f, 1.8f + x % 1.2f), new Vector3(0.45f, h, 0.45f), "Env_stone", collide: false)
                        .transform.rotation = Quaternion.Euler(0f, 45f, 0f);
                }
                for (var x = s + 5f; x < s + length - 2f; x += 11f) _w.Prop("jpk_toro", new Vector3(x, Y, 2.5f), 180f, 1.5f);
                if (say != null) _w.Say(s + 6f, Y, say);
                return Road(3f);
            }

            /// <summary>Tall growth close behind the road, all the way to here.</summary>
            public Journey Grove(string prop, float every, float scale)
            {
                for (var x = 4f; x < _x; x += every + (x * 11f) % (every * 0.6f))
                    _w.Prop(prop, new Vector3(x, -1.2f, 4f + (x * 5f) % 2.4f), (x * 37f) % 360f, scale * (0.85f + (x * 3f) % 0.4f));
                return this;
            }

            /// <summary>Goro on his own road: his men at half strength, then he brings the road down.</summary>
            public Journey Goro()
            {
                var s = _x;
                Mark();
                Road(34f);
                var goro = Meet(_w, "Goro", s + 4f, Y, s + 3f, s + 30f, "THE TOLL-CAPTAIN", Foe(EnemyKind.Chief, s + 22f, Y, 0f, "goro"));
                goro.gate = Gates(_w, _root, s + 2.2f, s + 31f, Y, "Env_woodDark");
                goro.clearedBanner = "HIS MEN DRAG HIM OFF THE ROAD";
                goro.phaseBeats = new[] { "toll_mid", "toll_last", "toll_death" };
                goro.phaseAt = new[] { 0.62f, 0.28f, 0f };
                goro.phaseCalls = new[] { Foe(EnemyKind.Ranged, s + 28f, Y), Foe(EnemyKind.Bandit, s + 5f, Y) };
                var drops = new System.Collections.Generic.List<GameObject>();
                for (var i = 0; i < 3; i++) { var d = Rock(_w, s + 8f + i * 7f, Y, i * 1.6f); d.name = $"RoadFall_{i}"; d.SetActive(false); drops.Add(d); }
                goro.phaseHazards = drops.ToArray();
                return Road(6f);
            }

            // ---- pieces written for one mission's own idea

            /// <summary>People in a pen that has been set alight. The guards are in the way, not in a ring:
            /// fight them or go past them, but the fire does not wait.</summary>
            public Journey Pen(string label, string shout, float seconds, params EnemyKind[] foes)
            {
                Mark();
                var s = _x;
                Road(34f);
                var spawns = new SectionTrigger.Spawn[foes.Length];
                for (var i = 0; i < foes.Length; i++) spawns[i] = Foe(foes[i], s + 15f + i * 5f, Y);
                var met = Meet(_w, $"Pen_{s:0}", s + 3f, Y, s + 2f, s + 32f, shout, spawns);
                met.noReinforce = true; met.clearedBanner = "NO ONE ELSE IN THE WAY";
                var x = s + 28f;
                var b = Breaker(Breakable.Kind.Cage, x, Y, 14f, label, out var v);
                b.piece = true;
                for (var i = 0; i < 10; i++)
                    _w.Box("Bar", new Vector3(x - 1.8f + i * 0.4f, Y + 1.2f, 1.2f), new Vector3(0.12f, 2.4f, 0.12f), "Env_woodDark", collide: false, parent: v);
                _w.Box("PenTop", new Vector3(x, Y + 2.45f, 1.9f), new Vector3(4f, 0.18f, 1.6f), "Env_wood", collide: false, parent: v);
                var src = Resources.Load<GameObject>("Prefabs/Cast/TOKU");
                if (src != null)
                {
                    var who = (GameObject)PrefabUtility.InstantiatePrefab(src, _root);
                    who.transform.SetPositionAndRotation(new Vector3(x, Y, 1.9f), Quaternion.Euler(0f, 180f, 0f));
                    foreach (var c in who.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                    b.part = who.transform;
                }
                var fire = new GameObject("PenFire").transform;
                fire.SetParent(_root, false);
                fire.position = new Vector3(x, Y, 3.2f);
                for (var i = 0; i < 9; i++)
                    _w.Box("Flame", new Vector3(x - 2.2f + i * 0.55f, Y + 1f + i % 3 * 0.2f, 3.2f), new Vector3(0.5f, 2f + i % 2 * 0.8f, 0.5f),
                        i % 3 == 0 ? "Env_colorYellow" : "Env_colorRed", collide: false, parent: fire);
                var clock = new GameObject($"Deadline_{s:0}");
                clock.transform.SetParent(_root, false);
                var d = clock.AddComponent<Deadline>();
                d.from = s + 4f; d.to = x; d.seconds = seconds; d.save = b; d.fire = fire;
                d.startText = shout; d.midText = "THE FIRE IS AT THE BARS"; d.lastText = "THE ROOF IS CATCHING — NOW"; d.lateText = "TOO LATE FOR THEM";
                return Road(4f);
            }

            /// <summary>Stones that must be struck in the order their flames show.</summary>
            public Journey Seals(string say, params int[] order)
            {
                Mark();
                var s = _x; var n = order.Length;
                Road(14f + n * 4.5f);
                var host = new GameObject($"Seals_{s:0}");
                host.transform.SetParent(_root, false);
                host.transform.position = new Vector3(s + 6f + (n - 1) * 2.25f, Y, 0f);
                var seal = host.AddComponent<SealStones>();
                seal.order = order; seal.stones = new Breakable[n]; seal.flames = new GameObject[n];
                for (var i = 0; i < n; i++)
                {
                    var x = s + 6f + i * 4.5f;
                    var b = Breaker(Breakable.Kind.Lever, x, Y, 1f, "", out var v);
                    _w.Box("Plinth", new Vector3(x, Y + 0.45f, 1.1f), new Vector3(1.3f, 0.9f, 1f), "Env_stoneDark", collide: false, parent: v);
                    _w.Box("Stone", new Vector3(x, Y + 1.25f, 1.1f), new Vector3(0.8f, 0.8f, 0.7f), "Env_stone", collide: false, parent: v);
                    var flame = new GameObject("Flame");
                    flame.transform.SetParent(_root, false);
                    flame.transform.position = new Vector3(x, Y + 2.2f, 1.1f);
                    foreach (var (dx, h, mat) in new[] { (-0.2f, 0.9f, "Env_colorRed"), (0f, 1.3f, "Env_colorYellow"), (0.2f, 0.8f, "Env_colorRed") })
                        _w.Box("Tongue", new Vector3(x + dx, Y + 1.7f + h * 0.5f, 1.1f), new Vector3(0.3f, h, 0.3f), mat, collide: false, parent: flame.transform);
                    seal.stones[i] = b; seal.flames[i] = flame;
                }
                seal.door = _w.Box("SealDoor", new Vector3(_x - 2.5f, Y + 3f, 0f), new Vector3(0.9f, 6f, 6f), "Env_stoneDark", parent: host.transform);
                _w.Say(s + 1.5f, Y, say);
                return Road(6f);
            }

            /// <summary>One exchange of a duel fought across the whole level: he breaks off and waits further on.</summary>
            public Journey Exchange(EnemyKind kind, string def, string cast, string banner, float yieldAt, string yieldText, float toughness)
            {
                var s = _x;
                Boss(kind, def, cast, banner, "", false, toughness, "", 0f, true);
                foreach (var t in _root.GetComponentsInChildren<SectionTrigger>(true))
                    if (t.name == $"Boss_{s:0}") { t.yieldAt = yieldAt; t.yieldText = yieldText; t.clearedBanner = yieldText; t.phaseAt = new[] { -1f, -1f, -1f }; t.phaseBeats = System.Array.Empty<string>(); }
                return this;
            }

            // ---- tension: every piece warns, can be answered, and is a prefab in Resources/Props/Hazards

            /// <summary>A rope bridge that goes span by span behind whoever steps on it. Keep running.</summary>
            public Journey RopeBridge(int spans = 5)
            {
                Mark();
                _w.Say(_x - 5f, Y, "THE ROPES ARE FRAYED — DO NOT STOP");
                var len = spans * 3f;
                _w.Pit(_x, _x + len);
                CollapsePlatform last = null;
                for (var i = 0; i < spans; i++)
                {
                    var x = _x + 1.5f + i * 3f;
                    var cp = HazardPrefab("BridgeSpan", MakeSpan, _root, new Vector3(x, Y, 0f)).GetComponent<CollapsePlatform>();
                    if (last != null) last.next = cp;
                    last = cp;
                    _w.Spans.Add(new SectionFloor.Span { s0 = x - 1.5f, s1 = x + 1.5f, y0 = Y, y1 = Y });
                    _w.Walk.Add((x - 1.5f, x + 1.5f, Y));
                }
                _x += len;
                return Road(8f);
            }

            /// <summary>Logs let go down the road at him: jump them.</summary>
            public Journey Logs(int count = 1)
            {
                Mark();
                Road(26f + count * 4f);
                for (var i = 0; i < count; i++)
                {
                    var log = HazardPrefab("RollingLog", MakeLog, _root, new Vector3(_x - 3f - i * 2f, Y, 0f)).GetComponent<RollingLog>();
                    log.distance = 22f; log.phase = i * 2.4f;
                }
                _w.Say(_x - 25f - count * 4f, Y, "LOGS ON THE ROAD — JUMP THEM");
                return Road(4f);
            }

            /// <summary>They are in the thicket. It shakes for a second before they come out, ahead and behind.</summary>
            public Journey Ambush(string banner, params EnemyKind[] foes)
            {
                Mark();
                var s = _x;
                Road(30f);
                var spawns = new SectionTrigger.Spawn[foes.Length];
                var hides = new GameObject[foes.Length];
                for (var i = 0; i < foes.Length; i++)
                {
                    // First ahead, then behind: never on top of him.
                    var x = s + 12f + (i % 2 == 0 ? 5.5f + i * 2f : -5.5f - i);
                    spawns[i] = Foe(foes[i], x, Y);
                    hides[i] = HazardPrefab("AmbushThicket", MakeThicket, _root, new Vector3(x, Y, 0f));
                }
                var t = Meet(_w, $"Ambush_{s:0}", s + 12f, Y, s + 2f, s + 29f, "THE THICKET MOVES", spawns);
                t.hideouts = hides; t.springDelay = 1.1f; t.noReinforce = true; t.clearedBanner = banner;
                // With someone in tow the road ahead stays shut: run past this and they would wait for good.
                if (_walking) RoadBar(t, s + 29.5f);
                return Road(4f);
            }

            /// <summary>The road itself is burning: cross on the stones.</summary>
            public Journey BurningPath(int stones = 3)
            {
                Mark();
                _w.Say(_x - 5f, Y, "THE ROAD IS BURNING — USE THE STONES");
                var len = stones * 5f + 2.6f;
                _w.Pit(_x, _x + len);
                for (var i = 0; i <= stones; i++)
                {
                    var fx = _x + 1.3f + i * 5f;
                    HazardPrefab("FireBed", MakeFire, _root, new Vector3(fx, Y - 1.5f, 0f));
                    _w.Box("Embers", new Vector3(fx, Y - 1.7f, 0f), new Vector3(2.6f, 0.4f, 5f), "Env_dirtDark", collide: false);
                    if (i == stones) break;
                    var x = _x + 2.6f + i * 5f;
                    _w.Box("Stone", new Vector3(x + 1.2f, Y - 1.1f, 0f), new Vector3(2.4f, 2.2f, 3.4f), "Env_stone");
                    _w.Spans.Add(new SectionFloor.Span { s0 = x, s1 = x + 2.4f, y0 = Y, y1 = Y });
                    _w.Walk.Add((x, x + 2.4f, Y));
                }
                _x += len;
                return Road(8f);
            }

            /// <summary>A shut-in fight under a loose cliff: the glow says where. It falls on them as well.</summary>
            public Journey RockFight(string banner, params EnemyKind[] foes)
            {
                var s = _x;
                Fight(banner, true, false, false, foes);
                var rocks = new GameObject[3];
                for (var i = 0; i < 3; i++)
                {
                    rocks[i] = Rock(_w, s + 8f + i * 7f, Y, i * 1.6f);
                    rocks[i].SetActive(false);
                }
                FightTrigger(s).fightHazards = rocks;
                return this;
            }

            /// <summary>A shut-in fight with logs coming down the middle of it.</summary>
            public Journey LogFight(string banner, params EnemyKind[] foes)
            {
                var s = _x;
                Fight(banner, true, false, false, foes);
                var log = HazardPrefab("RollingLog", MakeLog, _root, new Vector3(s + 27.5f, Y, 0f));
                log.GetComponent<RollingLog>().distance = 24f;
                log.SetActive(false);
                FightTrigger(s).fightHazards = new[] { log };
                return this;
            }

            private SectionTrigger FightTrigger(float s)
            {
                foreach (var t in _root.GetComponentsInChildren<SectionTrigger>(true)) if (t.name == $"Fight_{s:0}") return t;
                throw new System.Exception($"no fight at {s:0}");
            }

            /// <summary>Two ways on: the road, where they wait in the thicket, or the roofs, for whoever spots the lantern.</summary>
            public Journey Fork(string banner, params EnemyKind[] foes)
            {
                var s = _x;
                Road(6f);
                _w.Platform(s + 2.5f, s + 6f, Y + 1.35f);
                _w.Prop("town_lantern", new Vector3(s + 6f, Y + 1.35f, 1.6f), 0f, 1.4f);
                Ambush(banner, foes);
                for (var x = s + 7.5f; x < s + 34f; x += 6.6f)
                {
                    _w.Platform(x, x + 4.4f, Y + 2.7f + Mathf.Repeat(x - s, 13.2f) / 13.2f);
                }
                Keepsake(_w, s + 29f, Y + 3.8f);
                return Road(3f);
            }

            /// <summary>Fire vents across the road on a cycle; a flicker warns before each burst.</summary>
            public Journey Vents(int count = 3)
            {
                Mark();
                Road(6f + count * 5f);
                for (var i = 0; i < count; i++)
                {
                    var x = _x - 3f - i * 5f;
                    var host = new GameObject($"FireVent_{x:0}");
                    host.transform.SetParent(_root, false);
                    host.transform.position = new Vector3(x, Y, 0f);
                    var vent = host.AddComponent<FireVent>();
                    vent.phase = i * 1.3f;
                    _w.Box("Grate", new Vector3(x, Y + 0.02f, 0f), new Vector3(1.6f, 0.06f, 2f), "Env_stoneDark", collide: false, parent: host.transform);
                    var flames = new System.Collections.Generic.List<GameObject>();
                    for (var k = 0; k < 4; k++)
                    {
                        var pivot = new GameObject("Flame").transform;
                        pivot.SetParent(host.transform, false);
                        pivot.localPosition = new Vector3(-0.6f + k * 0.4f, 0f, 0f);
                        _w.Box("FlameBody", pivot.position + Vector3.up * (0.9f + k % 2 * 0.2f), new Vector3(0.35f, 1.8f + k % 2 * 0.4f, 0.35f),
                            k % 2 == 0 ? "Env_colorRed" : "Env_colorYellow", collide: false, parent: pivot);
                        pivot.gameObject.SetActive(false);
                        flames.Add(pivot.gameObject);
                    }
                    vent.flames = flames.ToArray();
                }
                _w.Say(_x - count * 5f - 5f, Y, "WATCH THE VENTS");
                return Road(4f);
            }

            public Vector3 End(string outro, string name, int seed, params string[] trees)
            {
                Road(20f);
                _w.Exit(_x - 9f, Y, "");
                var length = _x;
                _w.Rail.points = new[] { Vector3.zero, new Vector3(length, 0f, 0f) };
                _w.Box("Abyss", new Vector3(length * 0.5f, -14f, 20f), new Vector3(length + 300f, 1f, 160f), "Env_dirtDark", collide: false);
                foreach (var (n, x) in new[] { ("EndWest", -0.6f), ("EndEast", length + 0.6f) })
                    _w.Box(n, new Vector3(x, 8f, 0f), new Vector3(1f, 30f, 8f), "Env_stone").GetComponent<MeshRenderer>().enabled = false;
                _w.Box("Beyond", new Vector3(length * 0.5f, -1.7f, 27f), new Vector3(length + 120f, 1f, 47f), "Env_dirtDark", collide: false);
                if (_layers != null) Layers(_w, length, seed, _layers);
                else
                {
                    Backdrop(_w, length, seed, trees, 5f, 8f, 32f, -1.2f);
                    Hills(_w, length, new[] { "rock_largeA", "rock_tallC" }, -6f);
                    Foreground(_w, length, seed + 1);
                }
                return EmberSections.End(_w, _floor, _dir, Y, outro, name);
            }
        }

        private static Vector3 BrokenHouse(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Beat("broken_open")
            .Room("THE ROOM WHERE YOU LEARNED TO STAND", 20f, null, false).Beat("broken_training").Gap()
            .Room("OUR CREST, AND UNDER IT A SECOND MARK", 34f, "SOMEONE IS ALREADY HERE", false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Rise(2, "Env_wood", "Env_woodDark").Beat("broken_post")
            .Roofs(3, true).Note("STONE, POST AND BEAM LINE UP").Drop(2, "Env_wood", "Env_woodDark").Road(4f)
            .Beat("broken_letter").Beat("broken_search")
            .Fight("THEY FOLLOWED YOU", true, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Secret().Beat("broken_key").Rocks()
            .Fight("THE ROAD OUT IS WATCHED", false, false, true, EnemyKind.RaiderAxe)
            .Note("A ROAD DRAWN BY HAND, GOING UP")
            .Landmarks(90f, 23f, 2.2f, "jpk_minka_s", "jpk_hokora", "jpk_kura", "jpk_torii")
            .End("broken_end", "BrokenHouse", 101, "qn_sakura_3", "qn_matsu_1", "qn_broad_3");

        private static Vector3 FathersMark(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Beat("mark_open").Note("FADED, BUT OURS. FATHER CAME THIS WAY.")
            .Pillars(4).Note("DRAG MARKS. SOMEONE ELSE FOUND THE PATH.")
            .Sneak("THEY ARE STILL LOOKING", true, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Cave("THREE STONES, THREE GROOVES", 30f).Beat("mark_father").Blades()
            .Beat("mark_seal").Rise(2).Gap().Beat("mark_search")
            .Fight("GET PAST THE SEARCH PARTY", true, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .RopeBridge(4).Note("KUROGAWA BLOOD MUST NEVER...").Drop(2).Road(5f)
            .Fight("ONE LAST SEARCHER", false, false, false, EnemyKind.Samurai)
            .End("mark_end", "FathersMark", 103, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        private static Vector3 GirlInRed(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            // Stealth and tracking: stay unseen, read her trail, and only the whole trail leads on.
            .Beat("red_open").Note("RED THREAD. IT HAS BEEN OUT HERE A WHILE.")
            .Sneak("GET CLOSE — CROUCH", true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Beat("red_overheard").Beat("red_girl").Ferry()
            .Clue("HER SHELTER", "A SHELTER. THE ASH IS STILL WARM.", EnemyKind.RogueNinja)
            .Note("FOOTPRINTS. GROWN. NOT A SOLDIER'S.").Rise(2, "Env_grass", "Env_dirt").Beat("red_bracelet").Gap()
            .Drop(2, "Env_grass", "Env_dirt").Road(5f)
            .Sneak("STAY OFF THE SEARCH PARTY'S ROAD", true, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Pillars(3, "Env_grass").Beat("red_figure")
            .Clue("HER MARK", "SHE WENT THIS WAY. SO DID THEY.", EnemyKind.Bandit, EnemyKind.Ranged)
            .Barred("HER TRAIL", "THE TRAIL IS WHOLE").Gap()
            .Note("OUR MARK, AND A NEWER ONE BESIDE IT")
            .Grove("crops_bambooStageB", 2.6f, 4.2f)
            .End("red_end", "GirlInRed", 107, "crops_bambooStageB", "qn_matsu_3", "qn_maple_3", "qn_pine_2");

        private static Vector3 Serpent(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Beat("serpent_open").Note("A LIT POST. THIS ONE IS MANNED.").Gap()
            .Sneak("INFILTRATE THE OUTPOST", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .LeverGate("THEIR INNER GATE — STRIKE THE LEVER").Note("SEARCH TEAMS DEPLOYED")
            .Beat("serpent_overheard").Blades().Beat("serpent_alive")
            .Timed(34f, j => j.Barricade("THEY BARRED THE WAY BACK", 16f).Vents(2).Roofs(3, false, "Env_woodDark", "Env_stoneDark").Gap(), say: new[] {
                "THE OUTPOST IS AWAKE — GET OUT", "THE HORNS ARE ANSWERING", "THEY ARE CLOSING THE GATES", "THE GATES ARE SHUT" })
            .Fight("ESCAPE THE OUTPOST", false, false, false, EnemyKind.RogueNinja, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Fight("THE GATE IS HELD", true, false, false, EnemyKind.EliteWarrior)
            .Rise(3, keep: true).Beat("serpent_ridge")
            .Landmarks(40f, 18f, 2.8f, "castle_wall-pillar", "jpk_yagura", "castle_wall-narrow-wood", "jpk_kura")
            .End("serpent_end", "Serpent", 109, "qn_pine_5", "qn_matsu_3", "tree_pineDefaultA");

        // ---------------------------------------------------- chapter 2, missions 11-15

        /// <summary>11: the wagon road, a lift over the cutting, and a wagon to burn while its escort comes back.</summary>
        private static Vector3 SupplyRoute(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("RUTS, DEEP AND FRESH")
            .Sneak("TWO ON THE ROAD — CROUCH TO CLOSE", false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Logs(1).Note("CRATES STACKED FOR AN ARMY, NOT A RAID").Ferry()
            .Powder("THE LOADING POST — THEIR POWDER IS OPEN", EnemyKind.PikeGuard, EnemyKind.Bandit, EnemyKind.Ranged)
            .Gap().Secret().Roofs(3, true, "Env_wood", "Env_jpk_Timber", "Env_woodDark")
            .Hold("SET THE WAGON ALIGHT", "THE ESCORT IS BACK — LET IT BURN", true,
                new[] { EnemyKind.Bandit, EnemyKind.Bandit }, new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe })
            .Chase("THE FIRE IS IN THE POWDER — RUN", road: j => j.Gap().RopeBridge(4).Gap())
            .Landmarks(16f, 11f, 2.8f, "town_cart", "jpk_saku", "jpk_kura", "jp_ricebale_stack", "town_stall", "survival_tent-canvas", "jpk_yagura")
            .End("supply_burn", "SupplyRoute", 111, "qn_pine_1", "qn_broad_3", "qn_matsu_1");

        /// <summary>12: a night shipment. Every guard walks a beat, with a high road over each; the captain counts.</summary>
        private static Vector3 SilentCargo(Transform root) => new Journey(root, "Env_stone", "Env_dirtDark")
            .Note("NOT ONE LANTERN")
            .Sneak("REAR GUARD — HE HAS NOT SEEN YOU", true, EnemyKind.Bandit)
            .Roofs(4, false, "Env_jpk_Thatch", "Env_woodDark", "Env_wood").Note("STEEL FROM FOUR PROVINCES")
            .Sneak("THE MIDDLE OF THE COLUMN", false, EnemyKind.Assassin, EnemyKind.Bandit)
            .Scene("cargo_suzu").Drop(1).Gap()
            .Roofs(3, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood")
            .Sneak("TWO ON THE FAR SIDE, ONE ASLEEP", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Boss(EnemyKind.Samurai, "convoycaptain", "CONVOY CAPTAIN", "THE CONVOY CAPTAIN", "cargo_captain", false)
            .Note("A BILL OF LADING: A SUPPLIER, AND A VILLAGE")
            .Landmarks(14f, 12f, 2.4f, "town_cart", "town_cart", "jp_ricebale_stack", "town_cart")
            .End("cargo_end", "SilentCargo", 113, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        /// <summary>13: Ashfall. Over burnt roofs, under falling beams, to the man who made the ruin his.</summary>
        private static Vector3 Ashfall(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE CARTS WERE PACKED. NOBODY LEFT IN THEM.")
            .Roofs(4, true, "Env_jpk_Tile", "Env_woodBarkDark").Note("A NOTICE: SURRENDER THE SEAL BY NIGHTFALL")
            .Fight("SCAVENGERS IN THE RUIN", false, true, false, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .BurningPath(3).Note("DOORS BARRED FROM OUTSIDE").Rocks()
            .Roofs(3, false, "Env_jpk_Tile", "Env_woodBarkDark")
            .Boss(EnemyKind.RaiderAxe, "raiderleader", "SCAVENGER KING", "THE SCAVENGER KING", "ashfall_king", true)
            .Gap().Secret().Note("UNDER THE ELDER'S FLOOR: AN OLDER MAP")
            .Fight("HIS MEN WANT THE SQUARE BACK", true, false, true, EnemyKind.Bandit, EnemyKind.Bomber)
            .Landmarks(16f, 15f, 2.2f, "jpk_minka_s", "town_wall-broken", "jpk_minka_m", "town_chimney")
            .End("ashfall_end", "Ashfall", 127, "stump_round", "qn_pine_5", "stump_old");

        /// <summary>14: out of the cellar with the house coming down behind, then hold the road for her.</summary>
        private static Vector3 Survivor(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            // Escort: out of the burning house, then Fumi walks the road and every fight is fought in front of her.
            .Note("FUMI HAS THE LEDGER. CLEAR HER WAY.")
            .Chase("THEY FIRED THE HOUSE — RUN", road: j => j.Barricade("THE CELLAR DOOR — BREAK IT", 14f).Gap().BurningPath(2).Gap())
            .Walk("FUMI", j => j.Gap().Fight("THEY WERE WAITING OUTSIDE", false, false, true, EnemyKind.Bandit, EnemyKind.PikeGuard).Rocks())
            .Secret()
            .Hold("HOLD UNTIL SHE IS CLEAR", "FROM THE OTHER SIDE", false,
                new[] { EnemyKind.Bandit, EnemyKind.RogueNinja }, new[] { EnemyKind.RaiderAxe, EnemyKind.Assassin })
            .Walk("FUMI", j => j.Gap().Ambush("THEY WERE IN THE HEDGE", EnemyKind.RogueNinja, EnemyKind.Bandit).Gap())
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "AN OFFICER, TO FINISH THE VILLAGE", "survivor_elite", false)
            .Landmarks(60f, 19f, 2.2f, "jpk_minka_l", "jpk_minka_s_lit", "jpk_kura", "jpk_hokora")
            .End("survivor_end", "Survivor", 131, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>15: archers over the hidden road, lifts across the cuttings, and a climb to the watchtower.</summary>
        private static Vector3 HiddenRoad(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Ridge("ARCHERS ON THE RIDGE", 2).Pillars(4)
            .Cave("THE ROAD GOES UNDER", 34f).Gap()
            .Sneak("A WATCH ON THE PATH", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Ferry().Rise(3, "Env_grass", "Env_stoneDark", keep: true)
            .Ridge("MORE ABOVE", 1).RopeBridge(5).Note("A LIT TOWER. IT SEES EVERY ROAD.")
            .Drop(3, "Env_grass", "Env_stoneDark").Road(5f).Blades()
            .Fight("THE FOOT OF THE TOWER", true, false, true, EnemyKind.Assassin, EnemyKind.EliteWarrior)
            .End("road_tower", "HiddenRoad", 137, "qn_pine_1", "qn_pine_4", "qn_broad_3", "qn_matsu_1");

        // ---------------------------------------------------- chapter 2, missions 16-20

        /// <summary>16: up the tower under its archers, then light its fire and hold it.</summary>
        private static Vector3 Watchfire(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Sneak("THE FOOT OF THE TOWER", false, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .LeverGate("THE TOWER DOOR — STRIKE THE LEVER")
            .Rise(3, "Env_wood", "Env_stoneDark", lamp: "jpk_toro").Room("THE GUARD ROOM. STILL WARM.", 18f, null, false)
            .Pillars(3, "Env_wood").Note("THE STAIR IS OUT. WHAT IS LEFT OF IT HOLDS.")
            .Rise(2, "Env_wood", "Env_stoneDark").Ridge("ARCHERS ON THE STAIR", 1).Gap()
            .Rise(2, "Env_wood", "Env_stoneDark", keep: true).Gap()
            .Fight("TAKE THE TOWER", true, false, false, EnemyKind.RaiderAxe, EnemyKind.PikeGuard)
            .Note("MAPS: THREE TERRITORIES, AND A SERPENT").Rise(1, "Env_wood", "Env_stoneDark")
            .Scene("watch_hold")
            .Hold("HOLD THE TOWER", "THE RELIEF COLUMN — AND THE FIRE IS LIT", true,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard, EnemyKind.Bandit },
                new[] { EnemyKind.RaiderAxe, EnemyKind.Bandit, EnemyKind.Bomber }, true)
            .End("watch_end", "Watchfire", 139, "qn_pine_4", "qn_matsu_3", "qn_pine_2");

        /// <summary>17: he runs, his friends stand in the way, he runs again, and at the border he turns.</summary>
        private static Vector3 Messenger(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            // Over the post town's roofs, across the ford, up through the fields.
            .Pursuit(j => j.Roofs(4, true))
            .Fight("HIS FRIENDS HOLD THE PATH", false, false, false, EnemyKind.Bandit, EnemyKind.RogueNinja)
            .Pursuit(j => j.Stream(4).Logs(1).Gap())
            .Fight("THEY BUY HIM TIME", true, false, true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Pursuit(j => j.Terraces("Env_grass", "Env_dirtDark", false, 0.8f, 1.7f, 2.6f, 1.4f, 0.6f).Gap())
            .Note("THE BORDER STONES")
            .Boss(EnemyKind.RogueNinja, "", "RUNNER", "HE STOPS RUNNING", "messenger_turn", false, 4.5f)
            .Landmarks(14f, 21f, 2.2f, "jpk_minka_s", "jpk_toro", "jpk_minka_m", "jpk_kura")
            .End("messenger_end", "Messenger", 149, "qn_pine_5", "qn_broad_3", "tree_pineDefaultA");

        /// <summary>18: three pieces of a key, each held by killers, and a door that wants all three.</summary>
        private static Vector3 DeadLetter(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            .Note("THE RELAY POST. THREE PIECES.")
            .Room("THE SORTING ROOM", 18f, null, false).Piece("THE FIRST PIECE", EnemyKind.Assassin, EnemyKind.Bandit)
            .Rise(2, "Env_wood", "Env_woodDark").Ridge("EYES ON THE EAVES", 2).Gap()
            .Piece("THE SECOND PIECE", EnemyKind.Assassin, EnemyKind.Assassin)
            .Roofs(3, true).Drop(2, "Env_wood", "Env_woodDark").Road(4f)
            .Sneak("THE LAST ROOM IS WATCHED", false, EnemyKind.Assassin)
            .Room("THE DEAD MAN'S DESK", 16f, null, false)
            .Piece("THE LAST PIECE", EnemyKind.Assassin, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Barred().Scene("letter_decode").Gap()
            .Fight("THEY KNOW WHAT YOU READ", false, false, false, EnemyKind.EliteWarrior)
            .Landmarks(34f, 22f, 2.3f, "jpk_minka_s_lit", "jpk_toro", "jpk_kura", "jpk_hokora")
            .End("letter_end", "DeadLetter", 151, "qn_sakura_3", "qn_matsu_1", "qn_broad_3");

        /// <summary>19: quiet on the way in, the alarm at the rolls, and a run for the wall.</summary>
        private static Vector3 Daughter(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Sneak("THE OUTER WATCH", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .LeverGate("THE SIDE GATE — STRIKE THE LEVER").Stream(3)
            .Sneak("THE COURTYARD", false, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Terraces("Env_grass", "Env_stoneDark", true, 0.9f, 1.9f, 1f)
            .Sneak("THE ONE DOOR", false, EnemyKind.RogueNinja, EnemyKind.Bandit)
            .Room("SIX YEARS OF ROLLS. ONE NAME.", 22f, null, false)
            .Scene("daughter_alarm")
            .Chase("RUN — THE ROLL IS UNDER YOUR COAT", road: j => j.Barricade("THEY BARRED THE DOOR", 14f).Roofs(3).Gap())
            .Rocks()
            .Chase("THE WHOLE HOUSE IS BEHIND YOU", road: j => j.Gap().Logs(1).Gap())
            .Fight("THE LAST GATE", true, false, true, EnemyKind.PikeGuard, EnemyKind.EliteWarrior)
            .Landmarks(20f, 24f, 2.6f, "castle_wall-narrow-wood", "jpk_toro", "castle_wall-pillar", "jpk_kura")
            .End("daughter_end", "Daughter", 157, "qn_pine_4", "qn_matsu_3", "tree_pineDefaultA");

        /// <summary>20: light one tower, climb to the other under its bows, and break the squad that keeps it.</summary>
        private static Vector3 SecondLantern(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("TWO TOWERS. LIGHT ONE, THE OTHER WAKES.").Rise(3)
            .Fight("THE FIRST TOWER'S WATCH", false, true, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Hold("LIGHT THE FIRST TOWER", "IT BURNS — THE SECOND TOWER WAKES", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bandit }, new[] { EnemyKind.RogueNinja, EnemyKind.Assassin }, true)
            .Drop(3).Road(4f).Ridge("THE SECOND TOWER'S BOWS", 3).Vents(2).Stream(4)
            .Rise(2).RopeBridge(4).Rise(2, keep: true)
            .Scene("lantern2_squad")
            .Fight("THE SQUAD", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.RaiderAxe)
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE SQUAD'S OFFICER", "", true, 1.3f)
            .End("lantern2_end", "SecondLantern", 163, "qn_pine_5", "qn_matsu_1", "qn_broad_3");

        // ---------------------------------------------------- chapter 3, missions 21-25

        /// <summary>21: something pale that cannot be beaten yet. Most of the road is run.</summary>
        private static Vector3 TheHunter(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("NO BIRDS. NO WIND.")
            .Sneak("NOT SOLDIERS", true, EnemyKind.Shade)
            .Chase("SOMETHING IS BEHIND YOU — RUN", true, road: j => j.Logs(1).Gap().Terraces("Env_grass", "Env_dirtDark", true, 1f, 2f, 0.8f))
            .Cave("IT DOES NOT COME IN HERE. WHY?", 24f)
            .Fight("WHAT IT LEFT IN THE TREES", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("hunter_shade")
            .Chase("IT IS CLOSER", true, road: j => j.RopeBridge(5).Gap())
            .Sneak("DO NOT LET THEM SLOW YOU", false, EnemyKind.Assassin, EnemyKind.Shade)
            .Chase("DO NOT STOP", true, road: j => j.Pillars(3, "Env_dirt").Rocks().Gap())
            .Grove("tree_pineTallA", 5.5f, 4.6f)
            .End("hunter_end", "TheHunter", 167, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>22: no fight is required anywhere; every watch has a way over its head.</summary>
        private static Vector3 NoFootprints(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Note("TWENTY-EIGHT IN THE CAMP. LEAVE THEM TWENTY-EIGHT.")
            .Sneak("THE OUTER PICKET — TAKE THE HIGH WAY", true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Stream(5).Sneak("THE COOK FIRES", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Roofs(3, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood").Note("TRANSFER ORDERS. HER NAME.")
            .Sneak("BOWS AT REST", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Terraces("Env_grass", "Env_dirtDark", false, 0.9f, 1.8f, 0.7f).Blades().Gap()
            .Sneak("THE LAST PATROL, ACROSS THE ONLY WAY OUT", true, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.Bandit)
            .Landmarks(18f, 12f, 2.4f, "survival_tent-canvas", "survival_campfire-pit", "survival_tent", "jpk_saku", "survival_tent-canvas-half")
            .End("nofoot_end", "NoFootprints", 173, "crops_bambooStageB", "qn_matsu_3", "qn_pine_2");

        /// <summary>23: read the clearing, then the men who come back to clean it find you in it.</summary>
        private static Vector3 BloodOnSnow(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            // Investigation: three signs in the clearing to read, then the burial party returns.
            .Note("TRACKS. FOUR SETS. ONE STOPS HERE.")
            .Terraces("Env_jpk_Plaster", "Env_stoneDark", false, 0.7f, 1.6f, 0.9f)
            .Clue("THE TRACKS", "A LOOKOUT LEFT BEHIND", EnemyKind.Assassin)
            .Stream(4, "Env_jpk_Plaster").Note("HIS SWORD IS STILL SHEATHED")
            .Clue("THE SHEATHED SWORD", "SCAVENGERS AT THE BODY", EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Rise(2, "Env_jpk_Plaster", "Env_stoneDark", keep: true).Note("THE WOUNDS ARE FROM BEHIND")
            .Clue("THE WOUNDS", "THEY LEFT A WATCHER", EnemyKind.Assassin)
            .Scene("snow_return")
            .Hold("THEY CAME TO BURN HIM", "THE SECOND PARTY", true,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Barred("READ THE CLEARING", "THE CLEARING HAS SPOKEN")
            .RopeBridge(5).Drop(2, "Env_jpk_Plaster", "Env_stoneDark").Road(5f).Rocks()
            .Fight("HE REFUSED. THEY WILL NOT SAY WHY.", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Landmarks(30f, 26f, 3.2f, "rock_tallA", "rock_largeB", "jpk_hokora", "rock_tallE")
            .End("snow_end", "BloodOnSnow", 179, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>24: three duels on one road, each sister harder than the last.</summary>
        private static Vector3 ThreeBlades(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THREE SETS OF PRINTS, ONE STRIDE").Stream(3)
            .Boss(EnemyKind.Assassin, "", "BLADE", "THE FIRST BLADE", "", false, 3.5f)
            .Ridge("HER SISTERS' BOWS", 2).Rise(3, "Env_dirt", "Env_stoneDark", keep: true)
            .Boss(EnemyKind.Assassin, "", "BLADE", "THE SECOND BLADE", "", true, 4f)
            .Pillars(4).Blades().Drop(3, "Env_dirt", "Env_stoneDark").Road(4f)
            .Cave("ONE SET OF PRINTS NOW", 28f)
            .Boss(EnemyKind.Assassin, "threeblades", "BLADE", "THE LAST BLADE", "blades_last", true)
            .Note("A SILK CORD: THE CAMP MASTER'S MARK")
            .End("blades_end", "ThreeBlades", 181, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>25: three fires in a sleeping camp, and the way out opens on the third.</summary>
        private static Vector3 SilentCamp(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THREE FIRES. NOT ONE BELL.")
            .LeverGate("THE PALISADE — STRIKE THE LEVER")
            .FirePoint("THE STORES — TWO ASLEEP", EnemyKind.Bandit, EnemyKind.Bandit)
            .Roofs(3, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood")
            .FirePoint("THE ARMOURY", EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Ridge("THE NIGHT WATCH", 2).Barricade("BREAK THROUGH", 16f).Gap().Rise(2, "Env_wood", "Env_dirtDark")
            .FirePoint("THE COMMANDER'S TENT", EnemyKind.Samurai, EnemyKind.Assassin)
            .Barred("FIRES", "THE CAMP IS BURNING — GO")
            .Drop(2, "Env_wood", "Env_dirtDark").Road(4f).BurningPath(3).Gap()
            .Landmarks(16f, 13f, 2.6f, "survival_tent-canvas", "jpk_saku", "jpk_yagura", "survival_tent", "jp_ricebale_stack")
            .End("camp_end", "SilentCamp", 191, "crops_bambooStageB", "qn_pine_4", "qn_matsu_3");

        // ---------------------------------------------------- chapter 3, missions 26-30

        /// <summary>26: silent things in the fog, a warning shot, and all of it arriving at once.</summary>
        private static Vector3 BlindPath(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("TEN PACES OF SIGHT. RED THREAD ON A BRANCH.").Stream(5, "Env_dirt", "Env_stoneDark")
            .Sneak("SOMETHING BREATHING", false, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("blind_archer").Ridge("BOWS IN THE FOG", 2)
            .Ferry().Secret()
            .Ambush("THEY WERE CLOSER THAN THEY SOUNDED", EnemyKind.Assassin, EnemyKind.Shade)
            .Stream(3, "Env_dirt", "Env_stoneDark").Rocks()
            .Chase("EVERYTHING IN THE FOG, AT ONCE", true, road: j => j.Stream(4, "Env_dirt", "Env_stoneDark").Gap().Logs(1))
            .Note("THE THREAD ENDS AT A CLEARING")
            .Grove("tree_thin_dark", 4.2f, 3.8f)
            .End("blind_end", "BlindPath", 193, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>27: nothing to fight. Only the thread, the climb after it, and what is at its end.</summary>
        private static Vector3 TheRedThread(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Note("THAT IS NOT A SNAG. SOMEBODY TIED THAT.").Stream(4)
            .Note("TIED LOW. A CHILD'S REACH.").Terraces("Env_grass", "Env_dirtDark", true, 0.9f, 1.8f, 2.6f, 1.3f)
            .Note("SHE DOUBLED BACK HERE").Rise(4, "Env_grass", "Env_stoneDark", keep: true)
            .RopeBridge(5).Note("OLDER THREAD, FADED TO PINK").Rise(2, "Env_stone", "Env_stoneDark")
            .Pillars(5).Cave("THE KNOTS GET CLUMSIER. SHE WAS TIRED.", 26f)
            .Drop(3).Road(4f).Secret().Drop(3, "Env_grass", "Env_stoneDark").Road(4f).Rocks()
            .Stream(3).Note("SOMETHING SMALL, TIED AT THE END")
            .Grove("qn_sakura_3", 13f, 2.4f)
            .End("redthread_bead", "TheRedThread", 197, "crops_bambooStageB", "qn_sakura_3", "qn_matsu_3");

        /// <summary>28: a clean way to the pen, and then the pen is the ambush.</summary>
        private static Vector3 Decoy(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THE REPORT SAID: A GIRL, PENNED.")
            .Terraces("Env_dirt", "Env_dirtDark", true, 1.1f, 2f, 1f)
            .Sneak("TWO GUARDS. TOO FEW.", false, EnemyKind.Assassin, EnemyKind.Bandit)
            .LeverGate("THE PEN'S OUTER GATE. NOBODY ON IT.")
            .Fight("THE PEN'S WATCH", false, true, true, EnemyKind.PikeGuard)
            .Scene("decoy_trap")
            .Hold("THE WALLS WERE THE AMBUSH", "MORE BEHIND THE WALLS", false,
                new[] { EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.PikeGuard, EnemyKind.Bandit, EnemyKind.Assassin })
            .Barricade("BREAK OUT", 18f).Gap().Vents(2).Gap()
            .Fork("GET HER CLEAR", EnemyKind.RogueNinja, EnemyKind.Bandit).Gap()
            .Landmarks(50f, 12f, 2.6f, "jpk_saku", "jpk_yagura", "jpk_saku", "survival_tent-canvas")
            .End("decoy_end", "Decoy", 199, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>29: the ways shut one after another, and the last one has somebody standing in it.</summary>
        private static Vector3 HuntersTrap(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE PATHS ARE CLOSING").Rise(3, "Env_dirt", "Env_stoneDark")
            .Hold("THE FIRST WAY SHUTS", "FROM THE EAST", false,
                new[] { EnemyKind.Assassin, EnemyKind.Shade }, new[] { EnemyKind.Assassin })
            .RopeBridge(4).Drop(3, "Env_dirt", "Env_stoneDark").Road(4f)
            .Cave("DOWN, THEN. THERE IS ONLY DOWN.", 26f).Secret()
            .RockFight("THE SECOND WAY SHUTS", EnemyKind.Shade, EnemyKind.Assassin)
            .Pillars(4, "Env_dirt").Ridge("FROM ABOVE", 2).Logs(2)
            .Scene("trap_last")
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE LAST EXIT", "", false, 1.4f, style: BossPattern.Style.Hunter)
            .Landmarks(110f, 24f, 3.4f, "rock_tallA", "rock_tallC", "rock_largeB", "rock_tallE")
            .End("trap_end", "HuntersTrap", 211, "qn_pine_4", "qn_pine_1", "stump_round");

        /// <summary>30: the thing from mission 21, which is never where it was.</summary>
        private static Vector3 PaleShade(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("OF COURSE IT IS A GRAVEYARD")
            .Sneak("WHAT IT KEEPS", false, EnemyKind.Shade)
            .Chase("IT HUNTS YOU ONCE MORE", true, road: j => j.Pillars(3).Terraces("Env_stone", "Env_stoneDark", true, 0.9f, 1.8f, 0.8f).Gap())
            .Cave("THE OLDEST STONES ARE DOWN HERE", 20f)
            .Fight("ITS ECHOES", true, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Stream(3).Rise(4, lamp: "jpk_toro")
            .Boss(EnemyKind.Shade, "paleshade", "PALE SHADE", "THE PALE SHADE", "shade_confront", true, 0f, "shade_full", 0f, style: BossPattern.Style.Shadow)
            .Landmarks(8f, 7f, 2.6f, "stone_tallB", "stone_smallD", "jpk_hokora", "stone_tallE", "stone_largeC", "jpk_toro")
            .End("shade_death", "PaleShade", 223, "stump_old", "qn_pine_5", "stump_round");

        // ---------------------------------------------------- chapter 4, missions 31-35

        /// <summary>31: serpent banners up the pass, the first garrison, and the wagons seen from the ridge.</summary>
        private static Vector3 FortressRoad(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("A SERPENT EVERY HUNDRED PACES").Rise(2).Logs(2)
            .Tower("BOWS ON THE CUTTING", 2)
            .Sneak("THE ROAD WATCH", true, EnemyKind.PikeGuard, EnemyKind.PikeGuard)
            .RopeBridge(5).Rise(2, keep: true).Note("THIS IS NOT A TOLL POST ANY MORE")
            .ShieldWall("THE FIRST GARRISON", EnemyKind.Ranged, EnemyKind.RaiderAxe)
            .Barricade("THEIR GATE — BREAK IT", 18f).Drop(2).Road(4f).Secret().Rocks()
            .Fight("THE RIDGE PICKET", false, true, false, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Landmarks(12f, 20f, 3f, "castle_flag", "castle_wall-pillar", "jpk_yagura", "castle_flag", "castle_wall-narrow-wood")
            .End("road31_wagons", "FortressRoad", 227, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        /// <summary>32: run the wagons down while their escorts stand in the way.</summary>
        private static Vector3 PrisonerWagons(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THE DRIVERS WILL NOT STOP")
            .Pursuit(j => j.Stream(4).Logs(1), true)
            .Hold("FREE THE FIRST WAGON", "THE ESCORT TURNS BACK", false,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard }, new[] { EnemyKind.RaiderAxe })
            .Pursuit(j => j.Terraces("Env_dirt", "Env_dirtDark", true, 0.9f, 1.7f, 2.4f, 1.5f, 0.7f).Gap().Rocks(), true)
            .ShieldWall("THE REAR GUARD", EnemyKind.Ranged)
            .Note("THEY FIRED THE CAUSEWAY BEHIND THEM")
            .Pursuit(j => j.BurningPath(3).Gap(), true)
            .Note("THE ROAD IS RUNNING OUT")
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE ESCORT'S CAPTAIN", "wagons_captain", false, style: BossPattern.Style.ArcherCommander)
            .Landmarks(22f, 27f, 2.4f, "town_cart", "jpk_minka_s", "jp_ricebale_stack", "jpk_hokora")
            .End("wagons_end", "PrisonerWagons", 229, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>33: two pens, the second waking when the first goes quiet, and the yard burning.</summary>
        private static Vector3 BrokenChains(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            // Rescue and sabotage: open both pens and fire the stores and barracks; only then is the way out open.
            .Note("TWO PENS. TWO ROTATIONS.")
            .Sneak("THE OUTER ROTATION", true, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .LeverGate("THE CAMP GATE — STRIKE THE LEVER")
            .Cage("FIRST PEN OPEN", "OPEN THE FIRST PEN", EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Scene("chains_daigo")
            .FirePoint("THE STORES SLEEP", EnemyKind.Bandit)
            .Roofs(3, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood").Tower("THE YARD TOWER", 2)
            .Boss(EnemyKind.RaiderAxe, "", "SOLDIER", "THE CAMP COMMANDER", "chains_commander", true, 4f)
            .Gap().Cage("SECOND PEN OPEN", "OPEN THE SECOND PEN", EnemyKind.PikeGuard, EnemyKind.Bomber).Road(6f).Gap()
            .FirePoint("THE BARRACKS SLEEP", EnemyKind.RaiderAxe)
            .Barred("PENS AND FIRES", "THE CAMP BURNS BEHIND YOU")
            .BurningPath(3).Secret().Gap()
            .Landmarks(18f, 14f, 2.6f, "jpk_saku", "survival_tent", "jpk_yagura", "jpk_saku", "survival_campfire-pit")
            .End("chains_end", "BrokenChains", 233, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>34: against his walk to the platform, then hold its steps and put him down.</summary>
        private static Vector3 ExecutionGround(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE WALKS THE LINE. EVERY ONE HE REACHES IS GONE.")
            .Timed(24f, j => j.Roofs(4, true).Gap())
            .Fight("THE OUTER STEPS", true, false, false, EnemyKind.RaiderAxe, EnemyKind.Assassin)
            .Timed(24f, j => j.Barricade("THEY SHUT THE SQUARE", 14f).Stream(3).Gap())
            .Fight("THE LINE'S GUARD", false, false, true, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Rise(3, "Env_wood", "Env_woodDark", keep: true)
            .Scene("exec_hold")
            .Hold("HOLD THE PLATFORM", "CUT THEM LOOSE", false,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Boss(EnemyKind.RaiderAxe, "executioner", "EXECUTIONER", "THE EXECUTIONER", "exec_executioner", false, style: BossPattern.Style.Giant)
            .Landmarks(16f, 19f, 2.3f, "jpk_minka_m", "castle_flag", "jpk_minka_s", "jpk_kura")
            .End("exec_end", "ExecutionGround", 239, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>35: a drilled formation in the rain: pikes in front, bows behind, an officer calling it.</summary>
        private static Vector3 GorosArmy(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("PIKES IN FRONT. BOWS BEHIND.")
            .ShieldWall("THE SKIRMISH LINE", EnemyKind.Bandit)
            .Stream(5, "Env_dirt").Terraces("Env_grass", "Env_dirtDark", true, 0.8f, 1.6f, 0.8f)
            .Scene("army_tsuru")
            .Hold("BREAK THE FORMATION", "THE SECOND RANK", false,
                new[] { EnemyKind.PikeGuard, EnemyKind.PikeGuard }, new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.Bandit })
            .Tower("THE BOWS", 2).Gap()
            .Powder("THE RESERVE — AND THEIR POWDER", EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.Bandit)
            .Logs(1).Rise(2, "Env_grass", "Env_dirtDark", keep: true)
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE OFFICER", "army_officer", false, 1.5f, style: BossPattern.Style.ShieldCommander)
            .Landmarks(10f, 13f, 2.8f, "castle_flag", "survival_tent-canvas", "jpk_saku", "castle_flag", "jpk_yagura")
            .End("army_end", "GorosArmy", 241, "qn_pine_1", "qn_broad_3", "qn_matsu_3");

        // ---------------------------------------------------- chapter 4, missions 36-40

        /// <summary>36: get the smith out; he is slow, and the road bars lift only for him.</summary>
        private static Vector3 Blacksmith(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            .Note("HE MARKED EVERY BLADE THEY MADE HIM MAKE")
            .Room("THE FORGE NEVER GOES OUT", 18f, null, false).Vents(2)
            .Fight("THE FORGE GUARD", true, false, false, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Scene("smith_toku")
            .Walk("TOKU", j => j.Stream(3).Fight("THEY WANT HIM BACK", false, false, true, EnemyKind.Bandit, EnemyKind.Bandit))
            .Roofs(3, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood")
            .Walk("TOKU", j => j.Terraces("Env_dirt", "Env_dirtDark", false, 0.8f, 1.5f, 0.7f).Ambush("ON THE ROAD", EnemyKind.RaiderAxe, EnemyKind.Assassin))
            .Scene("smith_riders").Rise(2, "Env_wood", "Env_woodDark")
            .Hold("HOLD THE RIDERS OFF", "MORE RIDERS", false,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Gap()
            .Landmarks(48f, 24f, 2.3f, "jpk_kura", "jpk_minka_s", "jp_ricebale_stack", "jpk_minka_m")
            .End("smith_end", "Blacksmith", 251, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>37: three gates, each failing after the last, across a village on fire.</summary>
        private static Vector3 Siege(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE WALLS WILL FAIL ONE AT A TIME").Rise(2, keep: true)
            .Hold("THE EAST GATE", "IT GIVES WAY", true,
                new[] { EnemyKind.Bandit, EnemyKind.Bandit }, new[] { EnemyKind.PikeGuard, EnemyKind.Bomber })
            .Drop(2).Road(4f).Roofs(4, false, "Env_jpk_Tile", "Env_woodBarkDark").Ridge("BOWS ON THE ROOFS", 2)
            .Scene("siege_mid")
            .Hold("THE WELL GATE", "THEY ARE OVER THE WALL", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.Bandit })
            .Chase("THE LOWER TOWN IS GONE — FALL BACK", road: j => j.BurningPath(3).Barricade("CLEAR THE WAY", 14f).Gap())
            .Rise(3, "Env_wood", "Env_stoneDark", keep: true)
            .Hold("THE LAST GATE", "THE LAST WAVE", true,
                new[] { EnemyKind.RaiderAxe, EnemyKind.PikeGuard }, new[] { EnemyKind.EliteWarrior, EnemyKind.Bandit })
            .Landmarks(14f, 15f, 2.3f, "jpk_minka_m", "castle_wall-pillar", "jpk_minka_s", "jpk_yagura", "town_wall-broken")
            .End("siege_end", "Siege", 257, "stump_round", "qn_pine_5", "stump_old");

        /// <summary>38: Goro cannot be beaten here; he is behind you, and he wants it personally.</summary>
        private static Vector3 HunterReturns(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE CAME ALONE. AGAINST ORDERS.")
            .Chase("GORO — RUN", false, "GORO", j => j.Logs(1).Gap().Stream(3))
            .Fight("HIS OUTRIDERS", false, false, true, EnemyKind.RaiderAxe, EnemyKind.Bandit)
            .Scene("hunt_goro")
            .Chase("HE IS STILL COMING", false, "GORO", j => j.RopeBridge(5).Terraces("Env_stone", "Env_stoneDark", true, 0.9f, 1.7f, 0.8f).Gap())
            .Cave("HE IS TOO BIG FOR THIS. GOOD.", 24f)
            .Sneak("BETWEEN YOU AND THE ROAD", true, EnemyKind.PikeGuard, EnemyKind.RaiderAxe)
            .Rise(3).Scene("hunt_ridge")
            .Chase("OFF THE RIDGE", false, "GORO", j => j.Drop(3).Road(4f).Gap().Pillars(3))
            .Fight("THE MOUNTAIN ROAD", true, false, false, EnemyKind.RaiderAxe, EnemyKind.PikeGuard)
            .Landmarks(30f, 28f, 3.4f, "rock_tallA", "rock_tallE", "rock_largeB", "rock_tallC")
            .End("hunt_end", "HunterReturns", 263, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>39: under the wall's bows, burn the gate, take the gatehouse.</summary>
        private static Vector3 MountainGate(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("GORO'S LAST WALL").Rise(2)
            .Tower("THE WALL SHOOTS DOWN", 2).Logs(2).Secret()
            .Powder("THE APPROACH — THEIR POWDER IS HERE", EnemyKind.PikeGuard, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .RopeBridge(4)
            .Hold("BURN THE GATE", "THE GARRISON SALLIES — IT IS CATCHING", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bandit }, new[] { EnemyKind.RaiderAxe, EnemyKind.EliteWarrior })
            .Scene("gate_falls").BurningPath(2)
            .Barricade("THE GATEHOUSE DOOR — BREAK IT")
            .ShieldWall("THE GATEHOUSE — A WALL OF SHIELDS", EnemyKind.Ranged)
            .Rise(3, "Env_wood", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Fight("THE GATEHOUSE", true, false, false, EnemyKind.RaiderAxe, EnemyKind.EliteWarrior)
            .Room("HER CELL. HER THREAD ON THE BARS.", 16f, null, false).Gap()
            .Landmarks(20f, 17f, 3f, "castle_wall-pillar", "castle_flag", "jpk_yagura", "castle_wall-narrow-wood")
            .End("gate_end", "MountainGate", 269, "qn_pine_5", "qn_matsu_1", "tree_pineDefaultA");

        /// <summary>Test level: every interactive piece in order, for the check and for tuning.</summary>
        private static Vector3 ProvingGround(Transform root) => new Journey(root, "Env_dirt", "Env_stoneDark")
            .Layered(Scenery.Fortress)
            .Note("THE PROVING GROUND")
            .Barricade()
            .Powder("POWDER IN THE YARD", EnemyKind.Bandit, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Bridge()
            .LeverGate()
            .Tower("ARCHERS ON THE TOWER", 2)
            .Rocks().Gap().Climb()
            .Vents(3)
            .Cage("PRISONER FREED", "GUARDS AT THE CAGE", EnemyKind.Bandit)
            .Supplies("THE STORES", 2, EnemyKind.Bandit)
            .Secret()
            .Barred("PRISONER AND STORES", "ALL DONE — THE WAY OPENS")
            .Climb(null, true)
            .ShieldWall("A SHIELD WALL", EnemyKind.Ranged)
            .Yard(70f)
            .End("chains_end", "ProvingGround", 501, "qn_pine_4", "stump_old");

        /// <summary>The enemy prototype: each role alone, then in company that makes it harder.</summary>
        private static Vector3 SquadTrial(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("EACH OF THEM HAS ONE ANSWER. FIND IT.")
            .ShieldAlone().Gap()
            .AssassinAlone().Climb()
            .HeavyAlone().Gap()
            .Pincer().Climb(null, true)
            .NinjaAlone().Gap()
            .Command().Bridge()
            .HammerAndKnife().Climb(null, true)
            .End("chains_end", "SquadTrial", 613, "qn_pine_4", "qn_matsu_1", "stump_old");

        /// <summary>The hazard prototype: each new piece once, then two of them in a fight, then a timed way out.</summary>
        private static Vector3 HazardTrial(Transform root) => new Journey(root, "Env_dirt", "Env_stoneDark")
            .Note("WATCH THE ROAD. EVERYTHING WARNS YOU ONCE.")
            .Logs(1).Gap()
            .RopeBridge()
            .Ambush("THEY WERE WAITING FOR YOU", EnemyKind.Bandit, EnemyKind.Bandit)
            .BurningPath()
            .Climb(null, true)
            .RockFight("UNDER THE LOOSE CLIFF — LET IT FALL ON THEM", EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Blades()
            .Fork("THE ROAD WAS WATCHED", EnemyKind.Assassin, EnemyKind.Bandit)
            .Secret()
            .LogFight("THEY ARE ROLLING LOGS AT YOU", EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Timed(26f, j => j.RopeBridge(4).Barricade("SMASH THROUGH", 20f).Rocks().Gap(), say: new[] {
                "THE CLIFF IS COMING DOWN — RUN", "KEEP MOVING", "ALMOST ON YOU", "IT BURIES THE ROAD" })
            .End("chains_end", "HazardTrial", 607, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>The combat prototype: each foe alone, so his habits can be learned, then together.</summary>
        private static Vector3 CombatTrial(Transform root) => new Journey(root, "Env_dirt", "Env_stoneDark")
            .Note("WHITE MARK: BLOCK OR DODGE. RED MARK: ONLY DODGE.")
            .Fight("THE BANDIT — ACT WHEN THE MARK FLASHES", true, false, false, EnemyKind.Bandit)
            .Gap().Climb()
            .Note("BLOCK ON THE FLASH AND HE IS OPEN")
            .Fight("THE PIKE — ONE THRUST, THEN ANOTHER", true, false, false, EnemyKind.PikeGuard)
            .Bridge().Gap()
            .Fight("THE AXE — NEVER BLOCK THE RED BLOW", true, false, false, EnemyKind.RaiderAxe)
            .Climb(null, true)
            .Fight("THE KNIFE — THREE, AND FAST", true, false, false, EnemyKind.Assassin)
            .Gap().Climb()
            .Fight("THE BLADE — HE MIXES THEM", true, false, false, EnemyKind.Samurai)
            .Gap()
            .Fight("TOGETHER", true, false, false, EnemyKind.Bandit, EnemyKind.PikeGuard, EnemyKind.Samurai)
            .Climb(null, true)
            .End("chains_end", "CombatTrial", 601, "qn_pine_4", "qn_sakura_2", "stump_old");

        /// <summary>40: across his own yard to the man who learned from losing.</summary>
        private static Vector3 GorosEnd(Transform root) => new Journey(root, "Env_stone", "Env_dirtDark")
            .Note("THE YARD IS HIS").LeverGate("HIS GATE — STRIKE THE LEVER")
            .ShieldWall("HIS LAST GUARD", EnemyKind.Ranged)
            .Vents(3).Secret().Blades()
            .RockFight("THE INNER STEPS", EnemyKind.RaiderAxe, EnemyKind.EliteWarrior)
            .Pillars(3).Rise(4, "Env_stone", "Env_dirtDark", lamp: "jpk_toro")
            .Boss(EnemyKind.Chief, "goro", "GORO", "GORO", "goro_twice", true, 1.5f, "goro_pride")
            .Landmarks(12f, 14f, 3f, "castle_flag", "castle_wall-pillar", "castle_flag", "jpk_kura", "weaponrack")
            .End("goro_death", "GorosEnd", 271, "stump_old", "qn_pine_4", "stump_round");

        // ---------------------------------------------------- chapter 5, missions 41-45

        /// <summary>41: the road floods twice while he is on it.</summary>
        private static Vector3 DrownedRoad(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("CARTS UNTOUCHED. EVERY LANTERN GONE.")
            .Fight("SCAVENGERS ON THE ROAD", false, false, false, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Timed(24f, j => j.Stream(4).Terraces("Env_dirtDark", "Env_stoneDark", true, 0.8f, 1.5f, 0.7f).Gap(), true)
            .Rise(2, "Env_dirt", "Env_stoneDark").Scene("road41_voices")
            .Fight("THE HIGH GROUND IS TAKEN", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Drop(2, "Env_dirt", "Env_stoneDark").Road(4f)
            .Timed(26f, j => j.Stilts(4).Gap(), true)
            .Fight("ON THE FAR BANK", false, true, false, EnemyKind.Shade, EnemyKind.RaiderAxe)
            .Secret()
            .Landmarks(12f, 16f, 2.4f, "town_cart", "jp_ricebale_stack", "town_cart", "jpk_hokora")
            .End("road41_end", "DrownedRoad", 277, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>42: three voices, each answered by something, before the camp shows itself.</summary>
        private static Vector3 VoicesInTheFog(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("A VOICE. WHERE IT WAS, NOT WHERE IT IS.").Stream(3)
            .Clue("VOICE FOUND", "SOMETHING ANSWERED IT", EnemyKind.Shade, EnemyKind.Shade)
            .Cave("IT IS UNDER THE ROAD NOW", 26f)
            .Clue("VOICE FOUND", "THE SECOND VOICE", EnemyKind.Shade, EnemyKind.Assassin)
            .Stilts(3, true).Ridge("SHAPES ABOVE THE FOG", 2).Ferry()
            .Clue("VOICE FOUND", "THE LAST VOICE", EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Barred("VOICES", "THE CAMP IS HERE").Scene("fog_camp").Gap()
            .Grove("tree_thin_dark", 5f, 4.2f)
            .End("fog_end", "VoicesInTheFog", 281, "qn_pine_4", "stump_old", "qn_pine_5");

        /// <summary>43: search the shallows against the water, until what lives in the deep stands up.</summary>
        private static Vector3 SunkenCamp(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("HALF A CAMP. THE REST IS UNDER.").Stilts(2)
            .Clue("RECORD FOUND", "THE WATCH THAT DROWNED", EnemyKind.Shade, EnemyKind.Shade)
            .Timed(24f, j => j.Roofs(4, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood").Gap(), true)
            .Clue("RECORD FOUND", "THE COMMANDER'S HUT", EnemyKind.Shade, EnemyKind.RaiderAxe)
            .Scene("sunken_daigo").Barricade("THE HUT'S BACK WALL", 16f).Stilts(3)
            .Barred("RECORDS", "THE LAST RECORD LIES BEYOND")
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "WHAT THE DEEP KEPT", "sunken_deep", true)
            .Note("NOT A PRISONER. A LOCK.")
            .Landmarks(10f, 12f, 2.5f, "survival_tent-canvas", "jpk_saku", "survival_tent", "jpk_yagura", "survival_tent-canvas-half")
            .End("sunken_end", "SunkenCamp", 283, "stump_round", "stump_old", "qn_pine_5");

        /// <summary>44: killers closer than he can see, from the road, the roofs and behind.</summary>
        private static Vector3 MarshHunters(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE FOG IS FULL OF THEM")
            .Hold("AMBUSH", "FROM BEHIND", false,
                new[] { EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.Assassin, EnemyKind.RogueNinja })
            .Fork("THEY TRIED AGAIN", EnemyKind.Assassin).Stream(4, "Env_dirt")
            .Sneak("TURN IT ROUND ON THEM", true, EnemyKind.Assassin, EnemyKind.Assassin)
            .Scene("hunters_tsuru").Tower("BOWS YOU CANNOT SEE", 2).Blades().Pillars(3, "Env_dirt")
            .Hold("THE FOG THINS", "THE LAST OF THEM", false,
                new[] { EnemyKind.RogueNinja, EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.RogueNinja, EnemyKind.EliteWarrior })
            .Secret().Note("A KUROGANE CREST")
            .Grove("tree_pineTallC", 6.5f, 4.2f)
            .End("hunters_end", "MarshHunters", 293, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>45: follow the bodies to what made them.</summary>
        private static Vector3 MissingPatrol(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("A HELMET. NO CUT ON IT.").Rise(2, "Env_grass", "Env_stoneDark")
            .Note("THEIR PIKES ALL POINT INWARD")
            .Fight("THE FIRST OF WHAT DID IT", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .RopeBridge(5).Note("TWO MORE. THEY RAN.").Drop(2, "Env_grass", "Env_stoneDark").Road(4f).Rocks()
            .Sneak("STILL STANDING OVER THEM", false, EnemyKind.Shade, EnemyKind.Shade)
            .Pillars(4).Cave("THEY HID IN HERE. IT DID NOT HELP.", 28f).Secret().Note("THE LAST OF THE PATROL")
            .Fight("THE MARSH CLOSES", true, false, false, EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("patrol_last").Terraces("Env_grass", "Env_dirtDark", true, 0.9f, 1.9f, 1f)
            .Boss(EnemyKind.Shade, "", "WHISPER", "WHAT STOPPED THEM", "", true, 5f, "", 7f)
            .Landmarks(40f, 21f, 2.6f, "survival_tent", "stone_tallB", "weaponrack", "jpk_hokora")
            .End("patrol_end", "MissingPatrol", 307, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>46: a village that does not want him, until it has to be held.</summary>
        private static Vector3 ReedVillage(Transform root) => new Journey(root, "Env_grass", "Env_woodDark")
            .Note("HOUSES ON STILTS. NO SERPENT.").Stilts(4)
            .Note("A SHRINE WITHOUT A BANNER").Scene("reed_refused").Stilts(2, true)
            .Hold("HOLD THE VILLAGE", "THEY WANT THE LANTERNS", false,
                new[] { EnemyKind.Shade, EnemyKind.Shade }, new[] { EnemyKind.Shade, EnemyKind.Assassin }, true)
            .Scene("reed_guide").Roofs(4, true, "Env_jpk_Thatch", "Env_woodDark", "Env_wood")
            .Ridge("SHAPES ON THE REED ROOFS", 2).Ferry()
            .Room("SHE LEFT THE LAMP LIT", 16f, null, false)
            .Fight("AT HER BACK DOOR", true, false, false, EnemyKind.Ranged, EnemyKind.Shade)
            .Stilts(2)
            .Landmarks(10f, 13f, 2.2f, "jpk_minka_s_lit", "jpk_minka_s", "jpk_hokora", "jpk_minka_s_lit", "jpk_kura")
            .End("reed_end", "ReedVillage", 311, "qn_pine_5", "stump_old", "qn_pine_4");

        /// <summary>47: Nire stops for nothing; the road has to be clear before she reaches it.</summary>
        private static Vector3 OldGuide(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("SHE STOPS FOR NOTHING")
            .Walk("NIRE", j => j.Stilts(3).Fight("THE MARSH WANTS HER", false, false, false, EnemyKind.Shade, EnemyKind.Bandit))
            .Note("FATHER'S MARK, CUT IN A CAIRN").Scene("guide_father")
            .Ferry().Sneak("PAST THE SUNKEN WATCH", true, EnemyKind.Ranged, EnemyKind.Assassin)
            .Walk("NIRE", j => j.Terraces("Env_dirt", "Env_dirtDark", false, 0.8f, 1.6f, 0.8f).Ambush("THE WATER BRINGS MORE", EnemyKind.Shade, EnemyKind.Shade))
            .Scene("guide_stair").Rise(5, keep: true, lamp: "jpk_toro")
            .Fight("ON THE STAIR", true, false, false, EnemyKind.Shade, EnemyKind.Assassin, EnemyKind.Bandit)
            .Pillars(3)
            .Landmarks(14f, 19f, 2.4f, "jpk_hokora", "stone_tallB", "stump_old", "rock_tallC")
            .End("guide_end", "OldGuide", 313, "qn_pine_4", "stump_old", "stump_round");

        /// <summary>48: the flood is the clock, and the way in is gone.</summary>
        private static Vector3 BeneathTheWater(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THE SAME HAND AS THE SYMBOL IN THE PINES")
            .Rise(2, "Env_stoneDark", "Env_stoneDark").Cave("THE LAKE IS OVERHEAD", 32f)
            .Fight("SOMETHING IN THE HALLS", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Timed(24f, j => j.Pillars(4, "Env_stoneDark").Terraces("Env_stone", "Env_stoneDark", true, 1f, 2f, 1.2f).Gap(), true)
            .Note("THE WAY IN IS GONE").LeverGate("A SLUICE — STRIKE THE LEVER").Blades().Secret()
            .Timed(26f, j => j.Stilts(4).Gap(), true)
            .Fight("WHAT WAS LEFT HERE", true, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Scene("ruin_guardian")
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "THE LAST GUARDIAN", "", true)
            .Note("A SEALED DOOR. THE FRAGMENT FITS.")
            .Landmarks(12f, 11f, 5.5f, "castle_wall-pillar", "stone_tallB", "castle_wall-pillar", "rock_tallE", "jpk_toro")
            .End("ruin_end", "BeneathTheWater", 317, "stump_round", "stump_old", "rock_tallC");

        /// <summary>49: read the chamber first; the fight comes for what he lifts.</summary>
        private static Vector3 SealChamber(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("NOTHING HAS BEEN HERE SINCE FATHER").Gap().Climb(null, true)
            .Seals("THE FLAMES REMEMBER THE ORDER", 1, 2, 0)
            .Note("THREE LOCKS. FATHER MADE THE KEYS.").Blades().Bridge()
            .Seals("FOUR STONES. WATCH BEFORE YOU STRIKE.", 2, 0, 3, 1)
            .Secret().Note("\"WHAT I HID, I HID FROM HIM. NOT FROM YOU.\"").Climb()
            .Clue("THE FIRST KEY", "THE GUARDIANS WAKE", EnemyKind.Shade, EnemyKind.Shade)
            .Barred("THE FIRST KEY", "THE KEY COMES FREE — THE STAIR OPENS").Scene("chamber_dark")
            .Timed(26f, j => j.Rocks().Gap().RopeBridge(4).Gap(), say: new[] {
                "THE CHAMBER IS CLOSING — OUT", "THE CEILING IS COMING DOWN", "THE STAIR IS GOING", "IT CLOSES ON YOU" })
            .Fight("WHAT FATHER LEFT", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Shade)
            .Climb(null, true).Gap()
            .End("chamber_end", "SealChamber", 331, "rock_tallC", "stump_old", "rock_largeA");

        /// <summary>50: out with the key, the chamber turning on everyone and the elite below.</summary>
        private static Vector3 FirstKey(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THEY CAME FOR THE KEY").Barricade("THEY SHUT YOU IN", 16f)
            .Fight("KAGEHIRA'S ELITE, BELOW", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Timed(26f, j => j.Pillars(5, "Env_stoneDark").Gap(), true)
            .RockFight("THE CHAMBER TURNS ON BOTH SIDES", EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Rise(3, "Env_stone", "Env_stoneDark", keep: true).Scene("key_stair")
            .Chase("UP THE STAIR — THE ELITE ARE BEHIND YOU", road: j => j.Terraces("Env_stone", "Env_stoneDark", true, 1f, 2f, 3f, 1.6f).Gap())
            .Tower("BOWS OVER THE WAY OUT", 2)
            .Fight("THE LAST OF THEM", true, false, false, EnemyKind.Ranged, EnemyKind.EliteWarrior)
            .Landmarks(14f, 10f, 4.8f, "rock_tallC", "castle_wall-pillar", "jpk_toro", "rock_tallA", "castle_wall-pillar")
            .End("key_end", "FirstKey", 337, "rock_tallC", "stump_round", "qn_pine_5");

        /// <summary>51: the journal in pieces, each page watched.</summary>
        private static Vector3 FathersJournal(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HIS HAND, ON A TORN PAGE").Room("THE LOWER ARCHIVE", 20f, null, false)
            .Clue("PAGE FOUND", "SOMETHING READ OVER HIS SHOULDER", EnemyKind.Shade, EnemyKind.Shade)
            .Rise(4, "Env_stone", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Clue("PAGE FOUND", "THE WATCHERS", EnemyKind.Shade, EnemyKind.Samurai)
            .Scene("journal_watchers").Ridge("EYES IN THE UPPER HALL", 2)
            .Cave("THE STACKS RUN BACK INTO THE ROCK", 24f).Blades().Secret()
            .Drop(3).Road(4f).LeverGate("THE LAST DOOR — STRIKE THE LEVER")
            .Clue("PAGE FOUND", "FOR THE LAST PAGE", EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Samurai)
            .Barred("PAGES", "THE JOURNAL IS WHOLE").Pillars(3)
            .Landmarks(70f, 18f, 2.8f, "jpk_kura", "jpk_toro", "castle_wall-pillar", "jpk_toro")
            .End("journal_end", "FathersJournal", 347, "rock_tallC", "stump_old", "rock_largeA");

        /// <summary>52: Yorune whole, walked knowing; only the ridge is watched.</summary>
        private static Vector3 TheLastNight(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("THE LANTERNS ARE BEING LIT").Terraces("Env_grass", "Env_dirtDark", true, 0.7f, 1.4f, 2.1f, 1.2f)
            .Note("NOBODY HERE KNOWS YET").Stream(4)
            .Scene("memory_lastnight").Roofs(5, true, "Env_jpk_Thatch", "Env_jpk_Plaster", "Env_wood")
            .Sneak("SOMEBODY IS WATCHING THE HOUSE", true, EnemyKind.Bandit, EnemyKind.Ranged)
            .RopeBridge(4).Rise(4, "Env_grass", "Env_stoneDark", lamp: "jpk_toro")
            .Note("THE FIRST FIRE, ON THE RIDGE").Secret().Drop(2, "Env_grass", "Env_stoneDark").Road(4f)
            .Landmarks(12f, 15f, 2.3f, "jpk_minka_s_lit", "jp_ricebale_stack", "jpk_hokora", "jpk_minka_s_lit", "jpk_kura")
            .End("lastnight_end", "TheLastNight", 349, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>53: the fire, walked into this time.</summary>
        private static Vector3 BurningYorune(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("YORUNE BURNS").BurningPath(3)
            .Fight("THE SEARCHERS", false, false, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Scene("memory_burning").Barricade("A FALLEN BEAM — CUT THROUGH", 16f).Vents(3)
            .Fight("ARCHERS ON THE ROOFS", true, false, true, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Timed(24f, j => j.Roofs(4, true, "Env_jpk_Thatch", "Env_jpk_Plaster", "Env_woodDark").Gap())
            .Chase("THE ROOFS ARE COMING DOWN", road: j => j.Rocks().BurningPath(2).Gap())
            .Fight("AT FATHER'S DOOR", true, false, false, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Landmarks(14f, 14f, 2.5f, "jpk_minka_s", "jpk_kura", "jpk_minka_m", "town_cart")
            .End("burning_door", "BurningYorune", 353, "stump_old", "stump_round", "qn_pine_5");

        /// <summary>54: stand where his father stood, and hold it as long.</summary>
        private static Vector3 TheSwordmaster(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE DOOR. HE STOOD HERE.").Room("THE HOUSE IS ALREADY BURNING", 16f, null, false)
            .Hold("HOLD THE DOOR", "AS HE HELD IT", true,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard }, new[] { EnemyKind.Bandit, EnemyKind.Assassin })
            .Scene("sword_goro").Vents(2).Terraces("Env_wood", "Env_woodDark", true, 1.2f, 2.1f, 1f)
            .ShieldWall("RAIDERS THROUGH THE FIRE", EnemyKind.Assassin)
            .BurningPath(3).Rise(3, "Env_stone", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Boss(EnemyKind.Chief, "goro", "GORO", "THE MAN AT THE DOOR", "", true)
            .Scene("sword_scar").Gap()
            .Landmarks(46f, 20f, 2.6f, "jpk_minka_m", "weaponrack", "jpk_kura", "jpk_torii")
            .End("sword_end", "TheSwordmaster", 359, "stump_old", "stump_round", "qn_pine_4");

        /// <summary>55: his mother leads the village out by lantern.</summary>
        private static Vector3 MothersChoice(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("BEHIND MOTHER").Gap()
            .Walk("MOTHER", j => j.Gap().Fight("THEY SAW THE LANTERNS", false, false, false, EnemyKind.Bandit, EnemyKind.Bandit).Gap())
            .Note("THE PENS ARE BURNING. THE LOCKS ARE STILL ON.")
            .Pen("FAMILY FREED", "THE FIRST PEN IS ALIGHT", 20f, EnemyKind.Bandit)
            .RopeBridge(4)
            .Pen("FAMILY FREED", "THE SECOND PEN — RUN", 22f, EnemyKind.Bandit, EnemyKind.Ranged)
            .Climb(null, true).Gap()
            .Pen("FAMILY FREED", "THE LAST PEN — THE ROOF IS GOING", 22f, EnemyKind.RaiderAxe)
            .Barred("FAMILIES", "EVERYONE IS OUT").Scene("mother_seal")
            .Walk("MOTHER", j => j.Gap().Rocks().Gap())
            .End("mother_end", "MothersChoice", 367, "qn_pine_4", "stump_old", "qn_broad_3");

        /// <summary>56: her way out, unseen, until she is not.</summary>
        private static Vector3 AikosEscape(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE SMALL PATHS").Cave("SHE FITS. YOU HAVE TO STOOP.", 22f)
            .Sneak("UNSEEN, AS SHE WAS", true, EnemyKind.Bandit, EnemyKind.Assassin)
            .Stream(5).Scene("memory_aiko").Rise(3, "Env_grass", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Sneak("THE SEARCHERS AT THE SHRINE", true, EnemyKind.Assassin, EnemyKind.RogueNinja, EnemyKind.Bandit)
            .Secret().RopeBridge(5)
            .Chase("THEY HAVE SEEN HER — RUN", road: j => j.Pillars(3, "Env_dirt").Drop(3, "Env_grass", "Env_stoneDark").Road(4f).Logs(1).Gap())
            .Grove("qn_matsu_3", 9f, 2.6f)
            .Landmarks(40f, 26f, 2.3f, "jpk_hokora", "jpk_minka_s", "jpk_torii", "jpk_saku")
            .End("aiko_end", "AikosEscape", 373, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>57: the prison wing, cell by cell, past wardens who douse the lamps.</summary>
        private static Vector3 ThePrisoner(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("BELOW THE HALLS").Rise(2, "Env_stoneDark", "Env_stoneDark").Cave("SCRATCHED TALLIES, CELL AFTER CELL", 28f)
            .Fight("THE LAMPS GO OUT", false, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .LeverGate("THE WING DOOR — STRIKE THE LEVER").Note("ONE CELL HAS A RED THREAD")
            .Sneak("THE WARDENS", true, EnemyKind.PikeGuard, EnemyKind.Ranged, EnemyKind.PikeGuard)
            .Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Scene("prisoner_wall").Secret()
            .Cave("THE DEEPEST CELLS", 20f).Blades()
            .ShieldWall("NO ONE READS THE WALLS", EnemyKind.Samurai)
            .Barricade("THE OUTER BARS", 18f).Gap().Pillars(3, "Env_stoneDark")
            .Landmarks(12f, 12f, 3.4f, "jpk_saku", "castle_wall-pillar", "jpk_saku", "jpk_toro")
            .End("prisoner_end", "ThePrisoner", 379, "rock_tallC", "rock_largeA", "stump_old");

        /// <summary>58: through the flooded nave to the key, and off the floor as it gives.</summary>
        private static Vector3 TheSecondKey(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THEY MAKE PRISONERS TRY THE LOCK").Stream(3, "Env_stoneDark")
            .Fight("THE PEN BY THE LOCK", true, false, false, EnemyKind.PikeGuard, EnemyKind.Shade)
            .Scene("second_suzu").Timed(26f, j => j.Stilts(4, true).Gap(), true)
            .Fight("CHEST-DEEP", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Ferry().Rise(3, "Env_stone", "Env_stoneDark", lamp: "jpk_toro")
            .Clue("THE SECOND KEY", "THE LAST GUARD OF THE NAVE", EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Barred("THE SECOND KEY", "THE KEY IS LIFTED — THE FLOOR GIVES")
            .Timed(24f, j => j.Pillars(5, "Env_stoneDark").Gap(), true).Secret()
            .Landmarks(10f, 10f, 5f, "castle_wall-pillar", "jpk_toro", "castle_wall-pillar", "stone_tallE")
            .End("second_end", "TheSecondKey", 383, "rock_tallC", "stump_old", "stump_round");

        /// <summary>59: what it drags up, then the guardian itself.</summary>
        private static Vector3 TheDrownedGuardian(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THE WAY DOWN").Rise(4, "Env_stoneDark", "Env_stoneDark", keep: true)
            .Fight("SOMETHING STIRS IN THE DARK WATER", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Cave("IT KNOWS YOU ARE HERE", 24f).Scene("guardian_wakes")
            .Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f)
            .RockFight("THEY RISE FOR IT", EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Stream(5, "Env_stoneDark").Blades().Gap()
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "IT IS IN THE WATER WITH YOU", "", true, 1.5f, "guardian_blood")
            .Landmarks(14f, 13f, 4.6f, "rock_tallE", "castle_wall-pillar", "rock_tallA", "stone_tallB")
            .End("guardian_end", "DrownedGuardian", 389, "rock_largeA", "stump_old", "rock_tallC");

        /// <summary>60: no fight; the walk to the message and the walk back, changed.</summary>
        private static Vector3 TruthBeneath(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE TEMPLE IS QUIET").Pillars(4).Rise(5, keep: true, lamp: "jpk_toro")
            .Note("TEN YEARS, AND NOBODY CAME THIS FAR").Cave("THE LAMPS ARE STILL BURNING", 30f)
            .Scene("father_message").Note("THE WAY BACK")
            .Drop(3).Road(4f).Secret().RopeBridge(5).Scene("truth_changed")
            .Terraces("Env_stone", "Env_stoneDark", true, 1.2f, 0.6f, 1.6f, 0.8f).Stream(3).Drop(2).Road(4f).Gap()
            .Landmarks(12f, 11f, 4.6f, "castle_wall-pillar", "jpk_toro", "jpk_torii", "castle_wall-pillar", "jpk_hokora")
            .End("truth_end", "TruthBeneath", 397, "rock_tallC", "rock_largeA", "stump_old");

        /// <summary>61: under the banner, watchers told to slow him, and Jin gone over the roofs.</summary>
        private static Vector3 TheBlackBlade(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("UNDER THE SERPENT'S BANNER")
            .Sneak("HIS WATCHERS", true, EnemyKind.Assassin, EnemyKind.Assassin)
            .Scene("blade_jin").Roofs(3, true).Ridge("BOWS ON THE ROOFLINE", 2)
            .Ambush("THEY WERE TOLD TO SLOW YOU", EnemyKind.Assassin, EnemyKind.Ranged)
            .Secret().Barricade("A CART ACROSS THE STREET", 16f)
            .Roofs(4, true, "Env_jpk_Thatch", "Env_jpk_Plaster", "Env_wood")
            .Fight("HE WENT OVER THE ROOFS", true, true, false, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Gap()
            .Landmarks(12f, 15f, 2.5f, "jpk_minka_m", "castle_flag", "jpk_kura", "jpk_minka_s_lit", "castle_flag")
            .End("blade_end", "TheBlackBlade", 401, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>62: he is not running, he is leading.</summary>
        private static Vector3 ThePursuit(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("HE IS NOT RUNNING. HE IS LEADING.")
            .Pursuit(j => j.Terraces("Env_dirt", "Env_stoneDark", true, 1f, 2f, 1.2f).Stream(3).Gap())
            .Fork("HIS MEN AT THE LEDGE", EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Scene("pursuit_suzu").RopeBridge(4)
            .Fight("THEY FIGHT, THEN THEY RUN", true, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja)
            .Pursuit(j => j.Roofs(4, true).Gap())
            .Tower("THE LAST ROOF", 2)
            .Fight("THIS IS WHERE HE WANTED YOU", true, false, false, EnemyKind.Assassin, EnemyKind.Ranged)
            .Landmarks(30f, 22f, 2.5f, "jpk_yagura", "jpk_minka_s", "jpk_kura", "jpk_saku")
            .End("pursuit_end", "ThePursuit", 409, "stump_old", "stump_round", "qn_pine_5");

        /// <summary>63: he drew the ring for you, and watches your feet.</summary>
        private static Vector3 NoHonor(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE DREW THE RING FOR YOU").Rise(3, keep: true, lamp: "jpk_toro")
            .Fight("HE STEPS BACK AND LETS THEM TRY", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Scene("nohonor_draw")
            .Hold("THE RING TIGHTENS", "HE IS WATCHING YOUR FEET", false,
                new[] { EnemyKind.Assassin, EnemyKind.Samurai }, new[] { EnemyKind.Samurai, EnemyKind.Assassin })
            .Blades().Scene("jin_mercy").Drop(3).Road(4f)
            .ShieldWall("NO ONE LEAVES THE RING", EnemyKind.Samurai)
            .Logs(2).Secret().Pillars(4)
            .Landmarks(16f, 14f, 3f, "castle_flag", "weaponrack", "castle_flag", "jpk_toro")
            .End("nohonor_end", "NoHonor", 419, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>64: a hero here; ask, then take the ledger.</summary>
        private static Vector3 TheFallenSoldier(Transform root) => new Journey(root, "Env_dirt", "Env_stone")
            .Note("HE WAS A HERO HERE").Terraces("Env_wood", "Env_woodDark", true, 0.8f, 1.5f, 0.8f)
            .Note("THEY ALL KNEW HIM").Stream(3).Scene("fallen_ledger")
            .Sneak("THE LEDGER ROOM IS GUARDED", true, EnemyKind.PikeGuard, EnemyKind.Ranged, EnemyKind.PikeGuard)
            .Room("THE LEDGER. EVERY NAME BUT HIS.", 18f, null, false).Secret()
            .Fight("JIN'S OLD UNIT, STILL LOYAL", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .LeverGate("THE BARRACKS GATE — STRIKE THE LEVER").Roofs(3, true, "Env_jpk_Tile", "Env_wood", "Env_woodDark")
            .Fight("OUT OF THE HALL", false, true, false, EnemyKind.Assassin, EnemyKind.Ranged).Gap()
            .Landmarks(12f, 13f, 2.4f, "jpk_minka_m", "weaponrack", "town_stall", "jpk_minka_s_lit", "castle_flag")
            .End("fallen_end", "TheFallenSoldier", 421, "qn_pine_4", "stump_round", "qn_broad_3");

        /// <summary>65: they read his heavies; he taught them.</summary>
        private static Vector3 KuroganesMen(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THEY READ YOUR HEAVIES")
            .Fight("HE TAUGHT THEM", false, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("men_ryo").Roofs(3, true, "Env_jpk_Tile", "Env_wood", "Env_woodDark").Barricade("THEY BARRED THE YARD")
            .Powder("THE YARD IS FULL OF POWDER", EnemyKind.Samurai, EnemyKind.Assassin, EnemyKind.Samurai)
            .Vents(3).Tower("THE YARD TOWER", 2).Gap()
            .LogFight("THEY LOOSE THE TIMBER", EnemyKind.PikeGuard, EnemyKind.Samurai)
            .Rise(3, keep: true)
            .Fight("CAPTAIN RYO", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Pillars(3).Gap().Secret()
            .Landmarks(10f, 13f, 3f, "weaponrack", "castle_flag", "jpk_saku", "castle_wall-pillar", "jpk_yagura")
            .End("men_end", "KuroganesMen", 431, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>66: agreed terms, in the dust.</summary>
        private static Vector3 TheDuelist(Transform root) => new Journey(root, "Env_dirt", "Env_stone")
            // Samurai duel: three bouts, one blade each, and nobody steps into the ring to help.
            .Note("THE RING IN THE DUST. AGREED TERMS.")
            .Fight("FIRST BOUT — HIS SECOND", true, false, false, EnemyKind.Samurai)
            .Rise(3, "Env_dirt", "Env_stone", keep: true, lamp: "jpk_toro").RopeBridge(4)
            .Fight("SECOND BOUT — ONE BLADE EACH", true, false, false, EnemyKind.Samurai)
            .Pillars(4, "Env_dirt").Rise(3, "Env_dirt", "Env_stone", lamp: "jpk_toro").Secret().Scene("duelist_hoshu")
            .Boss(EnemyKind.Samurai, "finalcommander", "COMMANDER HOSHU", "THE DUELIST", "", false, 1f, "duelist_respect", duel: true, style: BossPattern.Style.Duelist)
            .Drop(2, "Env_dirt", "Env_stone").Road(4f)
            .Grove("qn_sakura_2", 10f, 2.8f)
            .Landmarks(24f, 30f, 2.6f, "jpk_torii", "castle_flag", "jpk_hokora")
            .End("duelist_end", "TheDuelist", 433, "stump_old", "qn_pine_5", "qn_broad_3");

        /// <summary>67: every room a clue, then they come to burn it.</summary>
        private static Vector3 TheBrokenMask(Transform root) => new Journey(root, "Env_dirt", "Env_woodDark")
            .Note("SOMEBODY KEEPS IT CLEAN").Room("EVERY ROOM IS A CLUE", 18f, null, false)
            .Terraces("Env_wood", "Env_woodDark", true, 0.9f, 1.7f, 0.9f).Secret()
            .Fight("THEY CAME TO BURN IT", true, false, false, EnemyKind.Assassin, EnemyKind.Bandit)
            .Scene("mask_fire").BurningPath(3)
            .Hold("BEFORE YOU CAN READ IT", "ARCHERS WITH FIRE ARROWS", true,
                new[] { EnemyKind.Assassin, EnemyKind.Ranged }, new[] { EnemyKind.RogueNinja, EnemyKind.Ranged })
            .Barricade("THE DOOR IS JAMMED — BREAK IT").Vents(2)
            .Roofs(4, true, "Env_jpk_Thatch", "Env_jpk_Plaster", "Env_woodDark")
            .Fight("THE ROOF IS CATCHING", true, false, true, EnemyKind.Ranged, EnemyKind.Assassin).Gap()
            .Landmarks(14f, 15f, 2.5f, "jpk_minka_m", "jpk_hokora", "jpk_kura", "jpk_minka_s_lit")
            .End("mask_end", "TheBrokenMask", 439, "stump_old", "qn_pine_4", "qn_broad_3");

        /// <summary>68: alone to the meeting, and then back to back.</summary>
        private static Vector3 TheConfession(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            // Survival, then a timed escape: back to back until they stop coming, then out before the pass is shut.
            .Note("ALONE. NO GUARDS.").RopeBridge(5).Rise(4, "Env_dirt", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Scene("jin_confession")
            .Ambush("KAGEHIRA'S ASSASSINS", EnemyKind.Assassin, EnemyKind.Assassin)
            .Hold("THEY CAME FOR BOTH OF YOU", "BACK TO BACK", false,
                new[] { EnemyKind.Assassin, EnemyKind.Ranged }, new[] { EnemyKind.RogueNinja, EnemyKind.Assassin })
            .Scene("confess_after")
            .Timed(28f, j => j.Pillars(3, "Env_dirt").Fight("THE LAST OF THEM", false, false, false, EnemyKind.Assassin, EnemyKind.RogueNinja).Gap(),
                say: new[] { "THEY ARE CLOSING THE PASS — RUN", "HALFWAY TO THE PASS", "THE GATE IS COMING DOWN", "THE PASS IS SHUT" })
            .Drop(3, "Env_dirt", "Env_stoneDark").Road(4f).Secret().Logs(2)
            .Banks("Env_dirt", "qn_pine_4", "rock_tallA", "qn_pine_5")
            .Landmarks(18f, 17f, 3.4f, "rock_tallA", "jpk_torii", "rock_tallE", "jpk_hokora")
            .End("confess_end", "TheConfession", 443, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>69: he lets them loose, and you watch how they break.</summary>
        private static Vector3 LastWarning(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE IS ALREADY THERE").Rise(3, lamp: "jpk_toro")
            .Fight("WATCH HOW THEY BREAK", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Scene("warning_rage").Rise(3, keep: true, lamp: "jpk_toro")
            .ShieldWall("HE LETS THEM LOOSE", EnemyKind.Samurai)
            .Scene("jin_warning").Pillars(4).Blades()
            .Hold("HOLD THE STEPS", "DOWN THE STEPS", false,
                new[] { EnemyKind.Samurai, EnemyKind.Assassin }, new[] { EnemyKind.Samurai, EnemyKind.Samurai })
            .Drop(3).Road(4f).Secret().Drop(3).Road(4f).Gap()
            .Banks("Env_stoneDark", "qn_pine_4", "stone_tallB", "qn_pine_5")
            .Landmarks(12f, 16f, 3f, "jpk_torii", "castle_flag", "jpk_toro", "castle_wall-pillar")
            .End("warning_end", "LastWarning", 449, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>70: only the two of you.</summary>
        private static Vector3 KuroganeDuel(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("NO GUARDS. ONLY THE TWO OF YOU.").Gap().Climb(null, true)
            .Scene("kurogane_draw")
            .Exchange(EnemyKind.Jin, "kurogane", "KUROGANE", "THE FIRST EXCHANGE", 0.45f, "HE STEPS BACK — FOLLOW HIM", 0.9f)
            .Note("HE IS WAITING ACROSS THE WATER").Bridge().Gap()
            .Scene("kurogane_storm")
            .Exchange(EnemyKind.Jin, "kurogane", "KUROGANE", "THE SECOND EXCHANGE", 0.35f, "ONE MORE. FURTHER UP.", 1.1f)
            .Climb().Note("HE HAS STOPPED WALKING").Gap()
            .Scene("kurogane_breath")
            .Boss(EnemyKind.Jin, "kurogane", "KUROGANE", "THE LAST EXCHANGE", "", false, 1.5f, "", 0f, true, BossPattern.Style.Duelist)
            .End("kurogane_death", "KuroganeDuel", 457, "stump_old", "qn_pine_5", "stump_round");

        // ----------------------------------------------------- Act IV, batch 1 (71–82)

        /// <summary>71: the climb itself is the enemy; their own dead line the road.</summary>
        private static Vector3 MountainRoad(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("THE ROAD IS THE ENEMY").Terraces("Env_stone", "Env_stoneDark", true, 1.1f, 2f, 3f, 2.1f).Rocks()
            .Note("THEIR OWN DEAD, IN THE SNOW").RopeBridge(5)
            .Scene("ascent_frozen").Cave("OUT OF THE WIND, FOR A MOMENT", 26f).Secret()
            .RockFight("THE FIRST GARRISON", EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Rise(5, keep: true).Ridge("ARCHERS IN THE BLIZZARD", 2)
            .Pillars(4).Logs(2)
            .Fight("THE LAST POST BELOW THE CAMP", true, false, true, EnemyKind.PikeGuard, EnemyKind.Samurai).Gap()
            .Banks("Env_stone", "qn_pine_4", "rock_tallE", "qn_pine_1")
            .Landmarks(10f, 12f, 4.6f, "rock_tallA", "rock_tallE", "rock_tallC", "stone_tallB")
            .End("ascent_end", "MountainRoad", 461, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>72: the guns that cover the road — get in quiet, spike them, get out loud.</summary>
        private static Vector3 FrozenCamp(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("THE GUNS COVER THE ROAD").Stream(4)
            .Sneak("THE CAMP SLEEPS IN THE COLD", true, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Terraces("Env_stone", "Env_stoneDark", true, 1f, 1.8f, 0.8f)
            .FirePoint("THE FIRST GUN", EnemyKind.Bandit).Cave("UNDER THE GUN ROAD", 20f)
            .FirePoint("THE SECOND GUN", EnemyKind.PikeGuard)
            .Scene("guns_alarm")
            .Powder("THE POWDER STORE", EnemyKind.Bandit, EnemyKind.Bomber)
            .Barred("SPIKE BOTH GUNS")
            .Fight("THEY KNOW NOW", true, false, true, EnemyKind.Samurai, EnemyKind.Bandit, EnemyKind.Ranged)
            .Barricade("OUT THROUGH THE PALISADE", 18f).Pillars(3)
            .Landmarks(12f, 12f, 2.8f, "survival_tent", "jpk_saku", "survival_tent-canvas", "weaponrack", "jpk_yagura")
            .End("guns_end", "FrozenCamp", 463, "qn_pine_5", "qn_pine_4", "stump_old");

        /// <summary>74: through the barricades and up the wall, to the man who holds it.</summary>
        private static Vector3 OuterWall(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE OUTER WALL").Barricade("BREAK THE BARRICADE")
            .Fight("THE WALL'S PICKETS", true, false, true, EnemyKind.PikeGuard, EnemyKind.Ranged)
            .Scene("wall_tsuru").Rise(4, "Env_stone", "Env_stoneDark", keep: true)
            .Hold("HOLD THE BREACH", "THEY COME OFF THE WALL", false,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bandit }, new[] { EnemyKind.Samurai, EnemyKind.Ranged })
            .Tower("TOPPLE THE ARCHER TOWER", 2).Roofs(3, true, "Env_stone", "Env_stoneDark", "Env_woodDark")
            .LeverGate("THE WALL'S INNER GATE — STRIKE THE LEVER").Drop(2, "Env_stone", "Env_stoneDark").Road(4f)
            .Boss(EnemyKind.EliteWarrior, "ironguard", "IRON GUARD", "THE WALL'S CAPTAIN", "wall_ironguard", false, 1.3f,
                style: BossPattern.Style.ShieldCommander)
            .Gap()
            .Banks("Env_stoneDark", "qn_matsu_1", "castle_flag", "rock_tallA")
            .Landmarks(10f, 10f, 4.4f, "castle_wall-pillar", "castle_flag", "castle_wall-pillar", "castle_tower-square-base")
            .End("wall_end", "OuterWall", 467, "qn_pine_5", "qn_matsu_1", "stump_round");

        /// <summary>76: up the prison tower unseen, and down it with Kanta.</summary>
        private static Vector3 PrisonTower(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("KANTA IS AT THE TOP").Rise(3, "Env_stoneDark", "Env_stoneDark", lamp: "jpk_toro")
            .Sneak("THE TOWER GUARD", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Rise(3, "Env_stoneDark", "Env_stoneDark", keep: true).Pillars(3, "Env_stoneDark")
            .LeverGate("STRIKE THE LEVER — THE CELL GATE")
            .Sneak("THE TURNKEYS", false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Cave("THE CELLS", 18f).Scene("tower_kanta").Secret()
            .Walk("KANTA", j => j.Terraces("Env_stone", "Env_stoneDark", false, 0.9f, 1.7f, 0.8f).Fight("THE STAIRS DOWN", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin))
            .Drop(3, "Env_stoneDark", "Env_stoneDark").Road(4f).Drop(3, "Env_stoneDark", "Env_stoneDark").Road(4f)
            .Banks("Env_stoneDark", "castle_wall-pillar", "jpk_toro", "castle_flag")
            .Landmarks(14f, 13f, 4.2f, "castle_tower-square-base", "castle_wall-pillar", "jpk_saku", "castle_wall-pillar")
            .End("tower_end", "PrisonTower", 469, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>77: the records room, read before the smoke takes it.</summary>
        private static Vector3 EmptyCell(Transform root) => new Journey(root, "Env_stoneDark", "Env_woodDark")
            .Note("THE CELL IS EMPTY").Cave("SOMEBODY SWEPT THE FLOOR", 20f)
            .Clue("THE CHAINS", "SOMEONE LEFT IN A HURRY", EnemyKind.Bandit)
            .Room("THE RECORDS ROOM", 18f, null, false).Terraces("Env_wood", "Env_woodDark", true, 1f, 1.9f, 1f)
            .Clue("THE LEDGER", "NAMES, AND WHERE THEY WENT", EnemyKind.Assassin)
            .Barred("READ THE ROOM").Scene("records_smoke")
            .Timed(28f, j => j.BurningPath(2).Fight("THROUGH THE SMOKE", false, false, false, EnemyKind.Assassin, EnemyKind.Bandit).Gap(),
                say: new[] { "THE RECORDS ARE BURNING — OUT", "THE SMOKE IS FILLING THE HALL", "THE STAIR IS CATCHING", "TOO LATE" })
            .Vents(2).Secret().Roofs(3, true, "Env_jpk_Tile", "Env_wood", "Env_woodDark")
            .Landmarks(40f, 16f, 2.8f, "jpk_kura", "jpk_saku", "jpk_toro", "jpk_kura")
            .End("records_end", "EmptyCell", 471, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>78: the iron guard himself, in his own yard.</summary>
        private static Vector3 IronGuard(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HIS YARD").LogFight("HIS DRILLED MEN", EnemyKind.PikeGuard, EnemyKind.Samurai)
            .Scene("iron_toku").Pillars(5, "Env_stoneDark").Blades()
            .ShieldWall("THE SHIELD LINE", EnemyKind.Ranged)
            .Vents(3).Secret().Stream(3, "Env_stoneDark")
            .Rise(3, keep: true, lamp: "jpk_toro")
            .Boss(EnemyKind.EliteWarrior, "ironguard", "IRON GUARD", "THE IRON GUARD", "iron_captain", false, 1.5f,
                style: BossPattern.Style.Giant)
            .Drop(2).Road(4f)
            .Landmarks(10f, 13f, 3.2f, "weaponrack", "castle_flag", "castle_wall-pillar", "jpk_yagura")
            .End("iron_end", "IronGuard", 473, "stump_round", "qn_matsu_1", "stump_old");

        /// <summary>79: Hoshu at the inner gate — a duel, nothing else.</summary>
        private static Vector3 InnerGate(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE INNER GATE").Pillars(4, "Env_stoneDark").LeverGate("THE OUTER PORTCULLIS — STRIKE THE LEVER")
            .Fight("THE GATE WARDENS", true, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("inner_hoshu").Rise(4, "Env_stoneDark", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Fight("ONE MORE BLADE BETWEEN YOU", true, false, false, EnemyKind.Samurai)
            .Blades().Secret().Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f)
            .Boss(EnemyKind.Samurai, "finalcommander", "COMMANDER HOSHU", "THE INNER GATE", "", false, 1.4f, "inner_strength",
                duel: true, style: BossPattern.Style.Duelist)
            .Scene("inner_death").Gap()
            .Banks("Env_stoneDark", "qn_matsu_1", "castle_flag", "stone_tallB")
            .Landmarks(11f, 12f, 3.6f, "castle_wall-narrow-gate", "castle_flag", "castle_wall-pillar", "castle_tower-square-base")
            .End("inner_end", "InnerGate", 479, "stump_round", "qn_matsu_1", "qn_pine_5");

        /// <summary>80: the warlord's hall, and he is not in it.</summary>
        private static Vector3 WarlordsHall(Transform root) => new Journey(root, "Env_woodDark", "Env_stoneDark")
            .Note("THE WARLORD'S HALL").Room("THE LAMPS ARE STILL LIT", 18f, null, false)
            .Sneak("HIS HOUSE GUARD", false, EnemyKind.Samurai, EnemyKind.Bandit)
            .Roofs(3, true, "Env_jpk_Tile", "Env_jpk_Plaster", "Env_woodDark").LeverGate("THE HALL DOORS")
            .Room("FIFTY MATS. NOBODY KNEELING.", 22f, null, false).Secret()
            .Clue("HIS SEAT", "STILL WARM", EnemyKind.Assassin)
            .Scene("hall_gone").Terraces("Env_wood", "Env_woodDark", true, 1f, 2f, 1.1f)
            .Supplies("HIS STORES", 2, EnemyKind.Bandit, EnemyKind.Ranged).Gap()
            .Landmarks(44f, 16f, 2.6f, "jpk_kura", "jpk_toro", "jpk_minka_m", "jpk_gate")
            .End("hall_end", "WarlordsHall", 481, "stump_round", "qn_pine_4", "qn_matsu_1");

        /// <summary>81: Aiko came. Walk her out of the hall.</summary>
        private static Vector3 YouCame(Transform root) => new Journey(root, "Env_woodDark", "Env_stoneDark")
            .Note("SOMEONE IS IN THE CELLAR").Cave("DOWN WHERE THE STORES ARE KEPT", 24f)
            .Scene("you_came")
            .Walk("AIKO", j => j.Terraces("Env_stone", "Env_stoneDark", true, 1f, 2f, 1f).Fight("THEY HEARD THE DOOR", true, false, false, EnemyKind.Bandit, EnemyKind.Assassin).Gap())
            .Scene("reunion_talk").Stream(4)
            .Fight("THE YARD", true, false, false, EnemyKind.Samurai, EnemyKind.Bandit)
            .Barricade("THE YARD GATE IS BARRED", 16f).Secret()
            .Fight("THE POSTERN", true, false, true, EnemyKind.Ranged, EnemyKind.Assassin)
            .RopeBridge(4)
            .Landmarks(40f, 14f, 2.5f, "building_well", "jpk_saku", "jpk_kura", "jp_ricebale_stack", "jpk_saku")
            .End("reunion_end", "YouCame", 483, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>82: one night on the stair, until the sun comes.</summary>
        private static Vector3 LongNight(Transform root) => new Journey(root, "Env_stoneDark", "Env_woodDark")
            .Note("HOLD UNTIL DAWN").Terraces("Env_stone", "Env_stoneDark", true, 1.1f, 2.1f, 1.2f)
            .Barricade("BUILD NOTHING — BREAK THEIR CART", 20f)
            .Hold("THE FIRST HOUR", "THEY TRY THE STAIR", false,
                new[] { EnemyKind.Bandit, EnemyKind.Ranged }, new[] { EnemyKind.Samurai, EnemyKind.Bandit })
            .Scene("longnight_story").Pillars(3)
            .Powder("THEIR POWDER, YOUR FIRE", EnemyKind.Bomber, EnemyKind.Bandit)
            .Rise(3, keep: true, lamp: "jpk_toro")
            .Hold("THE DEEP OF THE NIGHT", "FIRE ARROWS", true,
                new[] { EnemyKind.Assassin, EnemyKind.Ranged }, new[] { EnemyKind.Samurai, EnemyKind.RogueNinja })
            .Scene("long_night").Secret().Drop(3).Road(4f).Logs(2)
            .Fight("THE LAST CHARGE BEFORE DAWN", true, false, false, EnemyKind.Samurai, EnemyKind.EliteWarrior).Gap()
            .Banks("Env_stoneDark", "qn_matsu_2", "jpk_toro", "qn_pine_4")
            .Landmarks(13f, 13f, 2.9f, "jpk_yagura", "jpk_toro", "castle_wall-narrow-wood", "castle_flag")
            .End("longnight_end", "LongNight", 487, "stump_round", "qn_pine_4", "stump_old");

        // ----------------------------------------------------- Act IV, batch 2 (83–92)

        /// <summary>83: Aiko out through the fortress, quiet where it can be.</summary>
        private static Vector3 AikoEscape(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("AIKO STAYS BEHIND YOU")
            .Sneak("THE CORRIDOR GUARD", false, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Walk("AIKO", j => j.Gap().Fight("A PATROL TURNS THE CORNER", true, false, false, EnemyKind.PikeGuard, EnemyKind.Samurai).Terraces("Env_stone", "Env_stoneDark", true, 0.9f, 1.7f, 0.8f))
            .Scene("escape_hesitate").Cave("THE DRAIN UNDER THE WALL", 26f).LeverGate("THE POSTERN GATE")
            .Walk("AIKO", j => j.Stream(3).Fight("THE LAST WATCH", true, false, true, EnemyKind.Samurai, EnemyKind.Ranged).Gap())
            .Secret().RopeBridge(5).Logs(1)
            .Landmarks(9f, 15f, 3.3f, "castle_wall-pillar", "castle_wall-narrow-gate", "jpk_yagura", "castle_tower-square-base")
            .End("escape_end", "AikoEscape", 491, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>84: the army turns on itself; find the man turning it.</summary>
        private static Vector3 TheBetrayal(Transform root) => new Journey(root, "Env_stoneDark", "Env_woodDark")
            .Note("THE ARMY TURNS")
            .LogFight("MUTINEERS IN THE YARD", EnemyKind.Samurai, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Scene("mutiny_oba").Barricade("THEY BARRED THE STAIR").Rise(3, "Env_dirt", "Env_stoneDark", keep: true)
            .Hold("HOLD WITH OBA", "THEY COME OVER THE WALL", false,
                new[] { EnemyKind.Samurai, EnemyKind.Ranged }, new[] { EnemyKind.Assassin, EnemyKind.Samurai })
            .Scene("mutiny_aiko").BurningPath(3).Secret().Drop(3, "Env_dirt", "Env_stoneDark").Road(4f)
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE MAN LEADING IT", "", false, 1.4f,
                style: BossPattern.Style.ArcherCommander)
            .Gap()
            .Banks("Env_dirt", "qn_matsu_3", "castle_flag", "qn_matsu_1")
            .Landmarks(9f, 11f, 2.7f, "survival_tent-canvas", "weaponrack", "castle_flag", "survival_tent", "jpk_saku")
            .End("mutiny_end", "TheBetrayal", 493, "stump_round", "qn_matsu_1", "stump_old");

        /// <summary>85: down to the door, past what was left to guard it.</summary>
        private static Vector3 SealsDoor(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("THE OLD STAIR DOWN").Rise(2, lamp: "jpk_toro").Drop(2).Road(4f).Vents(3)
            .Cave("CARVINGS ON EVERY STEP", 24f)
            .Scene("sealdoor_guardians")
            .Fight("THE DOOR'S GUARDIANS", true, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Stilts(3, true).Secret()
            .Fight("THEY DO NOT STAY DOWN", true, false, false, EnemyKind.Shade, EnemyKind.RogueNinja)
            .Pillars(5)
            .Fight("THE LAST OF THE WATCHERS", true, false, false, EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Assassin)
            .Terraces("Env_stone", "Env_stoneDark", true, 1.1f, 1.9f, 0.9f)
            .Landmarks(8f, 11f, 3.1f, "stone_tallB", "jpk_toro", "stone_tallE", "jpk_torii", "stone_largeC")
            .End("sealdoor_end", "SealsDoor", 497, "qn_sakura_3", "stone_tallB", "qn_matsu_1");

        /// <summary>86: his father's last word, found piece by piece.</summary>
        private static Vector3 FathersFinalMessage(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HIS HAND ON THE WALL").Stream(5)
            .Clue("HIS WRITING", "THE FIRST LINE", EnemyKind.Shade)
            .Rise(3, "Env_grass", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Clue("HIS SIGN", "THE SECOND LINE", EnemyKind.Shade)
            .Scene("father_final").Room("HE SLEPT HERE. ONE BOWL. ONE BLANKET.", 18f, null, false).Secret()
            .Fight("SOMETHING WOKE WITH IT", true, false, false, EnemyKind.Shade, EnemyKind.RogueNinja)
            .Scene("final_hand").Drop(3, "Env_grass", "Env_stoneDark").Road(4f).Gap()
            .Banks("Env_grass", "qn_sakura_3", "qn_matsu_4", "qn_sakura_1")
            .Landmarks(12f, 15f, 2.7f, "jpk_hokora", "qn_sakura_3", "jpk_toro", "qn_sakura_2")
            .End("final_end", "FathersFinalMessage", 499, "qn_sakura_3", "stone_tallB", "qn_pine_4");

        /// <summary>87: three carvings that say what the Seal is.</summary>
        private static Vector3 MeaningOfTheSeal(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("THREE CARVINGS").Pillars(3)
            .Clue("THE FIRST CARVING", "THE SERPENT", EnemyKind.Shade)
            .Cave("OLDER THAN THE TEMPLE", 22f)
            .Clue("THE SECOND CARVING", "THE BLOOD", EnemyKind.Shade, EnemyKind.Assassin)
            .Scene("meaning_fumi").Seals("THE SERPENT. THE BLOOD. THE PRICE.", 1, 0, 2).Secret()
            .Clue("THE THIRD CARVING", "THE PRICE", EnemyKind.Shade, EnemyKind.RogueNinja)
            .Barred("READ ALL THREE")
            .Terraces("Env_stone", "Env_stoneDark", true, 1f, 2f, 3f, 1.9f, 0.9f).Gap()
            .Landmarks(8f, 13f, 3.4f, "stone_tallE", "stone_tallB", "stone_smallD", "jpk_hokora")
            .End("meaning_end", "MeaningOfTheSeal", 503, "qn_sakura_3", "stone_tallB", "qn_matsu_1");

        /// <summary>88: hear him out — and live through the hearing.</summary>
        private static Vector3 KagehirasTruth(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE WANTS TO TALK").RopeBridge(4)
            .Fight("HIS HONOUR GUARD", true, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("serpent88_arrives").Rise(2, "Env_stoneDark", "Env_stoneDark", keep: true)
            .Hold("ENDURE IT", "IT COILS CLOSER", false,
                new[] { EnemyKind.Shade, EnemyKind.Assassin }, new[] { EnemyKind.Shade, EnemyKind.Shade })
            .Scene("kagehira_truth")
            .Timed(28f, j => j.Pillars(3, "Env_stoneDark").Fight("OUT FROM UNDER IT", false, false, false, EnemyKind.Shade, EnemyKind.Assassin).Gap(),
                say: new[] { "THE SERPENT STIRS — GET CLEAR", "THE HALL IS SHAKING", "THE ROOF IS COMING IN", "TOO LATE" })
            .Scene("serpent88_withdraws").Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Secret().Rocks().Gap()
            .Banks("Env_stoneDark", "stone_tallE", "castle_flag", "stone_tallB")
            .Landmarks(10f, 14f, 3.5f, "castle_wall-pillar", "stone_tallE", "castle_tower-square-base", "stone_tallB")
            .End("serpent88_end", "KagehirasTruth", 509, "stump_round", "qn_matsu_1", "stump_old");

        /// <summary>89: the siege — hold the wall, then take the fight to them.</summary>
        private static Vector3 FinalMarch(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE ARMY IS AT THE WALL")
            .Hold("HOLD THE GATE", "LADDERS ON THE WALL", false,
                new[] { EnemyKind.Samurai, EnemyKind.PikeGuard }, new[] { EnemyKind.Ranged, EnemyKind.Bandit })
            .Scene("march_daigo").BurningPath(3).Tower("THEIR SIEGE TOWER", 2)
            .Terraces("Env_dirt", "Env_dirtDark", true, 1f, 1.9f, 1f)
            .Powder("THEIR POWDER CARTS", EnemyKind.Bomber, EnemyKind.Bandit)
            .Scene("march_inside").Logs(2)
            .ShieldWall("THEIR SHIELD LINE IN THE BREACH", EnemyKind.Ranged)
            .Secret().Rise(4, "Env_stone", "Env_stoneDark", keep: true)
            .Fight("DRIVE THEM BACK", true, false, true, EnemyKind.Samurai, EnemyKind.EliteWarrior).Gap()
            .Banks("Env_stoneDark", "castle_flag", "qn_matsu_1", "castle_flag")
            .Landmarks(8f, 12f, 3f, "castle_wall-narrow-wood", "survival_tent", "jpk_yagura", "castle_wall-pillar", "weaponrack")
            .End("march_end", "FinalMarch", 511, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>90: a race to the chamber before he opens it.</summary>
        private static Vector3 DoorOpens(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE IS ALREADY AT THE DOOR")
            .Chase("THE CHAMBER IS OPENING — RUN", road: j => j.Pillars(3).Gap().Terraces("Env_stone", "Env_stoneDark", false, 0.9f, 1.6f, 0.8f))
            .Fight("HIS MEN ON THE STAIR", false, false, false, EnemyKind.Assassin, EnemyKind.Samurai)
            .Scene("opens_aiko").Cave("THE OLD WAY IN", 20f).Vents(2).Secret()
            .Fight("THE ANTECHAMBER", true, false, false, EnemyKind.Shade, EnemyKind.Assassin)
            .Scene("opens_door").Rise(3, keep: true, lamp: "jpk_toro")
            .Fight("TOO LATE — THROUGH THEM", true, false, false, EnemyKind.Samurai, EnemyKind.Shade)
            .Drop(3).Road(4f).Blades()
            .Banks("Env_stone", "qn_matsu_1", "stone_tallB", "qn_sakura_3")
            .Landmarks(10f, 16f, 3f, "jpk_torii", "stone_tallB", "jpk_toro", "stone_tallE")
            .End("opens_end", "DoorOpens", 521, "qn_sakura_3", "stone_tallB", "qn_matsu_1");

        /// <summary>91: the fortress burning down around you, and Aiko with you.</summary>
        private static Vector3 BurningFortress(Transform root) => new Journey(root, "Env_woodDark", "Env_stoneDark")
            .Note("THE FORTRESS IS BURNING")
            .Chase("THE FIRE IS FOLLOWING YOU", road: j => j.Gap().Barricade("BARRED — SMASH THROUGH", 16f).Vents(2).RopeBridge(4))
            .Scene("burnfort_daigo")
            .Walk("AIKO", j => j.Gap().Rocks().Climb(null, true))
            .Chase("THE ROOF IS COMING IN — RUN", road: j => j.Logs(1).Gap().Barricade("THROUGH IT", 16f).RopeBridge(5).Gap())
            .Fight("THE LAST GATE", false, false, false, EnemyKind.Samurai, EnemyKind.Ranged)
            .Climb(null, true).Gap()
            .End("burnfort_end", "BurningFortress", 523, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>92: what is left of his army, on the mountain road.</summary>
        private static Vector3 LastArmy(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("WHAT IS LEFT OF HIS ARMY").RockFight("THE ROAD BLOCK", EnemyKind.Samurai, EnemyKind.PikeGuard)
            .Scene("lastarmy_tsuru").Stream(5).Ridge("ARCHERS ON THE RIDGE", 2)
            .Barricade("THEIR LAST CAMP WALL", 18f).ShieldWall("THE SHIELD LINE", EnemyKind.Ranged)
            .Scene("lastarmy_oba").Rise(3, keep: true).Secret().Logs(1)
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "IRON GUARD", "THEIR GENERAL", "", false, 1.4f,
                style: BossPattern.Style.Hunter)
            .Drop(3).Road(4f).Gap()
            .Banks("Env_stone", "qn_pine_4", "rock_tallA", "qn_pine_1")
            .Landmarks(8f, 11f, 2.8f, "survival_tent", "rock_tallA", "survival_tent-canvas", "castle_flag", "rock_tallE")
            .End("lastarmy_end", "LastArmy", 527, "qn_pine_4", "qn_pine_1", "stump_old");

        // ----------------------------------------------------- Act IV, batch 3 (93–100)

        /// <summary>93: the climb, and the ones who could not keep up with him.</summary>
        private static Vector3 SummitRoad(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE CLIMBED ON ALONE").Rise(3)
            .Sneak("THE ONES HE LEFT BEHIND", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .RopeBridge(6).Rise(2, keep: true)
            .Scene("summit_toku").Secret()
            .Ridge("BOWS ABOVE THE CLOUD", 2).Pillars(4)
            .Fight("THE LAST OF THE GUARD TURNS BACK", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Logs(2).Rise(3, keep: true)
            .Fight("THE SUMMIT PICKET", true, false, true, EnemyKind.Samurai, EnemyKind.PikeGuard).Gap()
            .Banks("Env_stone", "rock_tallE", "qn_pine_1", "rock_tallC")
            .Landmarks(9f, 14f, 4.2f, "rock_tallC", "rock_tallA", "rock_tallE", "stone_tallB")
            .End("summit_end", "SummitRoad", 541, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>94: every lesson he taught, in one unit, at the gate.</summary>
        private static Vector3 FinalGuard(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THEY KNOW HOW YOU FIGHT").ShieldWall("THEY PROTECT", EnemyKind.Ranged)
            .Vents(3)
            .Fight("THEY PUNISH", true, false, false, EnemyKind.Samurai, EnemyKind.EliteWarrior)
            .Roofs(4, true, "Env_stone", "Env_stoneDark", "Env_woodDark").Tower("THE GATE TOWER", 2)
            .LeverGate("THE LAST GATE — STRIKE THE LEVER").Secret().Blades()
            .Boss(EnemyKind.EliteWarrior, "ironguard", "IRON GUARD", "THE LAST CAPTAIN", "finalguard_captain", false, 1.3f,
                style: BossPattern.Style.Giant)
            .Terraces("Env_stone", "Env_stoneDark", true, 1.1f, 2.1f, 1f)
            .Landmarks(9f, 12f, 4f, "castle_tower-square-base", "castle_flag", "castle_wall-pillar", "castle_wall-narrow-gate")
            .End("finalguard_end", "FinalGuard", 547, "stump_round", "qn_pine_4", "stump_old");

        /// <summary>95: hunted in the fog by the man himself.</summary>
        private static Vector3 SerpentsShadow(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE IS IN THE FOG")
            .Chase("KAGEHIRA IS BEHIND YOU — RUN", hunter: "KAGEHIRA", road: j => j.Gap().Stilts(3).Gap())
            .Ambush("SHAPES IN THE FOG", EnemyKind.Shade, EnemyKind.Shade)
            .Scene("shadow_strike").Terraces("Env_dirt", "Env_dirtDark", true, 0.8f, 1.6f, 0.9f)
            .Hold("ENDURE", "HE SENDS THEM AGAIN", false,
                new[] { EnemyKind.Shade, EnemyKind.Assassin }, new[] { EnemyKind.Shade, EnemyKind.Shade })
            .Scene("shadow_alone").Secret().Stream(4, "Env_dirt")
            .Fight("ALONE NOW", true, false, false, EnemyKind.Assassin, EnemyKind.Shade)
            .Stilts(2, true)
            .Grove("tree_thin_dark", 6f, 4f)
            .Landmarks(11f, 12f, 2.6f, "stone_tallB", "jpk_hokora", "stone_smallD", "jpk_toro", "stone_tallE")
            .End("shadow_end", "SerpentsShadow", 557, "qn_pine_4", "stump_old", "stump_round");

        /// <summary>96: the shades and the last of the men, together, and nobody beside you.</summary>
        private static Vector3 NoWayBack(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("NO ONE IS COMING").Barricade("THEY SEALED THE STAIR").Cave("NO AIR. NO LIGHT. ON.", 22f)
            .Hold("EVERYTHING THE MARSH MADE", "AND THE LAST OF THE MEN", false,
                new[] { EnemyKind.Shade, EnemyKind.Shade }, new[] { EnemyKind.Assassin, EnemyKind.EliteWarrior })
            .Scene("noway_shades").RopeBridge(5)
            .Powder("THEIR LAST POWDER", EnemyKind.Bomber, EnemyKind.Shade)
            .BurningPath(3).Secret().Rise(4, keep: true)
            .ShieldWall("THE CHAMBER STAIR", EnemyKind.Ranged)
            .Scene("noway_voice").Vents(2).Gap()
            .Banks("Env_stoneDark", "rock_tallA", "stone_tallB", "rock_tallG")
            .Landmarks(44f, 12f, 3.7f, "rock_tallE", "stone_tallB", "rock_tallA", "stone_tallE")
            .End("noway_end", "NoWayBack", 563, "stump_old", "stone_tallB", "stump_round");

        /// <summary>97: he tells you what your father was. Then you refuse him.</summary>
        private static Vector3 FatherAndSon(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE IS NOT HIDING").Rise(2, lamp: "jpk_toro")
            .Sneak("HIS DOORKEEPERS", false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("father_and_son").Room("HE HAS SET OUT TWO CUPS", 18f, null, false).Rise(1, keep: true)
            .Scene("fatherson_offer")
            .Hold("YOU REFUSED HIM", "HIS GUARD ANSWERS", false,
                new[] { EnemyKind.EliteWarrior, EnemyKind.Samurai }, new[] { EnemyKind.Samurai, EnemyKind.Assassin })
            .Secret().Blades().Pillars(4)
            .Fight("THE WAY TO THE CHAMBER", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Drop(3).Road(4f).Stream(3)
            .Banks("Env_stone", "qn_maple_1", "jpk_toro", "qn_maple_3")
            .Landmarks(10f, 13f, 2.9f, "jpk_torii", "qn_maple_2", "jpk_toro", "jpk_hokora")
            .End("fatherson_end", "FatherAndSon", 569, "qn_sakura_3", "stone_tallB", "qn_matsu_1");

        /// <summary>98: the chamber, opened, and the water coming up in it.</summary>
        private static Vector3 BlackSeal(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("IT WAS MEANT TO BE GUARDED").LeverGate("THE OUTER SEAL")
            .Seals("IT ANSWERS FIRE. WATCH FIRST.", 2, 0, 1).Secret()
            .Fight("THE LAST GUARDIANS WAKE", true, false, false, EnemyKind.Shade, EnemyKind.EliteWarrior)
            .Scene("seal98_aiko")
            .Timed(32f, j => j.Stilts(3).Fight("ON BOTH SIDES", false, false, false, EnemyKind.Shade, EnemyKind.Shade).Gap(), tide: true)
            .Rise(3, "Env_stoneDark", "Env_stoneDark", keep: true).Pillars(3, "Env_stoneDark")
            .Fight("BETWEEN YOU AND THE SEAL", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Shade)
            .Terraces("Env_stoneDark", "Env_stoneDark", true, 0.9f, 1.8f, 0.8f)
            .Banks("Env_stoneDark", "stone_tallB", "stone_smallD", "stone_tallE")
            .Landmarks(9f, 11f, 3.8f, "stone_tallE", "stone_tallB", "jpk_torii", "stone_largeA")
            .End("seal98_end", "BlackSeal", 571, "stone_tallB", "stone_tallE", "stump_old");

        /// <summary>99: Kagehira: swordsman, warlord, the chamber falling — and the sword lowered.</summary>
        private static Vector3 KagachiEnd(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE END OF IT").RopeBridge(5)
            .Scene("kagachi_draw").Rise(4, "Env_stoneDark", "Env_stoneDark", keep: true, lamp: "jpk_toro")
            .Boss(EnemyKind.Kagachi, "", "KAGEHIRA", "KAGEHIRA", "", true, 1f, "kagachi_warlord", style: BossPattern.Style.Warlord)
            .Scene("lower_the_sword")
            .Rocks().Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Rocks().Drop(2, "Env_stoneDark", "Env_stoneDark").Road(4f).Gap()
            .Banks("Env_stoneDark", "stone_tallB", "jpk_toro", "stone_tallE")
            .Landmarks(9f, 13f, 4f, "stone_tallB", "jpk_torii", "stone_tallE", "stone_largeC")
            .End("kagachi_death", "KagachiEnd", 577, "stone_tallB", "stone_tallE", "stump_old");

        /// <summary>100: nobody left to fight. Walk out into the morning.</summary>
        private static Vector3 EmberlineDawn(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Note("IT IS OVER").Terraces("Env_grass", "Env_dirt", true, 0.8f, 1.6f, 0.8f)
            .Scene("dawn_road").Stream(4)
            .Note("THE ROAD HOME").Rise(3, "Env_grass", "Env_dirt", keep: true).Road(10f)
            .Scene("dawn_yorune").Bridge().Drop(3, "Env_grass", "Env_dirt").Road(6f).Gap()
            .Banks("Env_grass", "qn_sakura_3", "qn_broad_3", "qn_sakura_1")
            .Landmarks(10f, 13f, 2.5f, "qn_sakura_2", "jpk_minka_s_lit", "jpk_torii", "jpk_minka_m", "building_well")
            .End("emberline_dawn", "EmberlineDawn", 587, "qn_sakura_3", "qn_broad_3", "qn_sakura_2");

        private static Vector3 ForestJourney(Transform root)
        {
            const float L = 232f;
            var (w, floor, dir) = Level(root, L, "Env_grass", "Env_dirt");
            // 1. Into the trees.
            w.Slab(-6f, 30f, 0f);
            Story(w, 9f, 0f, "forest_open");
            w.Prop("survival_signpost", new Vector3(6f, 0f, -2.6f), 200f, 1.4f);
            // 2. First obstacles: a stream, fallen timber.
            w.Pit(30f, 33f);
            w.Slab(33f, 44f, 0f);
            w.Box("Log", new Vector3(39f, 0.55f, 0f), new Vector3(1.2f, 1.1f, 4f), "Env_woodBark");
            w.Pit(44f, 47.2f);
            // 3. A patrol on the path, and a keepsake above it.
            w.Slab(47.2f, 80f, 0f);
            Meet(w, "Patrol", 50f, 0f, 54f, 78f, "TWO ON THE PATH — CROUCH TO SLIP CLOSE",
                Foe(EnemyKind.Bandit, 64f, 0f, 5f), Foe(EnemyKind.Bandit, 73f, 0f, 4f));
            w.Platform(57f, 61f, 3.2f);
            Keepsake(w, 59f, 3.2f);
            // 4. The climb and the broken walkway.
            w.Slab(80f, 85f, 1.3f, "Env_stone", "Env_stoneDark");
            w.Slab(85f, 90f, 2.6f, "Env_stone", "Env_stoneDark");
            w.Slab(90f, 98f, 5.6f, "Env_stone", "Env_stoneDark");
            Keepsake(w, 94f, 5.6f);
            w.Ramp(98f, 108f, 5.6f, 0.8f, "Env_dirt");
            w.Slab(108f, 114f, 0.8f);
            w.Pit(114f, 132f);
            Planks(w, 116f, 120f, 0.8f); Planks(w, 121f, 125f, 0.8f); Planks(w, 126f, 130f, 0.8f);
            // 5. An ambush with an archer above it.
            w.Slab(132f, 162f, 0.8f);
            w.Platform(152f, 159f, 4.2f);
            Meet(w, "Ambush", 137f, 0.8f, 134f, 160f, "BRANCHES, BEHIND YOU",
                Foe(EnemyKind.RaiderAxe, 150f, 0.8f), Foe(EnemyKind.Assassin, 157f, 0.8f), Foe(EnemyKind.Ranged, 156f, 4.2f));
            // 6. What the runner left; blades and falling rock.
            w.Slab(162f, 194f, 0.8f);
            w.Prop("survival_campfire-pit", new Vector3(166f, 0.8f, -2.4f), 0f, 1.8f);
            Story(w, 165f, 0.8f, "forest_runner");
            Blade(w, 175f, 0.8f, 0f);
            Rock(w, 186f, 0.8f, 1.2f);
            // 7. The toll-captain bars the way.
            w.Slab(194f, L, 0.8f);
            var goro = Meet(w, "Captain", 199f, 0.8f, 198f, 217f, "GORO, THE TOLL-CAPTAIN", Foe(EnemyKind.Chief, 212f, 0.8f, 0f, "goro"));
            goro.gate = Gates(w, root, 196f, 219f, 0.8f, "Env_woodBark");
            goro.clearedBanner = "THE WAY IS OPEN";
            // 8. Out.
            w.Exit(224f, 0.8f, "THE EDGE OF THE FOREST");
            foreach (var (x, y) in new[] { (24f, 0f), (48.5f, 0f), (78f, 0f), (112f, 0.8f), (134f, 0.8f), (163f, 0.8f), (195f, 0.8f) })
                w.Checkpoint(x, y);
            Backdrop(w, L, 71, new[] { "qn_pine_1", "qn_pine_2", "qn_pine_3", "qn_matsu_2", "qn_maple_1", "qn_maple_3" }, 3f, 6f, 30f, -1.6f);
            w.Box("Meadow", new Vector3(L * 0.5f, -2.1f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_grass", collide: false);
            Hills(w, L, new[] { "rock_largeA", "rock_largeD", "rock_tallA" }, -6f);
            Foreground(w, L, 13);
            return End(w, floor, dir, 0f, "forest_end", "ForestJourney");
        }

        private static Vector3 FortressInfiltration(Transform root)
        {
            const float L = 216f;
            var (w, floor, dir) = Level(root, L, "Env_stone", "Env_stoneDark");
            // 1. The drain under the wall.
            w.Slab(-6f, 28f, 0f);
            Story(w, 8f, 0f, "drain_open");
            // 2. The first trap.
            w.Slab(28f, 36f, 0f);
            Blade(w, 32f, 0f, 0f);
            w.Pit(36f, 39f);
            // 3. A guarded yard, with a high walk over it.
            w.Slab(39f, 86f, 0f);
            w.Box("Step", new Vector3(44f, 0.7f, 0f), new Vector3(2.4f, 1.4f, 2.4f), "Env_wood");
            w.Platform(49f, 62f, 3.4f); w.Platform(65f, 76f, 3.4f);
            Keepsake(w, 70f, 3.4f);
            Meet(w, "Yard", 42f, 0f, 50f, 84f, "GUARDS — STAY LOW OR TAKE THE HIGH WALK",
                Foe(EnemyKind.PikeGuard, 62f, 0f, 7f), Foe(EnemyKind.Bandit, 77f, 0f, 5f));
            // 4. Up through the keep, across the shaft.
            w.Slab(86f, 91f, 1.3f); w.Slab(91f, 96f, 2.6f); w.Slab(96f, 106f, 5f);
            w.Pit(106f, 118f);
            Shuttle(w, new Vector3(109.3f, 5f, 0f), new Vector3(114.7f, 5f, 0f));
            w.Slab(118f, 124f, 5f);
            w.Ramp(124f, 134f, 5f, 1f);
            // 5. The armoury: a samurai and a balcony archer.
            w.Slab(134f, 162f, 1f);
            w.Prop("weaponrack", new Vector3(140f, 1f, -2.6f), 160f, 1.7f);
            w.Platform(152f, 159f, 4.4f);
            Story(w, 137f, 1f, "drain_armoury");
            Meet(w, "Armoury", 141f, 1f, 138f, 160f, "THE ARMOURY IS HELD",
                Foe(EnemyKind.Samurai, 151f, 1f), Foe(EnemyKind.Ranged, 156f, 4.4f));
            // 6. The trap corridor.
            w.Slab(162f, 170f, 1f);
            Rock(w, 166f, 1f, 0f);
            w.Pit(170f, 173.2f);
            w.Slab(173.2f, 182f, 1f);
            Blade(w, 178f, 1f, 1.6f);
            // 7. The gate itself.
            w.Slab(182f, L, 1f);
            var last = Meet(w, "Gate", 186f, 1f, 185f, 203f, "THE GATE'S KEEPER",
                Foe(EnemyKind.EliteWarrior, 198f, 1f, 0f, "ironguard"));
            last.gate = Gates(w, root, 183.5f, 204.5f, 1f, "Env_woodDark");
            last.clearedBanner = "THE GATE IS SILENT";
            w.Exit(209f, 1f, "INSIDE");
            foreach (var (x, y) in new[] { (26f, 0f), (41f, 0f), (84f, 0f), (104f, 5f), (120f, 5f), (135f, 1f), (163f, 1f), (182.5f, 1f) })
                w.Checkpoint(x, y);
            // Walls and towers behind the route.
            for (var x = 4f; x < L; x += 12f)
            {
                w.Box("Wall", new Vector3(x + 4f, 2f, 9f), new Vector3(10f, 14f, 1f), "Env_castle", collide: false);
                w.Prop("jp_lantern_stand", new Vector3(x, 0f, 6f), 0f, 1.8f);
            }
            for (var x = 20f; x < L; x += 46f) w.Prop("jpk_yagura", new Vector3(x, 0f, 14f), 180f, 1.9f);
            for (var x = 10f; x < L; x += 23f) w.Prop("castle_flag", new Vector3(x, 6f, 8f), 0f, 3f);
            Foreground(w, L, 17);
            return End(w, floor, dir, 0f, "drain_end", "Fortress");
        }

        private static Vector3 MountainEscape(Transform root)
        {
            const float L = 236f;
            var (w, floor, dir) = Level(root, L, "Env_stone", "Env_stoneDark");
            var front = new GameObject("Avalanche");
            front.transform.SetParent(root, false);
            var chase = front.AddComponent<Pursuer>();
            chase.rail = w.Rail; chase.speed = 4.1f; chase.headStart = 17f;
            var rnd = new System.Random(4);
            for (var i = 0; i < 26; i++)
            {
                var r = w.Box("Debris", Vector3.zero, Vector3.one * (1.2f + (float)rnd.NextDouble() * 2.2f), i % 3 == 0 ? "Env_stone" : "Env__defaultMat", collide: false, parent: front.transform);
                r.transform.localPosition = new Vector3(-(float)rnd.NextDouble() * 6f, (float)rnd.NextDouble() * 7f - 1f, (float)rnd.NextDouble() * 6f - 2f);
                r.transform.localRotation = Quaternion.Euler(rnd.Next(360), rnd.Next(360), rnd.Next(360));
            }
            front.SetActive(false);
            // 1. The pass.
            w.Slab(-6f, 30f, 6f);
            Story(w, 8f, 6f, "slide_open");
            w.Trigger("Slide", SectionTrigger.Kind.PursuitStart, 24f, 6f, 1.5f).pursuer = chase;
            w.Say(24.5f, 6f, "THE SLOPE IS COMING DOWN — RUN");
            // 2. Collapsing path.
            w.Pit(30f, 46f);
            Planks(w, 32f, 36f, 6f); Planks(w, 37f, 41f, 5.6f); Planks(w, 42f, 44f, 5.2f);
            w.Slab(46f, 60f, 5f);
            // 3. Over the ledges and down.
            w.Slab(60f, 65f, 6.3f); w.Slab(65f, 72f, 7.6f);
            Keepsake(w, 69f, 7.6f);
            w.Ramp(72f, 88f, 7.6f, 3f);
            // 4. Hunters behind and ahead.
            w.Slab(88f, 112f, 3f);
            Meet(w, "Hunters", 92f, 3f, 80f, 112f, "THEY ARE STILL BEHIND YOU", Foe(EnemyKind.Assassin, 84f, 3.4f), Foe(EnemyKind.Bandit, 106f, 3f));
            // 5. Gaps and falling stone.
            w.Pit(112f, 115f); w.Slab(115f, 128f, 3f);
            Rock(w, 122f, 3f, 0.6f);
            w.Pit(128f, 131f); w.Slab(131f, 144f, 2f);
            Meet(w, "CutOff", 132.5f, 2f, 132f, 143.5f, "ONE IN YOUR WAY", Foe(EnemyKind.Bandit, 141f, 2f));
            w.Pit(144f, 158f);
            Planks(w, 146f, 150f, 2f); Planks(w, 151f, 155f, 1.6f);
            // 6. Shelter: the slide stops, and a word.
            w.Slab(157.5f, 180f, 1f);
            w.Trigger("Shelter", SectionTrigger.Kind.PursuitStop, 163f, 1f, 1.5f).pursuer = chase;
            Story(w, 167f, 1f, "slide_truce");
            // 7. The last stand.
            w.Slab(180f, L, 1f);
            w.Platform(204f, 211f, 4.4f);
            var stand = Meet(w, "Stand", 186f, 1f, 186f, 213f, "NO FARTHER",
                Foe(EnemyKind.Samurai, 202f, 1f), Foe(EnemyKind.RaiderAxe, 209f, 1f));
            Meet(w, "Lookout", 186.5f, 1f, 204.4f, 210.6f, "", Foe(EnemyKind.Ranged, 208f, 4.4f));
            stand.gate = Gates(w, root, 183.5f, 215f, 1f, "Env_woodDark");
            stand.clearedBanner = "THE PASS IS YOURS";
            w.Exit(226f, 1f, "BELOW THE SNOW LINE");
            foreach (var (x, y) in new[] { (22f, 6f), (47f, 5f), (89f, 3f), (116f, 3f), (132f, 2f), (160f, 1f), (182f, 1f) })
                w.Checkpoint(x, y);
            Backdrop(w, L, 91, new[] { "tree_pineDefaultA", "qn_pine_4", "qn_pine_5", "rock_tallC" }, 6f, 12f, 34f, -3f);
            w.Box("Snow", new Vector3(L * 0.5f, -3.6f, 27f), new Vector3(L + 120f, 1f, 47f), "Env__defaultMat", collide: false);
            Hills(w, L, new[] { "rock_tallE", "rock_largeE", "rock_tallG" }, -4f);
            Foreground(w, L, 23);
            return End(w, floor, dir, 6f, "slide_end", "Mountain");
        }

        // ============================================================ pilot arrival

        // ============================================================ ruined village

    }
}
