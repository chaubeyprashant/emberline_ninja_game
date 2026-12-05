using System.IO;
using Emberline.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Emberline.EditorTools
{
    /// <summary>
    /// The launch splash: Emberline's key art and title instead of the "Made with
    /// Unity" card. <see cref="Build"/> sets the game's display font over the art's
    /// empty left side and <see cref="Apply"/> wires it into PlayerSettings. The APK
    /// build calls <see cref="Apply"/> so a build can never ship the Unity card.
    /// </summary>
    public static class EmberSplash
    {
        private const string ArtPath = "Assets/Art/Splash/splash_art.png";
        private const string ScreenPath = "Assets/Art/Splash/splash_screen.png";
        public const string LogoPath = "Assets/Art/Splash/splash_logo.png";

        /// <summary>The dark of the key art's sky.</summary>
        public static readonly Color Background = new(0.12f, 0.11f, 0.12f);

        private static readonly Color Ember = new(0.96f, 0.49f, 0.22f);
        private static readonly Color Pale = new(0.72f, 0.76f, 0.84f);
        private const int W = 2000, H = 1116;

        /// <summary>Render the splash screen, then apply it. Run WITHOUT -nographics.</summary>
        [MenuItem("Emberline/Build Splash Screen")]
        public static void Build()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("SplashCam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Background;
            cam.orthographic = true;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;

            var canvas = new GameObject("SplashCanvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            var root = (RectTransform)canvas.transform;

            var art = Rect<RawImage>(root, "Art", Vector2.zero, new Vector2(W, H));
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes(ArtPath));
            art.texture = source;

            // Title in the empty sky, kept clear of the edges that wide and square screens crop.
            var title = Rect<TextMeshProUGUI>(root, "Title", new Vector2(-450f, 205f), new Vector2(640f, 170f));
            title.font = UiKit.DisplayFont;
            title.text = "EMBERLINE";
            title.enableAutoSizing = true;
            title.fontSizeMin = 60f;
            title.fontSizeMax = 150f;
            title.characterSpacing = 6f;
            title.color = Ember;
            title.alignment = TextAlignmentOptions.Center;

            var rule = Rect<Image>(root, "Rule", new Vector2(-450f, 105f), new Vector2(240f, 4f));
            rule.color = new Color(Ember.r, Ember.g, Ember.b, 0.6f);

            var studio = Rect<TextMeshProUGUI>(root, "Studio", new Vector2(-450f, 55f), new Vector2(640f, 60f));
            studio.font = UiKit.HeadingFont;
            studio.text = "ERGEBINS TECHNOLOGIES";
            studio.fontSize = 30f;
            studio.characterSpacing = 14f;
            studio.color = Pale;
            studio.alignment = TextAlignmentOptions.Center;

            Canvas.ForceUpdateCanvases();
            title.ForceMeshUpdate();
            studio.ForceMeshUpdate();
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;

            File.WriteAllBytes(ScreenPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(source);
            rt.Release();

            // Unity only holds the splash while a logo is up: give it an empty one.
            var blank = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            blank.SetPixels32(new Color32[64]);
            File.WriteAllBytes(LogoPath, blank.EncodeToPNG());
            Object.DestroyImmediate(blank);
            AssetDatabase.ImportAsset(ScreenPath);
            AssetDatabase.ImportAsset(LogoPath);
            Debug.Log($"[Emberline] Splash screen rendered to {ScreenPath}");

            Apply();
            AssetDatabase.SaveAssets();
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        /// <summary>Show our key art full screen; the Unity logo is off.</summary>
        public static void Apply()
        {
            AsSprite(ScreenPath, false);
            AsSprite(LogoPath, true);

            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            var screen = AssetDatabase.LoadAssetAtPath<Sprite>(ScreenPath);
            if (logo == null || screen == null)
            {
                Debug.LogWarning($"[Emberline] No splash art at {ScreenPath} - run Emberline/Build Splash Screen.");
                return;
            }

            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.background = screen;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;
            PlayerSettings.SplashScreen.backgroundColor = Background;
            // The overlay would wash the art out; it already is dark.
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static; // a zoom would push the title off
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2.5f, logo) };
            Debug.Log("[Emberline] Splash: key art full screen, Unity logo off");
        }

        private static void AsSprite(string path, bool transparent)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter ti) return;
            if (ti.textureType == TextureImporterType.Sprite && !ti.mipmapEnabled &&
                ti.spriteImportMode == SpriteImportMode.Single && ti.alphaIsTransparency == transparent) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = transparent;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
        }

        private static T Rect<T>(RectTransform parent, string name, Vector2 pos, Vector2 size) where T : Component
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return go.AddComponent<T>();
        }
    }
}
