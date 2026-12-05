using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Emberline.EditorTools
{
    /// <summary>
    /// Renders the uGUI menu screens to PNGs in batch mode by driving EmberHud's
    /// private builders via reflection (runtime lifecycle doesn't run in edit
    /// mode). Verifies layout, fonts and Kenney sprites without a device.
    /// </summary>
    public static class EmberUiSnapshot
    {
        [MenuItem("Emberline/Snapshot UI")]
        public static void Render()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();

            var camGo = new GameObject("SnapCam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f);

            var hudGo = new GameObject("EmberHud");
            var hud = hudGo.AddComponent<UI.EmberHud>();
            var t = typeof(UI.EmberHud);
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
            t.GetField("_gm", F).SetValue(hud, gm);
            t.GetMethod("BuildCanvas", F).Invoke(hud, null);

            var canvas = hudGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;

            var screenEnum = t.GetNestedType("Screen", BindingFlags.NonPublic);
            var setScreen = t.GetMethod("SetScreen", F);

            // Screens that read mission state get it through reflection: the
            // harness has no live game, only a bare GameManager.
            var gmT = typeof(GameManager);
            void Set(string prop, object value) =>
                gmT.GetProperty(prop, F | BindingFlags.Public)?.SetValue(gm, value);
            Core.Session.Mode = Core.LaunchMode.Story;
            Core.Session.LevelIndex = 0;
            Set("CurrentLevel", Core.Session.Story[0]);
            Set("CurrentPlan", Resources.Load<Missions.MissionPlan>("Missions/" + Core.Session.Story[0].planAsset));

            var toggleSettings = t.GetMethod("ToggleSettings", F);

            foreach (var (name, file, state, pause) in new[]
            {
                ("Login", "Logs/ui_login.png", GameManager.Phase.Menu, false),
                ("MenuRoot", "Logs/ui_menu.png", GameManager.Phase.Menu, false),
                ("Story", "Logs/ui_story.png", GameManager.Phase.Menu, false),
                ("Fight", "Logs/ui_duels.png", GameManager.Phase.Menu, false),
                ("Briefing", "Logs/ui_briefing.png", GameManager.Phase.Intro, false),
                ("Hud", "Logs/ui_hud.png", GameManager.Phase.Playing, false),
                ("Hud", "Logs/ui_pause.png", GameManager.Phase.Playing, true),
                ("Skills", "Logs/ui_skills.png", GameManager.Phase.Menu, false),
                ("Forge", "Logs/ui_forge.png", GameManager.Phase.Menu, false),
                ("Weapons", "Logs/ui_armoury.png", GameManager.Phase.Menu, false),
                ("Result", "Logs/ui_complete.png", GameManager.Phase.Won, false),
                ("Result", "Logs/ui_gameover.png", GameManager.Phase.Lost, false),
                ("MenuRoot", "Logs/ui_settings.png", GameManager.Phase.Menu, true),
                ("March", "Logs/ui_march.png", GameManager.Phase.Menu, false),
                ("Arms", "Logs/ui_arms.png", GameManager.Phase.Menu, false),
                ("Wallet", "Logs/ui_wallet.png", GameManager.Phase.Menu, false),
            })
            {
                Set("State", state);
                setScreen.Invoke(hud, new[] { System.Enum.Parse(screenEnum, name) });
                if (pause) toggleSettings.Invoke(hud, null);
                Canvas.ForceUpdateCanvases();
                Shoot(cam, file, 1600, 720);   // the canvas reference and the A33's 20:9
                if (pause)
                {
                    // CloseSettings destroys its root with a deferred Destroy, which
                    // never runs in edit mode — the overlay bled into every later
                    // capture. Tear it down immediately here.
                    toggleSettings.Invoke(hud, null);
                    var settingsRoot = t.GetField("_settingsRoot", F)?.GetValue(hud) as RectTransform;
                    if (settingsRoot != null) Object.DestroyImmediate(settingsRoot.gameObject);
                }
            }

            // Settings as a signed-in player sees it (DELETE ACCOUNT beside CLOSE).
            var auth = Core.AuthManager.Instance;
            typeof(Core.AuthManager).GetProperty("IsAuthenticated")?.SetValue(auth, true);
            Set("State", GameManager.Phase.Menu);
            setScreen.Invoke(hud, new[] { System.Enum.Parse(screenEnum, "MenuRoot") });
            toggleSettings.Invoke(hud, null);
            Canvas.ForceUpdateCanvases();
            Shoot(cam, "Logs/ui_settings_signedin.png", 1600, 720);
            toggleSettings.Invoke(hud, null);
            var signedRoot = t.GetField("_settingsRoot", F)?.GetValue(hud) as RectTransform;
            if (signedRoot != null) Object.DestroyImmediate(signedRoot.gameObject);
            typeof(Core.AuthManager).GetProperty("IsAuthenticated")?.SetValue(auth, false);

            RenderWeaponGlyphs(cam);
            RenderPerfOverlay(cam);
            RenderFeelPanel(cam);

            Debug.Log("[Emberline] UI snapshots written to Logs/ui_*.png");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        /// <summary>
        /// The combat HUD with sample values at 20:9 and 4:3, free and side view, plus a
        /// press of every touch control checked against the input it should raise.
        /// </summary>
        [MenuItem("Emberline/Check HUD")]
        public static void RenderCombatHud()
        {
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
            const BindingFlags S = BindingFlags.NonPublic | BindingFlags.Static;
            var failed = 0;
            void Fail(string m) { failed++; Debug.LogError("[HUD] FAIL " + m); }

            foreach (var (w, h) in new[] { (2400, 1080), (1920, 1080), (1600, 720), (1440, 1080) })
            foreach (var side in new[] { false, true })
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var gm = new GameObject("GameManager").AddComponent<GameManager>();
                var cam = new GameObject("SnapCam").AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.24f, 0.31f, 0.36f);
                var rt = new RenderTexture(w, h, 24);
                cam.targetTexture = rt;
                var hudGo = new GameObject("EmberHud");
                var hud = hudGo.AddComponent<UI.EmberHud>();
                var t = typeof(UI.EmberHud);
                T Get<T>(string n) => (T)t.GetField(n, F).GetValue(hud);
                t.GetField("_gm", F).SetValue(hud, gm);
                t.GetMethod("BuildCanvas", F).Invoke(hud, null);
                var canvas = hudGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 1f;
                var scaler = hudGo.GetComponent<UnityEngine.UI.CanvasScaler>();
                typeof(UnityEngine.UI.CanvasScaler).GetMethod("Handle", F).Invoke(scaler, null);
                var screenEnum = t.GetNestedType("Screen", BindingFlags.NonPublic);
                t.GetMethod("SetScreen", F).Invoke(hud, new[] { System.Enum.Parse(screenEnum, "Hud") });
                if (side)
                {
                    var rail = new GameObject("Rail").AddComponent<Sections.SectionRail>();
                    typeof(Sections.SideScroll).GetProperty("Rail").SetValue(null, rail);
                    Sections.SideScroll.Weight = 1f;
                    t.GetMethod("UpdateSideControls", F).Invoke(hud, null);
                    Get<RectTransform>("_stickBase").gameObject.SetActive(false);
                    Get<RectTransform>("_stickKnob").gameObject.SetActive(false);
                }

                // Sample values, so the picture shows a fight rather than empty widgets.
                Get<UnityEngine.UI.Image>("_hpFill").fillAmount = 0.58f;
                Get<UnityEngine.UI.Image>("_hpTrail").fillAmount = 0.72f;
                Get<UnityEngine.UI.Image>("_senFill").fillAmount = 0.6f;
                Get<UnityEngine.UI.Image>("_surgeCharge").fillAmount = 1f;
                Get<UnityEngine.UI.Image>("_flickerCd").fillAmount = 0.55f;
                Get<TMPro.TMP_Text>("_hpValue").text = "174 / 300";
                Get<TMPro.TMP_Text>("_waveLabel").text = "1:24";
                Get<TMPro.TMP_Text>("_modeLabel").text = side ? "" : "STAGE 2/4";
                Get<TMPro.TMP_Text>("_objectiveText").text = "FOLLOW THE RED MARK";
                Get<CanvasGroup>("_objectiveGroup").alpha = 1f;
                Get<TMPro.TMP_Text>("_comboText").text = "12";
                Get<CanvasGroup>("_comboGroup").alpha = 1f;
                Canvas.ForceUpdateCanvases();

                var root = Get<RectTransform>("_screenRoot");
                void Tap(string name)
                {
                    foreach (var trigger in root.GetComponentsInChildren<UnityEngine.EventSystems.EventTrigger>())
                        if (trigger.name == name)
                            foreach (var e in trigger.triggers)
                                if (e.eventID == UnityEngine.EventSystems.EventTriggerType.PointerDown) e.callback.Invoke(null);
                }
                if (side)
                {
                    foreach (var hidden in new[] { "Cb_CLEAVE", "Cb_KUNAI", "Cb_SURGE", "Cb_TARGET" })
                        if (root.Find(hidden).gameObject.activeSelf) Fail(hidden + " showing with the cluster closed");
                    Save($"Logs/hud_side_{w}x{h}.png");
                    Tap("Cb_MORE");
                    Canvas.ForceUpdateCanvases();
                }
                var controls = new System.Collections.Generic.List<RectTransform>();
                foreach (var fx in root.GetComponentsInChildren<UI.UiKit.TouchFx>())
                    controls.Add((RectTransform)fx.transform);
                var frame = (RectTransform)canvas.transform;
                Vector2 Centre(RectTransform r) => frame.InverseTransformPoint(r.TransformPoint(r.rect.center));
                for (var i = 0; i < controls.Count; i++)
                {
                    var a = Centre(controls[i]);
                    var ra = controls[i].rect.width * 0.5f;
                    if (Mathf.Abs(a.x) + ra > frame.rect.width * 0.5f || Mathf.Abs(a.y) + ra > frame.rect.height * 0.5f)
                        Fail($"{controls[i].name} off screen at {w}x{h}");
                    for (var j = i + 1; j < controls.Count; j++)
                        if (Vector2.Distance(a, Centre(controls[j])) < ra + controls[j].rect.width * 0.5f - 2f)
                            Fail($"{controls[i].name} overlaps {controls[j].name} at {w}x{h}");
                }

                var input = typeof(Core.EmberInput);
                bool Flag(string n) => (bool)input.GetField(n, S).GetValue(null);
                void Fire(RectTransform c, UnityEngine.EventSystems.EventTriggerType id)
                {
                    foreach (var e in c.GetComponent<UnityEngine.EventSystems.EventTrigger>().triggers)
                        if (e.eventID == id) e.callback.Invoke(null);
                }
                void Check(string control, string flag, bool hold)
                {
                    var c = controls.Find(x => x.name == control);
                    if (c == null) { Fail(control + " missing"); return; }
                    Core.EmberInput.ResetHeld();
                    if (!hold) input.GetField(flag, S).SetValue(null, false);
                    Fire(c, UnityEngine.EventSystems.EventTriggerType.PointerDown);
                    if (!Flag(flag)) Fail($"{control} did not raise {flag}");
                    if (!hold) return;
                    Fire(c, UnityEngine.EventSystems.EventTriggerType.PointerUp);
                    if (Flag(flag)) Fail($"{control} stayed held");
                }
                Check("Cb_STRIKE", "_strike", false);
                Check("Cb_CLEAVE", "_cleave", false);
                Check("Cb_CLEAVE", "_cleaveHeld", true);
                Check("Cb_FLICKER", "_flicker", false);
                Check("Cb_SURGE", "_surge", false);
                Check("Cb_KUNAI", "_kunai", false);
                Check("Cb_JUMP", "_jump", false);
                Check("Cb_CROUCH", "_crouchHeld", true);
                Check("Cb_TARGET", "_cycle", false);
                if (side)
                {
                    Check("Hold_block", "_blockHeld", true);
                    foreach (var (name, want) in new[] { ("Hold_left", -1f), ("Hold_right", 1f) })
                    {
                        var c = controls.Find(x => x.name == name);
                        Fire(c, UnityEngine.EventSystems.EventTriggerType.PointerDown);
                        if (Get<float>("_sideDir") != want) Fail(name + " did not steer");
                        Fire(c, UnityEngine.EventSystems.EventTriggerType.PointerUp);
                        if (Get<float>("_sideDir") != 0f) Fail(name + " stayed held");
                    }
                }
                Core.EmberInput.ResetHeld();

                var file = $"Logs/hud_{(side ? "side_open" : "free")}_{w}x{h}.png";
                Save(file);
                void Save(string path)
                {
                    cam.Render();
                    RenderTexture.active = rt;
                    var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
                }
                if (side)
                {
                    Core.EmberInput.SetCleaveHeld(true);
                    Tap("Cb_MORE");
                    if (Flag("_cleaveHeld")) Fail("closing the cluster left cleave held");
                    if (root.Find("Cb_CLEAVE").gameObject.activeSelf) Fail("cluster did not close");
                }

                if (controls.Find(x => x.name == "Pause") is { } pause)
                {
                    pause.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    if (!Get<bool>("_settingsOpen")) Fail("pause did not open settings");
                }
                else Fail("Pause missing");
                Time.timeScale = 1f;
                Sections.SideScroll.Reset();
                Debug.Log($"[HUD] {file}: {controls.Count} controls");
            }
            Debug.Log(failed == 0 ? "[HUD] PASS" : $"[HUD] {failed} failures");
            if (Application.isBatchMode) EditorApplication.Exit(failed == 0 ? 0 : 1);
        }

        /// <summary>
        /// Dev perf overlay: edit mode never runs Start, so the panel is built
        /// and fed a synthetic frame window through reflection, the same way the
        /// menu screens above are driven.
        /// </summary>
        private static void RenderPerfOverlay(Camera cam)
        {
            var go = new GameObject("PerfOverlay");
            var overlay = go.AddComponent<UI.PerfOverlay>();
            var t = typeof(UI.PerfOverlay);
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
            t.GetMethod("Build", F).Invoke(overlay, null);

            // A believable 60fps window with one hitch, so every line has data.
            var frames = (System.Collections.Generic.Queue<float>)
                t.GetField("_frames", F).GetValue(overlay);
            for (var i = 0; i < 200; i++) frames.Enqueue(16.1f + (i % 7) * 0.3f);
            frames.Enqueue(38.4f);
            t.GetField("_worstMs", F).SetValue(overlay, 38.4f);
            t.GetField("_hitches", F).SetValue(overlay, 1);
            t.GetField("_sinceReset", F).SetValue(overlay, 4f);
            t.GetMethod("Refresh", F).Invoke(overlay, null);

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            Shoot(cam, "Logs/ui_perf_overlay.png", 1600, 900);
        }

        /// <summary>Dev feel-pass dials, opened; Start is driven by reflection as above.</summary>
        private static void RenderFeelPanel(Camera cam)
        {
            var go = new GameObject("FeelPanel");
            var panel = go.AddComponent<UI.FeelPanel>();
            var t = typeof(UI.FeelPanel);
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
            t.GetMethod("Start", F).Invoke(panel, null);
            t.GetMethod("Toggle", F).Invoke(panel, null);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();
            Shoot(cam, "Logs/ui_feel_panel.png", 1600, 720);
            Object.DestroyImmediate(go);
        }

        /// <summary>Contact sheet of the generated weapon glyphs (boss-card icons).</summary>
        private static void RenderWeaponGlyphs(Camera cam)
        {
            var go = new GameObject("GlyphSheet");
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);

            string[] names = { "sword", "axe", "spear", "bow", "claws", "bomb", "kunai" };
            for (var i = 0; i < names.Length; i++)
            {
                var rt = UI.UiKit.Rect(go.transform, names[i], new Vector2(0.5f, 0.5f),
                    new Vector2((i - (names.Length - 1) * 0.5f) * 150f, 20f),
                    new Vector2(110f, 110f));
                UI.UiKit.Img(rt, UI.UiKit.Icon(names[i]), UI.UiKit.Pale);
                UI.UiKit.Label(go.transform, names[i].ToUpperInvariant(), 16, UI.UiKit.Dim,
                    new Vector2(0.5f, 0.5f),
                    new Vector2((i - (names.Length - 1) * 0.5f) * 150f, -60f),
                    new Vector2(140f, 24f));
            }
            Canvas.ForceUpdateCanvases();
            Shoot(cam, "Logs/ui_weapon_glyphs.png", 1300, 420);
            Object.DestroyImmediate(go);
        }

        private static void Shoot(Camera cam, string file, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;
            System.IO.File.WriteAllBytes(file, tex.EncodeToPNG());
            Object.DestroyImmediate(rt);
        }
    }
}
