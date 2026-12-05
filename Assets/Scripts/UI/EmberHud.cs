using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using Emberline.Core;
using Emberline.Enemies;

namespace Emberline.UI
{
    /// <summary>
    /// v3 UI: full uGUI replacement for the IMGUI TouchHud. Same responsibilities
    /// (menus, briefing, in-game HUD, results, virtual stick input) rebuilt with
    /// the Kenney kit + Shojumaru/Rajdhani fonts, plus: cooldown rings, combo
    /// pop, low-HP pulse, boss bars, animated rank reveal and star fly-in,
    /// settings (volumes + graphics tier) and Renzo's backstory screen.
    /// Everything is generated in code — no scene/prefab wiring needed.
    /// </summary>
    public class EmberHud : MonoBehaviour
    {
        private enum Screen { None, Login, MenuRoot, Story, Fight, Bio, Skills, Codex, Briefing, Hud, Result, Weapons, Arms, March, Forge, Chapter, Wallet, Sections }

        private GameManager _gm;
        private Health _health;
        private SenGates _gates;
        private Player.CombatController _combat;
        private Player.PlayerLocomotion _motor;
        private Camera _cam;

        private Canvas _canvas;
        private RectTransform _root;
        private Screen _screen = Screen.None;
        private bool _settingsOpen;
        private RectTransform _screenRoot, _settingsRoot;

        /// <summary>The published privacy policy; also the URL set in Play Console.</summary>
        private const string PrivacyPolicyUrl = "https://chaubeyprashant.github.io/emberline_privacy_policy/";

        // Virtual stick.
        private int _stickFinger = -1;
        private Vector2 _stickOrigin, _stickPos;

        // Camera orbit drag (right side of the screen, off the buttons).
        private int _camFinger = -1;
        private Vector2 _camLast;
        private bool _movedOnce, _struckOnce, _jumpedOnce;
        private RectTransform _stickBase, _stickKnob;
        private Image _jumpImg, _jumpIcon;
        private TMP_Text _jumpCaption;
        private Player.TraversalKind _jumpKind;
        private string _jumpVerb = "";

        // HUD widgets updated per frame.
        private Image _hpFill, _senFill, _bossFill, _cleaveCd, _flickerCd, _kunaiCd, _cleaveImg;
        private Image _vignette;
        private float _vignetteT;
        private int _waveStamp = -1;
        private bool _victoryAdTried;
        private RectTransform _bannerSlot;
        private readonly List<(TMP_Text label, AdPlacement placement)> _offerLabels = new();
        private float _offerPoll;
        private TMP_Text _hpLabel, _bossLabel, _waveLabel, _comboText, _objectiveText, _bannerText, _hintText;

        /// <summary>
        /// The live HUD, so a mission can put one line on screen without owning a
        /// canvas of its own. There is exactly one HUD; a second dialogue system
        /// would be the wrong answer to a one-line problem.
        /// </summary>
        public static EmberHud Live { get; private set; }

        /// <summary>
        /// A single marker for where the mission wants you to go.
        ///
        /// <para>
        /// Enemies have had off-screen arrows since the beginning; objectives have
        /// only ever had a glowing ring on the ground, which is invisible from
        /// forty metres away behind a treeline. "Follow the red mark" is not a
        /// clear instruction if the mark is off screen, so it gets an arrow at the
        /// edge and a soft diamond when it is in view.
        /// </para>
        /// </summary>
        private void DrawObjectiveIndicator()
        {
            var dir = Missions.MissionDirector.Active;
            var point = dir?.ObjectivePoint;
            var cam = Core.SceneRefs.Cam;
            var show = point.HasValue && cam != null && _screen == Screen.Hud
                       && !GameManager.CinematicActive
                       && (dir.Plan == null || !dir.Plan.quietMarkers || Missions.StoryProp.Tracking);

            if (!show)
            {
                if (_objMark != null) _objMark.enabled = false;
                return;
            }

            if (_objMark == null)
            {
                var rt = UiKit.Rect(_screenRoot, "ObjectiveMark", new Vector2(0f, 0f),
                    Vector2.zero, new Vector2(26f, 26f), new Vector2(0.5f, 0.5f));
                _objMark = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
                _objMark.raycastTarget = false;
                _objMark.color = UiKit.Ember;
            }
            _objMark.enabled = true;

            var sp = cam.WorldToScreenPoint(point.Value + Vector3.up * 1.2f);
            var onScreen = sp.z > 0f && sp.x > 40f && sp.x < UnityEngine.Screen.width - 40f
                           && sp.y > 40f && sp.y < UnityEngine.Screen.height - 40f;
            var p = new Vector2(sp.x, sp.y);
            if (sp.z < 0f) p = new Vector2(UnityEngine.Screen.width - p.x, 60f);
            p.x = Mathf.Clamp(p.x, 40f, UnityEngine.Screen.width - 40f);
            p.y = Mathf.Clamp(p.y, 40f, UnityEngine.Screen.height - 40f);

            var scale = _root != null ? 1f / Mathf.Max(0.01f, _root.lossyScale.x) : 1f;
            var rtm = (RectTransform)_objMark.transform;
            rtm.anchoredPosition = p * scale;
            // On screen it is a quiet diamond; off screen it turns and points.
            rtm.localRotation = Quaternion.Euler(0f, 0f, onScreen ? 45f : 45f);
            rtm.localScale = Vector3.one * (onScreen ? 0.75f : 1.15f);
            var pulse = 0.55f + 0.25f * Mathf.Sin(Time.unscaledTime * 3f);
            _objMark.color = new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b,
                onScreen ? pulse * 0.8f : 0.95f);
        }

        private UnityEngine.UI.Image _objMark;

        /// <summary>
        /// Fold the gameplay HUD away while a beat plays. The cinematic director
        /// draws its letterbox and subtitles on its own canvas, so this hides the
        /// game's own furniture and nothing of the scene.
        /// </summary>
        private void HideForCinematic()
        {
            if (_screenRoot == null) return;
            var hide = GameManager.CinematicActive && _screen == Screen.Hud;
            // Not cached. The screen is destroyed and rebuilt whenever the HUD
            // changes, and a cached CanvasGroup outlives its object: Unity's null
            // check does not catch that, so every frame of every cinematic threw
            // MissingComponentException on the first property read. TryGetComponent
            // allocates nothing and cannot go stale.
            if (!_screenRoot.TryGetComponent<CanvasGroup>(out var fade))
                fade = _screenRoot.gameObject.AddComponent<CanvasGroup>();
            var target = hide ? 0f : 1f;
            fade.alpha = Mathf.MoveTowards(fade.alpha, target, Time.unscaledDeltaTime * 6f);
            fade.blocksRaycasts = !hide;
            fade.interactable = !hide;
        }


        /// <summary>Speak one line in the player's own voice, mid-mission.</summary>
        private RectTransform _sidePad, _results;
        private float _sideDir;

        /// <summary>Side view: arrows in place of the stick, and the compact combat layout.</summary>
        private void UpdateSideControls()
        {
            var want = _screen == Screen.Hud && Sections.SideScroll.Mapping && !Sections.SectionRuntime.ShowResults;
            if (!want)
            {
                if (_sidePad != null) { Destroy(_sidePad.gameObject); _sidePad = null; _sideDir = 0f; EmberInput.SetBlockHeld(false); }
                // Leaving the side view mid-screen: hand the 3D mode its own buttons back.
                if (_compact && _screen == Screen.Hud && !Sections.SideScroll.Mapping) { _compact = false; RebuildCombatButtons(); }
            }
            else if (_sidePad == null)
            {
                _compact = true;
                RebuildCombatButtons();
                _sidePad = UiKit.Group(_screenRoot, "SidePad");
                var bl = Vector2.zero;
                var br = new Vector2(1f, 0f);
                Hold("left", bl, new Vector2(108, 108), 108, down => _sideDir = down ? -1f : _sideDir < 0f ? 0f : _sideDir);
                Hold("right", bl, new Vector2(236, 108), 108, down => _sideDir = down ? 1f : _sideDir > 0f ? 0f : _sideDir);
                var block = Hold("block", br, new Vector2(-248, 90), 98, EmberInput.SetBlockHeld);
                Compact((RectTransform)block.transform, "BLOCK", br, new Vector2(-248, 90), 98, SideFace, SideLine);
                _blockImg = block;
                _blockCd = Sweep(block.transform, 98);
                block.GetComponent<UiKit.TouchFx>().cooldown = _blockCd;
                CompactCombatButtons();
            }
            UpdateResults();
        }

        private Image Hold(string icon, Vector2 anchor, Vector2 pos, float size, System.Action<bool> held)
        {
            var img = UiKit.RoundControl(_sidePad, "Hold_" + icon, anchor, pos, size,
                SideFace, UiKit.EmberBright, icon, 0f, out var fx);
            if (icon != "block") Compact((RectTransform)img.transform, null, anchor, pos, size, SideFace, SideLine);
            var trigger = img.gameObject.AddComponent<EventTrigger>();
            void On(EventTriggerType id, System.Action<BaseEventData> act)
            {
                var e = new EventTrigger.Entry { eventID = id };
                e.callback.AddListener(data => act(data));
                trigger.triggers.Add(e);
            }
            void Set(bool value) { fx.Hold(value); held(value); }
            On(EventTriggerType.PointerDown, _ => Set(true));
            On(EventTriggerType.PointerUp, _ => Set(false));
            On(EventTriggerType.PointerExit, _ => Set(false));
            if (icon != "block")
                // A thumb sliding from one arrow to the other turns round without lifting.
                On(EventTriggerType.PointerEnter, data =>
                {
                    if (data is PointerEventData p && p.pointerId >= 0 && p.pointerPress != null
                        && p.pointerPress != img.gameObject && p.pointerPress.name.StartsWith("Hold_")) Set(true);
                });
            return img;
        }

        // ---------------------------------------------------- compact side layout

        private bool _compact, _clusterOpen;
        private Image _blockImg, _blockCd, _moreRing, _moreIcon;
        private TMP_Text _moreTag;
        private static readonly Color SideFace = new(0.045f, 0.055f, 0.075f, 0.58f);
        private static readonly Color SideStrike = new(0.52f, 0.19f, 0.08f, 0.82f);
        private static readonly Color SideLine = new(0.82f, 0.86f, 0.92f, 0.38f);
        private static readonly string[] ClusterVerbs = { "CLEAVE", "KUNAI", "SURGE", "TARGET" };

        /// <summary>Four verbs under the thumb; the rest fold behind one small button.</summary>
        private void CompactCombatButtons()
        {
            if (_screenRoot.Find("Cb_STRIKE") == null) return;
            var br = new Vector2(1f, 0f);
            void Place(string verb, string tag, Vector2 pos, float size, Color face, Color line, Vector2? anchor = null)
                => Compact((RectTransform)_screenRoot.Find("Cb_" + verb), tag, anchor ?? br, pos, size, face, line);
            Place("STRIKE", "STRIKE", new Vector2(-108, 110), 136, SideStrike, UiKit.EmberBright);
            Place("FLICKER", "DODGE", new Vector2(-224, 212), 98, SideFace, SideLine);
            Place("JUMP", null, new Vector2(-96, 252), 98, SideFace, SideLine);
            Place("CLEAVE", "CLEAVE", new Vector2(-352, 190), 80, SideFace, SideLine);
            Place("KUNAI", "KUNAI", new Vector2(-340, 288), 80, SideFace, SideLine);
            Place("SURGE", $"SEN {SenGates.SurgeCost:0}", new Vector2(-236, 326), 80, SideFace, SideLine);
            Place("TARGET", "TARGET", new Vector2(-450, 128), 68, SideFace, SideLine);
            Place("CROUCH", "CROUCH", new Vector2(352, 84), 74, SideFace, SideLine, Vector2.zero);

            // JUMP's own caption is its label, so it can name the contextual verb.
            var jump = (RectTransform)_jumpImg.transform;
            Lift(jump, 98);
            var cap = _jumpCaption.rectTransform;
            cap.anchorMin = cap.anchorMax = new Vector2(0.5f, 0.5f);
            cap.anchoredPosition = new Vector2(0, -25);
            cap.sizeDelta = new Vector2(84, 16);
            _jumpCaption.fontSize = 12f;
            _jumpCaption.text = "JUMP";
            _jumpVerb = null; // forces the next update to restate the verb

            var more = UiKit.RoundControl(_sidePad, "Cb_MORE", br, new Vector2(-362, 80), 76,
                SideFace, UiKit.EmberBright, "more", 0f, out var fx);
            Compact((RectTransform)more.transform, "MORE", br, new Vector2(-362, 80), 76, SideFace, SideLine);
            _moreRing = more.transform.Find("Ring").GetComponent<Image>();
            _moreIcon = more.transform.Find("Icon").GetComponent<Image>();
            _moreTag = more.transform.Find("Tag").GetComponent<TMP_Text>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => { fx.Press(); SetCluster(!_clusterOpen); });
            more.gameObject.AddComponent<EventTrigger>().triggers.Add(down);
            SetCluster(_clusterOpen);
        }

        private void SetCluster(bool open)
        {
            _clusterOpen = open;
            // A folded button never hears its finger lift, so let go for it.
            if (!open) EmberInput.SetCleaveHeld(false);
            foreach (var verb in ClusterVerbs)
            {
                var t = _screenRoot.Find("Cb_" + verb);
                if (t == null) continue;
                if (!open) t.GetComponent<UiKit.TouchFx>().Release();
                t.gameObject.SetActive(open);
            }
            _moreIcon.sprite = UiKit.Icon(open ? "close" : "more");
            _moreTag.text = open ? "CLOSE" : "MORE";
            _moreRing.color = open ? UiKit.EmberBright : SideLine;
        }

        private static void Compact(RectTransform rt, string tag, Vector2 anchor, Vector2 pos, float size,
            Color face, Color line)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.anchoredPosition = pos;
            UiKit.Resize(rt, size);
            rt.GetComponent<Image>().color = face;
            rt.Find("Ring").GetComponent<Image>().color = line;
            var fx = rt.GetComponent<UiKit.TouchFx>();
            fx.accent = UiKit.EmberBright;
            fx.rest = 0f;
            fx.peak = 0.45f;
            fx.glow.color = Color.clear;
            if (rt.GetComponent<Shadow>() == null)
            {
                var shadow = rt.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
                shadow.effectDistance = new Vector2(0f, -3f);
            }
            if (tag == null) return;
            Lift(rt, size);
            var label = UiKit.Label(rt, tag, size > 120f ? 11 : 9, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, -size * 0.255f), new Vector2(size - 14f, 16));
            label.name = "Tag";
        }

        /// <summary>Raise the glyph to leave room for the word under it.</summary>
        private static void Lift(RectTransform rt, float size)
        {
            var icon = (RectTransform)rt.Find("Icon");
            if (icon == null) return;
            icon.sizeDelta = Vector2.one * (size * 0.4f);
            icon.anchoredPosition = new Vector2(0, size * 0.09f);
        }

        /// <summary>Throw the combat buttons away and build them afresh, keeping their draw order.</summary>
        private void RebuildCombatButtons()
        {
            var first = _screenRoot.Find("Cb_STRIKE");
            if (first == null) return;
            var index = first.GetSiblingIndex();
            var old = new System.Collections.Generic.List<Transform>();
            foreach (Transform c in _screenRoot) if (c.name.StartsWith("Cb_")) old.Add(c);
            foreach (var c in old)
            {
                c.gameObject.SetActive(false);
                c.SetParent(null, false);
                if (Application.isPlaying) Destroy(c.gameObject); else DestroyImmediate(c.gameObject);
            }
            BuildCombatButtons();
            var fresh = new System.Collections.Generic.List<Transform>();
            foreach (Transform c in _screenRoot) if (c.name.StartsWith("Cb_")) fresh.Add(c);
            foreach (var c in fresh) c.SetSiblingIndex(index++);
        }

        private void UpdateResults()
        {
            if (!Sections.SectionRuntime.ShowResults || _screen != Screen.Hud)
            {
                if (_results != null) { Destroy(_results.gameObject); _results = null; }
                return;
            }
            if (_results != null) return;
            _results = UiKit.Group(_screenRoot, "Results");
            UiKit.Img(_results, null, new Color(0f, 0f, 0f, 0.75f)).raycastTarget = true;
            UiKit.Label(_results, "MISSION COMPLETE", 40, UiKit.Pale, new Vector2(0.5f, 1f), new Vector2(0, -140),
                new Vector2(900, 52), display: true);
            var t = Mathf.RoundToInt(Time.timeSinceLevelLoad);
            UiKit.Label(_results, $"{t / 60}:{t % 60:00}   ·   {_gm.Kills} defeated   ·   keepsakes {Sections.SectionRuntime.Collected}/{Sections.SectionRuntime.Collectibles}   ·   falls {Sections.SectionRuntime.Respawns}",
                18, UiKit.Dim, new Vector2(0.5f, 0.5f), new Vector2(0, 76), new Vector2(1000, 30));
            UiKit.Label(_results, _combat != null ? $"best chain {_combat.MaxCombo}   ·   deflects {_combat.Deflects}" : "",
                15, UiKit.Dim, new Vector2(0.5f, 0.5f), new Vector2(0, 46), new Vector2(1000, 24));
            UiKit.Paragraph(_results, Sections.SectionRuntime.Report, 17, UiKit.EmberBright, new Vector2(0.5f, 0.5f),
                new Vector2(0, 20), new Vector2(1000, 130));
            var story = Sections.SectionRuntime.StoryIndex;
            var next = Sections.SectionRuntime.Current.id + 1;
            var more = story >= 0 ? story + 1 < Session.Story.Length : next <= 8;
            if (more)
                UiKit.MakeButton(_results, story >= 0 ? "NEXT MISSION" : "NEXT LEVEL", new Vector2(0.5f, 0f),
                    new Vector2(-150, 130), new Vector2(260, 60),
                    () => { if (story >= 0) _gm.LaunchStory(story + 1); else _gm.LaunchSection(next); }, 20, primary: true);
            UiKit.MakeButton(_results, "MENU", new Vector2(0.5f, 0f), new Vector2(more ? 150 : 0, 130), new Vector2(260, 60),
                () => _gm.OpenMenu(), 20);
            if (story >= 0) StartCoroutine(WhenAdReady(() => { }, true));
        }

        private TMP_Text _subtitle;
        private float _subtitleUntil;

        /// <summary>A line spoken over play: bottom centre, takes no touches, clears itself.</summary>
        public void Subtitle(string speaker, string text, float seconds)
        {
            if (_subtitle == null)
            {
                _subtitle = UiKit.Label(_root, "", 20, UiKit.Pale, new Vector2(0.5f, 0f),
                    new Vector2(0, 205), new Vector2(620, 60));
                _subtitle.raycastTarget = false;
            }
            _subtitle.text = UiKit.Clean(string.IsNullOrEmpty(speaker) ? text : speaker + ":  " + text);
            _subtitleUntil = Time.time + seconds;
        }

        public void SayLine(string speaker, string text)
        {
            if (_screenRoot == null || string.IsNullOrEmpty(text)) return;
            var line = string.IsNullOrEmpty(speaker) ? text : speaker + "|" + text;
            DialogueBox.Show(_screenRoot, new[] { line });
        }
        private Image _surgeGlow, _surgeCharge, _hpTrail, _vitalsEdge, _comboBurst, _objectiveLine, _objectiveFlash;
        private TMP_Text _hpValue, _lowHealth, _modeLabel, _objectiveKicker;
        private RectTransform _objectivePanel;
        private CanvasGroup _objectiveGroup, _stickGroup, _stickKnobGroup;
        private string _objectiveShown, _challengeShown;
        private float _objectiveT;
        private int _hpShown;
        private CanvasGroup _bannerGroup, _comboGroup;
        private readonly List<Image> _gateIcons = new();
        private RectTransform _bossBar;
        private int _lastCombo;
        private float _comboPop;

        // Pooled enemy markers.
        private class Marker { public RectTransform root; public Image back, fill, arrow, weapon; }
        private readonly List<Marker> _markers = new();
        private RectTransform _markerLayer;

        // Menu ember particles.
        private readonly List<RectTransform> _embers = new();
        private RectTransform _emberLayer;

        public static int GraphicsTier
        {
            get => PlayerPrefs.GetInt("gfx_tier", 1);
            set
            {
                PlayerPrefs.SetInt("gfx_tier", Mathf.Clamp(value, 0, 2));
                ApplyGraphicsTier();
            }
        }

        /// <summary>
        /// The back buffer stays at native resolution on every tier.
        ///
        /// This used to drop it to 90 % (default tier) and 75 % (low) through
        /// Screen.SetResolution on the theory that the UI would keep drawing at
        /// device resolution. It does not: SetResolution shrinks the whole
        /// back buffer, overlay canvases included, so every menu and every line
        /// of text was being upscaled — which read as a soft, pixelated UI on
        /// the Galaxy A33. The lever was also the wrong one for that device,
        /// whose thermal problem measured as CPU, not fill rate; the tiers keep
        /// their real savings (frame cap, shadows, particles, lantern lights).
        /// A 3D-only downscale belongs on the camera (a render texture, or
        /// dynamic resolution under Vulkan), never on the screen.
        /// </summary>
        private static void ApplyRenderScale(int tier)
        {
            var w = UnityEngine.Screen.currentResolution.width;
            var h = UnityEngine.Screen.currentResolution.height;
            if (w <= 0 || h <= 0) return;
            // Restore native if an earlier build left the buffer reduced.
            if (Mathf.Abs(UnityEngine.Screen.width - w) <= 2) return;
            UnityEngine.Screen.SetResolution(w, h, UnityEngine.Screen.fullScreen);
        }

        /// <summary>Off-screen enemy markers drawn at the current tier.</summary>
        public static int MarkerBudget { get; private set; } = 16;

        public static void ApplyGraphicsTier()
        {
            var tier = PlayerPrefs.GetInt("gfx_tier", 1);
            QualitySettings.shadowDistance = tier == 0 ? 18f : tier == 1 ? 30f : 45f;

            // The tier now scales what the fight actually costs to draw, not just
            // shadows: particle counts, the particle ceiling, and how many enemy
            // markers the HUD projects each frame.
            FxPools.Density = tier == 0 ? 0.5f : tier == 1 ? 1f : 1.35f;
            FxPools.MaxParticles = tier == 0 ? 96 : tier == 1 ? 256 : 384;
            MarkerBudget = tier == 0 ? 8 : tier == 1 ? 16 : 20;
            // Lanterns are per-pixel point lights. The default budget of 1 meant
            // only the moon ever reached the toon shader's additive pass, so the
            // arenas lit flat no matter how many lanterns were placed. Each one is
            // an extra pass over every renderer it touches, so the budget is the
            // main GPU dial on this game — keep it tight on the low tier.
            QualitySettings.pixelLightCount = tier == 0 ? 1 : tier == 1 ? 3 : 5;
            QualitySettings.shadowCascades = tier == 2 ? 2 : 1;
            // Soft shadows and the grade pass are the two new realistic-pass costs;
            // both are the first things to go on the 30fps floor.
            QualitySettings.shadows = tier == 0 ? ShadowQuality.HardOnly : ShadowQuality.All;
            QualitySettings.shadowResolution = tier == 0 ? ShadowResolution.Low
                : tier == 1 ? ShadowResolution.Medium : ShadowResolution.High;
            CinematicGrade.Enabled = tier > 0;
            QualitySettings.skinWeights = tier == 0 ? SkinWeights.TwoBones : SkinWeights.FourBones;
            ApplyRenderScale(tier);
        }

        // ------------------------------------------------------------ lifetime

        private void OnEnable() => Live = this;
        private void OnDisable()
        {
            if (Live != this) return;
            Live = null;
            MonetizationManager.HideMenuBanner();
        }

        private void Start()
        {
            _gm = FindFirstObjectByType<GameManager>();
            _combat = FindFirstObjectByType<Player.CombatController>();
            _cam = Camera.main;
            if (_combat != null)
            {
                _health = _combat.GetComponent<Health>();
                _gates = _combat.GetComponent<SenGates>();
                _motor = _combat.GetComponent<Player.PlayerLocomotion>();
            }
            ApplyGraphicsTier();
            BuildCanvas();
            // Damage feedback: flash the vignette whenever Renzo is hurt.
            if (_health != null) _health.OnHurt += (_, _) => _vignetteT = 1f;
        }

        private void BuildCanvas()
        {
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // Balanced match, not height-only. Height-only kept a 20:9 phone's
            // extra width unscaled, so anything placed by pixel offset drifted or
            // clipped on 4:3. Reference 1600x720 is the 20:9 device at 1.5x.
            scaler.referenceResolution = new Vector2(1600, 720);
            scaler.matchWidthOrHeight = 0.5f;
            gameObject.AddComponent<GraphicRaycaster>();
            // Everything a thumb touches lives inside the safe area; the canvas
            // itself still spans the whole panel so backdrops fill the notch.
            var safe = UiKit.Group((RectTransform)transform, "SafeArea");
            safe.gameObject.AddComponent<SafeArea>();
            _root = safe;

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }

        private void Update()
        {
            // The HUD is the live game; a cinematic is not. Nothing checked this
            // before, so every story beat in the campaign played with the touch
            // buttons and the movement hint sitting on top of it.
            HideForCinematic();
            DrawObjectiveIndicator();
            UpdateAdUi();
            if (_screenRoot != null) UpdateSideControls();
            if (_subtitle != null) _subtitle.enabled = _screen == Screen.Hud && Time.time < _subtitleUntil;

            if (_gm == null) return;
            ReadStick();
            UpdateScreenRouting();
            if (_screen == Screen.Hud) UpdateHud();
            if (_screen is Screen.Login or Screen.MenuRoot or Screen.Story or Screen.Fight or Screen.Bio or Screen.Chapter)
                UpdateEmbers();
        }

        private void UpdateScreenRouting()
        {
            if (AuthManager.Instance != null)
            {
                if (!AuthManager.Instance.IsInitialised) return;
                if (!AuthManager.Instance.IsAuthenticated)
                {
                    if (_screen != Screen.Login) SetScreen(Screen.Login);
                    return;
                }
            }

            var wanted = _gm.State switch
            {
                // Deny-list, not allow-list: in the menu phase the player may sit on
                // any menu screen, and only a gameplay screen (or nothing) is
                // routed back to the root.
                GameManager.Phase.Menu =>
                    _screen is Screen.None or Screen.Hud or Screen.Briefing or Screen.Result or Screen.Login
                        ? Screen.MenuRoot : _screen,
                GameManager.Phase.Intro => Screen.Briefing,
                GameManager.Phase.Playing => Screen.Hud,
                _ => _screen == Screen.Skills ? Screen.Skills : Screen.Result,
            };
            if (wanted != _screen) SetScreen(wanted);
        }

        private void SetScreen(Screen s)
        {
            _screen = s;
            _bannerSlot = null;
            _offerLabels.Clear();
            PreloadAds(s);
            if (s is Screen.Hud or Screen.Briefing or Screen.MenuRoot) _victoryAdTried = false;
            if (_screenRoot != null)
            {
                if (Application.isPlaying) Destroy(_screenRoot.gameObject);
                else DestroyImmediate(_screenRoot.gameObject); // editor snapshot tooling
            }
            _markers.Clear();
            _embers.Clear();
            _gateIcons.Clear();
            _screenRoot = UiKit.Group(_root, "Screen_" + s);

            // Opaque screens sit on a still of the arena and the camera stops.
            // The HUD is the live game; the briefing and results want the frozen
            // scene too, just darker.
            var backdrop = MenuBackdrop.Instance;
            if (s == Screen.Hud) backdrop?.Hide();
            else backdrop?.Show(_screenRoot, s is Screen.Briefing or Screen.Result ? 0.62f : 0.72f);

            switch (s)
            {
                case Screen.Login: BuildLogin(); break;
                case Screen.MenuRoot: BuildMenuRoot(); break;
                case Screen.Story: BuildStorySelect(); break;
                case Screen.Chapter: BuildChapterSelect(); break;
                case Screen.Fight: BuildFightSelect(); break;
                case Screen.Bio: BuildBio(); break;
                case Screen.Skills: BuildSkills(); break;
                case Screen.Codex: BuildCodex(); break;
                case Screen.Weapons: BuildWeaponSelect(); break;
                case Screen.Arms: BuildArms(); break;
                case Screen.March: BuildMarchBriefing(); break;
                case Screen.Forge: BuildForge(); break;
                case Screen.Wallet: BuildWallet(); break;
                case Screen.Sections: BuildSections(); break;
                case Screen.Briefing: BuildBriefing(); break;
                case Screen.Hud: BuildHud(); AddTrackButton(); break;
                case Screen.Result: BuildResult(); break;
            }
            if (s != Screen.Hud) UiKit.Enter(_screenRoot);
        }

        // ------------------------------------------------------------- helpers

        /// <summary>Kept for call-site compatibility; the backdrop shade now does this.</summary>
        private void Dim(float a) { }

        private void BuildEmberLayer()
        {
            _emberLayer = UiKit.Group(_screenRoot, "Embers");
            // Eight, small, faint: an ember drift is atmosphere, not confetti.
            for (var i = 0; i < 8; i++)
            {
                var e = UiKit.Rect(_emberLayer, "e", new Vector2(0.5f, 0f),
                    new Vector2(Random.Range(-760, 760), Random.Range(0, 720)),
                    Vector2.one * Random.Range(2f, 5f));
                var img = UiKit.Img(e, UiKit.Circle, new Color(1f, 0.55f, 0.3f, Random.Range(0.12f, 0.3f)));
                img.raycastTarget = false;
                _embers.Add(e);
            }
        }

        private void UpdateEmbers()
        {
            for (var i = 0; i < _embers.Count; i++)
            {
                var e = _embers[i];
                if (e == null) continue;
                var p = e.anchoredPosition;
                p.y += (12f + i * 3f) * Time.deltaTime;
                p.x += Mathf.Sin(Time.time * (0.6f + i * 0.13f) + i) * 18f * Time.deltaTime;
                if (p.y > 740) { p.y = -10; p.x = Random.Range(-760, 760); }
                e.anchoredPosition = p;
            }
        }

        // -------------------------------------------------------------- menus

        /// <summary>
        /// The home screen uses the whole screen. Left third: the title and a
        /// CONTINUE hero that says which mission is next, where it sits in the
        /// campaign and what it is about, with the one button that matters.
        /// Right two thirds: the six modes as large cards, each with its own
        /// live line. The old single left-hand list left seventy percent of a
        /// landscape phone empty and its text too small to read at arm's length.
        /// </summary>
        private void BuildMenuRoot()
        {
            BuildEmberLayer();

            // ---- left third: title + the next mission
            var col = UiKit.Rect(_screenRoot, "Column", new Vector2(0, 1), new Vector2(96, 0),
                new Vector2(480, 720), new Vector2(0, 1));
            UiKit.Kicker(col, "AN EMBERLINE STORY", new Vector2(0, 1), new Vector2(0, -56),
                new Vector2(480, 26), align: TextAnchor.MiddleLeft, size: 18);
            UiKit.Label(col, "EMBERLINE", 66, UiKit.Pale, new Vector2(0, 1), new Vector2(-4, -104),
                new Vector2(480, 80), display: true, align: TextAnchor.MiddleLeft);
            UiKit.Accent(col, new Vector2(0, 1), new Vector2(18, -152), 44);

            var next = Mathf.Clamp(Session.StoryUnlocked - 1, 0, Session.Story.Length - 1);
            var cleared = Session.StoryUnlocked - 1;
            var finished = cleared >= Session.Story.Length;
            var level = Session.Story[next];
            var chapter = Campaign.Campaign.ChapterOf(level.id);

            var hero = UiKit.Rect(col, "Hero", new Vector2(0, 1), new Vector2(0, -180),
                new Vector2(480, 318), new Vector2(0, 1));
            UiKit.Surface(hero, 0.55f);
            UiKit.Img(UiKit.Rect(hero, "Mark", new Vector2(0, 1), new Vector2(2, -34),
                new Vector2(3, 44), new Vector2(0, 1)), UiKit.White, UiKit.Ember);
            UiKit.Kicker(hero, finished ? "THE ROAD IS WALKED" : "CONTINUE", new Vector2(0, 1),
                new Vector2(22, -16), new Vector2(440, 22), align: TextAnchor.MiddleLeft, size: 16);
            UiKit.Label(hero, finished ? "REPLAY ANY CHAPTER" : $"{level.id:00}  {level.name}", 30,
                finished ? UiKit.Pale : UiKit.EmberBright, new Vector2(0, 1), new Vector2(22, -42),
                new Vector2(440, 40), align: TextAnchor.MiddleLeft).characterSpacing = 3f;
            UiKit.Label(hero, finished
                    ? $"{Session.Story.Length} of {Session.Story.Length} missions · {Session.TotalStars} stars"
                    : $"CHAPTER {chapter.number} — {chapter.name}  ·  {Campaign.Campaign.ActName(level.id)}",
                16, UiKit.Dim, new Vector2(0, 1), new Vector2(22, -86), new Vector2(440, 22),
                align: TextAnchor.MiddleLeft).characterSpacing = 2f;
            UiKit.Paragraph(hero, UiKit.Clean(finished
                    ? "Every mission stays open. New Game+ and the full duel roster are yours."
                    : level.story), 17, UiKit.Pale, new Vector2(0, 1), new Vector2(22, -116),
                new Vector2(436, 92), TextAnchor.UpperLeft);
            UiKit.MakeButton(hero, finished ? "STORY" : "MARCH", new Vector2(0, 0), new Vector2(132, 46),
                new Vector2(220, 56), () => { if (finished) SetScreen(Screen.Story); else _gm.LaunchStory(next); },
                19, primary: !finished);
            UiKit.Label(hero, finished ? "" : $"{Mathf.Clamp(cleared, 0, Session.Story.Length)} of {Session.Story.Length} cleared",
                15, UiKit.Dim, new Vector2(0, 0), new Vector2(262, 36), new Vector2(200, 20),
                align: TextAnchor.MiddleLeft);

            // Reference pages, bottom-left, under the hero.
            UiKit.MakeButton(_screenRoot, "RENZO", new Vector2(0, 0), new Vector2(168, 34),
                new Vector2(144, 52), () => SetScreen(Screen.Bio), 16);
            UiKit.MakeButton(_screenRoot, "CODEX", new Vector2(0, 0), new Vector2(322, 34),
                new Vector2(144, 52), () => SetScreen(Screen.Codex), 16);
            UiKit.MakeButton(_screenRoot, "ARMOURY", new Vector2(0, 0), new Vector2(488, 34),
                new Vector2(168, 52), () => SetScreen(Screen.Weapons), 16);

            // The open world: the valley and the region beyond it, no mission,
            // the clock running. Replaces the ZONE test-scene button.
            UiKit.MakeButton(_screenRoot, "THE VALLEY", new Vector2(0, 0), new Vector2(690, 34),
                new Vector2(156, 52), () => _gm.LaunchExplore(), 16);

            UiKit.MakeButton(_screenRoot, "LOGOUT", new Vector2(0, 0), new Vector2(840, 34),
                new Vector2(144, 52), () => 
                { 
                    AuthManager.Instance?.SignOut(); 
                    SetScreen(Screen.Login); 
                }, 16);

            // ---- right two thirds: the modes, as cards
            var items = new (string label, string sub, System.Action go)[]
            {
                ("STORY", $"{Mathf.Clamp(cleared, 0, Session.Story.Length)} of {Session.Story.Length} missions\nChapter {chapter.number} of {Campaign.Campaign.Chapters.Length}",
                    () => SetScreen(Screen.Story)),
                ("DUELS", $"{Session.DuelsUnlocked} of {Session.Duels.Length} opponents\nOne life. Full strength.",
                    () => SetScreen(Screen.Fight)),
                ("THE ROAD NORTH", Endless.RunStats.BestScore > 0
                    ? $"Best {Endless.RunStats.BestScore:N0} pts\nSeven countries, no end"
                    : "Seven countries, no end", () => SetScreen(Screen.March)),
                ("THE FORGE", $"Store · {Core.Wallet.Ryo:N0} ryo\nUpgrade with your coins", () => SetScreen(Screen.Forge)),
                ("SKILLS", $"{SkillTree.Shards} shards\n{SkillTree.OwnedCount}/{SkillTree.Nodes.Count} learned",
                    () => SetScreen(Screen.Skills)),
                ("SETTINGS", $"{Difficulty.Name}\nControls, audio, gyro", ToggleSettings),
            };
            const float cardW = 284f, cardH = 226f, gap = 24f;
            const float gridX = 616f, gridY = -104f;
            for (var i = 0; i < items.Length; i++)
            {
                var (label, sub, go) = items[i];
                var cx = gridX + (i % 3) * (cardW + gap);
                var cy = gridY - (i / 3) * (cardH + gap);
                ModeCard(i + 1, label, sub, new Vector2(cx, cy), new Vector2(cardW, cardH), go);
            }

            // Test builds only: the gameplay sections under construction.
            if (Debug.isDebugBuild)
                UiKit.MakeButton(_screenRoot, "SECTIONS (TEST)", new Vector2(0, 0), new Vector2(240, 150),
                    new Vector2(260, 52), () => SetScreen(Screen.Sections), 15);

            // Above the cards: where coins go (the store) and where they come from.
            UiKit.MakeButton(_screenRoot, "STORE  ·  UPGRADE WITH YOUR COINS", new Vector2(0, 1),
                new Vector2(gridX + 220, -52), new Vector2(440, 56), () => SetScreen(Screen.Forge), 16);
            if (AnyWalletOffer())
            {
                var claimable = System.Array.Exists(WalletOffers, p =>
                    MonetizationManager.Instance.IsOffered(p) && MonetizationManager.Instance.Status(p).Available);
                var wallet = UiKit.MakeButton(_screenRoot,
                    $"WALLET  ·  {Core.Wallet.Ryo:N0} RYO" + (claimable ? "  ·  FREE" : ""), new Vector2(1, 1),
                    new Vector2(-200, -52), new Vector2(320, 56), () => SetScreen(Screen.Wallet), 16, primary: true);
                var edge = wallet.gameObject.AddComponent<Outline>();
                edge.effectColor = UiKit.EmberBright;
                edge.effectDistance = new Vector2(2, 2);
            }

            // With a banner, the bottom-right corner is kept clear for it (below
            // the cards, right of LOGOUT) and the version moves to the top.
            var banner = MonetizationManager.Instance.IsOffered(AdPlacement.MenuBanner);
            if (banner)
            {
                _bannerSlot = UiKit.Group(_screenRoot, "BannerSlot");
                _bannerSlot.offsetMin = new Vector2(928, 0);
                _bannerSlot.offsetMax = new Vector2(0, gridY - 2 * cardH - gap - 8);
            }
            UiKit.Label(_screenRoot, "v" + Application.version, 13, UiKit.Faint,
                banner ? new Vector2(0, 1) : new Vector2(1, 0),
                banner ? new Vector2(200, -20) : new Vector2(-40, 30), new Vector2(200, 18),
                align: banner ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);
        }

        // --------------------------------------------------------------- login

        private bool _loginBusy;
        private TMP_Text _loginStatus;

        private RectTransform _loginErrorCard;

        private void BuildLogin()
        {
            _loginBusy = false;
            BuildEmberLayer();

            // Subscribe to auth events for this screen's lifetime.
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged -= OnLoginSuccess;
                AuthManager.Instance.OnAuthError -= OnLoginError;
                AuthManager.Instance.OnAuthStateChanged += OnLoginSuccess;
                AuthManager.Instance.OnAuthError += OnLoginError;
            }

            // ---- atmospheric vignette: full-screen, subtle darkening at the edges
            var vigRt = UiKit.Stretch(_screenRoot, "LoginVignette", Vector2.zero, Vector2.one);
            var vigImg = UiKit.Img(vigRt, UiKit.Vignette, new Color(0f, 0f, 0f, 0.45f));
            vigImg.raycastTarget = false;

            // ================================================================
            // LEFT WING — game feature showcase (three stacked cards)
            // ================================================================
            var leftWing = UiKit.Rect(_screenRoot, "LeftWing", new Vector2(0, 0.5f),
                new Vector2(80, 0), new Vector2(400, 520), new Vector2(0, 0.5f));

            UiKit.Kicker(leftWing, "WHAT AWAITS YOU", new Vector2(0, 1),
                new Vector2(14, -4), new Vector2(380, 20), align: TextAnchor.MiddleLeft, size: 11);
            UiKit.Accent(leftWing, new Vector2(0, 1), new Vector2(14, -28), 32f);

            LoginFeatureCard(leftWing, 0, "sword",  "STORY CAMPAIGN",
                "30+ hand-crafted missions across five acts. Escort, ambush, " +
                "siege and duel your way north through a burning country.");
            LoginFeatureCard(leftWing, 1, "cleave", "BLADE COMBAT",
                "Four weapon families — blade, daggers, bow, bomb — each with " +
                "its own combo tree, range and rhythm.");
            LoginFeatureCard(leftWing, 2, "flicker","ENDLESS MODE",
                "The Road North: seven countries, no end. Push your score " +
                "against escalating waves in procedural arenas.");

            // ================================================================
            // CENTRE — title + sign-in
            // ================================================================
            var col = UiKit.Rect(_screenRoot, "LoginColumn", new Vector2(0.5f, 0.5f),
                new Vector2(0, 20), new Vector2(480, 560), new Vector2(0.5f, 0.5f));

            // Decorative sword glyph above the title — the game's identity mark.
            var glyphRt = UiKit.Rect(col, "Glyph", new Vector2(0.5f, 1),
                new Vector2(0, 10), new Vector2(56, 56));
            var glyphImg = UiKit.Img(glyphRt, UiKit.Icon("sword"), UiKit.Ember);
            glyphImg.raycastTarget = false;
            glyphImg.color = new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, 0.7f);

            // Title block.
            UiKit.Label(col, "EMBERLINE", 62, UiKit.Pale, new Vector2(0.5f, 1),
                new Vector2(0, -54), new Vector2(480, 76), display: true).characterSpacing = 8f;
            UiKit.Label(col, "3D NINJA ACTION", 16, UiKit.Dim, new Vector2(0.5f, 1),
                new Vector2(0, -132), new Vector2(480, 22)).characterSpacing = 7f;
            UiKit.Accent(col, new Vector2(0.5f, 1), new Vector2(0, -162), 52f);

            // Lore tagline.
            UiKit.Label(col, "ONE BLADE. ONE ROAD. NO SECOND LIFE.", 13,
                new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, 0.65f),
                new Vector2(0.5f, 1), new Vector2(0, -182), new Vector2(480, 20)).characterSpacing = 4f;
            UiKit.Paragraph(col,
                "Take up the way of Renzo — a wandering blade on the burning road north. " +
                "Sign in to carry your progress across devices, or walk the road as a guest.",
                14, UiKit.Dim, new Vector2(0.5f, 1), new Vector2(0, -206), new Vector2(420, 52),
                TextAnchor.UpperCenter);

            // ---- frosted card surface behind the sign-in buttons
            var card = UiKit.Rect(col, "LoginCard", new Vector2(0.5f, 0.5f),
                new Vector2(0, -100), new Vector2(420, 200), new Vector2(0.5f, 0.5f));
            UiKit.Surface(card, 0.50f);

            // Continue with Google — primary button.
            UiKit.MakeButton(card, "CONTINUE WITH GOOGLE", new Vector2(0.5f, 0.5f),
                new Vector2(0, 40), new Vector2(360, 62), OnGoogleClicked, 18, primary: true);

            // OR divider with flanking hairlines.
            UiKit.Separator(card, new Vector2(0.5f, 0.5f), new Vector2(-76, -14), 96f, 0.08f);
            UiKit.Label(card, "OR", 12, UiKit.Faint, new Vector2(0.5f, 0.5f),
                new Vector2(0, -14), new Vector2(50, 18)).characterSpacing = 8f;
            UiKit.Separator(card, new Vector2(0.5f, 0.5f), new Vector2(76, -14), 96f, 0.08f);

            // Continue as Guest — secondary button.
            UiKit.MakeButton(card, "CONTINUE AS GUEST", new Vector2(0.5f, 0.5f),
                new Vector2(0, -60), new Vector2(360, 58), OnGuestClicked, 17);

            // ---- error / status banner
            _loginErrorCard = UiKit.Rect(col, "ErrorCard", new Vector2(0.5f, 0),
                new Vector2(0, 60), new Vector2(420, 0), new Vector2(0.5f, 0));
            var errGroup = _loginErrorCard.gameObject.AddComponent<CanvasGroup>();
            errGroup.alpha = 0f;
            _loginStatus = UiKit.Paragraph(_loginErrorCard, "", 20, UiKit.Dim,
                new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(380, 44),
                TextAnchor.MiddleCenter);

            // ================================================================
            // RIGHT WING — more features (three stacked cards)
            // ================================================================
            var rightWing = UiKit.Rect(_screenRoot, "RightWing", new Vector2(1, 0.5f),
                new Vector2(-80, 0), new Vector2(400, 520), new Vector2(1, 0.5f));

            UiKit.Kicker(rightWing, "AND MORE", new Vector2(0, 1),
                new Vector2(14, -4), new Vector2(380, 20), align: TextAnchor.MiddleLeft, size: 11);
            UiKit.Accent(rightWing, new Vector2(0, 1), new Vector2(14, -28), 32f);

            LoginFeatureCard(rightWing, 0, "surge",  "SKILL TREE",
                "Earn ember shards in battle. Unlock combat moves, defence " +
                "techniques, traversal abilities and ember powers.");
            LoginFeatureCard(rightWing, 1, "kunai",  "ARMOURY",
                "Collect blades, daggers, bows and bombs. Each weapon changes " +
                "your moveset, range and combo rhythm.");
            LoginFeatureCard(rightWing, 2, "skull",  "LORE CODEX",
                "Defeat an enemy to learn its story. Six lore entries, " +
                "feats of mastery, and the tale of the burning road.");

            // Version — bottom-right corner.
            UiKit.Label(_screenRoot, "v" + Application.version, 13, UiKit.Faint,
                new Vector2(1, 0), new Vector2(-40, 30), new Vector2(200, 18),
                align: TextAnchor.MiddleRight);
        }

        /// <summary>
        /// A feature highlight card for the login screen wings. Stacks vertically
        /// inside the parent: slot 0 starts below the kicker, each slot is 150px tall
        /// with a 10px gap. Contains an icon, a title, and a one-paragraph blurb.
        /// </summary>
        private static void LoginFeatureCard(RectTransform parent, int slot, string icon,
            string title, string blurb)
        {
            const float cardH = 148f, gap = 10f, topOffset = 44f;
            var y = -topOffset - slot * (cardH + gap);
            var rt = UiKit.Rect(parent, "Feature_" + icon, new Vector2(0, 1),
                new Vector2(0, y), new Vector2(400, cardH), new Vector2(0, 1));
            UiKit.Surface(rt, 0.42f);

            // Ember accent tick on the left — the house signature.
            UiKit.Img(UiKit.Rect(rt, "Tick", new Vector2(0, 1), new Vector2(0, -14),
                new Vector2(3, 22), new Vector2(0, 1)), UiKit.White, UiKit.Ember);

            // Icon glyph — small, ember-tinted, top-left.
            var iconRt = UiKit.Rect(rt, "Icon", new Vector2(0, 1),
                new Vector2(28, -16), new Vector2(36, 36));
            var iconImg = UiKit.Img(iconRt, UiKit.Icon(icon),
                new Color(UiKit.EmberBright.r, UiKit.EmberBright.g, UiKit.EmberBright.b, 0.8f));
            iconImg.raycastTarget = false;

            // Title — right of the icon.
            UiKit.Label(rt, title, 17, UiKit.Pale, new Vector2(0, 1),
                new Vector2(72, -18), new Vector2(310, 24),
                align: TextAnchor.MiddleLeft).characterSpacing = 3f;

            // Short separator under the title.
            UiKit.Accent(rt, new Vector2(0, 1), new Vector2(72, -48), 24f);

            // Blurb — wrapping body text.
            UiKit.Paragraph(rt, blurb, 13, UiKit.Dim, new Vector2(0, 1),
                new Vector2(16, -58), new Vector2(368, 80), TextAnchor.UpperLeft);
        }

        private void OnGoogleClicked()
        {
            if (_loginBusy) return;
            _loginBusy = true;
            SetLoginStatus("Signing in with Google…", UiKit.Dim);
            AuthManager.Instance?.SignInWithGoogle();
        }

        private void OnGuestClicked()
        {
            if (_loginBusy) return;
            _loginBusy = true;
            SetLoginStatus("Signing in…", UiKit.Dim);
            AuthManager.Instance?.SignInAsGuest();
        }

        private void OnLoginSuccess(string uid)
        {
            _loginBusy = false;
            // Unsubscribe — the login screen is done.
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged -= OnLoginSuccess;
                AuthManager.Instance.OnAuthError -= OnLoginError;
            }
            SetScreen(Screen.MenuRoot);
        }

        private void OnLoginError(string message)
        {
            _loginBusy = false;
            SetLoginStatus(message, UiKit.Blood);
        }

        private void SetLoginStatus(string text, Color color)
        {
            if (_loginStatus == null || _loginErrorCard == null) return;

            _loginStatus.text = text;
            _loginStatus.color = color;

            var hasText = !string.IsNullOrEmpty(text);
            var isError = color == UiKit.Blood;

            // Expand/collapse the error card.
            _loginErrorCard.sizeDelta = hasText ? new Vector2(440, isError ? 80 : 52) : Vector2.zero;

            // Ensure a CanvasGroup exists for fading.
            if (!_loginErrorCard.TryGetComponent<CanvasGroup>(out var cg))
                cg = _loginErrorCard.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = hasText ? 1f : 0f;

            // Rebuild the card's visuals: clear old surface/accent children, re-add.
            // (The status TMP_Text is always child 0 from BuildLogin.)
            for (var i = _loginErrorCard.childCount - 1; i >= 1; i--)
                Destroy(_loginErrorCard.GetChild(i).gameObject);

            if (hasText)
            {
                // Surface behind the text.
                var bg = UiKit.Stretch(_loginErrorCard, "ErrBg", Vector2.zero, Vector2.one);
                bg.SetAsFirstSibling(); // behind the text
                UiKit.Img(bg, null,
                    isError ? new Color(0.22f, 0.08f, 0.06f, 0.85f)
                            : new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.65f));
                UiKit.Hairline(bg, new Vector2(0, 1), isError ? 0.25f : 0.09f);
                UiKit.Hairline(bg, new Vector2(0, 0), 0.06f);

                // Ember accent bar on the left edge for errors — unmissable.
                if (isError)
                {
                    var accent = UiKit.Rect(_loginErrorCard, "ErrAccent", new Vector2(0, 0.5f),
                        new Vector2(0, 0), new Vector2(3, _loginErrorCard.sizeDelta.y - 8),
                        new Vector2(0, 0.5f));
                    UiKit.Img(accent, UiKit.White, UiKit.Ember);
                }
            }

            // Attention shake for errors — a short horizontal jitter.
            if (isError && Application.isPlaying)
                StartCoroutine(ShakeCard(_loginErrorCard));
        }

        private IEnumerator ShakeCard(RectTransform rt)
        {
            var origin = rt.anchoredPosition;
            var elapsed = 0f;
            const float duration = 0.35f;
            while (elapsed < duration && rt != null)
            {
                elapsed += Time.unscaledDeltaTime;
                var intensity = 8f * (1f - elapsed / duration);
                var offset = Mathf.Sin(elapsed * 55f) * intensity;
                rt.anchoredPosition = origin + new Vector2(offset, 0f);
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = origin;
        }

        /// <summary>One mode: a plate, a large name, two live lines, a hairline.</summary>
        /// <summary>
        /// One mode as a raised card: a real surface, an ember accent tick, a
        /// big faint index watermark for identity, a headline stat and a second
        /// line, and an OPEN affordance. Flat and hairline-based — the house
        /// language — but with enough weight and hierarchy to read as premium
        /// rather than as six identical dark rectangles.
        /// </summary>
        private void ModeCard(int index, string label, string sub, Vector2 pos, Vector2 size, System.Action go)
        {
            var rt = UiKit.Rect(_screenRoot, "Mode_" + label, new Vector2(0, 1), pos, size, new Vector2(0, 1));
            // The card body: a genuine translucent surface, not a whisper of white.
            var img = UiKit.Img(rt, null, new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.55f));
            img.raycastTarget = true;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.28f, 1.24f, 1.18f);   // warm lift on hover
            colors.pressedColor = new Color(1.5f, 1.4f, 1.25f);
            colors.fadeDuration = 0.12f;
            btn.colors = colors;
            btn.onClick.AddListener(() => { Sfx3D.Confirm(); go?.Invoke(); });
            rt.gameObject.AddComponent<UiKit.ButtonPunch>();

            // Top hairline, and an ember accent tick anchored to it — the signature.
            UiKit.Hairline(rt, new Vector2(0, 1), 0.14f);
            UiKit.Img(UiKit.Rect(rt, "Tick", new Vector2(0, 1), new Vector2(0, -18), new Vector2(3, 26),
                new Vector2(0, 1)), UiKit.White, UiKit.Ember);

            // A large, very faint index numeral in the far corner: curated, not busy.
            UiKit.Label(rt, index.ToString("00"), 46, new Color(UiKit.Pale.r, UiKit.Pale.g, UiKit.Pale.b, 0.06f),
                new Vector2(1, 1), new Vector2(-14, -8), new Vector2(90, 56), display: true,
                align: TextAnchor.UpperRight);

            // Title + a short accent line under it.
            UiKit.Label(rt, label, 25, UiKit.Pale, new Vector2(0, 1), new Vector2(18, -20),
                new Vector2(size.x - 40, 32), align: TextAnchor.MiddleLeft).characterSpacing = 3f;
            UiKit.Accent(rt, new Vector2(0, 1), new Vector2(19, -56), 28f);

            // The stat: the first line loud, the rest quiet — a clear hierarchy.
            var lines = (sub ?? "").Split('\n');
            UiKit.Label(rt, UiKit.Clean(lines.Length > 0 ? lines[0] : ""), 19, UiKit.Pale,
                new Vector2(0, 1), new Vector2(18, -76), new Vector2(size.x - 36, 26),
                align: TextAnchor.MiddleLeft);
            if (lines.Length > 1)
                UiKit.Label(rt, UiKit.Clean(lines[1]), 15, UiKit.Dim, new Vector2(0, 1),
                    new Vector2(18, -102), new Vector2(size.x - 36, 22), align: TextAnchor.MiddleLeft);

            // Bottom row: OPEN with a chevron, over a hairline.
            UiKit.Hairline(rt, new Vector2(0, 0), 0.09f).rectTransform.anchoredPosition = new Vector2(0, 40);
            UiKit.Kicker(rt, "OPEN", new Vector2(0, 0), new Vector2(18, 16), new Vector2(120, 16),
                color: UiKit.EmberBright, align: TextAnchor.MiddleLeft, size: 12);
            UiKit.Arrow(rt, new Vector2(1, 0), new Vector2(-18, 24), UiKit.EmberBright);
        }

        private void BuildCodex()
        {
            Dim(0.8f);
            BuildEmberLayer();
            UiKit.Label(_screenRoot, "LORE CODEX", 36, UiKit.Pale,
                new Vector2(0.5f, 1f), new Vector2(0, -56), new Vector2(700, 50), display: true);
            UiKit.Label(_screenRoot, $"{StoryMemory.LoreCount}/6 ENTRIES — defeat a foe to learn its story",
                18, UiKit.Dim, new Vector2(0.5f, 1f), new Vector2(0, -62), new Vector2(700, 26));

            // Feats strip along the bottom.
            for (var f = 0; f < Feats.All.Count; f++)
            {
                var feat = Feats.All[f];
                var has = Feats.Has(feat.id);
                var chip = UiKit.Rect(_screenRoot, "Feat_" + feat.id, new Vector2(0.5f, 0f),
                    new Vector2((f - 2.5f) * 200f, 130f), new Vector2(190, 64));
                UiKit.Img(chip, UiKit.PanelThin ?? UiKit.PanelSprite,
                    has ? new Color(0.32f, 0.18f, 0.12f) : new Color(0.08f, 0.085f, 0.11f), sliced: true);
                UiKit.Label(chip, has ? feat.title : "———", 13,
                    has ? UiKit.EmberBright : new Color(1, 1, 1, 0.25f),
                    new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(180, 20));
                UiKit.Paragraph(chip, feat.desc, 10, has ? UiKit.Dim : new Color(1, 1, 1, 0.18f),
                    new Vector2(0.5f, 0.5f), new Vector2(0, -16), new Vector2(178, 30))
                    .alignment = TextAlignmentOptions.Center;
            }

            UiKit.MakeButton(_screenRoot, "ARMS OF THE ROAD", new Vector2(1f, 1f),
                new Vector2(-160, -80), new Vector2(280, 50), () => SetScreen(Screen.Arms), 16);

            var kinds = (EnemyKind[])System.Enum.GetValues(typeof(EnemyKind));
            for (var i = 0; i < kinds.Length; i++)
            {
                var col = i % 3;
                var row = i / 3;
                var pos = new Vector2((col - 1) * 400f, 90f - row * 190f);
                var card = UiKit.Rect(_screenRoot, "Lore_" + kinds[i], new Vector2(0.5f, 0.5f),
                    pos, new Vector2(380, 185));
                var unlocked = StoryMemory.HasLore(kinds[i]);
                UiKit.Img(card, UiKit.PanelSprite,
                    unlocked ? UiKit.Panel : new Color(0.07f, 0.075f, 0.1f), sliced: true);
                if (!unlocked)
                {
                    UiKit.Label(card, "?", 54, new Color(1, 1, 1, 0.15f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(100, 90), display: true);
                    continue;
                }
                var (loreName, loreStory, loreTip) = StoryMemory.Lore(kinds[i]);
                UiKit.Label(card, loreName, 18, UiKit.EmberBright, new Vector2(0.5f, 1f),
                    new Vector2(0, -22), new Vector2(360, 26), display: true);
                UiKit.Paragraph(card, loreStory, 14, new Color(0.82f, 0.84f, 0.86f),
                    new Vector2(0.5f, 1f), new Vector2(0, -44), new Vector2(350, 70));
                UiKit.Paragraph(card, loreTip, 13, UiKit.Ember,
                    new Vector2(0.5f, 0f), new Vector2(0, 44), new Vector2(350, 44));
            }
            BackButton();
        }

        private static string FinishLine()
        {
            var f = BladeFinish.Current;
            var nextLock = "";
            foreach (var other in BladeFinish.All)
                if (!BladeFinish.IsUnlocked(other))
                {
                    nextLock = $"   (next at ★{other.starsRequired})";
                    break;
                }
            return $"FINISH — {f.name}{nextLock}";
        }

        private static string WeaponLine()
        {
            var w = Loadout.Current;
            if (w == null) return "WEAPON — NONE";
            var locked = 0;
            foreach (var other in Loadout.All)
                if (!Loadout.IsUnlocked(other)) locked++;
            // Archetype tag up front: the roster is no longer all swords, and the
            // family tells you how it plays before the name does.
            return $"{ArchetypeLabel(w.archetype)} — {w.displayName}"
                   + (locked > 0 ? $"   ({locked} LOCKED)" : "   ↻");
        }

        /// <summary>
        /// Display name for an enemy's weapon — used on the boss intro card, so a
        /// boss announces what it is holding as well as who it is.
        /// </summary>
        public static string WeaponLabel(EnemyWeapon w) => w switch
        {
            EnemyWeapon.Daggers => "TWIN KNIVES",
            EnemyWeapon.Sword => "BLADE",
            EnemyWeapon.Axe => "GREATAXE",
            EnemyWeapon.Spear => "PIKE",
            EnemyWeapon.Crossbow => "CROSSBOW",
            EnemyWeapon.Claws => "CLAWS",
            EnemyWeapon.Bomb => "POWDER CHARGE",
            _ => "",
        };

        /// <summary>Glyph name in UiKit.Icon for an enemy weapon.</summary>
        public static string WeaponIcon(EnemyWeapon w) => w switch
        {
            EnemyWeapon.Daggers => "kunai",
            EnemyWeapon.Axe => "axe",
            EnemyWeapon.Spear => "spear",
            EnemyWeapon.Crossbow => "bow",
            EnemyWeapon.Claws => "claws",
            EnemyWeapon.Bomb => "bomb",
            _ => "sword",
        };

        /// <summary>Short family label for the weapon cycle button.</summary>
        private static string ArchetypeLabel(WeaponArchetype a) => a switch
        {
            WeaponArchetype.Daggers => "DAGGERS",
            WeaponArchetype.Thrown => "BOMB",
            WeaponArchetype.Ranged => "BOW",
            _ => "BLADE",
        };

        /// <summary>Column order for the skill screen.</summary>
        private static readonly string[] SkillBranches =
            { "COMBAT", "DEFENSE", "EMBER", "TRAVERSAL" };

        /// <summary>
        /// The armoury: one card per weapon with its glyph, family, blurb and
        /// headline numbers. Replaces the old cycle button — with four families
        /// that play differently, you need to see what you are choosing between.
        /// </summary>
        private void BuildWeaponSelect()
        {
            Dim(0.85f);
            BuildEmberLayer();
            ScreenHeader("THE ARMOURY", "WEAPONS");
            UiKit.Label(_screenRoot, "WEAPONS UNLOCK AS THE STORY OPENS UP", 11, UiKit.Dim,
                new Vector2(1f, 1f), new Vector2(-104, -86), new Vector2(500, 18),
                align: TextAnchor.MiddleRight).characterSpacing = 3f;

            var all = Loadout.All;
            var current = Loadout.Current;
            for (var i = 0; i < all.Length; i++)
            {
                var w = all[i];
                var col = i % 3;
                var row = i / 3;
                var pos = new Vector2((col - 1) * 400f, 60f - row * 230f);
                var card = UiKit.Rect(_screenRoot, "Wpn_" + w.id, new Vector2(0.5f, 0.5f),
                    pos, new Vector2(380, 214));
                var unlocked = Loadout.IsUnlocked(w);
                var equipped = current != null && current.id == w.id;
                var img = UiKit.Img(card, UiKit.PanelSprite,
                    equipped ? new Color(0.22f, 0.13f, 0.10f)
                    : unlocked ? new Color(0.13f, 0.135f, 0.17f)
                    : new Color(0.085f, 0.09f, 0.115f), sliced: true);

                // Prop preview: the same glyph language the HUD and boss cards use.
                // Sits in its own top-left column so the blurb can run full width.
                var iconRt = UiKit.Rect(card, "Preview", new Vector2(0f, 1f),
                    new Vector2(74f, -52f), new Vector2(58f, 58f));
                UiKit.Img(iconRt, UiKit.Icon(ArchetypeIcon(w.archetype)),
                    unlocked ? new Color(0.96f, 0.95f, 0.92f, 0.95f) : new Color(1, 1, 1, 0.18f));

                UiKit.Label(card, w.displayName, 19,
                    unlocked ? UiKit.EmberBright : new Color(1, 1, 1, 0.3f),
                    new Vector2(0.5f, 1f), new Vector2(44, -34), new Vector2(266, 26), display: true);
                UiKit.Label(card, $"{ArchetypeLabel(w.archetype)}  ·  {CleaveLabel(w.cleaveStyle)}"
                                  + $"  ·  {w.strikeChainLength}-HIT", 13, UiKit.Sen,
                    new Vector2(0.5f, 1f), new Vector2(44, -60), new Vector2(266, 20));

                if (unlocked)
                {
                    UiKit.Paragraph(card, w.blurb, 14, new Color(0.82f, 0.84f, 0.86f),
                        new Vector2(0.5f, 1f), new Vector2(0, -114), new Vector2(336, 60));
                    UiKit.Label(card, equipped ? "EQUIPPED" : "TAP TO EQUIP", 14,
                        equipped ? UiKit.EmberBright : UiKit.Dim,
                        new Vector2(0.5f, 0f), new Vector2(0, 18), new Vector2(300, 22));
                    if (!equipped)
                    {
                        img.raycastTarget = true;
                        var btn = card.gameObject.AddComponent<Button>();
                        btn.targetGraphic = img;
                        var pick = w;
                        btn.onClick.AddListener(() =>
                        {
                            Loadout.Select(pick);
                            Sfx3D.Confirm();
                            SetScreen(Screen.Weapons); // rebuild to move the highlight
                        });
                    }
                }
                else
                {
                    UiKit.Label(card, $"LOCKED — CLEAR LEVEL {w.unlockLevel}", 15,
                        new Color(1, 1, 1, 0.3f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, -20), new Vector2(340, 24));
                }
            }
            BackButton();
        }

        /// <summary>
        /// "Arms of the Road": the reference page — every weapon Renzo can carry
        /// and every kind of thing that carries one back.
        /// </summary>
        private void BuildArms()
        {
            Dim(0.85f);
            BuildEmberLayer();
            UiKit.Label(_screenRoot, "ARMS OF THE ROAD", 34, UiKit.Pale,
                new Vector2(0.5f, 1f), new Vector2(0, -48), new Vector2(800, 46), display: true);

            UiKit.Label(_screenRoot, "YOUR KIT", 16, UiKit.Ember, new Vector2(0f, 1f),
                new Vector2(210, -96), new Vector2(300, 22), align: TextAnchor.MiddleLeft);
            var all = Loadout.All;
            for (var i = 0; i < all.Length; i++)
            {
                var w = all[i];
                var row = UiKit.Rect(_screenRoot, "Arm_" + w.id, new Vector2(0f, 1f),
                    new Vector2(330, -134 - i * 46), new Vector2(560, 42));
                var icon = UiKit.Rect(row, "i", new Vector2(0f, 0.5f),
                    new Vector2(24, 0), new Vector2(30, 30));
                UiKit.Img(icon, UiKit.Icon(ArchetypeIcon(w.archetype)),
                    Loadout.IsUnlocked(w) ? UiKit.Pale : new Color(1, 1, 1, 0.2f));
                UiKit.Label(row, Loadout.IsUnlocked(w) ? w.displayName : "— LOCKED —", 15,
                    Loadout.IsUnlocked(w) ? UiKit.EmberBright : new Color(1, 1, 1, 0.25f),
                    new Vector2(0f, 0.5f), new Vector2(190, 8), new Vector2(300, 20),
                    align: TextAnchor.MiddleLeft);
                UiKit.Label(row, $"{ArchetypeLabel(w.archetype)} · {CleaveLabel(w.cleaveStyle)}",
                    12, UiKit.Dim, new Vector2(0f, 0.5f), new Vector2(190, -10),
                    new Vector2(300, 18), align: TextAnchor.MiddleLeft);
            }

            UiKit.Label(_screenRoot, "WHAT WALKS THE ROAD", 16, UiKit.Ember, new Vector2(1f, 1f),
                new Vector2(-470, -96), new Vector2(340, 22), align: TextAnchor.MiddleLeft);
            var kinds = (EnemyKind[])System.Enum.GetValues(typeof(EnemyKind));
            for (var i = 0; i < kinds.Length; i++)
            {
                var k = kinds[i];
                var row = UiKit.Rect(_screenRoot, "Foe_" + k, new Vector2(1f, 1f),
                    new Vector2(-330, -134 - i * 42), new Vector2(560, 38));
                var known = StoryMemory.HasLore(k);
                var icon = UiKit.Rect(row, "i", new Vector2(0f, 0.5f),
                    new Vector2(24, 0), new Vector2(28, 28));
                UiKit.Img(icon, UiKit.Icon(WeaponIcon(KindWeapon(k))),
                    known ? UiKit.Pale : new Color(1, 1, 1, 0.18f));
                UiKit.Label(row, known ? KindName(k) : "— UNKNOWN —", 15,
                    known ? UiKit.Pale : new Color(1, 1, 1, 0.22f),
                    new Vector2(0f, 0.5f), new Vector2(190, 7), new Vector2(300, 20),
                    align: TextAnchor.MiddleLeft);
                UiKit.Label(row, known ? WeaponLabel(KindWeapon(k)) : "", 12, UiKit.Dim,
                    new Vector2(0f, 0.5f), new Vector2(190, -10), new Vector2(300, 18),
                    align: TextAnchor.MiddleLeft);
            }
            BackButton();
        }

        /// <summary>Weapon each kind fights with — mirrors the prefab assignments.</summary>
        private static EnemyWeapon KindWeapon(EnemyKind k) => k switch
        {
            EnemyKind.Bandit => EnemyWeapon.Daggers,
            EnemyKind.Ranged => EnemyWeapon.Crossbow,
            EnemyKind.Chief => EnemyWeapon.Axe,
            EnemyKind.Shade => EnemyWeapon.Claws,
            EnemyKind.RaiderAxe => EnemyWeapon.Axe,
            EnemyKind.PikeGuard => EnemyWeapon.Spear,
            EnemyKind.Bomber => EnemyWeapon.Bomb,
            _ => EnemyWeapon.Sword,
        };

        private static string KindName(EnemyKind k) => k switch
        {
            EnemyKind.Bandit => "RAIDER",
            EnemyKind.Ranged => "WEAVER",
            EnemyKind.Chief => "GORO",
            EnemyKind.Shade => "SHADE",
            EnemyKind.Kagachi => "KAGACHI",
            EnemyKind.Jin => "JIN KUROGANE",
            EnemyKind.RaiderAxe => "AXE RAIDER",
            EnemyKind.PikeGuard => "PIKE GUARD",
            _ => "BOMBER",
        };

        /// <summary>Glyph for a hero weapon family.</summary>
        private static string ArchetypeIcon(WeaponArchetype a) => a switch
        {
            WeaponArchetype.Daggers => "kunai",
            WeaponArchetype.Thrown => "bomb",
            WeaponArchetype.Ranged => "bow",
            _ => "sword",
        };

        private static string CleaveLabel(CleaveStyle c) => c switch
        {
            CleaveStyle.Spin => "SPIN",
            CleaveStyle.Ground => "GROUND",
            CleaveStyle.FanShot => "FAN SHOT",
            _ => "SLASH",
        };

        private void BuildSkills()
        {
            Dim(0.8f);
            BuildEmberLayer();
            ScreenHeader("SKILLS", "EMBER SKILLS");
            UiKit.Label(_screenRoot, $"{SkillTree.Shards} SHARDS TO SPEND", 12, UiKit.EmberBright,
                new Vector2(1f, 1f), new Vector2(-104, -86), new Vector2(400, 18),
                align: TextAnchor.MiddleRight).characterSpacing = 3f;

            var byBranch = new Dictionary<string, int>();
            foreach (var node in SkillTree.Nodes)
            {
                if (!byBranch.ContainsKey(node.branch)) byBranch[node.branch] = 0;
                var row = byBranch[node.branch]++;
                // Four branches now, so columns come from the order list rather
                // than a hardcoded ternary that collapsed anything new onto EMBER.
                var colIdx = System.Array.IndexOf(SkillBranches, node.branch);
                if (colIdx < 0) colIdx = SkillBranches.Length - 1;
                var pos = new Vector2((colIdx - (SkillBranches.Length - 1) * 0.5f) * 318f,
                    90f - row * 140f);

                if (row == 0)
                    UiKit.Label(_screenRoot, node.branch, 19, UiKit.Ember,
                        new Vector2(0.5f, 0.5f), pos + new Vector2(0, 82), new Vector2(300, 26));

                var card = UiKit.Rect(_screenRoot, "Skill_" + node.id, new Vector2(0.5f, 0.5f),
                    pos, new Vector2(300, 118));
                var owned = SkillTree.Has(node.id);
                var img = UiKit.Img(card, UiKit.PanelSprite,
                    owned ? new Color(0.32f, 0.18f, 0.12f) : UiKit.Panel, sliced: true);
                UiKit.Label(card, node.title, 20, owned ? UiKit.EmberBright : UiKit.Pale,
                    new Vector2(0.5f, 1f), new Vector2(0, -22), new Vector2(330, 26), display: true);
                var descText = UiKit.Paragraph(card, node.desc, 15, UiKit.Dim,
                    new Vector2(0.5f, 0.5f), new Vector2(0, -6), new Vector2(320, 40));
                descText.alignment = TextAlignmentOptions.Center;
                if (owned)
                {
                    UiKit.Label(card, "LEARNED", 15, UiKit.EmberBright,
                        new Vector2(0.5f, 0f), new Vector2(0, 16), new Vector2(200, 22));
                }
                else
                {
                    var n = node;
                    img.raycastTarget = true;
                    var btn = card.gameObject.AddComponent<Button>();
                    btn.targetGraphic = img;
                    btn.interactable = SkillTree.Shards >= node.cost;
                    btn.onClick.AddListener(() =>
                    {
                        if (SkillTree.TryBuy(n)) { Sfx3D.Confirm(); SetScreen(Screen.Skills); }
                        else Sfx3D.Error();
                    });
                    UiKit.Label(card, $"{node.cost} SHARDS", 11,
                        SkillTree.Shards >= node.cost ? UiKit.EmberBright : UiKit.Dim,
                        new Vector2(0.5f, 0f), new Vector2(0, 16), new Vector2(200, 22));
                }
            }
            BackButton();
        }

        private int _chapter = 1;

        /// <summary>
        /// Ten chapters in three acts, as a grid. A hundred missions do not fit
        /// on a screen and should not: the chapter is the unit the player
        /// thinks in, and the journey reads left to right across the acts.
        /// </summary>
        private void BuildStorySelect()
        {
            BuildEmberLayer();
            ScreenHeader("STORY", "THE ROAD FROM YORUNE");

            var chapters = Campaign.Campaign.Chapters;
            var unlockedId = Session.StoryUnlocked;
            const float cardW = 250f, cardH = 176f, gapX = 16f, gapY = 16f;
            const int perRow = 5;
            var x0 = -(perRow - 1) * 0.5f * (cardW + gapX);
            for (var i = 0; i < chapters.Length; i++)
            {
                var ch = chapters[i];
                var row = i / perRow;
                var col = i % perRow;
                var rt = UiKit.Rect(_screenRoot, "Chapter" + ch.number, new Vector2(0.5f, 1f),
                    new Vector2(x0 + col * (cardW + gapX), -140 - row * (cardH + gapY)),
                    new Vector2(cardW, cardH), new Vector2(0.5f, 1f));
                var open = ch.firstMission <= unlockedId;
                var cleared = 0;
                var stars = 0;
                for (var id = ch.firstMission; id <= ch.lastMission; id++)
                {
                    if (Session.Stars(id) > 0) cleared++;
                    stars += Session.Stars(id);
                }
                var img = UiKit.Img(rt, null, new Color(1, 1, 1, open ? 0.035f : 0.012f));
                img.raycastTarget = open;
                if (open)
                {
                    var n = ch.number;
                    var btn = rt.gameObject.AddComponent<Button>();
                    btn.targetGraphic = img;
                    var colors = btn.colors; colors.highlightedColor = new Color(1, 1, 1, 0.08f) * 4f;
                    colors.pressedColor = new Color(1, 1, 1, 0.12f) * 6f; btn.colors = colors;
                    btn.onClick.AddListener(() => { Sfx3D.Confirm(); _chapter = n; SetScreen(Screen.Chapter); });
                }
                UiKit.Kicker(rt, $"ACT {ToRoman(ch.act)}  ·  CHAPTER {ch.number}", new Vector2(0, 1),
                    new Vector2(12, -10), new Vector2(cardW - 24, 16), color: open ? UiKit.Ember : UiKit.Faint,
                    align: TextAnchor.MiddleLeft);
                // Two lines if the name needs them, shrunk if two are not enough:
                // "ASHES OF YORUNE" ran straight into the next card's LOCKED.
                var chName = UiKit.Label(rt, open ? ch.name : "LOCKED", 17, open ? UiKit.Pale : UiKit.Faint,
                    new Vector2(0, 1), new Vector2(12, -30), new Vector2(cardW - 24, 52), display: true,
                    align: TextAnchor.UpperLeft);
                chName.characterSpacing = 2f;
                chName.enableWordWrapping = true;
                chName.GetComponent<FitText>().fitHeight = true;
                UiKit.Paragraph(rt, open ? ch.theme : "Finish the chapter before it.", 12,
                    open ? UiKit.Dim : UiKit.Faint, new Vector2(0, 1), new Vector2(12, -84),
                    new Vector2(cardW - 24, 34), TextAnchor.UpperLeft);
                UiKit.Kicker(rt, ch.region.ToString().ToUpperInvariant(), new Vector2(0, 1),
                    new Vector2(12, -124), new Vector2(cardW - 24, 14), color: UiKit.Faint,
                    align: TextAnchor.MiddleLeft);
                UiKit.Label(rt, open ? $"{cleared}/10  ·  {stars} STARS" : "", 11, UiKit.Dim, new Vector2(0, 1),
                    new Vector2(12, -146), new Vector2(cardW - 24, 16), align: TextAnchor.MiddleLeft)
                    .characterSpacing = 2f;
                UiKit.Hairline(rt, new Vector2(0, 0), 0.06f);
            }
            BackButton();
        }

        /// <summary>One chapter's ten missions, in two columns of five.</summary>
        private void BuildChapterSelect()
        {
            BuildEmberLayer();
            var ch = Campaign.Campaign.ChapterOf(Mathf.Clamp(_chapter, 1, 10) * 10 - 9);
            // The chapter is the title; the act and its theme are the kicker.
            ScreenHeader($"{Campaign.Campaign.ActNames[ch.act - 1]}  ·  CHAPTER {ch.number}  ·  {ch.theme.ToUpperInvariant()}", ch.name);
            const float colW = 560f;
            for (var c = 0; c < 2; c++)
            {
                var col = UiKit.Rect(_screenRoot, "Col" + c, new Vector2(0.5f, 1f),
                    new Vector2((c - 0.5f) * (colW + 24f), -132), new Vector2(colW, 480), new Vector2(0.5f, 1f));
                var y = -6f;
                for (var i = 0; i < 5; i++)
                {
                    var id = ch.firstMission + c * 5 + i;
                    var level = System.Array.Find(Session.Story, l => l.id == id);
                    if (level == null) continue;
                    MissionRow(col, level, y, colW);
                    y -= 78f;
                }
            }
            BackButton(() => SetScreen(Screen.Story));
        }

        private void MissionRow(RectTransform col, LevelDef level, float y, float w)
        {
            var unlocked = level.id <= Session.StoryUnlocked;
            var stars = Session.Stars(level.id);
            var rt = UiKit.Rect(col, "Level" + level.id, new Vector2(0, 1), new Vector2(0, y),
                new Vector2(w, 72), new Vector2(0, 1));
            var img = UiKit.Img(rt, null, new Color(1, 1, 1, unlocked ? 0.025f : 0.0f));
            img.raycastTarget = unlocked;
            if (unlocked)
            {
                var idx = System.Array.IndexOf(Session.Story, level);
                var btn = rt.gameObject.AddComponent<Button>();
                btn.targetGraphic = img;
                var colors = btn.colors; colors.highlightedColor = new Color(1, 1, 1, 0.08f) * 4f;
                colors.pressedColor = new Color(1, 1, 1, 0.12f) * 6f; btn.colors = colors;
                btn.onClick.AddListener(() => { Sfx3D.Confirm(); _gm.LaunchStory(idx); });
            }
            UiKit.Label(rt, level.id.ToString("00"), 20, unlocked ? UiKit.Ember : UiKit.Faint,
                new Vector2(0, 1), new Vector2(8, -14), new Vector2(40, 26), display: true,
                align: TextAnchor.MiddleLeft);
            UiKit.Label(rt, unlocked ? level.name : "LOCKED", 15, unlocked ? UiKit.Pale : UiKit.Faint,
                new Vector2(0, 1), new Vector2(54, -12), new Vector2(w - 170, 20), align: TextAnchor.MiddleLeft)
                .characterSpacing = 2f;
            // One line, ending before the stars and the MASTERED/CLEARED badge
            // (which start 160 px from the right edge): the old 64-character cut
            // wrapped onto a second line and ran under the badge.
            var desc = unlocked ? level.story : "Clear the previous mission.";
            var descText = UiKit.Paragraph(rt, desc, 12, unlocked ? UiKit.Dim : UiKit.Faint,
                new Vector2(0, 1), new Vector2(54, -34), new Vector2(w - 230, 20), TextAnchor.UpperLeft);
            descText.enableWordWrapping = false;
            // Body copy never shrinks; it ends in an ellipsis at the box edge.
            descText.GetComponent<FitText>().minScale = 1f;
            for (var i = 0; i < 3; i++)
            {
                var sRt = UiKit.Rect(rt, "star", new Vector2(1, 1), new Vector2(-88 + i * 22f, -18),
                    new Vector2(15, 15));
                UiKit.Img(sRt, i < stars ? UiKit.Star : UiKit.StarOutline,
                    i < stars ? UiKit.EmberBright : new Color(1, 1, 1, unlocked ? 0.18f : 0.05f));
            }
            var state = !unlocked ? "" : stars >= 3 ? "MASTERED" : stars > 0 ? "CLEARED" : "NEW";
            UiKit.Label(rt, state, 10, stars > 0 ? UiKit.Dim : UiKit.Ember, new Vector2(1, 1),
                new Vector2(-66, -42), new Vector2(90, 14), align: TextAnchor.MiddleRight)
                .characterSpacing = 3f;
            UiKit.Hairline(rt, new Vector2(0, 0), 0.06f);
        }

        private static string ToRoman(int n) => n switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", _ => n.ToString() };

        /// <summary>Kicker + title, top-left, on every secondary screen.</summary>
        private void ScreenHeader(string kicker, string title)
        {
            UiKit.Kicker(_screenRoot, kicker, new Vector2(0, 1), new Vector2(104, -52),
                new Vector2(600, 18), align: TextAnchor.MiddleLeft);
            UiKit.Label(_screenRoot, title, 34, UiKit.Pale, new Vector2(0, 1), new Vector2(100, -86),
                new Vector2(900, 44), display: true, align: TextAnchor.MiddleLeft);
            UiKit.Accent(_screenRoot, new Vector2(0, 1), new Vector2(122, -114), 36);
        }

        private void BuildFightSelect()
        {
            BuildEmberLayer();
            ScreenHeader("DUELS", "CHOOSE YOUR OPPONENT");
            UiKit.Label(_screenRoot, "One life. Full strength. No mercy.", 14, UiKit.Dim,
                new Vector2(0, 1), new Vector2(104, -132), new Vector2(700, 20), align: TextAnchor.MiddleLeft);

            // The opponents as a card grid, the same language as the home screen:
            // a raised surface, an ember tick, a faint index, the name, the
            // epithet and philosophy, and a FIGHT / WON / LOCKED foot.
            // Left edge on the header's, right edge on the screen margin; three
            // rows of 148 with 14 between end at 630, clear of BACK (649+).
            const float x0 = 104f, cardW = (1496f - x0 - 2f * 24f) / 3f, cardH = 148f, gapX = 24f, gapY = 14f;
            const int perRow = 3;
            // In the order the story introduces them, so the locked cards read
            // as the road ahead.
            var order = Session.DuelsInStoryOrder;
            for (var slot = 0; slot < order.Length; slot++)
            {
                var col = slot % perRow;
                var row = slot / perRow;
                DuelCard(System.Array.IndexOf(Session.Duels, order[slot]), slot,
                    new Vector2(x0 + col * (cardW + gapX), -158f - row * (cardH + gapY)),
                    new Vector2(cardW, cardH));
            }
            BackButton();
        }

        /// <summary>One opponent as a card, matching the home grid's language.</summary>
        private void DuelCard(int i, int slot, Vector2 pos, Vector2 size)
        {
            var duel = Session.Duels[i];
            var unlocked = Session.IsDuelUnlocked(duel);
            var won = Session.DuelWon(duel.id);
            var rt = UiKit.Rect(_screenRoot, "Duel" + duel.id, new Vector2(0, 1), pos, size, new Vector2(0, 1));
            var img = UiKit.Img(rt, null, new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, unlocked ? 0.55f : 0.28f));
            img.raycastTarget = unlocked;
            if (unlocked)
            {
                var idx = i;
                var btn = rt.gameObject.AddComponent<Button>();
                btn.targetGraphic = img;
                var colors = btn.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.28f, 1.24f, 1.18f);
                colors.pressedColor = new Color(1.5f, 1.4f, 1.25f);
                colors.fadeDuration = 0.12f;
                btn.colors = colors;
                btn.onClick.AddListener(() => { Sfx3D.Confirm(); _gm.LaunchDuel(idx); });
                rt.gameObject.AddComponent<UiKit.ButtonPunch>();
            }

            UiKit.Hairline(rt, new Vector2(0, 1), unlocked ? 0.14f : 0.06f);
            UiKit.Img(UiKit.Rect(rt, "Tick", new Vector2(0, 1), new Vector2(0, -16), new Vector2(3, 24),
                new Vector2(0, 1)), UiKit.White, unlocked ? UiKit.Ember : UiKit.Faint);
            UiKit.Label(rt, (slot + 1).ToString("00"), 42,
                new Color(UiKit.Pale.r, UiKit.Pale.g, UiKit.Pale.b, unlocked ? 0.06f : 0.03f),
                new Vector2(1, 1), new Vector2(-14, -8), new Vector2(84, 52), display: true,
                align: TextAnchor.UpperRight);

            // A locked opponent still shows their name, faintly — the roster is
            // the promise — with the mission where the story introduces them.
            var met = duel.storyMission >= 1 && duel.storyMission <= Session.Story.Length
                ? Session.Story[duel.storyMission - 1] : null;
            var hint = met == null ? "Meet them in the story to unlock"
                : $"Meet them in mission {duel.storyMission:00} · {met.name}";
            UiKit.Label(rt, duel.name, 22, unlocked ? UiKit.Pale : UiKit.Faint,
                new Vector2(0, 1), new Vector2(18, -18), new Vector2(size.x - 40, 28), display: true,
                align: TextAnchor.MiddleLeft).characterSpacing = 2f;
            UiKit.Accent(rt, new Vector2(0, 1), new Vector2(19, -50), unlocked ? 26f : 14f);
            UiKit.Label(rt, unlocked ? duel.title : hint, 11,
                unlocked ? UiKit.Dim : UiKit.Faint, new Vector2(0, 1), new Vector2(18, -62),
                new Vector2(size.x - 34, 16), align: TextAnchor.MiddleLeft).characterSpacing = 2f;
            if (unlocked && !string.IsNullOrEmpty(duel.philosophy))
                UiKit.Label(rt, duel.philosophy, 11, UiKit.Faint, new Vector2(0, 1),
                    new Vector2(18, -82), new Vector2(size.x - 34, 16), align: TextAnchor.MiddleLeft)
                    .characterSpacing = 1f;

            UiKit.Hairline(rt, new Vector2(0, 0), unlocked ? 0.09f : 0.05f).rectTransform.anchoredPosition = new Vector2(0, 36);
            var foot = won ? "WON" : unlocked ? "FIGHT" : "LOCKED";
            UiKit.Kicker(rt, foot, new Vector2(0, 0), new Vector2(18, 14), new Vector2(140, 16),
                color: won ? UiKit.Ember : unlocked ? UiKit.EmberBright : UiKit.Faint,
                align: TextAnchor.MiddleLeft, size: 12);
            if (unlocked) UiKit.Arrow(rt, new Vector2(1, 0), new Vector2(-18, 22), won ? UiKit.Ember : UiKit.EmberBright);
        }

        private void BuildBio()
        {
            Dim(0.8f);
            BuildEmberLayer();
            UiKit.Label(_screenRoot, "RENZO", 44, UiKit.EmberBright,
                new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(600, 60), display: true);
            UiKit.Label(_screenRoot, "THE EMBER LANTERN", 18, UiKit.Ember,
                new Vector2(0.5f, 1f), new Vector2(0, -116), new Vector2(600, 26));

            var panel = UiKit.Rect(_screenRoot, "BioPanel", new Vector2(0.5f, 0.5f),
                new Vector2(0, -30), new Vector2(880, 380));
            UiKit.Img(panel, UiKit.PanelSprite, new Color(0.09f, 0.095f, 0.13f, 0.95f), sliced: true);
            UiKit.Paragraph(panel,
                "Renzo is the last lantern-bearer of the Emberline — the old road of flame-keepers " +
                "who carried fire across the rooftops of Yorune, guiding traders home through the " +
                "dark. The lantern on his belt is his family's heirloom: a flame that has not gone " +
                "out in two hundred years.\n\n" +
                "When the raiders came for the lantern oil, they found a guard instead — a quiet " +
                "young man with a borrowed sword and nothing left to lose. The Ember Lantern " +
                "answers him now. It flares when he fights. It gutters when he doubts.\n\n" +
                "They say the flame draws the dead as surely as it draws the living. Somewhere in " +
                "Ashfen marsh, something enormous has begun collecting lanterns — and Renzo's is " +
                "the oldest of them all.",
                19, new Color(0.85f, 0.86f, 0.88f),
                new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(800, 330));
            BackButton();
        }

        /// <summary>
        /// March briefing: the record book, the modifier wager, and the way in.
        /// Modifiers are chosen here rather than mid-run because the score
        /// multiplier they buy has to be fixed before the run that earns it.
        /// </summary>
        private void BuildMarchBriefing()
        {
            Dim(0.88f);
            BuildEmberLayer();
            ScreenHeader("THE MARCH", "THE ROAD NORTH");
            UiKit.Label(_screenRoot, "SEVEN COUNTRIES. NO TWO MARCHES THE SAME.", 11, UiKit.Dim,
                new Vector2(1f, 1f), new Vector2(-104, -86), new Vector2(600, 18),
                align: TextAnchor.MiddleRight).characterSpacing = 3f;

            // Record book.
            var recs = $"BEST {Endless.RunStats.BestScore} PTS   ·   DEPTH {Endless.RunStats.BestDepth}"
                       + $"   ·   {Endless.RunStats.TimeText(Endless.RunStats.BestTime)}"
                       + $"   ·   {Endless.RunStats.BestKills} KILLS"
                       + $"   ·   ×{Endless.RunStats.BestComboEver} THREAD";
            UiKit.Label(_screenRoot, recs, 12, UiKit.Ember,
                new Vector2(0, 1f), new Vector2(104, -134), new Vector2(1000, 18),
                align: TextAnchor.MiddleLeft).characterSpacing = 2f;
            UiKit.Label(_screenRoot,
                $"{Endless.RunStats.TotalRuns} MARCHES   ·   {Endless.RunStats.TotalKills} DEAD"
                + $"   ·   ¤ {Core.Wallet.Ryo} RYO",
                11, UiKit.Faint, new Vector2(0, 1f), new Vector2(104, -152), new Vector2(1000, 16),
                align: TextAnchor.MiddleLeft);

            // Modifier grid: four columns, two rows.
            var all = Endless.RunModifiers.All;
            for (var i = 0; i < all.Length; i++)
            {
                var d = all[i];
                var col = i % 4;
                var row = i / 4;
                var pos = new Vector2((col - 1.5f) * 282f, 30f - row * 148f);
                var card = UiKit.Rect(_screenRoot, "Mod_" + d.Mod, new Vector2(0.5f, 0.5f),
                    pos, new Vector2(270, 136));
                var on = Endless.RunModifiers.IsSelected(d.Mod);
                var img = UiKit.Img(card, UiKit.PanelSprite,
                    on ? new Color(0.24f, 0.14f, 0.10f) : new Color(0.12f, 0.125f, 0.155f),
                    sliced: true);
                img.raycastTarget = true;

                UiKit.Label(card, d.Name, 17, on ? UiKit.EmberBright : UiKit.Pale,
                    new Vector2(0.5f, 1f), new Vector2(0, -24), new Vector2(258, 22), display: true);
                UiKit.Paragraph(card, d.Blurb, 13,
                    on ? new Color(0.86f, 0.84f, 0.8f) : UiKit.Dim,
                    new Vector2(0.5f, 1f), new Vector2(0, -68), new Vector2(250, 52));
                UiKit.Label(card, $"+{Mathf.RoundToInt(d.ScoreBonus * 100f)}% SCORE", 13,
                    on ? UiKit.Ember : UiKit.Sen,
                    new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(258, 20));

                var btn = card.gameObject.AddComponent<Button>();
                btn.targetGraphic = img;
                var mod = d.Mod;
                btn.onClick.AddListener(() =>
                {
                    Endless.RunModifiers.Toggle(mod);
                    Sfx3D.Ui();
                    SetScreen(Screen.March); // rebuild so the wager line updates
                });
            }

            var mul = Endless.RunModifiers.ScoreMultiplier(Endless.RunModifiers.Selected);
            UiKit.Label(_screenRoot, $"WAGER  ×{mul:0.00}", 24, UiKit.EmberBright,
                new Vector2(0.5f, 0f), new Vector2(0, 148), new Vector2(600, 30), display: true);
            UiKit.Label(_screenRoot, Endless.RunModifiers.Describe(Endless.RunModifiers.Selected),
                14, UiKit.Sen, new Vector2(0.5f, 0f), new Vector2(0, 124), new Vector2(1000, 20));

            UiKit.MakeButton(_screenRoot, "MARCH", new Vector2(0.5f, 0f), new Vector2(-150, 56),
                new Vector2(260, 62), () => { Sfx3D.Confirm(); _gm.LaunchEndless(); }, 22);
            UiKit.MakeButton(_screenRoot, "THE FORGE", new Vector2(0.5f, 0f), new Vector2(150, 56),
                new Vector2(260, 62), () => { Sfx3D.Ui(); SetScreen(Screen.Forge); }, 20);
            BackButton();
        }

        /// <summary>
        /// The Forge: what Ryo is for. Weapon upgrade tracks on the left, cloth
        /// dyes on the right — one screen, because two half-empty shops read as
        /// padding rather than depth.
        /// </summary>
        private void BuildForge()
        {
            Dim(0.88f);
            BuildEmberLayer();
            ScreenHeader("THE FORGE", "UPGRADES AND CLOTH");
            UiKit.Label(_screenRoot, $"{Core.Wallet.Ryo:N0} RYO", 12, UiKit.EmberBright,
                new Vector2(1f, 1f), new Vector2(-104, -86), new Vector2(400, 18),
                align: TextAnchor.MiddleRight).characterSpacing = 3f;

            var w = Loadout.Current;
            var wid = w != null ? w.id : "katana";
            UiKit.Label(_screenRoot, w != null ? w.displayName : "NO WEAPON", 19, UiKit.Ember,
                new Vector2(0f, 1f), new Vector2(300, -152), new Vector2(460, 24), display: true);

            var tracks = new[]
            {
                (Core.WeaponUpgrades.Track.Damage, "EDGE", "+6% damage per point"),
                (Core.WeaponUpgrades.Track.Reach, "REACH", "+4% range per point"),
                (Core.WeaponUpgrades.Track.Speed, "TEMPO", "-4% recovery per point"),
            };
            for (var i = 0; i < tracks.Length; i++)
            {
                var (track, name, blurb) = tracks[i];
                var lv = Core.WeaponUpgrades.Level(wid, track);
                var cost = Core.WeaponUpgrades.Cost(wid, track);
                var maxed = lv >= Core.WeaponUpgrades.MaxLevel;
                var afford = !maxed && Core.Wallet.CanAfford(cost);

                var card = UiKit.Rect(_screenRoot, "Up_" + name, new Vector2(0f, 1f),
                    new Vector2(300, -236 - i * 116), new Vector2(460, 100));
                var img = UiKit.Img(card, UiKit.PanelSprite,
                    maxed ? new Color(0.20f, 0.15f, 0.10f)
                    : afford ? new Color(0.135f, 0.14f, 0.175f)
                    : new Color(0.10f, 0.10f, 0.125f), sliced: true);

                UiKit.Label(card, name, 18, maxed ? UiKit.EmberBright : UiKit.Pale,
                    new Vector2(0f, 1f), new Vector2(78, -24), new Vector2(160, 24), display: true);
                UiKit.Label(card, blurb, 13, UiKit.Sen,
                    new Vector2(0f, 1f), new Vector2(120, -48), new Vector2(250, 20));
                for (var pip = 0; pip < Core.WeaponUpgrades.MaxLevel; pip++)
                    UiKit.Img(UiKit.Rect(card, "pip", new Vector2(1f, 1f),
                            new Vector2(-150 + pip * 16f, -26), new Vector2(10, 4)),
                        UiKit.White, pip < lv ? UiKit.Ember : new Color(1, 1, 1, 0.12f));
                UiKit.Label(card, maxed ? "MASTERED" : $"{cost} RYO", 12,
                    maxed ? UiKit.EmberBright : afford ? UiKit.Pale : new Color(1, 1, 1, 0.32f),
                    new Vector2(1f, 0f), new Vector2(-80, 22), new Vector2(140, 22));

                if (maxed || !afford) continue;
                img.raycastTarget = true;
                var btn = card.gameObject.AddComponent<Button>();
                btn.targetGraphic = img;
                var t = track;
                btn.onClick.AddListener(() =>
                {
                    if (Core.WeaponUpgrades.TryBuy(wid, t)) Sfx3D.Confirm(); else Sfx3D.Error();
                    SetScreen(Screen.Forge);
                });
            }

            // Dyes.
            UiKit.Label(_screenRoot, "CLOTH", 19, UiKit.Ember,
                new Vector2(1f, 1f), new Vector2(-300, -152), new Vector2(460, 24), display: true);
            var sets = Core.Cosmetics.All;
            var cur = Core.Cosmetics.Current;
            for (var i = 0; i < sets.Length; i++)
            {
                var set = sets[i];
                var owned = Core.Cosmetics.IsOwned(set);
                var equipped = cur.Id == set.Id;
                var col = i % 2;
                var row = i / 2;
                var card = UiKit.Rect(_screenRoot, "Cos_" + set.Id, new Vector2(1f, 1f),
                    new Vector2(-460 + col * 230f, -226 - row * 112f), new Vector2(220, 96));
                var img = UiKit.Img(card, UiKit.PanelSprite,
                    equipped ? new Color(0.22f, 0.13f, 0.10f)
                    : owned ? new Color(0.135f, 0.14f, 0.175f)
                    : new Color(0.10f, 0.10f, 0.125f), sliced: true);

                // Swatch: the dye and its accent, so the card shows the thing itself.
                var sw = UiKit.Rect(card, "Swatch", new Vector2(0f, 0.5f),
                    new Vector2(34, 6), new Vector2(34, 34));
                UiKit.Img(sw, null, set.Dye);
                var ac = UiKit.Rect(card, "Accent", new Vector2(0f, 0.5f),
                    new Vector2(34, -24), new Vector2(34, 12));
                UiKit.Img(ac, null, set.Accent);

                UiKit.Label(card, set.Name, 15,
                    owned ? UiKit.Pale : new Color(1, 1, 1, 0.34f),
                    new Vector2(0.5f, 1f), new Vector2(28, -22), new Vector2(150, 22), display: true);
                UiKit.Label(card, equipped ? "WORN" : owned ? "TAP TO WEAR" : $"{set.Cost} RYO", 11,
                    equipped ? UiKit.EmberBright
                    : owned ? UiKit.Dim
                    : Core.Wallet.CanAfford(set.Cost) ? UiKit.Pale : new Color(1, 1, 1, 0.3f),
                    new Vector2(0.5f, 0f), new Vector2(28, 18), new Vector2(150, 20));

                if (equipped) continue;
                img.raycastTarget = true;
                var btn = card.gameObject.AddComponent<Button>();
                btn.targetGraphic = img;
                var pick = set;
                btn.onClick.AddListener(() =>
                {
                    if (Core.Cosmetics.IsOwned(pick)) { Core.Cosmetics.Select(pick); Sfx3D.Confirm(); }
                    else if (Core.Cosmetics.TryBuy(pick)) { Core.Cosmetics.Select(pick); Sfx3D.Confirm(); }
                    else Sfx3D.Error();
                    SetScreen(Screen.Forge);
                });
            }

            UiKit.MakeButton(_screenRoot, "THE ROAD", new Vector2(0f, 0f), new Vector2(150, 48),
                new Vector2(140, 46), () => { Sfx3D.Back(); SetScreen(Screen.March); }, 18);

            if (MonetizationManager.Instance.IsOffered(AdPlacement.ForgeSupplies))
            {
                OfferStatus(AdPlacement.ForgeSupplies, new Vector2(1f, 0f), new Vector2(-300, 106));
                OfferButton(AdPlacement.ForgeSupplies, $"FORGE SUPPLIES {RewardText(AdPlacement.ForgeSupplies)} (AD)",
                    new Vector2(1f, 0f), new Vector2(-300, 60), new Vector2(380, 52));
            }
        }

        /// <summary>Filled/empty pips for an upgrade track.</summary>
        private static string Pips(int filled, int max)
        {
            var s = "";
            for (var i = 0; i < max; i++) s += i < filled ? "◆" : "◇";
            return s;
        }

        private void BackButton() => BackButton(() => SetScreen(Screen.MenuRoot));

        private void BackButton(System.Action go) =>
            UiKit.MakeButton(_screenRoot, "BACK", new Vector2(0f, 0f), new Vector2(150, 48),
                new Vector2(140, 46), () => { Sfx3D.Back(); go(); }, 13);

        // ------------------------------------------------------------ settings

        private void ToggleSettings()
        {
            if (_settingsOpen) { CloseSettings(); return; }
            _settingsOpen = true;
            // This overlay is the pause menu. It used to leave the game running
            // underneath, so opening it mid-fight meant taking hits blind.
            if (_gm != null && _gm.State == GameManager.Phase.Playing)
            {
                Player.CombatController.TimeFrozen = true;
                Time.timeScale = 0f;
            }
            _settingsRoot = UiKit.Group(_root, "Settings");
            UiKit.Img(_settingsRoot, null, new Color(0, 0, 0, 0.7f)).raycastTarget = true;
            var panel = UiKit.Rect(_settingsRoot, "Panel", new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(560, 560));
            UiKit.Surface(panel, 0.96f);
            UiKit.Label(panel, "SETTINGS", 30, UiKit.Pale, new Vector2(0.5f, 1f),
                new Vector2(0, -42), new Vector2(400, 40), display: true);

            TMP_Text sfxLabel = null, musicLabel = null, gfxLabel = null, diffLabel = null;
            TMP_Text diffBlurb = null, fpsLabel = null;
            void Refresh()
            {
                sfxLabel.text = $"SFX VOLUME   {Mathf.RoundToInt(Sfx3D.SfxVolume * 100)}%";
                musicLabel.text = $"MUSIC VOLUME   {Mathf.RoundToInt(Sfx3D.MusicVolume * 100)}%";
                gfxLabel.text = "GRAPHICS   " + GraphicsTier switch { 0 => "LOW", 1 => "MEDIUM", _ => "HIGH" };
                if (diffLabel != null) diffLabel.text = "DIFFICULTY   " + Difficulty.Name;
                if (diffBlurb != null) diffBlurb.text = Difficulty.Now.Blurb;
                if (fpsLabel != null)
                    fpsLabel.text = $"FRAME RATE   {PerfGovernor.GameplayFps} FPS"
                                    + (PerfGovernor.ThermalStep > 0 ? "   (HOT)" : "");
            }

            void Row(float y, System.Func<TMP_Text> label, System.Action minus, System.Action plus)
            {
                UiKit.MakeButton(panel, "−", new Vector2(0.5f, 0.5f), new Vector2(-190, y),
                    new Vector2(64, 56), () => { minus(); Refresh(); }, 26);
                UiKit.MakeButton(panel, "+", new Vector2(0.5f, 0.5f), new Vector2(190, y),
                    new Vector2(64, 56), () => { plus(); Refresh(); }, 26);
            }

            sfxLabel = UiKit.Label(panel, "", 20, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, 150), new Vector2(280, 30));
            Row(150, () => sfxLabel, () => Sfx3D.SfxVolume -= 0.1f, () => Sfx3D.SfxVolume += 0.1f);
            musicLabel = UiKit.Label(panel, "", 20, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, 88), new Vector2(280, 30));
            Row(88, () => musicLabel, () => Sfx3D.MusicVolume -= 0.1f, () => Sfx3D.MusicVolume += 0.1f);
            gfxLabel = UiKit.Label(panel, "", 20, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, 26), new Vector2(280, 30));
            Row(26, () => gfxLabel, () => GraphicsTier--, () => GraphicsTier++);

            // Difficulty scales enemies as they spawn, so changing it mid-mission
            // would only affect the next wave — confusing at exactly the moment a
            // player reaches for it. Editable from the menu; read-only in the pause
            // overlay, where LEAVE MISSION is the way to act on it.
            // Frame rate. The single biggest lever on how warm the phone gets, so
            // it sits in the same list as the other comfort settings rather than
            // buried somewhere "advanced".
            fpsLabel = UiKit.Label(panel, "", 20, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, -110), new Vector2(320, 30));
            Row(-110, () => fpsLabel,
                () => PerfGovernor.GameplayFps = 30,
                () => PerfGovernor.GameplayFps = 60);

            var inPlay = _gm != null && _gm.State == GameManager.Phase.Playing;
            if (inPlay && SystemInfo.supportsGyroscope && _gm.ModeNow != LaunchMode.Section)
            {
                TMP_Text gyroText = null;
                var gyro = UiKit.MakeButton(panel, EmberInput.GyroOn ? "GYRO CAMERA   ON" : "GYRO CAMERA   OFF",
                    new Vector2(0.5f, 0.5f), new Vector2(0, -172), new Vector2(320, 52), () =>
                    {
                        EmberInput.GyroOn = !EmberInput.GyroOn;
                        gyroText.text = EmberInput.GyroOn ? "GYRO CAMERA   ON" : "GYRO CAMERA   OFF";
                    }, 16);
                gyroText = gyro.GetComponentInChildren<TMP_Text>();
            }
            diffLabel = UiKit.Label(panel, "", 20,
                inPlay ? UiKit.Dim : UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, -38), new Vector2(300, 30));
            if (inPlay)
                diffBlurb = UiKit.Label(panel, "", 14, new Color(1, 1, 1, 0.35f),
                    new Vector2(0.5f, 0.5f), new Vector2(0, -62), new Vector2(460, 22));
            else
            {
                Row(-38, () => diffLabel, () => Difficulty.Step(-1), () => Difficulty.Step(1));
                diffBlurb = UiKit.Label(panel, "", 14, UiKit.Sen,
                    new Vector2(0.5f, 0.5f), new Vector2(0, -66), new Vector2(460, 22));
            }
            Refresh();

            // Leaving a mission. Without this the only way out of a level was to
            // win or to die — the pause menu could adjust the volume but not let
            // go of the game. Two-step, because a single mistaken tap should not
            // throw away a run in progress.
            if (_gm != null && _gm.State == GameManager.Phase.Playing)
            {
                TMP_Text quitLabel = null;
                var armed = false;
                var quit = UiKit.MakeButton(panel, "LEAVE MISSION", new Vector2(0.5f, 0f),
                    new Vector2(-118, 40), new Vector2(228, 56), () =>
                    {
                        if (!armed)
                        {
                            armed = true;
                            if (quitLabel != null) quitLabel.text = "SURE? TAP AGAIN";
                            return;
                        }
                        // Hand time back before leaving, or the menu inherits a
                        // frozen timeScale and the whole game appears to hang.
                        Player.CombatController.TimeFrozen = false;
                        Time.timeScale = 1f;
                        CloseSettings();
                        _gm.OpenMenu();
                    }, 17);
                quitLabel = quit.GetComponentInChildren<TMP_Text>();

                UiKit.MakeButton(panel, "RESUME", new Vector2(0.5f, 0f), new Vector2(118, 40),
                    new Vector2(200, 56), CloseSettings, 20);
            }
            else
            {
                // Google Play requires a privacy-policy link inside the app itself. It
                // sits beside AD PRIVACY when that is required (EU/UK/CH), centred when not.
                var adPrivacy = MonetizationManager.Instance != null && MonetizationManager.Instance.PrivacyOptionsRequired;
                UiKit.MakeButton(panel, "PRIVACY POLICY", new Vector2(0.5f, 0f), new Vector2(adPrivacy ? -125 : 0, 108),
                    new Vector2(adPrivacy ? 230 : 260, 46), () => Application.OpenURL(PrivacyPolicyUrl), 14);
                if (adPrivacy)
                    UiKit.MakeButton(panel, "AD PRIVACY", new Vector2(0.5f, 0f), new Vector2(125, 108),
                        new Vector2(230, 46), () => MonetizationManager.Instance.ShowPrivacyOptions(), 14);
                if (AuthManager.Instance != null && AuthManager.Instance.IsAuthenticated)
                {
                    // Two taps: the first arms it, the second deletes.
                    TMP_Text deleteLabel = null;
                    var armed = false;
                    // Beside CLOSE: any higher and it lands on the FRAME RATE row.
                    var delete = UiKit.MakeButton(panel, "DELETE ACCOUNT", new Vector2(0.5f, 0f), new Vector2(125, 40),
                        new Vector2(230, 56), () =>
                        {
                            if (!armed)
                            {
                                armed = true;
                                if (deleteLabel != null) deleteLabel.text = "TAP AGAIN TO DELETE";
                                return;
                            }
                            AuthManager.Instance.DeleteAccount((ok, msg) =>
                            {
                                if (deleteLabel != null) deleteLabel.text = ok ? "ACCOUNT DELETED" : "NOT DELETED";
                                _gm.Announce(msg.ToUpperInvariant());
                            });
                        }, 14);
                    deleteLabel = delete.GetComponentInChildren<TMP_Text>();
                }
                var signedIn = AuthManager.Instance != null && AuthManager.Instance.IsAuthenticated;
                UiKit.MakeButton(panel, "CLOSE", new Vector2(0.5f, 0f), new Vector2(signedIn ? -125 : 0, 40),
                    new Vector2(signedIn ? 230 : 200, 56), CloseSettings, 20);
            }
        }

        private void CloseSettings()
        {
            _settingsOpen = false;
            if (Player.CombatController.TimeFrozen)
            {
                Player.CombatController.TimeFrozen = false;
                Time.timeScale = 1f;
            }
            if (_settingsRoot != null) Destroy(_settingsRoot.gameObject);
        }

        // ----------------------------------------------------------- briefing

        private void BuildBriefing()
        {
            BuildEmberLayer();
            string kicker = "", title = "", location = "", objective = "", optional = "";
            var plan = _gm.CurrentPlan;
            if (_gm.ModeNow == LaunchMode.Duel && _gm.CurrentDuel != null)
            {
                var d = _gm.CurrentDuel;
                kicker = string.IsNullOrEmpty(d.philosophy) ? "DUEL" : $"DUEL  ·  {d.philosophy}";
                title = d.name;
                location = $"{d.title}  ·  {(d.marsh ? "ASHFEN MARSH" : "YORUNE ROOFTOPS")}";
                objective = "Learn how this one fights. One life each.";
                optional = d.taunt;
            }
            else if (_gm.ModeNow == LaunchMode.Endless)
            {
                kicker = "THE MARCH"; title = "THE ROAD NORTH";
                location = _gm.Run != null ? _gm.Run.RegionName : "THE ROAD NORTH";
                objective = "March north. Survive what bars the way.";
                optional = Endless.RunModifiers.Describe(Endless.RunModifiers.Active);
            }
            else if (_gm.CurrentLevel != null)
            {
                var l = _gm.CurrentLevel;
                var chapter = Campaign.Campaign.ChapterOf(l.id);
                kicker = $"MISSION {l.id:00}  ·  CHAPTER {chapter.number} — {chapter.name}";
                title = l.name;
                location = (l.marsh ? "ASHFEN MARSH" : "YORUNE ROOFTOPS")
                           + (plan != null ? "  ·  " + plan.missionType : "");
                if (plan != null && plan.stages.Length > 0)
                {
                    foreach (var st in plan.stages)
                    {
                        if (!st.optional && objective.Length == 0) objective = st.objective;
                        if (st.optional && optional.Length == 0) optional = st.objective;
                    }
                    // The mission-wide condition is the optional objective for
                    // almost every mission now, and it changes how the whole
                    // thing is played — so it belongs on the sheet, before the
                    // player commits, not on the results screen afterwards.
                    if (optional.Length == 0 && plan.challenge != Missions.MissionChallenge.None)
                        optional = plan.challenge switch
                        {
                            Missions.MissionChallenge.NoAlarm =>
                                $"Finish without raising the alarm.  ◆ +{plan.challengeShards}",
                            Missions.MissionChallenge.SaveAllPrisoners =>
                                $"Free every prisoner you find.  ◆ +{plan.challengeShards}",
                            Missions.MissionChallenge.NoCivilianDeaths =>
                                $"No villager dies.  ◆ +{plan.challengeShards}",
                            Missions.MissionChallenge.SilentKill =>
                                $"Kill the target before it ever sees you.  ◆ +{plan.challengeShards}",
                            Missions.MissionChallenge.UnderTime =>
                                $"Finish inside {Mathf.RoundToInt(plan.challengeSeconds)} seconds.  ◆ +{plan.challengeShards}",
                            _ => optional,
                        };
                }
                if (objective.Length == 0)
                    objective = l.objective switch
                    {
                        MissionObjective.Escort => "Walk Yotsu to the temple. If the flame goes out, the night is lost.",
                        MissionObjective.Stealth => "Cut them down unseen. An alarm costs the rank.",
                        MissionObjective.Chase => "Run them down before they scatter.",
                        _ => l.holdSeconds > 0f
                            ? $"Hold the road for {Mathf.RoundToInt(l.holdSeconds)} seconds."
                            : $"Clear {l.waves.Length} wave{(l.waves.Length > 1 ? "s" : "")}.",
                    };
            }

            // Left: the operation sheet. Right: dialogue, if any. Bottom: the way in.
            var sheet = UiKit.Rect(_screenRoot, "Sheet", new Vector2(0, 1), new Vector2(100, -52),
                new Vector2(640, 420), new Vector2(0, 1));
            UiKit.Kicker(sheet, kicker, new Vector2(0, 1), new Vector2(0, -8), new Vector2(640, 18),
                align: TextAnchor.MiddleLeft);
            UiKit.Label(sheet, title, 40, UiKit.Pale, new Vector2(0, 1), new Vector2(-2, -44),
                new Vector2(640, 52), display: true, align: TextAnchor.MiddleLeft);
            UiKit.Accent(sheet, new Vector2(0, 1), new Vector2(18, -76), 36);

            var y = -104f;
            void Line(string k, string v, Color? colour = null)
            {
                if (string.IsNullOrEmpty(v)) return;
                UiKit.Kicker(sheet, k, new Vector2(0, 1), new Vector2(0, y), new Vector2(200, 16),
                    color: UiKit.Faint, align: TextAnchor.MiddleLeft);
                UiKit.Paragraph(sheet, UiKit.Clean(v), 16, colour ?? UiKit.Pale, new Vector2(0, 1),
                    new Vector2(0, y - 18), new Vector2(620, 40), TextAnchor.UpperLeft);
                UiKit.Hairline(sheet, new Vector2(0, 1), 0.07f).rectTransform.anchoredPosition = new Vector2(0, y - 60);
                y -= 72f;
            }
            Line("MISSION", _gm.CurrentLevel != null ? _gm.CurrentLevel.story : "");
            Line("LOCATION", location);
            Line("OBJECTIVE", objective, UiKit.EmberBright);
            Line("OPTIONAL OBJECTIVE", string.IsNullOrEmpty(optional) ? "—" : optional, UiKit.Dim);

            if (_gm.ModeNow == LaunchMode.Story && _gm.CurrentLevel != null
                && _gm.CurrentLevel.dialogue.Length > 0)
                DialogueBox.Show(_screenRoot, _gm.CurrentLevel.dialogue,
                    () => StoryMemory.MarkDialogueSeen(_gm.CurrentLevel.id));

            if (_gm.ModeNow == LaunchMode.Duel && _gm.CurrentDuel != null
                && _gm.CurrentDuel.intro.Length > 0)
                DialogueBox.Show(_screenRoot, _gm.CurrentDuel.intro, null);

            if (_gm.ModeNow == LaunchMode.Duel)
            {
                var mod = Session.CurrentDuelModifier;
                var bonus = mod.bonusShards > 0 ? $"  +{mod.bonusShards} shards" : "";
                UiKit.MakeButton(_screenRoot, $"TERMS — {mod.name}{bonus}", new Vector2(1, 0),
                    new Vector2(-360, 48), new Vector2(360, 48), () =>
                    {
                        Session.DuelModifierIndex =
                            (Session.DuelModifierIndex + 1) % Session.DuelModifiers.Length;
                        SetScreen(Screen.Briefing);
                    }, 13);
            }

            UiKit.MakeButton(_screenRoot, "MARCH", new Vector2(1, 0), new Vector2(-150, 48),
                new Vector2(220, 54), () => { Sfx3D.Confirm(); _gm.BeginMission(); }, 20,
                display: true, primary: true);
            UiKit.MakeButton(_screenRoot, "MENU", new Vector2(0, 0), new Vector2(150, 48),
                new Vector2(140, 48), () => _gm.OpenMenu(), 13);
        }

        // ---------------------------------------------------------------- hud

        private void BuildHud()
        {
            // Damage vignette first: above the world, under every readout and control.
            var vig = UiKit.Group(_screenRoot, "HurtVignette");
            _vignette = UiKit.Img(vig, UiKit.Vignette, new Color(0.9f, 0.12f, 0.1f, 0f));
            _vignette.raycastTarget = false;
            // Enemy marker layer (under panels and buttons).
            _markerLayer = UiKit.Group(_screenRoot, "Markers");

            BuildVitals();
            BuildObjectivePanel();
            BuildClock();
            BuildComboCounter();

            // Boss bar, under the objective.
            _bossBar = UiKit.Rect(_screenRoot, "BossBar", new Vector2(0.5f, 1f),
                new Vector2(0, -122), new Vector2(540, 44));
            _bossLabel = UiKit.Label(_bossBar, "", 11, UiKit.Pale, new Vector2(0.5f, 1f),
                new Vector2(0, -9), new Vector2(520, 18));
            _bossLabel.characterSpacing = 6f;
            Plate(_bossBar, "Track", new Vector2(0.5f, 0f), new Vector2(0, 9), new Vector2(526, 18), 0.8f);
            _bossFill = FillBar(_bossBar, new Vector2(0.5f, 0f), new Vector2(0, 9), new Vector2(520, 12), UiKit.Ember);
            _bossBar.gameObject.SetActive(false);

            var bannerRt = UiKit.Rect(_screenRoot, "Banner", new Vector2(0.5f, 1f),
                new Vector2(0, -196), new Vector2(760, 60));
            _bannerGroup = bannerRt.gameObject.AddComponent<CanvasGroup>();
            _bannerText = UiKit.Label(bannerRt, "", 30, UiKit.Pale, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(760, 60), display: true);
            _bannerGroup.alpha = 0f;
            _hintText = UiKit.Label(_screenRoot, "", 12, UiKit.EmberBright, new Vector2(0.5f, 0f),
                new Vector2(0, 258), new Vector2(520, 20));
            _hintText.characterSpacing = 3f;

            BuildStick();
            BuildCombatButtons();
        }

        private static Image Plate(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size,
            float alpha, Vector2? pivot = null)
        {
            var rt = UiKit.Rect(parent, name, anchor, pos, size, pivot);
            var img = UiKit.Img(rt, UiKit.Plate, new Color(UiKit.Glass.r, UiKit.Glass.g, UiKit.Glass.b, alpha), true);
            img.pixelsPerUnitMultiplier = 1.2f;
            return img;
        }

        private static Image FillBar(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color,
            Vector2? pivot = null)
        {
            var fill = UiKit.Img(UiKit.Rect(parent, "Fill", anchor, pos, size, pivot), UiKit.Sheen, color);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            return fill;
        }

        private static Image Line(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color,
            Vector2? pivot = null) =>
            UiKit.Img(UiKit.Rect(parent, "Line", anchor, pos, size, pivot), UiKit.White, color);

        /// <summary>Top left: health with a damage trail, Sen with the Surge cost marked, and the Gates.</summary>
        private void BuildVitals()
        {
            var tl = new Vector2(0, 1);
            var panel = Plate(_screenRoot, "Vitals", tl, new Vector2(18, -14), new Vector2(372, 106), 0.66f, tl).rectTransform;
            _vitalsEdge = Line(panel, new Vector2(0, 0.5f), new Vector2(3, 0), new Vector2(3, 84), UiKit.Ember);

            _hpLabel = UiKit.Label(panel, "HEALTH", 10, UiKit.Pale, tl, new Vector2(18, -18),
                new Vector2(160, 18), align: TextAnchor.MiddleLeft);
            _hpLabel.characterSpacing = 5f;
            _hpValue = UiKit.Label(panel, "", 12, UiKit.Pale, tl, new Vector2(356, -18),
                new Vector2(150, 18), align: TextAnchor.MiddleRight);
            Line(panel, tl, new Vector2(18, -39), new Vector2(338, 18), new Color(0, 0, 0, 0.6f), new Vector2(0, 0.5f));
            _hpTrail = FillBar(panel, tl, new Vector2(19, -39), new Vector2(336, 16),
                new Color(1f, 0.86f, 0.62f, 0.9f), new Vector2(0, 0.5f));
            _hpFill = FillBar(panel, tl, new Vector2(19, -39), new Vector2(336, 16), UiKit.Blood, new Vector2(0, 0.5f));
            for (var i = 1; i < 4; i++)
                Line(panel, tl, new Vector2(19 + i * 84, -39), new Vector2(2, 16), new Color(0, 0, 0, 0.35f));

            Line(panel, tl, new Vector2(18, -60), new Vector2(278, 11), new Color(0, 0, 0, 0.6f), new Vector2(0, 0.5f));
            _senFill = FillBar(panel, tl, new Vector2(19, -60), new Vector2(276, 9), UiKit.Sen, new Vector2(0, 0.5f));
            Line(panel, tl, new Vector2(19 + 276 * SenGates.SurgeCost / 100f, -60), new Vector2(2, 13),
                new Color(1, 1, 1, 0.7f));
            var sen = UiKit.Label(panel, "SEN", 9, UiKit.Sen, tl, new Vector2(356, -60),
                new Vector2(52, 16), align: TextAnchor.MiddleRight);
            sen.characterSpacing = 4f;

            var gates = UiKit.Label(panel, "GATES", 9, UiKit.Dim, tl, new Vector2(18, -86),
                new Vector2(70, 16), align: TextAnchor.MiddleLeft);
            gates.characterSpacing = 4f;
            for (var i = 0; i < SenGates.TotalGates; i++)
            {
                var g = UiKit.Rect(panel, "gate", tl, new Vector2(100 + i * 24, -86), new Vector2(11, 11));
                g.localRotation = Quaternion.Euler(0, 0, 45);
                _gateIcons.Add(UiKit.Img(g, UiKit.White, UiKit.Pale));
            }

            _lowHealth = UiKit.Label(_screenRoot, "LOW HEALTH", 11, UiKit.Blood, tl, new Vector2(26, -134),
                new Vector2(220, 18), align: TextAnchor.MiddleLeft);
            _lowHealth.characterSpacing = 6f;
            _lowHealth.enabled = false;
            _hpShown = -1;
        }

        /// <summary>Top centre: the objective, which slides and sweeps in whenever it changes.</summary>
        private void BuildObjectivePanel()
        {
            var top = new Vector2(0.5f, 1f);
            var panel = Plate(_screenRoot, "Objective", top, new Vector2(0, -14), new Vector2(450, 72), 0.62f, top).rectTransform;
            _objectivePanel = panel;
            _objectiveGroup = panel.gameObject.AddComponent<CanvasGroup>();
            _objectiveKicker = UiKit.Label(panel, "OBJECTIVE", 9, UiKit.Ember, top, new Vector2(0, -14),
                new Vector2(300, 16));
            _objectiveKicker.characterSpacing = 8f;
            _objectiveText = UiKit.Label(panel, "", 13, UiKit.Pale, top, new Vector2(0, -45),
                new Vector2(420, 40));
            _objectiveText.characterSpacing = 3f;
            _objectiveFlash = UiKit.Img(UiKit.Stretch(panel, "Flash", Vector2.zero, Vector2.one),
                UiKit.Plate, new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, 0f), true);
            _objectiveLine = Line(panel, new Vector2(0.5f, 0f), new Vector2(0, 1), new Vector2(410, 2), UiKit.Ember);
            _objectiveShown = null;
            _objectiveGroup.alpha = 0f;
        }

        /// <summary>Top right: clock, one quiet line of mode information, and pause.</summary>
        private void BuildClock()
        {
            var tr = new Vector2(1, 1);
            Plate(_screenRoot, "Clock", tr, new Vector2(-156, -44), new Vector2(122, 50), 0.62f);
            _waveLabel = UiKit.Label(_screenRoot, "", 17, UiKit.Pale, tr, new Vector2(-156, -44), new Vector2(110, 28));
            _waveLabel.characterSpacing = 4f;
            _modeLabel = UiKit.Label(_screenRoot, "", 10, UiKit.Dim, tr, new Vector2(-22, -84),
                new Vector2(280, 18), align: TextAnchor.MiddleRight);
            _modeLabel.characterSpacing = 3f;

            // Pause. The settings overlay is the pause menu (gyro lives there too).
            var pause = UiKit.RoundControl(_screenRoot, "Pause", tr, new Vector2(-52, -44), 62,
                new Color(UiKit.Glass.r, UiKit.Glass.g, UiKit.Glass.b, 0.75f), UiKit.Rim, "pause", 0.08f, out var fx);
            var button = pause.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => { Sfx3D.Ui(); fx.Press(); ToggleSettings(); });
        }

        private void BuildComboCounter()
        {
            var comboRt = UiKit.Rect(_screenRoot, "Combo", new Vector2(1f, 1f),
                new Vector2(-132, -214), new Vector2(200, 110));
            _comboGroup = comboRt.gameObject.AddComponent<CanvasGroup>();
            _comboGroup.alpha = 0f;
            _comboBurst = UiKit.Img(UiKit.Rect(comboRt, "Burst", new Vector2(0.5f, 0.5f), new Vector2(0, 14),
                new Vector2(112, 112)), UiKit.Glow, new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, 0f));
            _comboText = UiKit.Label(comboRt, "", 38, UiKit.EmberBright, new Vector2(0.5f, 0.5f),
                new Vector2(0, 14), new Vector2(180, 58), display: true);
            var word = UiKit.Label(comboRt, "THREAD", 10, UiKit.Pale, new Vector2(0.5f, 0.5f),
                new Vector2(0, -28), new Vector2(160, 18));
            word.characterSpacing = 8f;
            Line(comboRt, new Vector2(0.5f, 0.5f), new Vector2(0, -42), new Vector2(72, 2), UiKit.Ember);
        }

        /// <summary>The floating stick, shown faintly at rest so the control is discoverable.</summary>
        private void BuildStick()
        {
            _stickBase = UiKit.Rect(_screenRoot, "StickBase", Vector2.zero, StickHome, new Vector2(176, 176));
            _stickGroup = _stickBase.gameObject.AddComponent<CanvasGroup>();
            UiKit.Img(_stickBase, UiKit.Disc, new Color(UiKit.Glass.r, UiKit.Glass.g, UiKit.Glass.b, 0.45f));
            UiKit.Img(UiKit.Rect(_stickBase, "Ring", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(176, 176)),
                UiKit.Ring, new Color(UiKit.Rim.r, UiKit.Rim.g, UiKit.Rim.b, 0.7f));
            _stickKnob = UiKit.Rect(_screenRoot, "StickKnob", Vector2.zero, StickHome, new Vector2(76, 76));
            _stickKnobGroup = _stickKnob.gameObject.AddComponent<CanvasGroup>();
            UiKit.Img(_stickKnob, UiKit.Disc, new Color(UiKit.Pale.r, UiKit.Pale.g, UiKit.Pale.b, 0.75f));
            UiKit.Img(UiKit.Rect(_stickKnob, "Ring", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(76, 76)),
                UiKit.Ring, Color.white);
        }

        private static readonly Vector2 StickHome = new(180, 170);

        /// <summary>
        /// Glyph for a combat verb, bent by the equipped weapon: the strike and
        /// cleave buttons should show what Renzo is actually about to do, and the
        /// throw slot shows the ammunition he actually carries.
        /// </summary>
        private static string VerbIcon(string verb)
        {
            var w = Loadout.Current;
            var arch = w != null ? w.archetype : WeaponArchetype.Blade;
            switch (verb)
            {
                case "STRIKE":
                    return arch switch
                    {
                        WeaponArchetype.Ranged => "bow",     // strike fires a bolt
                        WeaponArchetype.Daggers => "kunai",
                        WeaponArchetype.Thrown => "bomb",
                        _ => "strike",
                    };
                case "CLEAVE":
                    return w != null && w.cleaveStyle == CleaveStyle.FanShot ? "bow"
                        : w != null && w.cleaveStyle == CleaveStyle.Ground ? "bomb"
                        : "cleave";
                case "KUNAI":
                    return w != null && w.replacesKunaiWithThrown
                           && w.thrownId == "Bomb" ? "bomb" : "kunai";
                default:
                    return verb.ToLowerInvariant();
            }
        }

        private void BuildCombatButtons()
        {
            var br = new Vector2(1, 0);
            Image CombatButton(string label, Vector2 pos, float size, Color face, Color accent,
                System.Action press, System.Action<bool> hold = null, float rest = 0.14f)
            {
                var img = UiKit.RoundControl(_screenRoot, "Cb_" + label, br, pos, size, face, accent,
                    VerbIcon(label), rest, out var fx);
                // PointerDown (not click) — combat inputs must fire on touch, not release.
                var trigger = img.gameObject.AddComponent<EventTrigger>();
                var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
                entry.callback.AddListener(_ =>
                {
                    press();
                    if (hold != null) { fx.Hold(true); hold(true); }
                    else fx.Press();
                    _struckOnce = true;
                });
                trigger.triggers.Add(entry);
                if (hold != null)
                {
                    // Release matters for the deflect stance, so track both edges.
                    foreach (var id in new[] { EventTriggerType.PointerUp, EventTriggerType.PointerExit })
                    {
                        var up = new EventTrigger.Entry { eventID = id };
                        up.callback.AddListener(_ => { fx.Hold(false); hold(false); });
                        trigger.triggers.Add(up);
                    }
                }
                var cd = Sweep(img.transform, size);
                fx.cooldown = cd;
                return cd;
            }

            var steel = new Color(UiKit.Glass.r + 0.065f, UiKit.Glass.g + 0.065f, UiKit.Glass.b + 0.07f, 0.68f);
            // Primary attack: largest, warm, nearest the thumb. The rest arc around it.
            CombatButton("STRIKE", new Vector2(-122, 128), 166, new Color(0.62f, 0.2f, 0.11f, 0.86f),
                UiKit.EmberBright, EmberInput.PressStrike, rest: 0.42f);
            _cleaveCd = CombatButton("CLEAVE", new Vector2(-290, 100), 114, CleaveFace, UiKit.Ember,
                EmberInput.PressCleave, hold: EmberInput.SetCleaveHeld); // holding keeps the deflect stance open
            _cleaveImg = _cleaveCd.transform.parent.GetComponent<Image>();
            _flickerCd = CombatButton("FLICKER", new Vector2(-258, 232), 106, steel, UiKit.Rim,
                EmberInput.PressFlicker);
            var surgeCd = CombatButton("SURGE", new Vector2(-250, 372), 98, steel, UiKit.Ember,
                EmberInput.PressSurge);
            _surgeGlow = surgeCd.transform.parent.GetComponent<Image>();
            _surgeCharge = UiKit.Img(UiKit.Rect(_surgeGlow.transform, "Charge", new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(112, 112)), UiKit.Ring, UiKit.EmberBright);
            _surgeCharge.type = Image.Type.Filled;
            _surgeCharge.fillMethod = Image.FillMethod.Radial360;
            _surgeCharge.fillOrigin = (int)Image.Origin360.Top;
            _kunaiCd = CombatButton("KUNAI", new Vector2(-394, 262), 90, steel, UiKit.Rim,
                EmberInput.PressKunai);
            var jumpCd = CombatButton("JUMP", new Vector2(-102, 298), 106, steel, UiKit.Rim, () =>
            {
                // A shrine, a fire, a signpost in reach: the press is the verb.
                var it = Interactable.Current;
                if (it != null) { it.Use(); return; }
                EmberInput.PressJump();
                _jumpedOnce = true;
            });
            _jumpImg = jumpCd.transform.parent.GetComponent<Image>();
            _jumpIcon = jumpCd.transform.parent.Find("Icon").GetComponent<Image>();
            _jumpKind = Player.TraversalKind.None;
            _jumpVerb = "";
            _jumpCaption = UiKit.Label(jumpCd.transform.parent, "", 11, UiKit.Pale,
                new Vector2(0.5f, 0f), new Vector2(0, -13), new Vector2(120, 18));
            _jumpCaption.characterSpacing = 2f;
            // Crouch is a hold: press-and-hold to stay low, quiet and hard to see.
            CombatButton("CROUCH", new Vector2(-520, 204), 82, steel, UiKit.Rim,
                () => EmberInput.SetCrouchHeld(true), held => EmberInput.SetCrouchHeld(held));
            CombatButton("TARGET", new Vector2(-366, 368), 74, steel, UiKit.Rim, EmberInput.PressCycleTarget);
        }

        /// <summary>Cooldown sweep (radial fill) over a whole control.</summary>
        private static Image Sweep(Transform control, float size)
        {
            var cd = UiKit.Img(UiKit.Rect(control, "Cd", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(size, size)), UiKit.Disc, new Color(0.01f, 0.02f, 0.05f, 0.72f));
            cd.type = Image.Type.Filled;
            cd.fillMethod = Image.FillMethod.Radial360;
            cd.fillOrigin = (int)Image.Origin360.Top;
            cd.fillClockwise = false;
            cd.fillAmount = 0f;
            return cd;
        }

        private static readonly Color CleaveFace = new(0.34f, 0.13f, 0.12f, 0.74f);

        /// <summary>Quiet missions: a button that shows the way for a few seconds.</summary>
        private void AddTrackButton()
        {
            var dir = Missions.MissionDirector.Active;
            if (dir == null || dir.Plan == null || !dir.Plan.quietMarkers) return;
            UiKit.MakeButton(_screenRoot, "TRACK", new Vector2(1f, 1f), new Vector2(-92, -128),
                new Vector2(140, 52), () => Missions.StoryProp.TrackUntil = Time.time + 5f, 15);
        }

        private void UpdateHud()
        {
            if (_health != null)
            {
                var frac = _health.Hp / _health.MaxHp;
                _hpFill.fillAmount = Mathf.Lerp(_hpFill.fillAmount, frac, Time.deltaTime * 14f);
                // The pale trail lags behind, so the size of a hit can be read.
                _hpTrail.fillAmount = _hpTrail.fillAmount < _hpFill.fillAmount
                    ? _hpFill.fillAmount
                    : Mathf.MoveTowards(_hpTrail.fillAmount, _hpFill.fillAmount, Time.deltaTime * 0.35f);
                var low = !_health.Dead && frac < 0.3f;
                var beat = Mathf.PingPong(Time.time * 2.4f, 1f);
                _hpFill.color = low ? Color.Lerp(UiKit.Blood, UiKit.EmberBright, beat) : UiKit.Blood;
                _vitalsEdge.color = low ? Color.Lerp(UiKit.Blood, Color.white, beat * 0.35f) : UiKit.Ember;
                _lowHealth.enabled = low;
                if (low) _lowHealth.alpha = 0.45f + 0.55f * beat;
                var hp = Mathf.CeilToInt(Mathf.Max(0f, _health.Hp));
                if (hp != _hpShown)
                {
                    _hpShown = hp;
                    _hpValue.text = $"{hp} / {Mathf.CeilToInt(_health.MaxHp)}";
                }
            }
            if (_gates != null)
            {
                _senFill.fillAmount = _gates.Sen / 100f; // bar shows Sen against full scale
                for (var i = 0; i < _gateIcons.Count; i++)
                {
                    var cracked = i >= SenGates.TotalGates - _gates.CrackedGates;
                    _gateIcons[i].color = cracked ? UiKit.Ember : UiKit.Pale;
                }
                var ready = _gates.Sen >= SenGates.SurgeCost;
                _surgeCharge.fillAmount = Mathf.Clamp01(_gates.Sen / SenGates.SurgeCost);
                _surgeGlow.color = ready
                    ? new Color(0.68f, 0.27f, 0.1f, 0.74f + Mathf.PingPong(Time.time * 0.6f, 0.2f))
                    : _compact ? SideFace : new Color(UiKit.Glass.r, UiKit.Glass.g, UiKit.Glass.b, 0.6f);
                if (_compact && _moreRing != null && !_clusterOpen)
                    _moreRing.color = ready ? UiKit.EmberBright : SideLine; // Surge is waiting inside
            }

            if (_combat != null)
            {
                _cleaveCd.fillAmount = _combat.CleaveCd01;
                _kunaiCd.fillAmount = _combat.KunaiCd01;
                // Guard stance reads on the cleave button itself: it lights pale
                // while deflecting, dims while the stance is recharging.
                if (_cleaveImg != null)
                    _cleaveImg.color = _combat.Deflecting
                        ? new Color(0.86f, 0.82f, 0.72f, 0.92f)
                        : _compact ? SideFace
                        : new Color(CleaveFace.r, CleaveFace.g, CleaveFace.b, _combat.DeflectCd01 > 0f ? 0.45f : CleaveFace.a);
                if (_compact && _blockImg != null)
                {
                    _blockImg.color = _combat.Deflecting ? new Color(0.86f, 0.82f, 0.72f, 0.85f) : SideFace;
                    _blockCd.fillAmount = _combat.DeflectCd01;
                }
            }
            if (_motor != null)
            {
                _flickerCd.fillAmount = _motor.FlickerCd01;
                // Contextual action: the same thumb spot jumps, vaults or climbs,
                // and the glyph says which before the press.
                var kind = _motor.Hanging ? Player.TraversalKind.Grab : _motor.Hint;
                var it = Interactable.Nearest(_motor.transform.position);
                var verb = it != null ? it.verb : "";
                if ((kind != _jumpKind || verb != _jumpVerb) && _jumpImg != null && _jumpIcon != null)
                {
                    _jumpKind = kind;
                    _jumpVerb = verb;
                    var interact = verb.Length > 0;
                    _jumpIcon.sprite = UiKit.Icon(interact ? "surge" : kind switch
                    {
                        Player.TraversalKind.Vault => "vault",
                        Player.TraversalKind.Mantle or Player.TraversalKind.Grab => "climb",
                        _ => "jump",
                    });
                    var live = interact || kind != Player.TraversalKind.None;
                    _jumpImg.color = live ? new Color(0.68f, 0.3f, 0.12f, 0.86f)
                        : _compact ? SideFace
                        : new Color(UiKit.Glass.r + 0.065f, UiKit.Glass.g + 0.065f, UiKit.Glass.b + 0.07f, 0.68f);
                    if (_jumpCaption != null)
                        _jumpCaption.text = interact ? verb : kind switch
                        {
                            Player.TraversalKind.Vault => "VAULT",
                            Player.TraversalKind.Mantle => "CLIMB",
                            Player.TraversalKind.Grab => _motor.Hanging ? "PULL UP" : "GRAB",
                            _ => _compact ? "JUMP" : "",
                        };
                }
            }

            // Rebuilt only when the visible second (or wave/distance) actually
            // changes. This ran string interpolation every frame — ~60 short-lived
            // strings a second for a label that changes once a second.
            var t = (int)_gm.MissionTime;
            var stamp = t * 1000 + _gm.WaveIndex * 7 + (_gm.ModeNow == LaunchMode.Endless
                ? _gm.DistanceNorth : 0);
            if (stamp != _waveStamp) RebuildWaveLabel(t, stamp);

            UpdateVignette();
            UpdateCombo();
            UpdateBossBar();
            UpdateBannerObjective();
            UpdateMarkers();
            UpdateStickVisual();
        }

        private void RebuildWaveLabel(int t, int stamp)
        {
            _waveStamp = stamp;
            _waveLabel.text = $"{t / 60}:{t % 60:00}";
            _modeLabel.text = _gm.ModeNow switch
            {
                // The march reads score-first: it is the number the run is played
                // for, and distance alone stopped describing a run once encounters
                // replaced the old distance-scaled packs.
                LaunchMode.Endless =>
                    $"{Endless.RunStats.Score} PTS   DEPTH {Endless.RunStats.Depth}"
                    + (_gm.Run != null ? $"   {_gm.Run.RegionName}" : "")
                    + (Endless.RunStats.CurrentCombo >= 5
                        ? $"   ×{Endless.RunStats.CurrentCombo}" : ""),
                LaunchMode.Duel => "DUEL",
                // Side levels have no waves: just the clock.
                LaunchMode.Section => "",
                // A staged mission has stages, not waves; showing "WAVE 1/2" over
                // a four-beat plan described something that was not happening.
                _ when _gm.StageProgress.Length > 0 => $"STAGE {_gm.StageProgress}",
                _ => $"WAVE {Mathf.Max(1, _gm.WaveIndex + 1)}/{_gm.WaveCount}",
            };
        }

        /// <summary>
        /// Red edge flash on damage, plus a permanent low-HP throb so the last
        /// sliver of health is felt at the edges of the screen, not just read off
        /// the bar. Unscaled so hit-stop doesn't freeze the flash mid-hit.
        /// </summary>
        private void UpdateVignette()
        {
            if (_vignette == null) return;
            _vignetteT = Mathf.Max(0f, _vignetteT - Time.unscaledDeltaTime * 2.2f);
            var lowHp = _health != null && !_health.Dead && _health.Hp < _health.MaxHp * 0.3f
                ? 0.16f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.4f)
                : 0f;
            var alpha = Mathf.Max(lowHp, _vignetteT * 0.55f);
            // A full-screen transparent image still costs fill rate at alpha 0, and
            // this one covers the whole viewport. Switch it off when it has nothing
            // to say rather than drawing an invisible quad every frame.
            var wanted = alpha > 0.004f;
            if (_vignette.enabled != wanted) _vignette.enabled = wanted;
            if (!wanted) return;
            _vignette.color = new Color(0.9f, 0.12f, 0.1f, alpha);
        }

        private void UpdateCombo()
        {
            var combo = _combat != null ? _combat.Combo : 0;
            if (combo > _lastCombo) _comboPop = 1f;
            if (combo > 1 && combo != _lastCombo) _comboText.text = combo.ToString();
            _lastCombo = combo;
            _comboPop = Mathf.Max(0, _comboPop - Time.deltaTime * 4f);
            _comboGroup.alpha = Mathf.MoveTowards(_comboGroup.alpha, combo > 1 ? 1f : 0f,
                Time.deltaTime * (combo > 1 ? 6f : 3f));
            if (_comboGroup.alpha <= 0f) return;
            // Each hit punches the number and throws a short burst behind it.
            _comboText.transform.localScale = Vector3.one * (1f + _comboPop * 0.32f);
            _comboBurst.color = new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, _comboPop * 0.8f);
            _comboBurst.transform.localScale = Vector3.one * (1.5f - _comboPop * 0.7f);
        }

        /// <summary>Show the objective; a change slides it down, sweeps the rule and flashes.</summary>
        private void UpdateObjectivePanel()
        {
            var objective = _gm.Objective ?? "";
            var challenge = _gm.ChallengeLine ?? "";
            if (_objectiveShown == null || objective != _objectiveShown || challenge != _challengeShown)
            {
                if (objective != _objectiveShown) _objectiveT = 0f;
                _objectiveShown = objective;
                _challengeShown = challenge;
                // The optional condition rides under the objective: it is a promise
                // the player is keeping, so it has to be visible while it can still
                // be broken, not revealed on the results screen.
                _objectiveText.text = UiKit.Clean(challenge.Length == 0
                    ? objective : $"{objective}\n<size=70%>{challenge}</size>");
            }
            if (objective.Length == 0) { _objectiveGroup.alpha = 0f; return; }
            if (_objectiveT >= 3f) return;
            _objectiveT += Time.unscaledDeltaTime;
            var k = Mathf.SmoothStep(0f, 1f, _objectiveT / 0.35f);
            _objectiveGroup.alpha = k;
            _objectivePanel.anchoredPosition = new Vector2(0f, -14f + (1f - k) * 22f);
            _objectiveLine.rectTransform.sizeDelta = new Vector2(410f * Mathf.SmoothStep(0f, 1f, _objectiveT / 0.7f), 2f);
            _objectiveFlash.color = new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b,
                Mathf.Clamp01(1f - _objectiveT / 0.9f) * 0.28f);
            _objectiveKicker.text = _objectiveT < 2.4f ? "NEW OBJECTIVE" : "OBJECTIVE";
        }

        private void UpdateBossBar()
        {
            // The bar is shared: escort health and stealth detection reuse it, so
            // the new mission types need no UI of their own.
            var npc = Missions.EscortNpc.Active;
            if (npc != null && npc.Health != null && !npc.Health.Dead)
            {
                _bossBar.gameObject.SetActive(true);
                _bossLabel.text = npc.UnderThreat ? "YOTSU — UNDER ATTACK" : "YOTSU — THE LANTERN";
                _bossFill.color = npc.UnderThreat ? UiKit.Blood : new Color(1f, 0.62f, 0.35f);
                _bossFill.fillAmount = Mathf.Lerp(_bossFill.fillAmount,
                    npc.Health.Hp / npc.Health.MaxHp, Time.deltaTime * 8f);
                return;
            }

            var detect = _gm.Detection01;
            if (detect > 0.01f)
            {
                _bossBar.gameObject.SetActive(true);
                _bossLabel.text = detect > 0.65f ? "THEY'RE LOOKING RIGHT AT YOU" : "EYES SEARCHING";
                _bossFill.color = Color.Lerp(UiKit.Sen, UiKit.Blood, detect);
                _bossFill.fillAmount = detect;
                return;
            }
            _bossFill.color = UiKit.Ember; // restore for real boss bars

            EnemyBrain boss = null;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e.isClone) continue;
                if (_gm.ModeNow == LaunchMode.Duel
                    || e.kind is EnemyKind.Chief or EnemyKind.Kagachi or EnemyKind.Jin)
                { boss = e; break; }
            }
            _bossBar.gameObject.SetActive(boss != null);
            if (boss == null) return;
            _bossFill.fillAmount = Mathf.Lerp(_bossFill.fillAmount, boss.Hp / boss.maxHp,
                Time.deltaTime * 8f);
            _bossLabel.text = _gm.ModeNow == LaunchMode.Duel && _gm.CurrentDuel != null
                ? _gm.CurrentDuel.name
                : Session.BossCard(boss.kind).name ?? "";
        }

        private void UpdateBannerObjective()
        {
            UpdateObjectivePanel();
            if (_gm.BannerTimer > 0)
            {
                _bannerText.text = UiKit.Clean(_gm.Banner);
                _bannerGroup.alpha = Mathf.Min(1f, _gm.BannerTimer / 0.4f);
            }
            else _bannerGroup.alpha = 0f;

            // First-run hints, story level 1 only.
            if (_gm.ModeNow == LaunchMode.Story && Session.LevelIndex == 0
                && _gm.MissionTime < 30f && (!_movedOnce || !_struckOnce || !_jumpedOnce))
            {
                _hintText.text = !_movedOnce
                    ? "DRAG THE LEFT SIDE OF THE SCREEN TO MOVE"
                    : !_struckOnce
                        ? "TAP STRIKE WHEN AN ENEMY IS CLOSE"
                        : "TAP JUMP TO VAULT COVER — OR LEAP AT A WALL TO RUN IT";
            }
            else if (Missions.MissionDirector.Active != null && Missions.MissionDirector.Active.Stage != null && !string.IsNullOrEmpty(Missions.MissionDirector.Active.Stage.hint))
            {
                _hintText.text = Missions.MissionDirector.Active.Stage.hint.ToUpperInvariant();
            }
            else
            {
                _hintText.text = "";
            }
        }

        private void UpdateMarkers()
        {
            if (_cam == null) return;
            var used = 0;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead) continue;
                if (used >= MarkerBudget) break;
                var m = GetMarker(used++);
                var sp = _cam.WorldToScreenPoint(e.transform.position + Vector3.up * 2.4f);
                var scale = 1f / _canvas.scaleFactor;
                var onScreen = sp.z > 0 && sp.x > 0 && sp.x < UnityEngine.Screen.width
                               && sp.y > 0 && sp.y < UnityEngine.Screen.height;
                var locked = _combat != null && _combat.LockedTarget == e;
                // The bar belongs to enemies you're actually fighting: it appears
                // on the hit and fades over 2s, so a busy screen isn't wallpapered
                // with health bars. A locked target keeps its bar while locked.
                var sinceHit = Time.unscaledTime - e.LastHitTime;
                var showBar = locked || e.GuardBroken || sinceHit < HpBarSeconds;
                var barAlpha = locked ? 1f
                    : Mathf.Clamp01((HpBarSeconds - sinceHit) / HpBarFade);

                // Glyph is set once per enemy per frame; Icon() caches by name.
                if (m.weapon != null)
                {
                    m.weapon.sprite = UiKit.Icon(WeaponIcon(e.weapon));
                    m.weapon.enabled = showBar || !onScreen;
                    m.weapon.color = new Color(0.95f, 0.94f, 0.9f,
                        onScreen ? 0.85f * barAlpha : 0.9f);
                }

                if (onScreen)
                {
                    m.back.enabled = showBar;
                    m.fill.enabled = showBar;
                    m.arrow.enabled = false;
                    m.root.anchoredPosition = new Vector2(sp.x * scale, sp.y * scale);
                    m.fill.fillAmount = Mathf.Clamp01(e.Hp / e.maxHp);
                    // A broken guard is the single most actionable thing on screen,
                    // so the bar turns gold for the whole opening rather than
                    // needing a separate readout.
                    m.fill.color = e.GuardBroken
                        ? new Color(1f, 0.82f, 0.42f, Mathf.Max(0.85f, barAlpha))
                        : HealthColor(e, barAlpha);
                    // The cycled target wears an ember tint so the lock is legible.
                    m.back.color = locked
                        ? new Color(UiKit.Ember.r, UiKit.Ember.g, UiKit.Ember.b, 0.85f)
                        : new Color(0, 0, 0, 0.55f * barAlpha);
                    m.root.localScale = Vector3.one * (locked ? 1.3f : 1f);
                }
                else
                {
                    var p = new Vector2(sp.x, sp.y);
                    if (sp.z < 0) p = new Vector2(UnityEngine.Screen.width - p.x, 40);
                    p.x = Mathf.Clamp(p.x, 30, UnityEngine.Screen.width - 30);
                    p.y = Mathf.Clamp(p.y, 30, UnityEngine.Screen.height - 30);
                    // Off-screen: the arrow carries the same HP read, so you can
                    // tell a wounded flanker from a fresh one before it arrives.
                    m.back.enabled = showBar;
                    m.fill.enabled = showBar;
                    m.arrow.enabled = true;
                    m.root.anchoredPosition = p * scale;
                    m.fill.fillAmount = Mathf.Clamp01(e.Hp / e.maxHp);
                    m.fill.color = HealthColor(e, barAlpha);
                    m.back.color = new Color(0, 0, 0, 0.55f * barAlpha);
                    m.root.localScale = Vector3.one * (locked ? 1.25f : 1f);
                    m.arrow.color = locked ? UiKit.Ember
                        : HealthColor(e, 0.9f); // arrow itself reads health too
                }
            }
            for (var i = used; i < _markers.Count; i++)
            {
                _markers[i].back.enabled = false;
                _markers[i].fill.enabled = false;
                _markers[i].arrow.enabled = false;
                if (_markers[i].weapon != null) _markers[i].weapon.enabled = false;
                _markers[i].root.localScale = Vector3.one;
            }
        }

        /// <summary>How long an enemy's HP bar stays up after a hit, and its fade tail.</summary>
        private const float HpBarSeconds = 2f;
        private const float HpBarFade = 0.6f;

        /// <summary>Ember when healthy, blood when nearly dead — readable at a glance.</summary>
        private static Color HealthColor(EnemyBrain e, float alpha)
        {
            var frac = e.maxHp > 0f ? Mathf.Clamp01(e.Hp / e.maxHp) : 1f;
            var c = Color.Lerp(UiKit.Blood, UiKit.Ember, frac);
            return new Color(c.r, c.g, c.b, alpha);
        }

        private Marker GetMarker(int i)
        {
            while (_markers.Count <= i)
            {
                var root = UiKit.Rect(_markerLayer, "Marker", Vector2.zero, Vector2.zero,
                    new Vector2(60, 8));
                var back = UiKit.Img(root, null, new Color(0, 0, 0, 0.5f));
                var fillRt = UiKit.Rect(root, "fill", new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(58, 6));
                var fill = UiKit.Img(fillRt, null, UiKit.Ember);
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.sprite = Sprite.Create(Texture2D.whiteTexture,
                    new UnityEngine.Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
                var arrowRt = UiKit.Rect(root, "arrow", new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(18, 18));
                arrowRt.localRotation = Quaternion.Euler(0, 0, 45);
                var arrow = UiKit.Img(arrowRt, null, new Color(1f, 0.35f, 0.25f, 0.9f));
                // Weapon glyph rides above the bar so an off-screen threat is
                // identifiable before it arrives — an axe is not an archer.
                var wpnRt = UiKit.Rect(root, "wpn", new Vector2(0.5f, 0.5f),
                    new Vector2(0, 15), new Vector2(20, 20));
                var wpn = UiKit.Img(wpnRt, null, UiKit.Pale);
                _markers.Add(new Marker
                    { root = root, back = back, fill = fill, arrow = arrow, weapon = wpn });
            }
            return _markers[i];
        }

        // -------------------------------------------------------------- stick

        private void ReadStick()
        {
            if (_gm.State != GameManager.Phase.Playing)
            {
                // A finger lifted off a result card is never seen here, and a
                // destroyed button sends no PointerUp. Let go of everything, or a
                // revived Renzo keeps the old stick (a slow creep) or crouch.
                _stickFinger = -1;
                _camFinger = -1;
                EmberInput.ResetHeld();
                return;
            }

            if (Sections.SideScroll.Mapping)
            {
                // The arrows drive; a shade under full deflection runs without tripping sprint.
                _stickFinger = -1;
                EmberInput.TouchMove = new Vector2(_sideDir * 0.92f, 0f);
                EmberInput.TouchActive = _sideDir != 0f;
                return;
            }

            EmberInput.TouchActive = _stickFinger >= 0;
            foreach (var t in Input.touches)
            {
                if (t.phase == TouchPhase.Began && _stickFinger < 0
                    && t.position.x < UnityEngine.Screen.width * 0.45f)
                {
                    _stickFinger = t.fingerId;
                    _stickOrigin = t.position;
                    _stickPos = t.position;
                }
                // Right-side drags that miss the buttons orbit the camera.
                else if (t.phase == TouchPhase.Began && _camFinger < 0
                    && t.fingerId != _stickFinger
                    && t.position.x >= UnityEngine.Screen.width * 0.45f
                    && !(EventSystem.current != null
                         && EventSystem.current.IsPointerOverGameObject(t.fingerId)))
                {
                    _camFinger = t.fingerId;
                    _camLast = t.position;
                }
                else if (t.fingerId == _camFinger)
                {
                    if (t.phase is TouchPhase.Ended or TouchPhase.Canceled)
                    {
                        _camFinger = -1;
                    }
                    else
                    {
                        EmberInput.AddCamYaw((t.position.x - _camLast.x)
                            * (220f / UnityEngine.Screen.width)); // full swipe ≈ 220°
                        // Drag up → camera drops to see farther up the road.
                        EmberInput.AddCamPitch((_camLast.y - t.position.y)
                            * (80f / UnityEngine.Screen.height));
                        _camLast = t.position;
                    }
                }
                else if (t.fingerId == _stickFinger)
                {
                    if (t.phase is TouchPhase.Ended or TouchPhase.Canceled)
                    {
                        _stickFinger = -1;
                        EmberInput.TouchMove = Vector2.zero;
                        EmberInput.TouchActive = false;
                    }
                    else
                    {
                        _stickPos = t.position;
                        var delta = (t.position - _stickOrigin)
                                    / (UnityEngine.Screen.dpi > 0 ? UnityEngine.Screen.dpi * 0.4f : 160f);
                        // Radial dead zone, remapped so 0.12 reads as 0 and the rim
                        // as 1: no drift from a resting thumb, no lurch at the edge.
                        const float dead = 0.12f;
                        var mag = delta.magnitude;
                        delta = mag <= dead ? Vector2.zero
                            : delta / mag * Mathf.Clamp01((mag - dead) / (1f - dead));
                        EmberInput.TouchMove = delta;
                        EmberInput.TouchActive = true;
                        if (delta.sqrMagnitude > 0.1f) _movedOnce = true;
                    }
                }
            }
            if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
                _movedOnce = true;
        }

        private void UpdateStickVisual()
        {
            var shown = !Sections.SideScroll.Mapping; // the arrows replace it in side view
            _stickBase.gameObject.SetActive(shown);
            _stickKnob.gameObject.SetActive(shown);
            if (!shown) return;
            var active = _stickFinger >= 0;
            _stickGroup.alpha = active ? 1f : 0.42f;
            _stickKnobGroup.alpha = active ? 1f : 0.5f;
            if (!active)
            {
                _stickBase.anchoredPosition = StickHome;
                _stickKnob.anchoredPosition = StickHome;
                return;
            }
            var scale = 1f / _canvas.scaleFactor;
            // Touches are in screen pixels; the stick lives inside the safe area.
            var inset = UnityEngine.Screen.safeArea.position;
            var o = (_stickOrigin - inset) * scale;
            var p = o + Vector2.ClampMagnitude((_stickPos - inset) * scale - o, 62);
            _stickBase.anchoredPosition = o;
            _stickKnob.anchoredPosition = p;
        }

        // ------------------------------------------------------------- result

        private void BuildResult()
        {
            Dim(0.92f);
            if (_gm.State == GameManager.Phase.Won) BuildVictory();
            else BuildDefeat();
        }

        private void BuildVictory()
        {
            var r = _gm.MissionResult();
            var t = Mathf.RoundToInt(_gm.MissionTime);
            var duel = _gm.ModeNow == LaunchMode.Duel && _gm.CurrentDuel != null;

            UiKit.Kicker(_screenRoot, duel ? "DUEL" : "MISSION", new Vector2(0.5f, 1), new Vector2(0, -70),
                new Vector2(600, 18));
            UiKit.Label(_screenRoot, duel ? "VICTORY" : "MISSION COMPLETE", 40, UiKit.Pale,
                new Vector2(0.5f, 1), new Vector2(0, -108), new Vector2(900, 52), display: true);
            UiKit.Accent(_screenRoot, new Vector2(0.5f, 1), new Vector2(0, -140), 36);

            // Stars: quiet reveal, no fireworks.
            var stars = duel ? 0 : _gm.StarsEarned;
            if (!duel)
                for (var i = 0; i < 3; i++)
                {
                    var s = UiKit.Rect(_screenRoot, "star", new Vector2(0.5f, 1), new Vector2((i - 1) * 44f, -186),
                        new Vector2(28, 28));
                    var img = UiKit.Img(s, i < stars ? UiKit.Star : UiKit.StarOutline,
                        i < stars ? UiKit.EmberBright : new Color(1, 1, 1, 0.18f));
                    if (i < stars) StartCoroutine(StarFlyIn(s, img, 0.35f + i * 0.18f));
                }

            var opt = _gm.OptionalObjectives;
            var rows = new System.Collections.Generic.List<(string k, string v)>
            {
                ("TIME", $"{t / 60}:{t % 60:00}"),
                ("RANK", r.rank),
                ("ENEMIES DEFEATED", _gm.Kills.ToString()),
                ("OBJECTIVE", duel ? $"{_gm.CurrentDuel.name} falls" : "Complete"),
            };
            if (opt.total > 0) rows.Add(("OPTIONAL OBJECTIVES", $"{opt.done} of {opt.total}"));
            var reward = $"+{_gm.ShardsEarned} shards";
            if (_gm.BonusShardsEarned > 0) reward += $"  ·  {_gm.BonusShardsEarned} from optional";
            rows.Add(("REWARD", reward));

            var y = -236f;
            foreach (var (k, v) in rows)
            {
                UiKit.Kicker(_screenRoot, k, new Vector2(0.5f, 1), new Vector2(-150, y), new Vector2(280, 16),
                    color: UiKit.Faint, align: TextAnchor.MiddleRight);
                UiKit.Label(_screenRoot, UiKit.Clean(v), 15, k == "RANK" ? UiKit.EmberBright : UiKit.Pale,
                    new Vector2(0.5f, 1), new Vector2(160, y), new Vector2(300, 18), align: TextAnchor.MiddleLeft)
                    .characterSpacing = 2f;
                UiKit.Separator(_screenRoot, new Vector2(0.5f, 1), new Vector2(0, y - 14), 600, 0.06f);
                y -= 30f;
            }

            var nextLabel = "NEXT MISSION";
            if (duel && _gm.CurrentDuel != null && _gm.CurrentDuel.defeat.Length > 0)
            {
                // A duel does not end at HP 0 and a victory card — the opponent
                // gets a last word, and it moves the story on.
                var lines = _gm.CurrentDuel.defeat;
                var dy = y - 6f;
                foreach (var raw in lines)
                {
                    var bar = raw.IndexOf('|');
                    var who = bar > 0 ? raw.Substring(0, bar) : "";
                    var text = bar > 0 ? raw.Substring(bar + 1) : raw;
                    if (who.Length > 0)
                        UiKit.Kicker(_screenRoot, who, new Vector2(0.5f, 1), new Vector2(0, dy),
                            new Vector2(680, 12), color: UiKit.Ember, align: TextAnchor.MiddleCenter);
                    var line = UiKit.Paragraph(_screenRoot, UiKit.Clean(text), 13, UiKit.Pale,
                        new Vector2(0.5f, 1), new Vector2(0, dy - 14), new Vector2(700, 34), TextAnchor.UpperCenter);
                    line.fontStyle = FontStyles.Italic;
                    dy -= 52f;
                }
            }
            if (!duel && _gm.CurrentLevel != null && !string.IsNullOrEmpty(_gm.CurrentLevel.debrief))
            {
                var debrief = UiKit.Paragraph(_screenRoot, _gm.CurrentLevel.debrief, 13, UiKit.Dim,
                    new Vector2(0.5f, 1), new Vector2(0, y - 6), new Vector2(680, 40));
                debrief.fontStyle = FontStyles.Italic;

                // Never "mission complete" and then some other level. The ending
                // is the reason the next mission exists, so it is said here, and
                // the button names where that reason leads.
                var mission = Campaign.Campaign.Get(_gm.CurrentLevel.id);
                var following = Campaign.Campaign.Get(_gm.CurrentLevel.id + 1);
                if (mission != null && !string.IsNullOrEmpty(mission.nextReason))
                {
                    UiKit.Kicker(_screenRoot, following != null ? $"NEXT — {following.name}" : "THE END",
                        new Vector2(0.5f, 1), new Vector2(0, y - 46), new Vector2(680, 14),
                        color: UiKit.Ember, align: TextAnchor.MiddleCenter);
                    UiKit.Paragraph(_screenRoot, UiKit.Clean(mission.nextReason), 12, UiKit.Pale,
                        new Vector2(0.5f, 1), new Vector2(0, y - 62), new Vector2(680, 34), TextAnchor.UpperCenter);
                }
                if (following != null) nextLabel = $"{following.id:00} {following.name}";
                else nextLabel = "RETURN TO YORUNE";
            }

            var buttons = new System.Collections.Generic.List<(string label, System.Action action)>();
            if (_gm.CanDoubleVictory && MonetizationManager.Instance.IsOffered(AdPlacement.DoubleVictory))
            {
                buttons.Add(($"+ 2X SHARDS (+{_gm.ShardsEarned}) (AD)", () => PromptDoubleRewardVictory()));
            }

            if (duel)
            {
                buttons.Add(("NEXT OPPONENT", () => AfterInterstitial(() => _gm.NextDuel(), true)));
                buttons.Add(("REMATCH", () => AfterInterstitial(() => _gm.Retry(), true)));
                buttons.Add(("MENU", () => AfterInterstitial(() => _gm.OpenMenu(), true)));
            }
            else
            {
                var eligible = _gm.CurrentLevel != null && _gm.CurrentLevel.id
                    >= MonetizationManager.Instance.Settings.firstStoryMissionWithAd;
                buttons.Add((nextLabel, () => AfterInterstitial(() => _gm.NextStoryLevel(), eligible)));
                buttons.Add(("REPLAY", () => AfterInterstitial(() => _gm.Retry(), eligible)));
                buttons.Add(("MENU", () => AfterInterstitial(() => _gm.OpenMenu(), eligible)));
            }
            ResultButtons(buttons.ToArray());

            if (!_victoryAdTried && Application.isPlaying)
            {
                _victoryAdTried = true;
                StartCoroutine(VictoryAd(duel || _gm.CurrentLevel != null && _gm.CurrentLevel.id
                    >= MonetizationManager.Instance.Settings.firstStoryMissionWithAd));
            }
        }

        /// <summary>
        /// The interstitial plays by itself once a mission is won (pacing allowing).
        /// The card takes no taps until then, so nothing can be hit by accident
        /// as the ad appears.
        /// </summary>
        private IEnumerator VictoryAd(bool eligible)
        {
            var card = _screenRoot;
            if (!card.TryGetComponent(out CanvasGroup group)) group = card.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            yield return new WaitForSecondsRealtime(1.2f);
            System.Action open = () => { if (group != null) group.interactable = true; };
            if (_screen == Screen.Result) yield return WhenAdReady(open, eligible);
            else open();
        }

        /// <summary>An ad still loading gets a few more seconds before the player is let through.</summary>
        private IEnumerator WhenAdReady(System.Action then, bool eligible)
        {
            var ads = MonetizationManager.Instance;
            ads.Preload(AdPlacement.MissionTransition);
            var until = Time.realtimeSinceStartup + 4f;
            while (eligible && ads.IsOffered(AdPlacement.MissionTransition) && ads.Status(AdPlacement.MissionTransition).Available
                   && !ads.IsReady(AdPlacement.MissionTransition) && Time.realtimeSinceStartup < until)
                yield return null;
            ads.ShowPacedInterstitial(then, eligible);
        }

        private void BuildDefeat()
        {
            UiKit.Kicker(_screenRoot, "THE LANTERN GUTTERS", new Vector2(0.5f, 1), new Vector2(0, -70),
                new Vector2(600, 18));
            UiKit.Label(_screenRoot, "BUT IT DOES NOT GO OUT", 32, UiKit.Pale, new Vector2(0.5f, 1),
                new Vector2(0, -108), new Vector2(900, 44), display: true);
            UiKit.Accent(_screenRoot, new Vector2(0.5f, 1), new Vector2(0, -140), 36);
            if (_gm.ModeNow == LaunchMode.Endless)
            {
                BuildRunReport();
                var endlessBtns = new System.Collections.Generic.List<(string label, System.Action action)>();
                if (_gm.CanRevive)
                {
                    endlessBtns.Add(($"+ {_gm.NextWind} (AD)", () => PromptReviveAd()));
                }
                endlessBtns.Add(("RISE AGAIN", () => _gm.Retry()));
                endlessBtns.Add(("THE FORGE", () => SetScreen(Screen.Forge)));
                endlessBtns.Add(("MENU", () => _gm.OpenMenu()));
                ResultButtons(endlessBtns.ToArray());
                return;
            }
            var t = Mathf.RoundToInt(_gm.MissionTime);
            UiKit.Label(_screenRoot,
                $"{t / 60}:{t % 60:00}   ·   {_gm.Kills} defeated   ·   {Mathf.RoundToInt(_gm.DamageTaken)} damage taken",
                14, UiKit.Dim, new Vector2(0.5f, 1), new Vector2(0, -190), new Vector2(800, 20));

            var defeatButtons = new System.Collections.Generic.List<(string label, System.Action action)>();
            if (_gm.CanRevive)
            {
                defeatButtons.Add(($"+ {_gm.NextWind} (AD)", () => PromptReviveAd()));
            }
            defeatButtons.Add(("RISE AGAIN", () => _gm.Retry()));
            defeatButtons.Add(("MENU", () => _gm.OpenMenu()));
            ResultButtons(defeatButtons.ToArray());
        }

        /// <summary>
        /// The run report. Score is the headline because score is what the
        /// modifiers were wagered on; everything else is the evidence for it.
        /// </summary>
        private void BuildRunReport()
        {
            UiKit.Label(_screenRoot, $"{Endless.RunStats.Score:N0}", 48, UiKit.EmberBright,
                new Vector2(0.5f, 1), new Vector2(0, -196), new Vector2(600, 56), display: true);
            UiKit.Kicker(_screenRoot, Endless.RunStats.NewScoreRecord ? "A NEW BEST" : "POINTS",
                new Vector2(0.5f, 1), new Vector2(0, -236), new Vector2(600, 16),
                color: Endless.RunStats.NewScoreRecord ? UiKit.Ember : UiKit.Faint);

            var t = Mathf.RoundToInt(Endless.RunStats.Time);
            var stats = new (string label, string value, bool record)[]
            {
                ("DEPTH", Endless.RunStats.Depth.ToString(), Endless.RunStats.NewDepthRecord),
                ("SURVIVED", Endless.RunStats.TimeText(t), Endless.RunStats.NewTimeRecord),
                ("KILLS", Endless.RunStats.Kills.ToString(), false),
                ("THREAD", $"×{Endless.RunStats.BestCombo}", false),
                ("MARCHED", $"{Endless.RunStats.Distance}m", false),
            };
            for (var i = 0; i < stats.Length; i++)
            {
                var (label, value, record) = stats[i];
                var x = (i - (stats.Length - 1) * 0.5f) * 150f;
                UiKit.Label(_screenRoot, value, 22, record ? UiKit.EmberBright : UiKit.Pale,
                    new Vector2(0.5f, 1), new Vector2(x, -278), new Vector2(140, 26));
                UiKit.Kicker(_screenRoot, label, new Vector2(0.5f, 1), new Vector2(x, -300), new Vector2(140, 14),
                    color: record ? UiKit.Ember : UiKit.Faint);
            }
            UiKit.Separator(_screenRoot, new Vector2(0.5f, 1), new Vector2(0, -318), 760, 0.08f);
            UiKit.Label(_screenRoot,
                $"WAGER ×{Endless.RunModifiers.ActiveScoreMultiplier:0.00}   ·   "
                + Endless.RunModifiers.Describe(Endless.RunModifiers.Active),
                12, UiKit.Dim, new Vector2(0.5f, 1), new Vector2(0, -334), new Vector2(1000, 16));
            UiKit.Label(_screenRoot,
                $"+{Endless.RunStats.RyoEarned:N0} ryo"
                + (Endless.RunStats.ShardsEarned > 0 ? $"   ·   +{Endless.RunStats.ShardsEarned} shards" : ""),
                15, UiKit.EmberBright, new Vector2(0.5f, 1), new Vector2(0, -358), new Vector2(800, 20));

            if ((Endless.RunStats.RyoToDouble > 0 || Endless.RunStats.ShardsToDouble > 0)
                && MonetizationManager.Instance.IsOffered(AdPlacement.DoubleMarch))
            {
                AdReadyGate.Attach(UiKit.MakeButton(_screenRoot,
                    $"+ DOUBLE MARCH SPOILS (+{Endless.RunStats.RyoToDouble:N0} RYO) (AD)",
                    new Vector2(0.5f, 1), new Vector2(0, -396), new Vector2(380, 40),
                    () => PromptDoubleRewardEndless(), 12, primary: true), AdPlacement.DoubleMarch);
            }
        }

        /// <summary>Leave the result card through a paced interstitial (usually none).</summary>
        private static void AfterInterstitial(System.Action next, bool eligible) =>
            MonetizationManager.Instance.ShowPacedInterstitial(next, eligible);

        private const string AdFailed = "NO REWARD — THE AD DID NOT FINISH OR IS NOT READY";

        private void PromptReviveAd() =>
            MonetizationManager.Instance.ShowRewardedAd(AdPlacement.Revive,
                () => _gm.RevivePlayer(0.5f), () => Toast(AdFailed));

        private void PromptDoubleRewardVictory() =>
            MonetizationManager.Instance.ShowRewardedAd(AdPlacement.DoubleVictory, () =>
            {
                _gm.DoubleVictoryRewards();
                SetScreen(Screen.Result);
                Toast($"REWARDS DOUBLED  ·  +{_gm.ShardsEarned} SHARDS  ·  +150 RYO");
            }, () => Toast(AdFailed));

        private void PromptDoubleRewardEndless() =>
            MonetizationManager.Instance.ShowRewardedAd(AdPlacement.DoubleMarch, () =>
            {
                var ryo = Endless.RunStats.RyoToDouble;
                Endless.RunStats.DoubleSpoils();
                Sfx3D.Surge();
                SetScreen(Screen.Result);
                Toast($"SPOILS DOUBLED  ·  +{ryo:N0} RYO");
            }, () => Toast(AdFailed));

        // ------------------------------------------------------- ad offers

        /// <summary>The playable gameplay sections (test builds): one card each.</summary>
        private void BuildSections()
        {
            BuildEmberLayer();
            ScreenHeader("TEST BUILD", "GAMEPLAY SECTIONS");
            var all = System.Array.FindAll(Sections.SectionDefs.All, d => !d.hidden);
            for (var i = 0; i < all.Length; i++)
            {
                var def = all[i];
                var step = Mathf.Min(400f, 1540f / all.Length);
                var x = (i - (all.Length - 1) * 0.5f) * step;
                var card = UiKit.Rect(_screenRoot, "Section_" + def.id, new Vector2(0.5f, 0.5f), new Vector2(x, -20),
                    new Vector2(step - 20f, 330));
                UiKit.Surface(card, 0.7f);
                UiKit.Label(card, def.title, 17, UiKit.Pale, new Vector2(0.5f, 1f), new Vector2(0, -40),
                    new Vector2(step - 40f, 32), display: true);
                UiKit.Paragraph(card, def.blurb, 14, UiKit.Dim, new Vector2(0.5f, 1f), new Vector2(0, -82),
                    new Vector2(step - 50f, 150), TextAnchor.UpperCenter);
                UiKit.MakeButton(card, "PLAY", new Vector2(0.5f, 0f), new Vector2(0, 48), new Vector2(200, 56),
                    () =>
                    {
                        if (def.pilot != null) _gm.LaunchPilot(def.pilot, def.pilotId, def.level);
                        else _gm.LaunchSection(def.id);
                    }, 18, primary: true);
            }
            BackButton();
        }

        private static readonly AdPlacement[] WalletOffers =
            { AdPlacement.DailyBonus, AdPlacement.TreasureChest, AdPlacement.FreeCoins };

        private static bool AnyWalletOffer() =>
            System.Array.Exists(WalletOffers, MonetizationManager.Instance.IsOffered);

        private void PreloadAds(Screen s)
        {
            var ads = MonetizationManager.Instance;
            if (s is Screen.MenuRoot or Screen.Wallet) ads.Preload(WalletOffers);
            else if (s == Screen.Forge) ads.Preload(AdPlacement.ForgeSupplies);
            else if (s is Screen.Briefing or Screen.Hud)
                ads.Preload(AdPlacement.Revive, AdPlacement.MissionTransition,
                    _gm != null && _gm.ModeNow == LaunchMode.Endless
                        ? AdPlacement.DoubleMarch : AdPlacement.DoubleVictory);
        }

        private void BuildWallet()
        {
            BuildEmberLayer();
            ScreenHeader("THE PURSE", "WALLET");
            UiKit.Label(_screenRoot, $"{Core.Wallet.Ryo:N0} RYO", 30, UiKit.EmberBright, new Vector2(1f, 1f),
                new Vector2(-300, -86), new Vector2(400, 40), align: TextAnchor.MiddleRight);

            var offers = System.Array.FindAll(WalletOffers, MonetizationManager.Instance.IsOffered);
            for (var i = 0; i < offers.Length; i++)
            {
                var p = offers[i];
                var x = (i - (offers.Length - 1) * 0.5f) * 380f;
                var card = UiKit.Rect(_screenRoot, "Offer_" + p, new Vector2(0.5f, 0.5f), new Vector2(x, -20),
                    new Vector2(350, 260));
                UiKit.Surface(card, 0.7f);
                UiKit.Label(card, p switch
                    {
                        AdPlacement.DailyBonus => "DAILY BONUS",
                        AdPlacement.TreasureChest => "TREASURE CHEST",
                        _ => "FREE COINS",
                    }, 21, UiKit.Pale, new Vector2(0.5f, 1f), new Vector2(0, -40), new Vector2(320, 32), display: true);
                UiKit.Label(card, RewardText(p), 28, UiKit.EmberBright, new Vector2(0.5f, 1f),
                    new Vector2(0, -96), new Vector2(320, 36));
                OfferStatus(p, new Vector2(0.5f, 1f), new Vector2(0, -150), card);
                OfferButton(p, p == AdPlacement.TreasureChest ? "OPEN (AD)" : "CLAIM (AD)",
                    new Vector2(0.5f, 0f), new Vector2(0, 48), new Vector2(260, 56), card);
            }
            UiKit.Label(_screenRoot, "VISIT THE STORE: SPEND YOUR COINS ON WEAPON UPGRADES AND DYES", 18, UiKit.Pale,
                new Vector2(0.5f, 0f), new Vector2(0, 150), new Vector2(900, 26));
            UiKit.MakeButton(_screenRoot, "OPEN THE STORE", new Vector2(0.5f, 0f), new Vector2(0, 80),
                new Vector2(300, 56), () => SetScreen(Screen.Forge), 18, primary: true);
            BackButton();
        }

        private static string RewardText(AdPlacement p)
        {
            var c = MonetizationManager.Instance.Settings.Get(p);
            return c.ryoMax > c.ryoMin ? $"+{c.ryoMin}–{c.ryoMax} RYO" : $"+{c.ryoMin} RYO";
        }

        private void OfferButton(AdPlacement p, string label, Vector2 anchor, Vector2 pos, Vector2 size,
            RectTransform parent = null)
        {
            var screen = _screen;
            AdReadyGate.Attach(UiKit.MakeButton(parent != null ? parent : _screenRoot, label, anchor, pos, size,
                () => MonetizationManager.Instance.ShowRyoOffer(p, amount =>
                {
                    Sfx3D.Confirm();
                    if (this == null) return;
                    SetScreen(screen);
                    Toast($"+{amount} RYO ADDED");
                }, () => { if (this != null) Toast(AdFailed); }), 15, primary: true), p);
        }

        private void OfferStatus(AdPlacement p, Vector2 anchor, Vector2 pos, RectTransform parent = null)
        {
            var label = UiKit.Label(parent != null ? parent : _screenRoot, "", 15, UiKit.Dim, anchor, pos,
                new Vector2(340, 22));
            _offerLabels.Add((label, p));
            _offerPoll = 0f;
        }

        /// <summary>Banner visibility every frame; offer countdowns twice a second.</summary>
        private void UpdateAdUi()
        {
            Vector2? corner = null;
            if (_bannerSlot != null && _screen == Screen.MenuRoot && !_settingsOpen)
            {
                var c = new Vector3[4];
                _bannerSlot.GetWorldCorners(c);   // overlay canvas: world = screen pixels
                corner = new Vector2(UnityEngine.Screen.width - c[0].x, c[2].y);
            }
            MonetizationManager.Instance.SetMenuBanner(corner);

            if (_offerLabels.Count == 0 || (_offerPoll -= Time.unscaledDeltaTime) > 0f) return;
            _offerPoll = 0.5f;
            var ads = MonetizationManager.Instance;
            foreach (var (label, p) in _offerLabels)
            {
                if (label == null) continue;
                var st = ads.Status(p);
                var t = System.TimeSpan.FromSeconds(st.SecondsLeft);
                label.text = st.CapReached ? "DONE FOR TODAY — BACK TOMORROW"
                    : st.SecondsLeft > 0 ? $"NEXT IN {(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
                    : ads.IsReady(p) ? "WATCH AN AD TO CLAIM" : "NO AD AVAILABLE RIGHT NOW";
            }
        }

        /// <summary>A short message on any screen; the mission banner only draws during play.</summary>
        private void Toast(string text)
        {
            var label = UiKit.Label(_root, text, 18, UiKit.EmberBright, new Vector2(0.5f, 1f),
                new Vector2(0, -24), new Vector2(900, 28));
            label.raycastTarget = false;
            StartCoroutine(Fade(label));
        }

        private static IEnumerator Fade(TMP_Text label)
        {
            yield return new WaitForSecondsRealtime(2.5f);
            if (label != null) Destroy(label.gameObject);
        }

        private void DailyLine()
        {
            var lines = new System.Collections.Generic.List<string>();
            if (_gm.DailyShards > 0) lines.Add($"Daily challenge complete  +{_gm.DailyShards}");
            if (_gm.WeeklyShards > 0) lines.Add($"Weekly challenge complete  +{_gm.WeeklyShards}");
            if (!string.IsNullOrEmpty(_gm.FeatsLine)) lines.Add(UiKit.Clean(_gm.FeatsLine));
            for (var i = 0; i < lines.Count; i++)
                UiKit.Label(_screenRoot, lines[i], 12, UiKit.Ember, new Vector2(0.5f, 0),
                    new Vector2(0, 118 + i * 18), new Vector2(900, 16)).characterSpacing = 2f;
        }

        private void ResultButtons(params (string label, System.Action action)[] buttons)
        {
            DailyLine();
            // The primary button carries the next mission's name ("60 THE TRUTH
            // BENEATH YORUNE"), which at 200 px ran into REPLAY beside it.
            const float primaryW = 320f, otherW = 180f, gap = 16f;
            var left = -(primaryW + (buttons.Length - 1) * (otherW + gap)) * 0.5f;
            for (var i = 0; i < buttons.Length; i++)
            {
                var w = i == 0 ? primaryW : otherW;
                var x = left + w * 0.5f;
                left += w + gap;
                var (label, action) = buttons[i];
                var b = UiKit.MakeButton(_screenRoot, label, new Vector2(0.5f, 0), new Vector2(x, 60),
                    new Vector2(w, 50), () => { Sfx3D.Confirm(); action(); }, 13, primary: i == 0);
                if (label.EndsWith("(AD)"))
                    AdReadyGate.Attach(b, label.Contains("WIND") ? AdPlacement.Revive : AdPlacement.DoubleVictory);
            }
        }

        private IEnumerator RankReveal(TMP_Text rankText, string finalRank)
        {
            string[] ladder = { "D", "C", "B", "A", "S" };
            var target = System.Array.IndexOf(ladder, finalRank);
            for (var i = 0; i <= target; i++)
            {
                rankText.text = ladder[i];
                rankText.transform.localScale = Vector3.one * 1.5f;
                Sfx3D.Ui();
                var t = 0f;
                while (t < (i == target ? 0.3f : 0.14f))
                {
                    t += Time.deltaTime;
                    rankText.transform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, t / 0.14f);
                    yield return null;
                }
            }
            if (finalRank == "S")
            {
                rankText.color = UiKit.EmberBright;
                Sfx3D.Win();
            }
        }

        private IEnumerator StarFlyIn(RectTransform star, Image img, float delay)
        {
            star.localScale = Vector3.zero;
            yield return new WaitForSeconds(delay);
            Sfx3D.Confirm();
            var t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                var k = t / 0.3f;
                star.localScale = Vector3.one * (3f - 2.2f * Mathf.SmoothStep(0, 1, k));
                star.localRotation = Quaternion.Euler(0, 0, 180f * (1f - k));
                yield return null;
            }
            star.localScale = Vector3.one * 0.8f;
            var b = 0f;
            while (b < 0.15f)
            {
                b += Time.deltaTime;
                star.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, b / 0.15f);
                yield return null;
            }
        }
    }
}
