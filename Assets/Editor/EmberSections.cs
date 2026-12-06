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
        public const string SideForest = "Assets/Scenes/Side_Forest.unity";
        public const string SideFortress = "Assets/Scenes/Side_Fortress.unity";
        public const string SideMountain = "Assets/Scenes/Side_Mountain.unity";

        private const float MaxGap = 3.4f, MaxStep = 1.45f;

        [MenuItem("Emberline/Build Sections")]
        public static void BuildAll()
        {
            EmberlineBootstrap.BuildSectionScene(SideAshes, EnvThemeId.BurningVillage, Ashes);
            EmberlineBootstrap.BuildSectionScene(SideRedThread, EnvThemeId.Village, RedThread);
            EmberlineBootstrap.BuildSectionScene(SideLanterns, EnvThemeId.RainyBattlefield, Lanterns);
            EmberlineBootstrap.BuildSectionScene(SideToll, EnvThemeId.Forest, TollRoad);
            EmberlineBootstrap.BuildSectionScene(SideKawai, EnvThemeId.Temple, HouseOfKawai);
            EmberlineBootstrap.BuildSectionScene(SideBroken, EnvThemeId.Village, BrokenHouse);
            EmberlineBootstrap.BuildSectionScene(SideMark, EnvThemeId.Mountain, FathersMark);
            EmberlineBootstrap.BuildSectionScene(SideRed, EnvThemeId.Bamboo, GirlInRed);
            EmberlineBootstrap.BuildSectionScene(SideSerpent, EnvThemeId.Castle, Serpent);
            EmberlineBootstrap.BuildSectionScene(SideSupply, EnvThemeId.Village, SupplyRoute);
            EmberlineBootstrap.BuildSectionScene(SideCargo, EnvThemeId.Graveyard, SilentCargo);
            EmberlineBootstrap.BuildSectionScene(SideAshfall, EnvThemeId.BurningVillage, Ashfall);
            EmberlineBootstrap.BuildSectionScene(SideSurvivor, EnvThemeId.Village, Survivor);
            EmberlineBootstrap.BuildSectionScene(SideHidden, EnvThemeId.Forest, HiddenRoad);
            EmberlineBootstrap.BuildSectionScene(SideWatchfire, EnvThemeId.Castle, Watchfire);
            EmberlineBootstrap.BuildSectionScene(SideMessenger, EnvThemeId.Forest, Messenger);
            EmberlineBootstrap.BuildSectionScene(SideLetter, EnvThemeId.Village, DeadLetter);
            EmberlineBootstrap.BuildSectionScene(SideDaughter, EnvThemeId.Castle, Daughter);
            EmberlineBootstrap.BuildSectionScene(SideLantern2, EnvThemeId.Castle, SecondLantern);
            EmberlineBootstrap.BuildSectionScene(SideHunter, EnvThemeId.Forest, TheHunter);
            EmberlineBootstrap.BuildSectionScene(SideFootprints, EnvThemeId.Bamboo, NoFootprints);
            EmberlineBootstrap.BuildSectionScene(SideSnow, EnvThemeId.Mountain, BloodOnSnow);
            EmberlineBootstrap.BuildSectionScene(SideBlades, EnvThemeId.Forest, ThreeBlades);
            EmberlineBootstrap.BuildSectionScene(SideCamp, EnvThemeId.Bamboo, SilentCamp);
            EmberlineBootstrap.BuildSectionScene(SideBlind, EnvThemeId.Forest, BlindPath);
            EmberlineBootstrap.BuildSectionScene(SideThread, EnvThemeId.Bamboo, TheRedThread);
            EmberlineBootstrap.BuildSectionScene(SideDecoy, EnvThemeId.Forest, Decoy);
            EmberlineBootstrap.BuildSectionScene(SideTrap, EnvThemeId.Forest, HuntersTrap);
            EmberlineBootstrap.BuildSectionScene(SideShade, EnvThemeId.Graveyard, PaleShade);
            EmberlineBootstrap.BuildSectionScene(SideFortressRoad, EnvThemeId.Castle, FortressRoad);
            EmberlineBootstrap.BuildSectionScene(SideWagons, EnvThemeId.RainyBattlefield, PrisonerWagons);
            EmberlineBootstrap.BuildSectionScene(SideChains, EnvThemeId.Fortress, BrokenChains);
            EmberlineBootstrap.BuildSectionScene(SideExecution, EnvThemeId.Fortress, ExecutionGround);
            EmberlineBootstrap.BuildSectionScene(SideArmy, EnvThemeId.RainyBattlefield, GorosArmy);
            EmberlineBootstrap.BuildSectionScene(SideBlacksmith, EnvThemeId.Village, Blacksmith);
            EmberlineBootstrap.BuildSectionScene(SideSiege, EnvThemeId.BurningVillage, Siege);
            EmberlineBootstrap.BuildSectionScene(SideGoroHunt, EnvThemeId.Mountain, HunterReturns);
            EmberlineBootstrap.BuildSectionScene(SideGate, EnvThemeId.Fortress, MountainGate);
            EmberlineBootstrap.BuildSectionScene(SideGoroEnd, EnvThemeId.Fortress, GorosEnd);
            EmberlineBootstrap.BuildSectionScene(SideDrowned, EnvThemeId.Graveyard, DrownedRoad);
            EmberlineBootstrap.BuildSectionScene(SideVoices, EnvThemeId.Graveyard, VoicesInTheFog);
            EmberlineBootstrap.BuildSectionScene(SideSunken, EnvThemeId.Graveyard, SunkenCamp);
            EmberlineBootstrap.BuildSectionScene(SideHunters, EnvThemeId.Graveyard, MarshHunters);
            EmberlineBootstrap.BuildSectionScene(SidePatrol, EnvThemeId.Graveyard, MissingPatrol);
            EmberlineBootstrap.BuildSectionScene(SideReeds, EnvThemeId.Village, ReedVillage);
            EmberlineBootstrap.BuildSectionScene(SideGuide, EnvThemeId.Graveyard, OldGuide);
            EmberlineBootstrap.BuildSectionScene(SideRuin, EnvThemeId.Temple, BeneathTheWater);
            EmberlineBootstrap.BuildSectionScene(SideChamber, EnvThemeId.Temple, SealChamber);
            EmberlineBootstrap.BuildSectionScene(SideKey, EnvThemeId.Temple, FirstKey);
            EmberlineBootstrap.BuildSectionScene(SideJournal, EnvThemeId.Temple, FathersJournal);
            EmberlineBootstrap.BuildSectionScene(SideLastNight, EnvThemeId.VillageDawn, TheLastNight);
            EmberlineBootstrap.BuildSectionScene(SideBurning, EnvThemeId.BurningVillage, BurningYorune);
            EmberlineBootstrap.BuildSectionScene(SideSword, EnvThemeId.BurningVillage, TheSwordmaster);
            EmberlineBootstrap.BuildSectionScene(SideMother, EnvThemeId.BurningVillage, MothersChoice);
            EmberlineBootstrap.BuildSectionScene(SideAiko, EnvThemeId.BurningVillage, AikosEscape);
            EmberlineBootstrap.BuildSectionScene(SidePrisonWing, EnvThemeId.Temple, ThePrisoner);
            EmberlineBootstrap.BuildSectionScene(SideSecondKey, EnvThemeId.Temple, TheSecondKey);
            EmberlineBootstrap.BuildSectionScene(SideGuardian, EnvThemeId.Temple, TheDrownedGuardian);
            EmberlineBootstrap.BuildSectionScene(SideTruth, EnvThemeId.Temple, TruthBeneath);
            EmberlineBootstrap.BuildSectionScene(SideBlade, EnvThemeId.RainyBattlefield, TheBlackBlade);
            EmberlineBootstrap.BuildSectionScene(SidePursuit, EnvThemeId.RainyBattlefield, ThePursuit);
            EmberlineBootstrap.BuildSectionScene(SideNoHonor, EnvThemeId.Castle, NoHonor);
            EmberlineBootstrap.BuildSectionScene(SideFallen, EnvThemeId.Village, TheFallenSoldier);
            EmberlineBootstrap.BuildSectionScene(SideMen, EnvThemeId.Castle, KuroganesMen);
            EmberlineBootstrap.BuildSectionScene(SideDuelist, EnvThemeId.Village, TheDuelist);
            EmberlineBootstrap.BuildSectionScene(SideMask, EnvThemeId.Village, TheBrokenMask);
            EmberlineBootstrap.BuildSectionScene(SideConfession, EnvThemeId.RainyBattlefield, TheConfession);
            EmberlineBootstrap.BuildSectionScene(SideWarning, EnvThemeId.Castle, LastWarning);
            EmberlineBootstrap.BuildSectionScene(SideKurogane, EnvThemeId.RainyBattlefield, KuroganeDuel);
            EmberlineBootstrap.BuildSectionScene(SideForest, EnvThemeId.VillageDawn, ForestJourney);
            EmberlineBootstrap.BuildSectionScene(SideFortress, EnvThemeId.Castle, FortressInfiltration);
            EmberlineBootstrap.BuildSectionScene(SideMountain, EnvThemeId.Mountain, MountainEscape);

            // Development builds carry the sections; the store bundle lists its
            // scenes explicitly and does not.
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var p in new[] { SideAshes, SideRedThread, SideLanterns, SideToll, SideKawai, SideBroken, SideMark, SideRed, SideSerpent, SideSupply, SideCargo, SideAshfall, SideSurvivor, SideHidden, SideWatchfire, SideMessenger, SideLetter, SideDaughter, SideLantern2, SideHunter, SideFootprints, SideSnow, SideBlades, SideCamp, SideBlind, SideThread, SideDecoy, SideTrap, SideShade, SideFortressRoad, SideWagons, SideChains, SideExecution, SideArmy, SideBlacksmith, SideSiege, SideGoroHunt, SideGate, SideGoroEnd, SideDrowned, SideVoices, SideSunken, SideHunters, SidePatrol, SideReeds, SideGuide, SideRuin, SideChamber, SideKey, SideJournal, SideLastNight, SideBurning, SideSword, SideMother, SideAiko, SidePrisonWing, SideSecondKey, SideGuardian, SideTruth, SideBlade, SidePursuit, SideNoHonor, SideFallen, SideMen, SideDuelist, SideMask, SideConfession, SideWarning, SideKurogane, SideForest, SideFortress, SideMountain })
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
            public void Slab(float x0, float x1, float top, string topMat = null, string bodyMat = null)
            {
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

            private static void OneWay(GameObject ledge, float top)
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
                go.transform.position = new Vector3((x0 + x1) * 0.5f, -8f, 0f);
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

        private static GameObject Rock(W w, float x, float floorY, float phase)
        {
            var go = new GameObject("FallingRock");
            go.transform.SetParent(w.Root, false);
            go.transform.position = new Vector3(x, floorY, 0f);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Rock";
            rock.transform.SetParent(go.transform, false);
            rock.transform.localScale = new Vector3(2.0f, 1.8f, 2.0f);
            rock.GetComponent<MeshRenderer>().sharedMaterial = W.Mat("Env_stone");
            Object.DestroyImmediate(rock.GetComponent<Collider>());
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
        private static Vector3 RedThread(Transform root)
        {
            const float L = 210f;
            var (w, floor, dir) = Level(root, L, "Env_dirt", "Env_dirtDark");
            // 1. Out of Yorune on the red road.
            w.Slab(-6f, 30f, 0f);
            Story(w, 8f, 0f, "thread_open");
            w.Say(20f, 0f, "BOOTS. GOING OUT, NOT IN.");
            w.Prop("town_cart", new Vector3(25f, 0f, -3.1f), 20f, 1.8f);
            // 2. The broken road.
            w.Pit(30f, 33f);
            w.Slab(33f, 43f, 0f);
            w.Box("Log", new Vector3(38f, 0.55f, 0f), new Vector3(1.2f, 1.1f, 4f), "Env_woodBark");
            w.Pit(43f, 46.2f);
            // 3. Their camp and the patrol: crouch to slip close.
            w.Slab(46.2f, 88f, 0f);
            w.Platform(72f, 78f, 3.4f);
            Meet(w, "Patrol", 49f, 0f, 53f, 86f, "THREE OF THEM — CROUCH TO SLIP CLOSE",
                Foe(EnemyKind.Bandit, 63f, 0f, 5f), Foe(EnemyKind.Bandit, 81f, 0f, 4f));
            Meet(w, "Watcher", 49.5f, 0f, 72.4f, 77.6f, "", Foe(EnemyKind.Ranged, 75f, 3.4f));
            w.Prop("survival_campfire-pit", new Vector3(67f, 0f, -2.4f), 0f, 1.8f);
            w.Prop("survival_tent", new Vector3(70f, 0f, 3.4f), 160f, 2f);
            w.Prop("town_stall", new Vector3(58f, 0f, 3.6f), 180f, 1.8f);
            w.Say(68f, 0f, "THE FIRE IS STILL WARM. THEY WILL BE BACK.");
            // 4. Up to the lookout, where the lanterns answer each other.
            w.Slab(88f, 93f, 1.3f, "Env_stone", "Env_stoneDark");
            w.Slab(93f, 98f, 2.6f, "Env_stone", "Env_stoneDark");
            w.Slab(98f, 112f, 5.6f, "Env_stone", "Env_stoneDark");
            Story(w, 105f, 5.6f, "thread_lanterns");
            Keepsake(w, 110f, 5.6f);
            foreach (var (x, y, z) in new[] { (104f, 5.6f, 2.4f), (122f, 4f, 12f), (140f, 5f, 20f), (162f, 6f, 28f) })
                w.Prop("jp_lantern_stand", new Vector3(x, y, z), 0f, 2.4f);
            // 5. Down the other side and over the gorge.
            w.Ramp(112f, 122f, 5.6f, 1f);
            w.Slab(122f, 126f, 1f);
            w.Pit(126f, 140f);
            Planks(w, 128f, 132f, 1f); Planks(w, 133f, 137.4f, 1f);
            // 6. Two of them, talking.
            w.Slab(139.6f, 164f, 1f);
            w.Checkpoint(141f, 1f);
            Story(w, 145f, 1f, "thread_kurogawa");
            Meet(w, "Talkers", 148f, 1f, 148f, 163f, "TWO OF THEM, TALKING", Foe(EnemyKind.Bandit, 159f, 1f, 3f));
            // 7. The watch post.
            w.Pit(164f, 167f);
            w.Slab(167f, L, 1f);
            var post = Meet(w, "Post", 171f, 1f, 170f, 187f, "THE WATCH POST WAKES",
                Foe(EnemyKind.PikeGuard, 181f, 1f), Foe(EnemyKind.Bandit, 185f, 1f));
            post.gate = Gates(w, root, 168.5f, 188.5f, 1f, "Env_woodDark");
            post.clearedBanner = "THEIR MAP IS YOURS";
            w.Exit(199f, 1f, "THE LINE REACHES FURTHER THAN THE VALLEY");
            foreach (var (x, y) in new[] { (28f, 0f), (47f, 0f), (86f, 0f), (100f, 5.6f), (123f, 1f), (168f, 1f) })
                w.Checkpoint(x, y);
            for (var x = 8f; x < 88f; x += 13f)
                w.Prop("town_wall-wood-broken", new Vector3(x, 0f, 3.2f), 0f, 2.4f);
            Backdrop(w, L, 61, new[] { "qn_pine_1", "qn_pine_3", "qn_matsu_2", "qn_maple_3", "qn_broad_3" }, 4f, 8f, 32f, -1.2f);
            w.Box("Meadow", new Vector3(L * 0.5f, -1.7f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_grass", collide: false);
            Hills(w, L, new[] { "rock_largeA", "rock_tallC" }, -6f);
            Foreground(w, L, 37);
            return End(w, floor, dir, 0f, "thread_map", "RedThread");
        }

        /// <summary>Mission 3 as a level: the signal line, the officer's post, the orders, the way out.</summary>
        private static Vector3 Lanterns(Transform root)
        {
            const float L = 214f;
            var (w, floor, dir) = Level(root, L, "Env_dirtDark", "Env_stoneDark");
            void Lamp(float x, float y, float z) => w.Prop("jp_lantern_stand", new Vector3(x, y, z), 0f, 2.4f);
            // 1. The ridge road and the first light.
            w.Slab(-6f, 28f, 0f);
            Story(w, 8f, 0f, "lanterns_open");
            Lamp(21f, 0f, 2.4f);
            Story(w, 21f, 0f, "lanterns_signal");
            // 2. The washed-out ridge.
            w.Pit(28f, 31.2f); w.Slab(31.2f, 38f, 0f);
            w.Pit(38f, 52f);
            Planks(w, 40f, 44f, 0f); Planks(w, 45f, 49.4f, 0f);
            // 3. The second lantern and its two guards.
            w.Slab(51.6f, 84f, 0f);
            Lamp(76f, 0f, 2.4f);
            w.Platform(70f, 76f, 3.4f);
            Meet(w, "Second", 54f, 0f, 57f, 82f, "TWO ON THE PATH — CROUCH TO SLIP CLOSE",
                Foe(EnemyKind.Bandit, 68f, 0f, 5f));
            Meet(w, "SecondRoof", 54.5f, 0f, 70.4f, 75.6f, "", Foe(EnemyKind.Ranged, 73f, 3.4f));
            // 4. Up the scaffold to hear them.
            w.Slab(84f, 89f, 1.3f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(89f, 94f, 2.6f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(94f, 108f, 5f, "Env_woodBarkDark", "Env_woodDark");
            Story(w, 100f, 5f, "lanterns_overheard");
            Keepsake(w, 105f, 5f);
            w.Ramp(108f, 118f, 5f, 0.8f);
            // 5. The command post.
            w.Slab(118f, 156f, 0.8f);
            w.Platform(138f, 145f, 4.2f);
            Meet(w, "Post", 120f, 0.8f, 122f, 154f, "THREE ON THE POST",
                Foe(EnemyKind.PikeGuard, 134f, 0.8f, 6f), Foe(EnemyKind.Bandit, 149f, 0.8f, 4f));
            w.Prop("survival_tent-canvas", new Vector3(147f, 0.8f, 3.4f), 180f, 2.2f);
            w.Prop("weaponrack", new Vector3(131f, 0.8f, -2.6f), 160f, 1.7f);
            Story(w, 141f, 0.8f, "lanterns_officer");
            w.Say(152f, 0.8f, "PRIORITY: KUROGAWA. REPORT IF HE APPEARS.");
            // 6. They know: out, under the falling scaffold.
            w.Pit(156f, 159.2f); w.Slab(159.2f, 172f, 0.8f);
            Rock(w, 166f, 0.8f, 0.5f);
            w.Pit(172f, 175f);
            w.Slab(175f, L, 0.8f);
            var out_ = Meet(w, "Alarm", 178f, 0.8f, 177f, 192f, "THEY KNOW YOU ARE HERE",
                Foe(EnemyKind.Assassin, 187f, 0.8f), Foe(EnemyKind.Bandit, 190f, 0.8f));
            out_.gate = Gates(w, root, 176f, 193.5f, 0.8f, "Env_woodDark");
            out_.clearedBanner = "THE WAY OUT IS OPEN";
            w.Exit(204f, 0.8f, "THE SERPENT EATS THE LANTERN");
            foreach (var (x, y) in new[] { (26f, 0f), (36f, 0f), (53f, 0f), (96f, 5f), (119f, 0.8f), (160f, 0.8f), (175.4f, 0.8f) })
                w.Checkpoint(x, y);
            for (var x = 10f; x < L; x += 17f) Lamp(x, 0f, 8f);
            for (var x = 122f; x < 156f; x += 11f) w.Prop("town_wall-wood", new Vector3(x, 0.8f, 3.4f), 0f, 2.6f);
            Backdrop(w, L, 83, new[] { "qn_pine_5", "qn_matsu_3", "qn_pine_2" }, 5f, 12f, 34f, -1.2f);
            w.Box("Ground3", new Vector3(L * 0.5f, -1.7f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_dirtDark", collide: false);
            Hills(w, L, new[] { "rock_tallE", "rock_largeE" }, -6f);
            Foreground(w, L, 43);
            return End(w, floor, dir, 0f, "lanterns_document", "Lanterns");
        }

        /// <summary>Mission 5 as a level: the toll road, the checkpoint, the ledger, and Goro in three phases.</summary>
        private static Vector3 TollRoad(Transform root)
        {
            const float L = 220f;
            var (w, floor, dir) = Level(root, L, "Env_dirt", "Env_dirtDark");
            // 1. His road.
            w.Slab(-6f, 30f, 0f);
            Story(w, 8f, 0f, "toll_open");
            w.Prop("survival_signpost", new Vector3(17f, 0f, -2.6f), 200f, 1.6f);
            w.Say(18f, 0f, "THE SAME MARK AS THE TOKEN. THIS ROAD IS HIS.");
            w.Box("Barricade", new Vector3(26f, 0.55f, 0f), new Vector3(1f, 1.1f, 4f), "Env_woodBarkDark");
            // 2. The cut bridge.
            w.Pit(30f, 50f);
            Planks(w, 32f, 36f, 0f); Planks(w, 37f, 41f, 0f); Planks(w, 42f, 47.4f, 0f);
            // 3. The checkpoint.
            w.Slab(49.6f, 86f, 0f);
            w.Platform(68f, 75f, 3.4f);
            Meet(w, "Checkpoint", 52f, 0f, 56f, 84f, "THEY HOLD THE ROAD — CROUCH TO SLIP CLOSE",
                Foe(EnemyKind.PikeGuard, 66f, 0f, 6f), Foe(EnemyKind.Bandit, 80f, 0f, 4f));
            Meet(w, "Roof", 52.5f, 0f, 68.4f, 74.6f, "", Foe(EnemyKind.Ranged, 72f, 3.4f));
            w.Prop("castle_flag", new Vector3(60f, 3f, 3.4f), 0f, 3f);
            // Secret: from the archer's roof, two more ledges up to a cache nobody mentions.
            w.Platform(62f, 64.5f, 1.35f); w.Platform(65.5f, 67.2f, 2.5f);
            w.Platform(77f, 80.5f, 4.6f);
            Keepsake(w, 79f, 4.6f);
            // 4. Over the palisade.
            w.Slab(86f, 91f, 1.3f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(91f, 96f, 2.6f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(96f, 106f, 5.4f, "Env_woodBarkDark", "Env_woodDark");
            Keepsake(w, 102f, 5.4f);
            w.Ramp(106f, 116f, 5.4f, 0.8f);
            // 5. His paperwork.
            w.Slab(116f, 146f, 0.8f);
            w.Prop("survival_tent-canvas", new Vector3(128f, 0.8f, 3.4f), 180f, 2.2f);
            w.Say(127f, 0.8f, "YORUNE, SEARCH COMPLETE. KUROGAWA, UNRESOLVED.");
            w.Say(138f, 0.8f, "A KUROGAWA... REFUSED... FATHER.");
            Meet(w, "Post", 119f, 0.8f, 120f, 144f, "THE POST IS GUARDED", Foe(EnemyKind.RaiderAxe, 136f, 0.8f));
            // 6. The last stretch is rigged.
            w.Pit(146f, 149.2f); w.Slab(149.2f, 160f, 0.8f);
            Blade(w, 154f, 0.8f, 0f);
            w.Pit(160f, 163f); w.Slab(163f, L, 0.8f);
            // 7. Goro.
            Story(w, 169f, 0.8f, "toll_confront");
            var goro = Meet(w, "Goro", 172f, 0.8f, 171f, 197f, "THE TOLL-CAPTAIN", Foe(EnemyKind.Chief, 190f, 0.8f, 0f, "goro"));
            goro.gate = Gates(w, root, 170.2f, 199f, 0.8f, "Env_woodDark");
            goro.clearedBanner = "HIS MEN DRAG HIM OFF THE ROAD";
            goro.phaseBeats = new[] { "toll_mid", "toll_last", "toll_death" };
            goro.phaseAt = new[] { 0.62f, 0.28f, 0f };
            // The signature: his men at half strength, then he drops the road itself.
            goro.phaseCalls = new[] { Foe(EnemyKind.Ranged, 196f, 0.8f), Foe(EnemyKind.Bandit, 173f, 0.8f) };
            var drops = new System.Collections.Generic.List<GameObject>();
            foreach (var (x, phase) in new[] { (176f, 0f), (183f, 1.6f), (190f, 3.2f) })
            {
                var drop = Rock(w, x, 0.8f, phase);
                drop.name = $"RoadFall_{x:0}";
                drop.SetActive(false);
                drops.Add(drop);
            }
            goro.phaseHazards = drops.ToArray();
            // 8. What he dropped.
            w.Say(202f, 0.8f, "\"THE KUROGAWA HAS RETURNED.\" NO NAME UNDER IT.");
            w.Exit(211f, 0.8f, "HE WAS REPORTING TO SOMEBODY");
            foreach (var (x, y) in new[] { (28f, 0f), (51f, 0f), (84f, 0f), (98f, 5.4f), (117f, 0.8f), (150f, 0.8f), (167f, 0.8f) })
                w.Checkpoint(x, y);
            for (var x = 54f; x < 144f; x += 15f) w.Prop("town_wall-wood", new Vector3(x, x > 90f && x < 112f ? 0f : 0.4f, 3.6f), 0f, 2.4f);
            Backdrop(w, L, 97, new[] { "qn_pine_1", "qn_pine_4", "qn_matsu_3", "qn_broad_3" }, 3.4f, 7f, 30f, -1.2f);
            w.Box("Floor5", new Vector3(L * 0.5f, -1.7f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_grass", collide: false);
            Hills(w, L, new[] { "rock_largeD", "rock_tallA" }, -6f);
            Foreground(w, L, 47);
            return End(w, floor, dir, 0f, "toll_end", "Toll");
        }

        /// <summary>Mission 6 as a level: the old road, the house floor by floor, what he hid, the search party.</summary>
        private static Vector3 HouseOfKawai(Transform root)
        {
            const float L = 224f;
            var (w, floor, dir) = Level(root, L, "Env_dirt", "Env_dirtDark");
            // 1. The old road out of the valley.
            w.Slab(-6f, 28f, 0f);
            Story(w, 8f, 0f, "kawai_open");
            w.Pit(28f, 31.2f); w.Slab(31.2f, 40f, 0f);
            w.Pit(40f, 54f);
            Planks(w, 42f, 46f, 0f); Planks(w, 47f, 51.4f, 0f);
            // 2. Watchers outside the house.
            w.Slab(53.6f, 78f, 0f);
            Meet(w, "Outside", 55f, 0f, 58f, 77f, "SOMEBODY IS WATCHING THE HOUSE",
                Foe(EnemyKind.Bandit, 66f, 0f, 5f), Foe(EnemyKind.RogueNinja, 74f, 0f, 3f));
            // 3. The ground floor.
            w.Slab(78f, 110f, 0.8f, "Env_wood", "Env_woodDark");
            w.Prop("jpk_minka_l", new Vector3(92f, 0.8f, 7f), 180f, 2.2f);
            w.Say(84f, 0.8f, "AN OLD LEDGER: FORTY NAMES, AND WHERE EACH WAS SENT");
            Meet(w, "Inside", 86f, 0.8f, 85f, 108f, "ONE WAS LEFT TO SEARCH", Foe(EnemyKind.RaiderAxe, 103f, 0.8f));
            w.Prop("jp_tansu", new Vector3(96f, 0.8f, 2.4f), 180f, 1.8f);
            w.Say(97f, 0.8f, "MEDICINE. CHILDREN'S CLOTHES. NOT HIS SIZE.");
            w.Say(108f, 0.8f, "OUR CREST, AND ONE CUT BESIDE IT");
            // 4. Up into the roof, where he hid things.
            w.Slab(110f, 115f, 2.1f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(115f, 120f, 3.4f, "Env_woodBarkDark", "Env_woodDark");
            w.Slab(120f, 134f, 6.2f, "Env_woodBarkDark", "Env_woodDark");
            Story(w, 126f, 6.2f, "kawai_father");
            Keepsake(w, 131f, 6.2f);
            w.Pit(134f, 137f);
            w.Slab(137f, 144f, 5f, "Env_woodBarkDark", "Env_woodDark");
            Blade(w, 141f, 5f, 0.8f);
            // 5. Down: somebody searched this place.
            w.Ramp(144f, 154f, 5f, 0.8f, "Env_wood");
            w.Slab(154f, 168f, 0.8f);
            w.Say(156f, 0.8f, "THE LOCK IS FORCED. THIS WEEK. THEY WERE HERE.");
            Story(w, 164f, 0.8f, "kawai_thread");
            w.Pit(168f, 171f); w.Slab(171f, L, 0.8f);
            // 6. The search party.
            Story(w, 174f, 0.8f, "kawai_letter");
            var party = Meet(w, "Party", 179f, 0.8f, 178f, 199f, "THEY CAME BACK",
                Foe(EnemyKind.RogueNinja, 190f, 0.8f), Foe(EnemyKind.RogueNinja, 196f, 0.8f), Foe(EnemyKind.Assassin, 193f, 0.8f));
            party.gate = Gates(w, root, 176.5f, 200.5f, 0.8f, "Env_woodDark");
            party.clearedBanner = "THE HOUSE IS QUIET AGAIN";
            w.Say(206f, 0.8f, "AN OLD MAP: ONE PLACE HE NEVER TOLD ANYONE");
            w.Exit(214f, 0.8f, "SOUTH");
            foreach (var (x, y) in new[] { (26f, 0f), (38f, 0f), (55f, 0f), (79f, 0.8f), (122f, 6.2f), (155f, 0.8f), (173f, 0.8f) })
                w.Checkpoint(x, y);
            for (var x = 10f; x < 78f; x += 13f) w.Prop("town_fence", new Vector3(x, 0f, 3.4f), 0f, 2.2f);
            for (var x = 80f; x < 110f; x += 7.5f) w.Prop("town_wall-wood-window-small", new Vector3(x, 0.8f, 3.4f), 0f, 3f);
            w.Prop("jpk_kura", new Vector3(160f, 0f, 10f), 180f, 1.8f);
            w.Prop("jpk_hokora", new Vector3(207f, 0.8f, 2.6f), 180f, 1.8f);
            Backdrop(w, L, 67, new[] { "qn_sakura_2", "qn_matsu_1", "qn_pine_3", "qn_broad_3" }, 5f, 13f, 32f, -1.2f);
            w.Box("Garden", new Vector3(L * 0.5f, -1.7f, 27f), new Vector3(L + 120f, 1f, 47f), "Env_grass", collide: false);
            Hills(w, L, new[] { "rock_largeA", "rock_tallC" }, -6f);
            Foreground(w, L, 59);
            return End(w, floor, dir, 0f, "kawai_end", "Kawai");
        }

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
            private const float Y = 0f;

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
            public Journey Chase(string shout, bool pale = false, string hunter = null)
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
                Road(10f); Gap(); Bridge(); Gap(); Road(12f);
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
                float toughness = 0f, string midBeat = "", float blink = 0f)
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
                t.phaseCalls = new[] { Foe(EnemyKind.Bandit, s + 27f, Y) };
                if (hazards)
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
            public Journey Timed(float seconds, System.Action<Journey> road, bool tide = false)
            {
                Mark();
                var clock = new GameObject($"Deadline_{_x:0}");
                clock.transform.SetParent(_root, false);
                var d = clock.AddComponent<Deadline>();
                d.from = _x + 2f; d.seconds = seconds;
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

            /// <summary>Walk someone slower out over a stretch; the bar at its end waits for him.</summary>
            public Journey Walk(string who, System.Action<Journey> road)
            {
                Mark();
                var host = new GameObject($"Escort_{_x:0}");
                host.transform.SetParent(_root, false);
                var w = host.AddComponent<Escort>();
                w.who = who; w.from = _x + 6f;
                Road(10f);
                road(this);
                Road(12f);
                w.to = _x;
                w.door = _w.Box("EscortBar", new Vector3(_x - 5f, Y + 3f, 0f), new Vector3(0.9f, 6f, 6f), "Env_woodDark", parent: host.transform);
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
                Backdrop(_w, length, seed, trees, 5f, 8f, 32f, -1.2f);
                _w.Box("Beyond", new Vector3(length * 0.5f, -1.7f, 27f), new Vector3(length + 120f, 1f, 47f), "Env_dirtDark", collide: false);
                Hills(_w, length, new[] { "rock_largeA", "rock_tallC" }, -6f);
                Foreground(_w, length, seed + 1);
                return EmberSections.End(_w, _floor, _dir, Y, outro, name);
            }
        }

        private static Vector3 BrokenHouse(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Beat("broken_open").Gap().Beat("broken_training")
            .Fight("SOMEONE IS ALREADY HERE", false, true, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Note("OUR CREST, AND UNDER IT A SECOND MARK").Climb("broken_post")
            .Note("STONE, POST AND BEAM LINE UP").Bridge().Beat("broken_letter").Beat("broken_search")
            .Fight("THEY FOLLOWED YOU", true, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Blades().Climb(null, true).Beat("broken_key").Rocks()
            .Fight("THE ROAD OUT IS WATCHED", false, false, true, EnemyKind.RaiderAxe)
            .Note("A ROAD DRAWN BY HAND, GOING UP")
            .End("broken_end", "BrokenHouse", 101, "qn_sakura_3", "qn_matsu_1", "qn_broad_3");

        private static Vector3 FathersMark(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Beat("mark_open").Note("FADED, BUT OURS. FATHER CAME THIS WAY.").Gap()
            .Note("DRAG MARKS. SOMEONE ELSE FOUND THE PATH.").Climb(null, true)
            .Fight("THEY ARE STILL LOOKING", false, true, false, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Note("THREE STONES, THREE GROOVES").Bridge().Beat("mark_father").Blades()
            .Beat("mark_seal").Beat("mark_search")
            .Fight("GET PAST THE SEARCH PARTY", true, false, true, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Rocks().Climb().Note("KUROGAWA BLOOD MUST NEVER...")
            .Fight("ONE LAST SEARCHER", false, false, false, EnemyKind.Samurai)
            .End("mark_end", "FathersMark", 103, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        private static Vector3 GirlInRed(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Beat("red_open").Note("RED THREAD. IT HAS BEEN OUT HERE A WHILE.").Gap()
            .Note("FOOTPRINTS. GROWN. NOT A SOLDIER'S.")
            .Fight("GET CLOSE — CROUCH", false, true, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Beat("red_overheard").Beat("red_girl").Bridge().Note("A SHELTER. THE ASH IS STILL WARM.")
            .Climb("red_bracelet")
            .Fight("GET AWAY FROM THE SEARCH PARTY", false, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Blades().Gap().Beat("red_figure")
            .Fight("SHE WENT THIS WAY. SO DID THEY.", false, true, true, EnemyKind.Bandit)
            .Climb(null, true).Note("OUR MARK, AND A NEWER ONE BESIDE IT")
            .End("red_end", "GirlInRed", 107, "crops_bambooStageB", "qn_matsu_3", "qn_maple_3", "qn_pine_2");

        private static Vector3 Serpent(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Beat("serpent_open").Note("A LIT POST. THIS ONE IS MANNED.").Gap()
            .Fight("INFILTRATE THE OUTPOST", false, true, true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Note("SEARCH TEAMS DEPLOYED").Climb("serpent_overheard").Blades().Beat("serpent_alive")
            .Fight("ESCAPE THE OUTPOST", false, false, false, EnemyKind.RogueNinja, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Bridge().Rocks()
            .Fight("THE GATE IS HELD", true, false, false, EnemyKind.EliteWarrior)
            .Climb(null, true).Beat("serpent_ridge")
            .End("serpent_end", "Serpent", 109, "qn_pine_5", "qn_matsu_3", "tree_pineDefaultA");

        // ---------------------------------------------------- chapter 2, missions 11-15

        /// <summary>11: the wagon road, a lift over the cutting, and a wagon to burn while its escort comes back.</summary>
        private static Vector3 SupplyRoute(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("RUTS, DEEP AND FRESH").Gap()
            .Sneak("TWO ON THE ROAD — CROUCH TO CLOSE", false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Climb().Note("CRATES STACKED FOR AN ARMY, NOT A RAID").Ferry()
            .Fight("THE LOADING POST", true, false, true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Rocks().Bridge()
            .Hold("SET THE WAGON ALIGHT", "THE ESCORT IS BACK — LET IT BURN", true,
                new[] { EnemyKind.Bandit, EnemyKind.Bandit }, new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe })
            .Climb(null, true)
            .End("supply_burn", "SupplyRoute", 111, "qn_pine_1", "qn_broad_3", "qn_matsu_1");

        /// <summary>12: a night shipment. Every guard walks a beat, with a high road over each; the captain counts.</summary>
        private static Vector3 SilentCargo(Transform root) => new Journey(root, "Env_stone", "Env_dirtDark")
            .Note("NOT ONE LANTERN")
            .Sneak("REAR GUARD — HE HAS NOT SEEN YOU", true, EnemyKind.Bandit)
            .Gap().Sneak("THE MIDDLE OF THE COLUMN", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Scene("cargo_suzu").Bridge()
            .Sneak("TWO ON THE FAR SIDE, ONE ASLEEP", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Note("STEEL FROM FOUR PROVINCES").Gap().Blades().Climb()
            .Boss(EnemyKind.Samurai, "convoycaptain", "CONVOY CAPTAIN", "THE CONVOY CAPTAIN", "cargo_captain", false)
            .Note("A BILL OF LADING: A SUPPLIER, AND A VILLAGE")
            .End("cargo_end", "SilentCargo", 113, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        /// <summary>13: Ashfall. Over burnt roofs, under falling beams, to the man who made the ruin his.</summary>
        private static Vector3 Ashfall(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE CARTS WERE PACKED. NOBODY LEFT IN THEM.").Climb(null, true)
            .Note("A NOTICE: SURRENDER THE SEAL BY NIGHTFALL").Rocks().Bridge()
            .Fight("SCAVENGERS IN THE RUIN", false, true, false, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Gap().Climb(null, true).Rocks().Gap()
            .Note("DOORS BARRED FROM OUTSIDE").Bridge()
            .Fight("THE SQUARE IS CLAIMED", true, false, true, EnemyKind.Bandit, EnemyKind.Bomber)
            .Boss(EnemyKind.RaiderAxe, "raiderleader", "SCAVENGER KING", "THE SCAVENGER KING", "ashfall_king", true)
            .Note("UNDER THE ELDER'S FLOOR: AN OLDER MAP")
            .End("ashfall_end", "Ashfall", 127, "stump_round", "qn_pine_5", "stump_old");

        /// <summary>14: out of the cellar with the house coming down behind, then hold the road for her.</summary>
        private static Vector3 Survivor(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            .Note("FUMI HAS THE LEDGER. CLEAR HER WAY.")
            .Chase("THEY FIRED THE HOUSE — RUN")
            .Fight("THEY WERE WAITING OUTSIDE", false, false, true, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Climb(null, true)
            .Hold("HOLD UNTIL SHE IS CLEAR", "FROM THE OTHER SIDE", false,
                new[] { EnemyKind.Bandit, EnemyKind.RogueNinja }, new[] { EnemyKind.RaiderAxe, EnemyKind.Assassin })
            .Gap().Blades()
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "AN OFFICER, TO FINISH THE VILLAGE", "survivor_elite", false)
            .End("survivor_end", "Survivor", 131, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>15: archers over the hidden road, lifts across the cuttings, and a climb to the watchtower.</summary>
        private static Vector3 HiddenRoad(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Ridge("ARCHERS ON THE RIDGE", 2).Gap()
            .Sneak("A WATCH ON THE PATH", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Ferry().Ridge("MORE ABOVE", 2).Bridge().Blades()
            .Note("A LIT TOWER. IT SEES EVERY ROAD.")
            .Climb().Ferry().Climb(null, true)
            .Fight("THE FOOT OF THE TOWER", true, false, true, EnemyKind.Assassin, EnemyKind.EliteWarrior)
            .End("road_tower", "HiddenRoad", 137, "qn_pine_1", "qn_pine_4", "qn_broad_3", "qn_matsu_1");

        // ---------------------------------------------------- chapter 2, missions 16-20

        /// <summary>16: up the tower under its archers, then light its fire and hold it.</summary>
        private static Vector3 Watchfire(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Sneak("THE FOOT OF THE TOWER", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Ridge("ARCHERS ON THE STAIR", 2).Climb().Gap().Bridge().Gap().Climb().Rocks()
            .Fight("TAKE THE TOWER", true, false, true, EnemyKind.RaiderAxe, EnemyKind.PikeGuard)
            .Note("MAPS: THREE TERRITORIES, AND A SERPENT").Climb(null, true)
            .Scene("watch_hold")
            .Hold("HOLD THE TOWER", "THE RELIEF COLUMN — AND THE FIRE IS LIT", true,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard, EnemyKind.Bandit },
                new[] { EnemyKind.RaiderAxe, EnemyKind.Bandit, EnemyKind.Bomber }, true)
            .End("watch_end", "Watchfire", 139, "qn_pine_4", "qn_matsu_3", "qn_pine_2");

        /// <summary>17: he runs, his friends stand in the way, he runs again, and at the border he turns.</summary>
        private static Vector3 Messenger(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Pursuit(j => j.Gap().Bridge().Gap())
            .Fight("HIS FRIENDS HOLD THE PATH", false, false, false, EnemyKind.Bandit, EnemyKind.RogueNinja)
            .Pursuit(j => j.Rocks().Gap().Climb(null, true).Blades())
            .Fight("THEY BUY HIM TIME", true, false, true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Pursuit(j => j.Bridge().Gap().Climb().Gap())
            .Note("THE BORDER STONES")
            .Boss(EnemyKind.RogueNinja, "", "RUNNER", "HE STOPS RUNNING", "messenger_turn", false, 4.5f)
            .End("messenger_end", "Messenger", 149, "qn_pine_5", "qn_broad_3", "tree_pineDefaultA");

        /// <summary>18: three pieces of a key, each held by killers, and a door that wants all three.</summary>
        private static Vector3 DeadLetter(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            .Note("THE RELAY POST. THREE PIECES.").Gap()
            .Piece("THE FIRST PIECE", EnemyKind.Assassin, EnemyKind.Bandit)
            .Climb(null, true).Blades().Ridge("EYES ON THE EAVES", 2)
            .Piece("THE SECOND PIECE", EnemyKind.Assassin, EnemyKind.Assassin)
            .Bridge().Climb().Sneak("THE LAST ROOM IS WATCHED", true, EnemyKind.Assassin)
            .Piece("THE LAST PIECE", EnemyKind.Assassin, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Barred().Scene("letter_decode").Rocks()
            .Fight("THEY KNOW WHAT YOU READ", false, false, false, EnemyKind.EliteWarrior)
            .End("letter_end", "DeadLetter", 151, "qn_sakura_3", "qn_matsu_1", "qn_broad_3");

        /// <summary>19: quiet on the way in, the alarm at the rolls, and a run for the wall.</summary>
        private static Vector3 Daughter(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Sneak("THE OUTER WATCH", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Climb().Sneak("THE COURTYARD", true, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Gap().Blades().Sneak("THE ONE DOOR", true, EnemyKind.RogueNinja, EnemyKind.Bandit)
            .Note("SIX YEARS OF ROLLS. ONE NAME.")
            .Scene("daughter_alarm")
            .Chase("RUN — THE ROLL IS UNDER YOUR COAT")
            .Climb(null, true).Rocks()
            .Chase("THE WHOLE HOUSE IS BEHIND YOU")
            .Fight("THE LAST GATE", true, false, true, EnemyKind.PikeGuard, EnemyKind.EliteWarrior)
            .End("daughter_end", "Daughter", 157, "qn_pine_4", "qn_matsu_3", "tree_pineDefaultA");

        /// <summary>20: light one tower, climb to the other under its bows, and break the squad that keeps it.</summary>
        private static Vector3 SecondLantern(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("TWO TOWERS. LIGHT ONE, THE OTHER WAKES.").Gap()
            .Fight("THE FIRST TOWER'S WATCH", false, true, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Hold("LIGHT THE FIRST TOWER", "IT BURNS — THE SECOND TOWER WAKES", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bandit }, new[] { EnemyKind.RogueNinja, EnemyKind.Assassin }, true)
            .Ridge("THE SECOND TOWER'S BOWS", 3).Ferry().Climb(null, true).Rocks().Bridge()
            .Scene("lantern2_squad")
            .Fight("THE SQUAD", true, false, true, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.RaiderAxe)
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE SQUAD'S OFFICER", "", true, 1.3f)
            .End("lantern2_end", "SecondLantern", 163, "qn_pine_5", "qn_matsu_1", "qn_broad_3");

        // ---------------------------------------------------- chapter 3, missions 21-25

        /// <summary>21: something pale that cannot be beaten yet. Most of the road is run.</summary>
        private static Vector3 TheHunter(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("NO BIRDS. NO WIND.").Gap()
            .Sneak("NOT SOLDIERS", true, EnemyKind.Shade)
            .Chase("SOMETHING IS BEHIND YOU — RUN", true)
            .Climb(null, true)
            .Fight("WHAT IT LEFT IN THE TREES", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("hunter_shade")
            .Chase("IT IS CLOSER", true).Rocks()
            .Sneak("DO NOT LET THEM SLOW YOU", true, EnemyKind.Assassin, EnemyKind.Shade)
            .Chase("DO NOT STOP", true)
            .End("hunter_end", "TheHunter", 167, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>22: no fight is required anywhere; every watch has a way over its head.</summary>
        private static Vector3 NoFootprints(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Note("TWENTY-EIGHT IN THE CAMP. LEAVE THEM TWENTY-EIGHT.")
            .Sneak("THE OUTER PICKET — TAKE THE HIGH WAY", true, EnemyKind.Bandit, EnemyKind.Bandit)
            .Gap().Sneak("THE COOK FIRES", true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Ferry().Sneak("BOWS AT REST", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Blades().Climb(null, true).Note("TRANSFER ORDERS. HER NAME.")
            .Bridge().Sneak("THE LAST PATROL, ACROSS THE ONLY WAY OUT", true, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.Bandit)
            .Gap()
            .End("nofoot_end", "NoFootprints", 173, "crops_bambooStageB", "qn_matsu_3", "qn_pine_2");

        /// <summary>23: read the clearing, then the men who come back to clean it find you in it.</summary>
        private static Vector3 BloodOnSnow(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("TRACKS. FOUR SETS. ONE STOPS HERE.").Gap()
            .Note("HIS SWORD IS STILL SHEATHED").Climb(null, true)
            .Note("THE WOUNDS ARE FROM BEHIND").Bridge().Rocks()
            .Fight("A LOOKOUT LEFT BEHIND", false, true, true, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Scene("snow_return")
            .Hold("THEY CAME TO BURN HIM", "THE SECOND PARTY", true,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Gap().Ferry().Climb(null, true)
            .Fight("HE REFUSED. THEY WILL NOT SAY WHY.", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .End("snow_end", "BloodOnSnow", 179, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>24: three duels on one road, each sister harder than the last.</summary>
        private static Vector3 ThreeBlades(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THREE SETS OF PRINTS, ONE STRIDE").Gap()
            .Boss(EnemyKind.Assassin, "", "BLADE", "THE FIRST BLADE", "", false, 3.5f)
            .Ridge("HER SISTERS' BOWS", 2).Climb(null, true).Bridge()
            .Boss(EnemyKind.Assassin, "", "BLADE", "THE SECOND BLADE", "", true, 4f)
            .Blades().Ferry().Climb(null, true).Rocks()
            .Boss(EnemyKind.Assassin, "threeblades", "BLADE", "THE LAST BLADE", "blades_last", true)
            .Note("A SILK CORD: THE CAMP MASTER'S MARK")
            .End("blades_end", "ThreeBlades", 181, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>25: three fires in a sleeping camp, and the way out opens on the third.</summary>
        private static Vector3 SilentCamp(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THREE FIRES. NOT ONE BELL.").Gap()
            .FirePoint("THE STORES — TWO ASLEEP", EnemyKind.Bandit, EnemyKind.Bandit)
            .Climb(null, true).Blades()
            .FirePoint("THE ARMOURY", EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Bridge().Ridge("THE NIGHT WATCH", 2).Ferry()
            .FirePoint("THE COMMANDER'S TENT", EnemyKind.Samurai, EnemyKind.Assassin)
            .Barred("FIRES", "THE CAMP IS BURNING — GO").Climb(null, true).Gap()
            .End("camp_end", "SilentCamp", 191, "crops_bambooStageB", "qn_pine_4", "qn_matsu_3");

        // ---------------------------------------------------- chapter 3, missions 26-30

        /// <summary>26: silent things in the fog, a warning shot, and all of it arriving at once.</summary>
        private static Vector3 BlindPath(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("TEN PACES OF SIGHT. RED THREAD ON A BRANCH.").Gap()
            .Sneak("SOMETHING BREATHING", true, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("blind_archer").Ridge("BOWS IN THE FOG", 2).Bridge()
            .Fight("THEY WERE CLOSER THAN THEY SOUNDED", false, false, false, EnemyKind.Assassin, EnemyKind.Shade)
            .Climb(null, true).Rocks().Gap()
            .Chase("EVERYTHING IN THE FOG, AT ONCE", true)
            .Note("THE THREAD ENDS AT A CLEARING")
            .End("blind_end", "BlindPath", 193, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>27: nothing to fight. Only the thread, the climb after it, and what is at its end.</summary>
        private static Vector3 TheRedThread(Transform root) => new Journey(root, "Env_grass", "Env_dirt")
            .Note("THAT IS NOT A SNAG. SOMEBODY TIED THAT.").Gap()
            .Note("TIED LOW. A CHILD'S REACH.").Climb(null, true).Bridge()
            .Note("SHE DOUBLED BACK HERE").Gap().Gap().Climb(null, true)
            .Note("OLDER THREAD, FADED TO PINK").Rocks().Bridge().Climb(null, true)
            .Note("THE KNOTS GET CLUMSIER. SHE WAS TIRED.").Gap().Bridge()
            .Note("SOMETHING SMALL, TIED AT THE END")
            .End("redthread_bead", "TheRedThread", 197, "crops_bambooStageB", "qn_sakura_3", "qn_matsu_3");

        /// <summary>28: a clean way to the pen, and then the pen is the ambush.</summary>
        private static Vector3 Decoy(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THE REPORT SAID: A GIRL, PENNED.").Gap()
            .Sneak("TWO GUARDS. TOO FEW.", true, EnemyKind.Assassin, EnemyKind.Bandit)
            .Climb(null, true).Bridge()
            .Fight("THE PEN'S WATCH", false, true, true, EnemyKind.PikeGuard)
            .Scene("decoy_trap")
            .Hold("THE WALLS WERE THE AMBUSH", "MORE BEHIND THE WALLS", false,
                new[] { EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.PikeGuard, EnemyKind.Bandit, EnemyKind.Assassin })
            .Gap().Rocks().Climb()
            .Fight("GET HER CLEAR", false, false, true, EnemyKind.RogueNinja, EnemyKind.Bandit)
            .End("decoy_end", "Decoy", 199, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>29: the ways shut one after another, and the last one has somebody standing in it.</summary>
        private static Vector3 HuntersTrap(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE PATHS ARE CLOSING").Gap()
            .Hold("THE FIRST WAY SHUTS", "FROM THE EAST", false,
                new[] { EnemyKind.Assassin, EnemyKind.Shade }, new[] { EnemyKind.Assassin })
            .Climb(null, true).Bridge().Ridge("FROM ABOVE", 2)
            .Hold("THE SECOND WAY SHUTS", "FROM BEHIND", true,
                new[] { EnemyKind.Shade, EnemyKind.Shade }, new[] { EnemyKind.PikeGuard, EnemyKind.Assassin })
            .Gap().Rocks().Climb()
            .Scene("trap_last")
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE LAST EXIT", "", false, 1.4f)
            .End("trap_end", "HuntersTrap", 211, "qn_pine_4", "qn_pine_1", "stump_round");

        /// <summary>30: the thing from mission 21, which is never where it was.</summary>
        private static Vector3 PaleShade(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("OF COURSE IT IS A GRAVEYARD").Gap()
            .Sneak("WHAT IT KEEPS", true, EnemyKind.Shade)
            .Chase("IT HUNTS YOU ONCE MORE", true)
            .Climb(null, true).Rocks().Bridge()
            .Fight("ITS ECHOES", true, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Gap()
            .Boss(EnemyKind.Shade, "paleshade", "PALE SHADE", "THE PALE SHADE", "shade_confront", true, 0f, "shade_full", 5.5f)
            .End("shade_death", "PaleShade", 223, "stump_old", "qn_pine_5", "stump_round");

        // ---------------------------------------------------- chapter 4, missions 31-35

        /// <summary>31: serpent banners up the pass, the first garrison, and the wagons seen from the ridge.</summary>
        private static Vector3 FortressRoad(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("A SERPENT EVERY HUNDRED PACES").Climb(null, true).Rocks().Gap()
            .Sneak("THE ROAD WATCH", true, EnemyKind.PikeGuard, EnemyKind.PikeGuard)
            .Ferry().Ridge("BOWS ON THE CUTTING", 2).Bridge().Rocks()
            .Fight("THE FIRST GARRISON", true, false, true, EnemyKind.PikeGuard, EnemyKind.RaiderAxe)
            .Note("THIS IS NOT A TOLL POST ANY MORE").Climb().Climb(null, true)
            .Fight("THE RIDGE PICKET", false, true, false, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .End("road31_wagons", "FortressRoad", 227, "qn_pine_4", "qn_pine_5", "tree_pineDefaultA");

        /// <summary>32: run the wagons down while their escorts stand in the way.</summary>
        private static Vector3 PrisonerWagons(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("THE DRIVERS WILL NOT STOP")
            .Pursuit(j => j.Gap().Bridge().Gap(), true)
            .Hold("FREE THE FIRST WAGON", "THE ESCORT TURNS BACK", false,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard }, new[] { EnemyKind.RaiderAxe })
            .Pursuit(j => j.Rocks().Gap().Climb(null, true).Bridge(), true)
            .Fight("THE REAR GUARD", true, false, true, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Pursuit(j => j.Gap().Climb().Gap(), true)
            .Note("THE ROAD IS RUNNING OUT")
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE ESCORT'S CAPTAIN", "wagons_captain", false)
            .End("wagons_end", "PrisonerWagons", 229, "qn_pine_5", "qn_broad_3", "qn_matsu_1");

        /// <summary>33: two pens, the second waking when the first goes quiet, and the yard burning.</summary>
        private static Vector3 BrokenChains(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("TWO PENS. TWO ROTATIONS.").Gap()
            .Sneak("THE OUTER ROTATION", true, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Climb(null, true)
            .Hold("OPEN THE FIRST PEN", "THE SECOND ROTATION WAKES", false,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard }, new[] { EnemyKind.RaiderAxe, EnemyKind.Bandit })
            .Scene("chains_daigo").Bridge().Blades().Ridge("THE YARD TOWERS", 2).Gap()
            .Hold("OPEN THE SECOND PEN", "BURN IT ALL", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bomber }, new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe })
            .Climb(null, true).Rocks()
            .Boss(EnemyKind.RaiderAxe, "", "SOLDIER", "THE CAMP COMMANDER", "chains_commander", true, 4f)
            .End("chains_end", "BrokenChains", 233, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>34: against his walk to the platform, then hold its steps and put him down.</summary>
        private static Vector3 ExecutionGround(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE WALKS THE LINE. EVERY ONE HE REACHES IS GONE.")
            .Timed(24f, j => j.Gap().Bridge().Climb(null, true).Gap())
            .Fight("THE OUTER STEPS", true, false, false, EnemyKind.RaiderAxe, EnemyKind.Assassin)
            .Timed(24f, j => j.Rocks().Bridge().Gap().Climb())
            .Fight("THE LINE'S GUARD", false, false, true, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Scene("exec_hold")
            .Hold("HOLD THE PLATFORM", "CUT THEM LOOSE", false,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Gap().Climb(null, true)
            .Boss(EnemyKind.RaiderAxe, "executioner", "EXECUTIONER", "THE EXECUTIONER", "exec_executioner", false)
            .End("exec_end", "ExecutionGround", 239, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>35: a drilled formation in the rain: pikes in front, bows behind, an officer calling it.</summary>
        private static Vector3 GorosArmy(Transform root) => new Journey(root, "Env_dirt", "Env_dirtDark")
            .Note("PIKES IN FRONT. BOWS BEHIND.").Gap()
            .Fight("THE SKIRMISH LINE", false, false, true, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Climb(null, true).Bridge()
            .Scene("army_tsuru")
            .Hold("BREAK THE FORMATION", "THE SECOND RANK", false,
                new[] { EnemyKind.PikeGuard, EnemyKind.PikeGuard }, new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.Bandit })
            .Ridge("THE BOWS", 3).Gap().Rocks().Climb().Bridge()
            .Fight("THE RESERVE", true, false, true, EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.Bandit)
            .Climb(null, true)
            .Boss(EnemyKind.EliteWarrior, "elite", "OFFICER", "THE OFFICER", "army_officer", false, 1.5f)
            .End("army_end", "GorosArmy", 241, "qn_pine_1", "qn_broad_3", "qn_matsu_3");

        // ---------------------------------------------------- chapter 4, missions 36-40

        /// <summary>36: get the smith out; he is slow, and the road bars lift only for him.</summary>
        private static Vector3 Blacksmith(Transform root) => new Journey(root, "Env_wood", "Env_woodDark")
            .Note("HE MARKED EVERY BLADE THEY MADE HIM MAKE")
            .Fight("THE FORGE GUARD", true, false, false, EnemyKind.Bandit, EnemyKind.PikeGuard)
            .Scene("smith_toku")
            .Walk("TOKU", j => j.Gap().Fight("THEY WANT HIM BACK", false, false, true, EnemyKind.Bandit, EnemyKind.Bandit).Gap())
            .Climb(null, true).Bridge()
            .Walk("TOKU", j => j.Rocks().Gap().Fight("ON THE ROAD", false, true, false, EnemyKind.RaiderAxe, EnemyKind.Assassin))
            .Scene("smith_riders").Climb()
            .Hold("HOLD THE RIDERS OFF", "MORE RIDERS", false,
                new[] { EnemyKind.Bandit, EnemyKind.RaiderAxe }, new[] { EnemyKind.PikeGuard, EnemyKind.Bandit })
            .Gap()
            .End("smith_end", "Blacksmith", 251, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>37: three gates, each failing after the last, across a village on fire.</summary>
        private static Vector3 Siege(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE WALLS WILL FAIL ONE AT A TIME").Gap()
            .Hold("THE EAST GATE", "IT GIVES WAY", true,
                new[] { EnemyKind.Bandit, EnemyKind.Bandit }, new[] { EnemyKind.PikeGuard, EnemyKind.Bomber })
            .Climb(null, true).Bridge().Ridge("BOWS ON THE ROOFS", 2)
            .Scene("siege_mid")
            .Hold("THE WELL GATE", "THEY ARE OVER THE WALL", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.RaiderAxe }, new[] { EnemyKind.Assassin, EnemyKind.Bandit })
            .Gap().Rocks().Climb().Gap()
            .Hold("THE LAST GATE", "THE LAST WAVE", true,
                new[] { EnemyKind.RaiderAxe, EnemyKind.PikeGuard }, new[] { EnemyKind.EliteWarrior, EnemyKind.Bandit })
            .Climb(null, true)
            .End("siege_end", "Siege", 257, "stump_round", "qn_pine_5", "stump_old");

        /// <summary>38: Goro cannot be beaten here; he is behind you, and he wants it personally.</summary>
        private static Vector3 HunterReturns(Transform root) => new Journey(root, "Env_stone", "Env_stoneDark")
            .Note("HE CAME ALONE. AGAINST ORDERS.").Gap()
            .Chase("GORO — RUN", false, "GORO")
            .Fight("HIS OUTRIDERS", false, false, true, EnemyKind.RaiderAxe, EnemyKind.Bandit)
            .Scene("hunt_goro")
            .Chase("HE IS STILL COMING", false, "GORO")
            .Climb(null, true).Bridge().Gap()
            .Sneak("BETWEEN YOU AND THE ROAD", true, EnemyKind.PikeGuard, EnemyKind.RaiderAxe)
            .Scene("hunt_ridge")
            .Chase("OFF THE RIDGE", false, "GORO")
            .Fight("THE MOUNTAIN ROAD", true, false, false, EnemyKind.RaiderAxe, EnemyKind.PikeGuard)
            .End("hunt_end", "HunterReturns", 263, "qn_pine_4", "qn_pine_1", "stump_old");

        /// <summary>39: under the wall's bows, burn the gate, take the gatehouse.</summary>
        private static Vector3 MountainGate(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("GORO'S LAST WALL").Gap()
            .Ridge("THE WALL SHOOTS DOWN", 3).Climb(null, true).Rocks()
            .Fight("THE APPROACH", false, true, true, EnemyKind.PikeGuard, EnemyKind.PikeGuard)
            .Bridge()
            .Hold("BURN THE GATE", "THE GARRISON SALLIES — IT IS CATCHING", true,
                new[] { EnemyKind.PikeGuard, EnemyKind.Bandit }, new[] { EnemyKind.RaiderAxe, EnemyKind.EliteWarrior })
            .Scene("gate_falls").Gap().Blades().Climb()
            .Fight("THE GATEHOUSE", true, false, true, EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.EliteWarrior)
            .Note("HER CELL. HER THREAD ON THE BARS.").Climb(null, true)
            .End("gate_end", "MountainGate", 269, "qn_pine_5", "qn_matsu_1", "tree_pineDefaultA");

        /// <summary>40: across his own yard to the man who learned from losing.</summary>
        private static Vector3 GorosEnd(Transform root) => new Journey(root, "Env_stone", "Env_dirtDark")
            .Note("THE YARD IS HIS").Gap()
            .Fight("HIS LAST GUARD", true, false, true, EnemyKind.PikeGuard, EnemyKind.PikeGuard)
            .Climb(null, true).Blades().Bridge()
            .Fight("THE INNER STEPS", false, false, false, EnemyKind.RaiderAxe, EnemyKind.EliteWarrior)
            .Rocks().Climb().Gap()
            .Boss(EnemyKind.Chief, "goro", "GORO", "GORO", "goro_twice", true, 1.5f, "goro_pride")
            .End("goro_death", "GorosEnd", 271, "stump_old", "qn_pine_4", "stump_round");

        // ---------------------------------------------------- chapter 5, missions 41-45

        /// <summary>41: the road floods twice while he is on it.</summary>
        private static Vector3 DrownedRoad(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("CARTS UNTOUCHED. EVERY LANTERN GONE.").Gap()
            .Fight("SCAVENGERS ON THE ROAD", false, false, false, EnemyKind.PikeGuard, EnemyKind.Bandit)
            .Timed(24f, j => j.Gap().Bridge().Climb(null, true).Gap(), true)
            .Scene("road41_voices")
            .Fight("THE HIGH GROUND IS TAKEN", true, false, true, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Rocks().Bridge()
            .Timed(24f, j => j.Bridge().Gap().Climb().Gap(), true)
            .Fight("ON THE FAR BANK", false, true, false, EnemyKind.Shade, EnemyKind.RaiderAxe)
            .Climb(null, true)
            .End("road41_end", "DrownedRoad", 277, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>42: three voices, each answered by something, before the camp shows itself.</summary>
        private static Vector3 VoicesInTheFog(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("A VOICE. WHERE IT WAS, NOT WHERE IT IS.").Gap()
            .Clue("VOICE FOUND", "SOMETHING ANSWERED IT", EnemyKind.Shade, EnemyKind.Shade)
            .Climb(null, true).Bridge().Rocks()
            .Clue("VOICE FOUND", "THE SECOND VOICE", EnemyKind.Shade, EnemyKind.Assassin)
            .Gap().Ridge("SHAPES ABOVE THE FOG", 2).Climb().Bridge()
            .Clue("VOICE FOUND", "THE LAST VOICE", EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Barred("VOICES", "THE CAMP IS HERE").Scene("fog_camp").Climb(null, true).Gap()
            .End("fog_end", "VoicesInTheFog", 281, "qn_pine_4", "stump_old", "qn_pine_5");

        /// <summary>43: search the shallows against the water, until what lives in the deep stands up.</summary>
        private static Vector3 SunkenCamp(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("HALF A CAMP. THE REST IS UNDER.").Gap()
            .Clue("RECORD FOUND", "THE WATCH THAT DROWNED", EnemyKind.Shade, EnemyKind.Shade)
            .Timed(22f, j => j.Bridge().Gap().Climb(null, true), true)
            .Clue("RECORD FOUND", "THE COMMANDER'S HUT", EnemyKind.Shade, EnemyKind.RaiderAxe)
            .Scene("sunken_daigo").Rocks().Bridge().Gap().Climb()
            .Barred("RECORDS", "THE LAST RECORD LIES BEYOND")
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "WHAT THE DEEP KEPT", "sunken_deep", true)
            .Note("NOT A PRISONER. A LOCK.")
            .End("sunken_end", "SunkenCamp", 283, "stump_round", "stump_old", "qn_pine_5");

        /// <summary>44: killers closer than he can see, from the road, the roofs and behind.</summary>
        private static Vector3 MarshHunters(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE FOG IS FULL OF THEM").Gap()
            .Hold("AMBUSH", "FROM BEHIND", false,
                new[] { EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.Assassin, EnemyKind.RogueNinja })
            .Climb(null, true).Bridge()
            .Sneak("TURN IT ROUND ON THEM", true, EnemyKind.Assassin, EnemyKind.Ranged, EnemyKind.Assassin)
            .Scene("hunters_tsuru").Blades().Ridge("BOWS YOU CANNOT SEE", 3).Gap().Climb().Rocks()
            .Hold("THE FOG THINS", "THE LAST OF THEM", false,
                new[] { EnemyKind.RogueNinja, EnemyKind.Assassin, EnemyKind.Assassin }, new[] { EnemyKind.RogueNinja, EnemyKind.EliteWarrior })
            .Climb(null, true).Note("A KUROGANE CREST")
            .End("hunters_end", "MarshHunters", 293, "qn_pine_4", "qn_pine_5", "stump_old");

        /// <summary>45: follow the bodies to what made them.</summary>
        private static Vector3 MissingPatrol(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("A HELMET. NO CUT ON IT.").Gap()
            .Note("THEIR PIKES ALL POINT INWARD")
            .Fight("THE FIRST OF WHAT DID IT", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Climb(null, true).Bridge().Note("TWO MORE. THEY RAN.").Rocks()
            .Sneak("STILL STANDING OVER THEM", true, EnemyKind.Shade, EnemyKind.Shade)
            .Gap().Climb().Bridge().Note("THE LAST OF THE PATROL")
            .Fight("THE MARSH CLOSES", true, false, false, EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("patrol_last").Climb(null, true).Gap()
            .Boss(EnemyKind.Shade, "", "WHISPER", "WHAT STOPPED THEM", "", true, 5f, "", 7f)
            .End("patrol_end", "MissingPatrol", 307, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>46: a village that does not want him, until it has to be held.</summary>
        private static Vector3 ReedVillage(Transform root) => new Journey(root, "Env_grass", "Env_woodDark")
            .Note("HOUSES ON STILTS. NO SERPENT.").Gap()
            .Note("A SHRINE WITHOUT A BANNER").Scene("reed_refused").Climb(null, true).Bridge()
            .Hold("HOLD THE VILLAGE", "THEY WANT THE LANTERNS", false,
                new[] { EnemyKind.Shade, EnemyKind.Shade }, new[] { EnemyKind.Shade, EnemyKind.Assassin }, true)
            .Scene("reed_guide").Rocks().Gap().Ridge("SHAPES ON THE REED ROOFS", 2).Climb().Bridge()
            .Fight("AT HER BACK DOOR", true, false, false, EnemyKind.Ranged, EnemyKind.Shade)
            .Climb(null, true).Gap()
            .End("reed_end", "ReedVillage", 311, "qn_pine_5", "stump_old", "qn_pine_4");

        /// <summary>47: Nire stops for nothing; the road has to be clear before she reaches it.</summary>
        private static Vector3 OldGuide(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("SHE STOPS FOR NOTHING").Gap()
            .Walk("NIRE", j => j.Gap().Fight("THE MARSH WANTS HER", false, false, false, EnemyKind.Shade, EnemyKind.Bandit).Gap())
            .Note("FATHER'S MARK, CUT IN A CAIRN").Scene("guide_father").Climb(null, true)
            .Sneak("PAST THE SUNKEN WATCH", true, EnemyKind.Ranged, EnemyKind.Assassin)
            .Bridge()
            .Walk("NIRE", j => j.Rocks().Gap().Fight("THE WATER BRINGS MORE", false, false, false, EnemyKind.Shade, EnemyKind.Shade))
            .Scene("guide_stair").Climb()
            .Fight("ON THE STAIR", true, false, false, EnemyKind.Shade, EnemyKind.Assassin, EnemyKind.Bandit)
            .Climb(null, true).Gap()
            .End("guide_end", "OldGuide", 313, "qn_pine_4", "stump_old", "stump_round");

        /// <summary>48: the flood is the clock, and the way in is gone.</summary>
        private static Vector3 BeneathTheWater(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THE SAME HAND AS THE SYMBOL IN THE PINES").Gap().Bridge()
            .Fight("SOMETHING IN THE HALLS", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Timed(24f, j => j.Gap().Bridge().Climb(null, true).Gap(), true)
            .Note("THE WAY IN IS GONE").Rocks().Blades()
            .Timed(24f, j => j.Bridge().Gap().Climb().Gap(), true)
            .Fight("WHAT WAS LEFT HERE", true, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Scene("ruin_guardian").Climb(null, true)
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "THE LAST GUARDIAN", "", true)
            .Note("A SEALED DOOR. THE FRAGMENT FITS.")
            .End("ruin_end", "BeneathTheWater", 317, "stump_round", "stump_old", "rock_tallC");

        /// <summary>49: read the chamber first; the fight comes for what he lifts.</summary>
        private static Vector3 SealChamber(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("NOTHING HAS BEEN HERE SINCE FATHER").Gap().Climb(null, true)
            .Note("THREE LOCKS. FATHER MADE THE KEYS.").Blades().Bridge()
            .Note("\"WHAT I HID, I HID FROM HIM. NOT FROM YOU.\"").Rocks().Climb()
            .Clue("THE FIRST KEY", "THE GUARDIANS WAKE", EnemyKind.Shade, EnemyKind.Shade)
            .Barred("THE FIRST KEY", "THE KEY COMES FREE — THE STAIR OPENS").Scene("chamber_dark")
            .Fight("IN THE DARK", true, false, false, EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Bomber)
            .Gap().Climb(null, true).Bridge()
            .Fight("WHAT FATHER LEFT", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Climb(null, true).Gap()
            .End("chamber_end", "SealChamber", 331, "rock_tallC", "stump_old", "rock_largeA");

        /// <summary>50: out with the key, the chamber turning on everyone and the elite below.</summary>
        private static Vector3 FirstKey(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THEY CAME FOR THE KEY").Gap()
            .Fight("KAGEHIRA'S ELITE, BELOW", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Note("THE CHAMBER TURNS ON BOTH SIDES").Blades().Rocks().Bridge()
            .Timed(26f, j => j.Gap().Bridge().Climb(null, true).Gap(), true)
            .Fight("THE STAIR IS HELD", false, false, false, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Scene("key_stair")
            .Chase("UP THE STAIR — THE ELITE ARE BEHIND YOU")
            .Fight("THE LAST OF THEM", true, false, false, EnemyKind.Ranged, EnemyKind.EliteWarrior)
            .Climb(null, true).Gap()
            .End("key_end", "FirstKey", 337, "rock_tallC", "stump_round", "qn_pine_5");

        /// <summary>51: the journal in pieces, each page watched.</summary>
        private static Vector3 FathersJournal(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HIS HAND, ON A TORN PAGE").Gap()
            .Clue("PAGE FOUND", "SOMETHING READ OVER HIS SHOULDER", EnemyKind.Shade, EnemyKind.Shade)
            .Climb(null, true).Bridge().Rocks()
            .Clue("PAGE FOUND", "THE WATCHERS", EnemyKind.Shade, EnemyKind.Samurai)
            .Scene("journal_watchers").Gap().Ridge("EYES IN THE UPPER HALL", 2).Climb()
            .Clue("PAGE FOUND", "FOR THE LAST PAGE", EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Samurai)
            .Barred("PAGES", "THE JOURNAL IS WHOLE").Climb(null, true).Gap()
            .End("journal_end", "FathersJournal", 347, "rock_tallC", "stump_old", "rock_largeA");

        /// <summary>52: Yorune whole, walked knowing; only the ridge is watched.</summary>
        private static Vector3 TheLastNight(Transform root) => new Journey(root, "Env_grass", "Env_dirtDark")
            .Note("THE LANTERNS ARE BEING LIT").Gap().Note("NOBODY HERE KNOWS YET").Climb(null, true)
            .Scene("memory_lastnight").Bridge().Rocks()
            .Sneak("SOMEBODY IS WATCHING THE HOUSE", true, EnemyKind.Bandit, EnemyKind.Ranged)
            .Gap().Climb().Note("THE FIRST FIRE, ON THE RIDGE").Bridge().Gap().Climb(null, true)
            .End("lastnight_end", "TheLastNight", 349, "qn_sakura_3", "qn_broad_3", "qn_matsu_3");

        /// <summary>53: the fire, walked into this time.</summary>
        private static Vector3 BurningYorune(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("YORUNE BURNS").Rocks()
            .Fight("THE SEARCHERS", false, false, false, EnemyKind.Bandit, EnemyKind.Bandit)
            .Scene("memory_burning").Climb(null, true).Bridge()
            .Fight("ARCHERS ON THE ROOFS", true, false, true, EnemyKind.Bandit, EnemyKind.RaiderAxe)
            .Gap().Blades().Timed(26f, j => j.Gap().Bridge().Climb(null, true).Gap())
            .Chase("THE ROOFS ARE COMING DOWN").Climb()
            .Fight("AT FATHER'S DOOR", true, false, false, EnemyKind.Bandit, EnemyKind.PikeGuard).Gap()
            .End("burning_door", "BurningYorune", 353, "stump_old", "stump_round", "qn_pine_5");

        /// <summary>54: stand where his father stood, and hold it as long.</summary>
        private static Vector3 TheSwordmaster(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE DOOR. HE STOOD HERE.").Gap().Climb(null, true)
            .Hold("HOLD THE DOOR", "AS HE HELD IT", false,
                new[] { EnemyKind.Bandit, EnemyKind.PikeGuard }, new[] { EnemyKind.Bandit, EnemyKind.Assassin })
            .Scene("sword_goro").Bridge().Rocks()
            .Fight("RAIDERS THROUGH THE FIRE", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.Bandit)
            .Gap().Climb()
            .Boss(EnemyKind.Chief, "goro", "GORO", "THE MAN AT THE DOOR", "", true)
            .Scene("sword_scar").Climb(null, true)
            .End("sword_end", "TheSwordmaster", 359, "stump_old", "stump_round", "qn_pine_4");

        /// <summary>55: his mother leads the village out by lantern.</summary>
        private static Vector3 MothersChoice(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("BEHIND MOTHER").Gap()
            .Walk("MOTHER", j => j.Gap().Fight("THEY SAW THE LANTERNS", false, false, false, EnemyKind.Bandit, EnemyKind.Bandit).Gap())
            .Clue("FAMILY FREED", "THE FIRST PEN", EnemyKind.Bandit, EnemyKind.Ranged)
            .Climb(null, true).Bridge()
            .Clue("FAMILY FREED", "THE SECOND PEN", EnemyKind.RaiderAxe, EnemyKind.Ranged)
            .Barred("FAMILIES", "EVERYONE IS OUT").Scene("mother_seal").Rocks()
            .Walk("MOTHER", j => j.Gap().Fight("BOMBS ON THE PATH", false, false, false, EnemyKind.Bomber, EnemyKind.Bandit).Rocks())
            .Climb()
            .End("mother_end", "MothersChoice", 367, "qn_pine_4", "stump_old", "qn_broad_3");

        /// <summary>56: her way out, unseen, until she is not.</summary>
        private static Vector3 AikosEscape(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("THE SMALL PATHS").Gap().Climb(null, true).Bridge()
            .Sneak("UNSEEN, AS SHE WAS", true, EnemyKind.Bandit, EnemyKind.Assassin)
            .Scene("memory_aiko").Rocks().Gap()
            .Sneak("THE SEARCHERS AT THE SHRINE", true, EnemyKind.Assassin, EnemyKind.RogueNinja, EnemyKind.Bandit)
            .Bridge().Chase("THEY HAVE SEEN HER — RUN").Climb(null, true).Gap()
            .End("aiko_end", "AikosEscape", 373, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>57: the prison wing, cell by cell, past wardens who douse the lamps.</summary>
        private static Vector3 ThePrisoner(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("BELOW THE HALLS").Gap().Note("SCRATCHED TALLIES, CELL AFTER CELL").Climb(null, true).Bridge()
            .Fight("THE LAMPS GO OUT", false, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin)
            .Note("ONE CELL HAS A RED THREAD")
            .Sneak("THE WARDENS", true, EnemyKind.PikeGuard, EnemyKind.Ranged, EnemyKind.PikeGuard)
            .Scene("prisoner_wall").Blades().Gap().Climb()
            .Fight("NO ONE READS THE WALLS", true, false, false, EnemyKind.PikeGuard, EnemyKind.PikeGuard, EnemyKind.Samurai)
            .Climb(null, true).Rocks().Gap()
            .End("prisoner_end", "ThePrisoner", 379, "rock_tallC", "rock_largeA", "stump_old");

        /// <summary>58: through the flooded nave to the key, and off the floor as it gives.</summary>
        private static Vector3 TheSecondKey(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THEY MAKE PRISONERS TRY THE LOCK").Gap()
            .Fight("THE PEN BY THE LOCK", true, false, false, EnemyKind.PikeGuard, EnemyKind.Shade)
            .Scene("second_suzu").Timed(24f, j => j.Bridge().Gap().Climb(null, true).Gap(), true)
            .Fight("CHEST-DEEP", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Rocks().Bridge()
            .Clue("THE SECOND KEY", "THE LAST GUARD OF THE NAVE", EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Barred("THE SECOND KEY", "THE KEY IS LIFTED — THE FLOOR GIVES")
            .Timed(24f, j => j.Gap().Bridge().Climb().Gap(), true).Climb(null, true)
            .End("second_end", "TheSecondKey", 383, "rock_tallC", "stump_old", "stump_round");

        /// <summary>59: what it drags up, then the guardian itself.</summary>
        private static Vector3 TheDrownedGuardian(Transform root) => new Journey(root, "Env_stoneDark", "Env_dirtDark")
            .Note("THE WAY DOWN").Gap()
            .Fight("SOMETHING STIRS IN THE DARK WATER", false, false, false, EnemyKind.Shade, EnemyKind.Shade)
            .Climb(null, true).Bridge().Scene("guardian_wakes")
            .Fight("THEY RISE FOR IT", true, false, false, EnemyKind.Shade, EnemyKind.Shade, EnemyKind.Shade)
            .Rocks().Gap().Climb()
            .Boss(EnemyKind.EliteWarrior, "drownedguardian", "DROWNED GUARDIAN", "IT IS IN THE WATER WITH YOU", "", true, 1.5f, "guardian_blood")
            .End("guardian_end", "DrownedGuardian", 389, "rock_largeA", "stump_old", "rock_tallC");

        /// <summary>60: no fight; the walk to the message and the walk back, changed.</summary>
        private static Vector3 TruthBeneath(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THE TEMPLE IS QUIET").Gap().Climb(null, true).Note("TEN YEARS, AND NOBODY CAME THIS FAR").Bridge()
            .Rocks().Scene("father_message").Note("THE WAY BACK").Gap().Climb().Scene("truth_changed")
            .Bridge().Climb(null, true).Gap()
            .End("truth_end", "TruthBeneath", 397, "rock_tallC", "rock_largeA", "stump_old");

        /// <summary>61: under the banner, watchers told to slow him, and Jin gone over the roofs.</summary>
        private static Vector3 TheBlackBlade(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("UNDER THE SERPENT'S BANNER").Gap()
            .Fight("HIS WATCHERS", false, false, false, EnemyKind.Assassin, EnemyKind.Assassin)
            .Scene("blade_jin").Climb(null, true).Bridge().Rocks()
            .Fight("THEY WERE TOLD TO SLOW YOU", true, false, true, EnemyKind.Assassin, EnemyKind.Ranged)
            .Gap().Climb().Bridge()
            .Fight("HE WENT OVER THE ROOFS", true, true, false, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Climb(null, true).Gap()
            .End("blade_end", "TheBlackBlade", 401, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>62: he is not running, he is leading.</summary>
        private static Vector3 ThePursuit(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("HE IS NOT RUNNING. HE IS LEADING.").Gap()
            .Pursuit(j => j.Gap().Bridge().Climb(null, true).Gap())
            .Fight("HIS MEN AT THE LEDGE", false, false, false, EnemyKind.RogueNinja, EnemyKind.Assassin)
            .Scene("pursuit_suzu").Rocks().Bridge()
            .Fight("THEY FIGHT, THEN THEY RUN", true, false, false, EnemyKind.RogueNinja, EnemyKind.RogueNinja)
            .Timed(24f, j => j.Gap().Bridge().Climb().Gap())
            .Fight("THE LAST ROOF", true, false, true, EnemyKind.Assassin, EnemyKind.Ranged)
            .Climb(null, true).Gap()
            .End("pursuit_end", "ThePursuit", 409, "stump_old", "stump_round", "qn_pine_5");

        /// <summary>63: he drew the ring for you, and watches your feet.</summary>
        private static Vector3 NoHonor(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE DREW THE RING FOR YOU").Gap()
            .Fight("HE STEPS BACK AND LETS THEM TRY", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Scene("nohonor_draw").Climb(null, true).Bridge()
            .Hold("THE RING TIGHTENS", "HE IS WATCHING YOUR FEET", false,
                new[] { EnemyKind.Assassin, EnemyKind.Samurai }, new[] { EnemyKind.Samurai, EnemyKind.Assassin })
            .Rocks().Gap().Scene("jin_mercy").Climb()
            .Fight("NO ONE LEAVES THE RING", true, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Climb(null, true).Gap()
            .End("nohonor_end", "NoHonor", 419, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>64: a hero here; ask, then take the ledger.</summary>
        private static Vector3 TheFallenSoldier(Transform root) => new Journey(root, "Env_dirt", "Env_stone")
            .Note("HE WAS A HERO HERE").Gap().Note("THEY ALL KNEW HIM").Climb(null, true).Bridge()
            .Scene("fallen_ledger")
            .Sneak("THE LEDGER ROOM IS GUARDED", true, EnemyKind.PikeGuard, EnemyKind.Ranged, EnemyKind.PikeGuard)
            .Rocks().Gap().Climb()
            .Fight("JIN'S OLD UNIT, STILL LOYAL", true, false, false, EnemyKind.PikeGuard, EnemyKind.Assassin, EnemyKind.PikeGuard)
            .Bridge()
            .Fight("OUT OF THE HALL", false, true, false, EnemyKind.Assassin, EnemyKind.Ranged)
            .Climb(null, true).Gap()
            .End("fallen_end", "TheFallenSoldier", 421, "qn_pine_4", "stump_round", "qn_broad_3");

        /// <summary>65: they read his heavies; he taught them.</summary>
        private static Vector3 KuroganesMen(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("THEY READ YOUR HEAVIES").Gap()
            .Fight("HE TAUGHT THEM", false, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("men_ryo").Climb(null, true).Bridge()
            .Hold("HOLD THE YARD", "THEY NEVER BLOCK TWICE THE SAME WAY", false,
                new[] { EnemyKind.Samurai, EnemyKind.Assassin }, new[] { EnemyKind.Samurai, EnemyKind.EliteWarrior })
            .Rocks().Gap().Climb()
            .Fight("CAPTAIN RYO", true, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Climb(null, true).Gap()
            .End("men_end", "KuroganesMen", 431, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>66: agreed terms, in the dust.</summary>
        private static Vector3 TheDuelist(Transform root) => new Journey(root, "Env_dirt", "Env_stone")
            .Note("THE RING IN THE DUST. AGREED TERMS.").Gap()
            .Fight("HIS SECONDS", false, false, false, EnemyKind.Samurai, EnemyKind.PikeGuard)
            .Climb(null, true).Bridge()
            .Fight("THE CROWD CLOSES", true, false, false, EnemyKind.Samurai, EnemyKind.Ranged)
            .Rocks().Gap().Scene("duelist_hoshu")
            .Boss(EnemyKind.Samurai, "finalcommander", "COMMANDER HOSHU", "THE DUELIST", "", false, 1f, "duelist_respect")
            .Climb(null, true)
            .End("duelist_end", "TheDuelist", 433, "stump_old", "qn_pine_5", "qn_broad_3");

        /// <summary>67: every room a clue, then they come to burn it.</summary>
        private static Vector3 TheBrokenMask(Transform root) => new Journey(root, "Env_dirt", "Env_woodDark")
            .Note("SOMEBODY KEEPS IT CLEAN").Gap().Note("EVERY ROOM IS A CLUE").Climb(null, true).Bridge()
            .Fight("THEY CAME TO BURN IT", true, false, false, EnemyKind.Assassin, EnemyKind.Bandit)
            .Scene("mask_fire").Rocks().Gap().Climb()
            .Hold("BEFORE YOU CAN READ IT", "ARCHERS WITH FIRE ARROWS", true,
                new[] { EnemyKind.Assassin, EnemyKind.Ranged }, new[] { EnemyKind.RogueNinja, EnemyKind.Ranged })
            .Bridge()
            .Fight("THE ROOF IS CATCHING", true, false, true, EnemyKind.Ranged, EnemyKind.Assassin)
            .Climb(null, true).Gap()
            .End("mask_end", "TheBrokenMask", 439, "stump_old", "qn_pine_4", "qn_broad_3");

        /// <summary>68: alone to the meeting, and then back to back.</summary>
        private static Vector3 TheConfession(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("ALONE. NO GUARDS.").Gap().Climb(null, true)
            .Scene("jin_confession").Bridge().Rocks()
            .Fight("KAGEHIRA'S ASSASSINS", true, false, false, EnemyKind.Assassin, EnemyKind.Assassin)
            .Gap().Climb()
            .Hold("THEY CAME FOR BOTH OF YOU", "BACK TO BACK", false,
                new[] { EnemyKind.Assassin, EnemyKind.Ranged }, new[] { EnemyKind.RogueNinja, EnemyKind.Assassin })
            .Scene("confess_after").Bridge()
            .Fight("THE LAST OF THEM", false, false, false, EnemyKind.Assassin, EnemyKind.RogueNinja)
            .Climb(null, true).Gap()
            .End("confess_end", "TheConfession", 443, "stump_old", "qn_pine_5", "stump_round");

        /// <summary>69: he lets them loose, and you watch how they break.</summary>
        private static Vector3 LastWarning(Transform root) => new Journey(root, "Env_stoneDark", "Env_stone")
            .Note("HE IS ALREADY THERE").Gap().Climb(null, true)
            .Fight("WATCH HOW THEY BREAK", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin)
            .Scene("warning_rage").Bridge().Rocks()
            .Fight("HE LETS THEM LOOSE", false, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("jin_warning").Gap().Climb()
            .Fight("DOWN THE STEPS", true, false, false, EnemyKind.Samurai, EnemyKind.Assassin, EnemyKind.Samurai)
            .Climb(null, true).Gap()
            .End("warning_end", "LastWarning", 449, "stump_old", "qn_pine_4", "stump_round");

        /// <summary>70: only the two of you.</summary>
        private static Vector3 KuroganeDuel(Transform root) => new Journey(root, "Env_dirtDark", "Env_stoneDark")
            .Note("NO GUARDS. ONLY THE TWO OF YOU.").Gap().Climb(null, true)
            .Fight("HIS LAST GUARD", true, false, false, EnemyKind.Samurai, EnemyKind.Samurai)
            .Scene("kurogane_draw").Bridge().Rocks()
            .Fight("THE FIELD BELOW THE GARRISON", false, false, false, EnemyKind.EliteWarrior, EnemyKind.Samurai)
            .Gap().Climb()
            .Boss(EnemyKind.Jin, "kurogane", "KUROGANE", "THE LAST EXCHANGE", "", true, 2f, "kurogane_storm")
            .Scene("kurogane_breath")
            .End("kurogane_death", "KuroganeDuel", 457, "stump_old", "qn_pine_5", "stump_round");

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
