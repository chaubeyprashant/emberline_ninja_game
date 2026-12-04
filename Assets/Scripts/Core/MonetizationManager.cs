using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using Unity.Services.Core;

namespace Emberline.Core
{
    public class MonetizationManager : MonoBehaviour, IDetailedStoreListener
    {
        private static MonetizationManager _instance;
        public static MonetizationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<MonetizationManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("MonetizationManager");
                        _instance = go.AddComponent<MonetizationManager>();
                    }
                }
                return _instance;
            }
            private set => _instance = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            var _ = Instance;
        }

        private readonly Queue<Action> _mainThread = new Queue<Action>();

        [Header("IAP Settings")]
        public const string RemoveAdsId = "remove_ads";
        public const string Coins100Id = "100_coins";

        private IStoreController _storeController;
        private IExtensionProvider _storeExtensionProvider;

        public bool HasRemovedAds
        {
            get => PlayerPrefs.GetInt("RemoveAds", 0) == 1;
            private set
            {
                PlayerPrefs.SetInt("RemoveAds", value ? 1 : 0);
                PlayerPrefs.Save();
                if (value) DropBanner();   // the interstitial slot empties on the next tick
            }
        }

        private async void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize ads synchronously on boot without awaiting cloud services
            InitializeAds();

            try
            {
                await UnityServices.InitializeAsync();
            }
            catch (Exception e)
            {
                // The usual cause is a project not linked to a Unity Cloud project
                // (Project Settings > Services). AdMob does not need it; purchasing
                // still starts below, but link the project before a store build.
                Debug.LogWarning($"[MonetizationManager] Unity Services did not start ({e.GetType().Name}): {e.Message}");
            }

            InitializePurchasing();
        }

        private void Update()
        {
            // One at a time, outside the lock: a callback that throws or loads a
            // scene must not strand the ones queued behind it.
            while (true)
            {
                Action next;
                lock (_mainThread)
                {
                    if (_mainThread.Count == 0) break;
                    next = _mainThread.Dequeue();
                }
                try { next?.Invoke(); }
                catch (Exception e) { Debug.LogException(e); }
            }
            // After the queue: an "opened" or "earned" callback is read first.
            WatchSession();
            MaintainSlots();
        }

        private void OnMainThread(Action action)
        {
            lock (_mainThread) _mainThread.Enqueue(action);
        }

        #region Ads Integration

        // Rewarded and interstitial ads expire after an hour.
        private const float AdLifetime = 55 * 60f;
        private const float LoadTimeout = 90f;
        private const float RewardGrace = 1f;     // a reward callback may trail the close
        private const float OpenTimeout = 8f;     // Show() that never opens must not freeze the game

        /// <summary>One preloaded ad per unit id; placements sharing a unit share it.</summary>
        private class Slot
        {
            public string Unit;
            public AdPlacement Placement;
            public AdFormat Format;
            public RewardedAd Rewarded;
            public InterstitialAd Interstitial;
            public bool Loading;
            public float LoadStarted, LoadedAt, RetryAt;
            public int Attempt, Generation;

            public bool HasAd => Rewarded != null || Interstitial != null;

            public void Drop()
            {
                Rewarded?.Destroy();
                Interstitial?.Destroy();
                Rewarded = null;
                Interstitial = null;
            }
        }

        private class PrefsStore : IAdStore
        {
            public long Get(string key) => long.TryParse(PlayerPrefs.GetString(key, "0"), out var v) ? v : 0;
            public void Set(string key, long value) => PlayerPrefs.SetString(key, value.ToString());
            public void Save() => PlayerPrefs.Save();
        }

        private readonly Dictionary<string, Slot> _slots = new();
        private readonly InterstitialPacer _pacer = new();
        private MonetizationSettings _settings;
        private AdLedger _ledger;
        private bool _adsReady, _wasOnline = true;
        private float _maintainAt;

        // The one full-screen ad on screen, if any.
        private AdShowSession _session;
        private float _shownAt, _settleAt;

        private BannerView _banner;
        private bool _bannerLoaded, _bannerVisible;
        private float _bannerRetryAt;
        private int _bannerAttempt;

        // A full-screen ad owns the game: time stops and the score goes quiet,
        // and both come back exactly as they were when it closes.
        private float _savedTimeScale = 1f;
        private bool _savedAudioPause, _inFullScreen;

        public MonetizationSettings Settings => _settings != null ? _settings : _settings = MonetizationSettings.Load();
        private AdLedger Ledger => _ledger ??= new AdLedger(new PrefsStore());

        private static bool TestBuild => Application.isEditor || Debug.isDebugBuild;

        private string UnitFor(AdPlacement p) =>
            Settings.UnitId(p, TestBuild, Application.platform == RuntimePlatform.IPhonePlayer);

        private static string LedgerKey(AdPlacement p) => "ad_" + p;

        /// <summary>Switched on and has a unit this build may request.</summary>
        public bool IsOffered(AdPlacement p)
        {
            if (HasRemovedAds && MonetizationSettings.Format(p) != AdFormat.Rewarded) return false;
            return Settings.Get(p).enabled && UnitFor(p).Length > 0;
        }

        /// <summary>Cooldown and daily cap, for the offer's status line.</summary>
        public AdLedger.Status Status(AdPlacement p)
        {
            var c = Settings.Get(p);
            return Ledger.Check(LedgerKey(p), c.cooldownSeconds, c.dailyCap);
        }

        /// <summary>The offer can be taken right now. "(AD)" buttons grey out while it is false.</summary>
        public bool IsReady(AdPlacement p)
        {
            if (!IsOffered(p) || !Status(p).Available) return false;
            if (Application.isEditor) return true;
            return _slots.TryGetValue(UnitFor(p), out var s) && CanShow(s);
        }

        private static bool CanShow(Slot s) =>
            Time.realtimeSinceStartup - s.LoadedAt < AdLifetime
            && (s.Rewarded != null && s.Rewarded.CanShowAd()
                || s.Interstitial != null && s.Interstitial.CanShowAd());

        /// <summary>Never over play, a briefing or a cutscene: menus and result cards only.</summary>
        private static bool Interruptible()
        {
            if (Story.IntroVideo.Active != null) return false;
            // A side-scrolling level's results card is a result screen too.
            if (Session.Mode == LaunchMode.Section && Sections.SectionRuntime.ShowResults) return true;
            var gm = SceneRefs.Game;
            // A death freezes the clock, so an intro it interrupted never ends:
            // that flag must not take the revive offer away.
            if (gm != null && gm.State == GameManager.Phase.Lost) return true;
            if (GameManager.CinematicActive) return false;
            return gm == null || gm.State is GameManager.Phase.Menu or GameManager.Phase.Won
                or GameManager.Phase.Lost;
        }

        /// <summary>True when European privacy rules require a way to change the ad choice.</summary>
        public bool PrivacyOptionsRequired
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                return ConsentInformation.PrivacyOptionsRequirementStatus ==
                       PrivacyOptionsRequirementStatus.Required;
#endif
            }
        }

        public void ShowPrivacyOptions()
        {
#if !UNITY_EDITOR
            ConsentForm.ShowPrivacyOptionsForm(error =>
            {
                OnMainThread(() =>
                {
                    if (error != null)
                        Debug.LogWarning($"[MonetizationManager] Privacy options: {error.Message}");
                });
            });
#endif
        }

        private void InitializeAds()
        {
#if UNITY_EDITOR
            Debug.Log("[MonetizationManager] AdMob is not shown in the Editor. Rewarded buttons grant the reward so the flow can be tested.");
#else
            Debug.Log("[MonetizationManager] Requesting ad consent.");
            var request = new ConsentRequestParameters
            {
                TagForUnderAgeOfConsent = false,
            };
#if DEVELOPMENT_BUILD
            // Test switches, development builds only. A file ads_debug.txt in the
            // app's files folder, one directive per line:
            //   eea              treat this phone as being in the EU (consent form shows)
            //   reset            forget the stored consent choice first
            //   device <id>      a test device: test ads only, never live ones. The id
            //                    is printed in logcat by the SDK on first launch.
            var debug = ReadAdsDebug();
            if (debug.reset) ConsentInformation.Reset();
            if (debug.eea || debug.devices.Count > 0)
                request.ConsentDebugSettings = new ConsentDebugSettings
                {
                    DebugGeography = debug.eea ? DebugGeography.EEA : DebugGeography.Disabled,
                    TestDeviceHashedIds = debug.devices,
                };
            if (debug.devices.Count > 0)
                MobileAds.SetRequestConfiguration(new RequestConfiguration { TestDeviceIds = debug.devices });
            Debug.Log($"[MonetizationManager] ads debug: eea={debug.eea} reset={debug.reset} devices={debug.devices.Count}");
#endif
            ConsentInformation.Update(request, updateError =>
            {
                OnMainThread(() =>
                {
                    if (updateError != null)
                        Debug.LogWarning($"[MonetizationManager] Consent info: {updateError.Message}");

                    ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                    {
                        OnMainThread(() =>
                        {
                            if (formError != null)
                                Debug.LogWarning($"[MonetizationManager] Consent form: {formError.Message}");
                            if (ConsentInformation.CanRequestAds())
                                StartMobileAds();
                            else
                                Debug.LogWarning("[MonetizationManager] The consent choice does not allow ads.");
                        });
                    });
                });
            });
#endif
        }

#if DEVELOPMENT_BUILD
        private static (bool eea, bool reset, List<string> devices) ReadAdsDebug()
        {
            var devices = new List<string>();
            bool eea = false, reset = false;
            var path = System.IO.Path.Combine(Application.persistentDataPath, "ads_debug.txt");
            if (!System.IO.File.Exists(path)) return (false, false, devices);
            foreach (var raw in System.IO.File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (line == "eea") eea = true;
                else if (line == "reset") reset = true;
                else if (line.StartsWith("device ")) devices.Add(line.Substring(7).Trim());
            }
            return (eea, reset, devices);
        }
#endif

        private void StartMobileAds()
        {
            Debug.Log("[MonetizationManager] Initializing AdMob.");
            MobileAds.Initialize(status =>
            {
                OnMainThread(() =>
                {
                    if (status == null)
                    {
                        Debug.LogError("[MonetizationManager] AdMob initialization failed.");
                        return;
                    }

                    Debug.Log("[MonetizationManager] AdMob initialization complete. Loading ads.");
                    _adsReady = true;
                    Preload(AdPlacement.Revive, AdPlacement.MissionTransition);
                });
            });
        }

        /// <summary>
        /// Keep an ad ready for these placements. Screens call it ahead of need;
        /// loading, retrying and expiry are handled from then on.
        /// </summary>
        public void Preload(params AdPlacement[] placements)
        {
            foreach (var p in placements)
            {
                var format = MonetizationSettings.Format(p);
                if (format == AdFormat.Banner || !IsOffered(p) || Status(p).CapReached) continue;
                var unit = UnitFor(p);
                if (!_slots.ContainsKey(unit))
                    _slots[unit] = new Slot { Unit = unit, Placement = p, Format = format };
            }
            _maintainAt = 0f;
        }

        private void MaintainSlots()
        {
            var now = Time.realtimeSinceStartup;
            if (!_adsReady || now < _maintainAt) return;
            _maintainAt = now + 1f;

            var online = Application.internetReachability != NetworkReachability.NotReachable;
            var reconnected = online && !_wasOnline;
            _wasOnline = online;

            foreach (var s in _slots.Values)
            {
                if (reconnected) s.RetryAt = 0f;
                if (s.Format == AdFormat.Interstitial && HasRemovedAds) { s.Drop(); continue; }
                if (s.HasAd && now - s.LoadedAt >= AdLifetime) s.Drop();
                if (s.Loading && now - s.LoadStarted > LoadTimeout) s.Loading = false;
                if (online && !s.HasAd && !s.Loading && now >= s.RetryAt) Load(s);
            }
        }

        private void Load(Slot s)
        {
            s.Loading = true;
            s.LoadStarted = Time.realtimeSinceStartup;
            var generation = ++s.Generation;
            Track("request", s.Placement);

            if (s.Format == AdFormat.Rewarded)
                RewardedAd.Load(s.Unit, new AdRequest(), (ad, error) => OnMainThread(() =>
                {
                    if (generation != s.Generation) { ad?.Destroy(); return; }
                    s.Rewarded = error == null ? ad : null;
                    if (s.Rewarded != null) ad.OnAdPaid += v => OnMainThread(() => LogPaid(s.Placement, v));
                    Loaded(s, error);
                }));
            else
                InterstitialAd.Load(s.Unit, new AdRequest(), (ad, error) => OnMainThread(() =>
                {
                    if (generation != s.Generation) { ad?.Destroy(); return; }
                    s.Interstitial = error == null ? ad : null;
                    if (s.Interstitial != null) ad.OnAdPaid += v => OnMainThread(() => LogPaid(s.Placement, v));
                    Loaded(s, error);
                }));
        }

        private static void Loaded(Slot s, LoadAdError error)
        {
            s.Loading = false;
            if (s.HasAd)
            {
                s.Attempt = 0;
                s.LoadedAt = Time.realtimeSinceStartup;
                Debug.Log($"[MonetizationManager] {s.Format} loaded.");
                return;
            }
            // No fill and network errors back off 2, 4, 8 ... 60 s.
            s.Attempt = Mathf.Min(s.Attempt + 1, 6);
            s.RetryAt = Time.realtimeSinceStartup + Mathf.Min(60f, Mathf.Pow(2f, s.Attempt));
            Track("failed", s.Placement, "load_" + (error != null ? error.GetCode().ToString() : "null"));
        }

        /// <summary>
        /// Show a rewarded ad. <paramref name="onReward"/> runs once, after the ad
        /// closes, only if the SDK reported the reward earned; every other ending
        /// runs <paramref name="onFailed"/>. Ignored while another ad is up.
        /// </summary>
        public void ShowRewardedAd(AdPlacement placement, Action onReward, Action onFailed = null)
        {
            if (_session != null) return;
            var refused = !IsOffered(placement) ? "not_offered"
                : !Status(placement).Available ? "capped"
                : !Interruptible() ? "gameplay" : null;
            Slot slot = null;
            if (refused == null && !Application.isEditor
                && (!_slots.TryGetValue(UnitFor(placement), out slot) || !CanShow(slot)))
                refused = "not_ready";
            if (refused != null)
            {
                Track("failed", placement, refused);
                Preload(placement);
                onFailed?.Invoke();
                return;
            }

            RewardedAd ad = null;
            var session = new AdShowSession(earned =>
            {
                FinishFullScreen();
                ad?.Destroy();
                if (earned)
                {
                    Ledger.Record(LedgerKey(placement));
                    Track("completed", placement);
                    Track("reward", placement);
                    onReward?.Invoke();
                }
                else
                {
                    Track("failed", placement, "not_earned");
                    onFailed?.Invoke();
                }
            });

            if (Application.isEditor)
            {
                _session = session;
                session.Earn();
                session.Close();
                return;
            }

            ad = slot.Rewarded;
            slot.Rewarded = null;   // this show owns it now; the slot reloads
            Begin(session);
            Follow(session, placement, h => ad.OnAdFullScreenContentOpened += h,
                h => ad.OnAdImpressionRecorded += h);
            ad.OnAdFullScreenContentFailed += error => OnMainThread(() =>
            {
                Track("failed", placement, "show_" + error.GetCode());
                session.Settle();
            });
            ad.OnAdFullScreenContentClosed += () => OnMainThread(() =>
            {
                session.Close();
                _settleAt = Time.realtimeSinceStartup + RewardGrace;
            });
            ad.Show(_ => OnMainThread(session.Earn));
        }

        /// <summary>
        /// A rewarded offer that pays Ryo (wallet and forge). The wallet is paid
        /// here, so the reward does not depend on the screen that asked.
        /// </summary>
        public void ShowRyoOffer(AdPlacement placement, Action<int> onPaid, Action onFailed = null) =>
            ShowRewardedAd(placement, () =>
            {
                var c = Settings.Get(placement);
                var amount = UnityEngine.Random.Range(c.ryoMin, Mathf.Max(c.ryoMin, c.ryoMax) + 1);
                Wallet.Earn(amount);
                onPaid?.Invoke(amount);
            }, onFailed);

        /// <summary>Call when a mission or duel is won; drives interstitial pacing.</summary>
        public void OnMissionComplete() => _pacer.MissionCompleted();

        /// <summary>
        /// Leave a result card through an interstitial if pacing allows, then
        /// continue with <paramref name="next"/> either way. Only where the caller
        /// says it is fair (<paramref name="eligible"/>: not the first missions).
        /// </summary>
        public void ShowPacedInterstitial(Action next, bool eligible)
        {
            if (_session != null) return;
            const AdPlacement p = AdPlacement.MissionTransition;
            var c = Settings.Get(p);
            Slot slot = null;
            // Say why when no ad plays: a silent skip cannot be diagnosed on a phone.
            var skipped = !eligible ? "not_eligible"
                : Application.isEditor ? "editor"
                : !IsOffered(p) ? "not_offered"
                : !Interruptible() ? "gameplay"
                : !_pacer.Due(Time.realtimeSinceStartup, Settings.missionsPerInterstitial,
                    c.cooldownSeconds, Settings.interstitialsPerSession) ? "pacing"
                : !Status(p).Available ? "capped"
                : !_slots.TryGetValue(UnitFor(p), out slot) || !CanShow(slot) ? "not_ready"
                : null;
            if (skipped != null)
            {
                Track("failed", p, "skipped_" + skipped);
                Preload(p);
                next?.Invoke();
                return;
            }

            var ad = slot.Interstitial;
            slot.Interstitial = null;
            var session = new AdShowSession(_ =>
            {
                FinishFullScreen();
                ad.Destroy();
                next?.Invoke();
            });
            Begin(session);
            Follow(session, p, h => ad.OnAdFullScreenContentOpened += h,
                h => ad.OnAdImpressionRecorded += h);
            ad.OnAdFullScreenContentFailed += error => OnMainThread(() =>
            {
                Track("failed", p, "show_" + error.GetCode());
                session.Settle();
            });
            ad.OnAdFullScreenContentClosed += () => OnMainThread(() =>
            {
                if (!session.Settled) Track("completed", p);
                session.Settle();
            });
            _pacer.Shown();
            Ledger.Record(LedgerKey(p));
            ad.Show();
        }

        private void Follow(AdShowSession session, AdPlacement p, Action<Action> opened, Action<Action> impression)
        {
            opened(() => OnMainThread(() => session.Opened = true));
            impression(() => OnMainThread(() =>
            {
                session.Opened = true;
                Track("impression", p);
            }));
        }

        private void Begin(AdShowSession session)
        {
            _session = session;
            _shownAt = Time.realtimeSinceStartup;
            SetMenuBanner(null);
            if (_inFullScreen) return;
            _inFullScreen = true;
            _savedTimeScale = Time.timeScale;
            _savedAudioPause = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }

        private void FinishFullScreen()
        {
            _session = null;
            _maintainAt = 0f;
            _pacer.FullScreenEnded(Time.realtimeSinceStartup);
            if (!_inFullScreen) return;
            _inFullScreen = false;
            Time.timeScale = _savedTimeScale;
            AudioListener.pause = _savedAudioPause;
        }

        private void WatchSession()
        {
            if (_session == null) return;
            var now = Time.realtimeSinceStartup;
            if (_session.Closed && now >= _settleAt) _session.Settle();
            else if (!_session.Opened && !_session.Closed && now - _shownAt > OpenTimeout) _session.Settle();
        }

        /// <summary>Safe during teardown: never creates the manager.</summary>
        public static void HideMenuBanner()
        {
            if (_instance != null) _instance.SetMenuBanner(null);
        }

        /// <summary>
        /// The menu reports each frame the empty screen area (pixels, measured from
        /// the bottom-right corner) it can spare, or null to hide the banner. The
        /// banner is shown only when it fits entirely inside that area.
        /// </summary>
        public void SetMenuBanner(Vector2? freeCorner)
        {
            const AdPlacement p = AdPlacement.MenuBanner;
            var show = false;
            if (freeCorner.HasValue && _adsReady && _session == null && IsOffered(p) && Interruptible())
            {
                var scale = MobileAds.Utils.GetDeviceScale();
                show = 320f * scale <= freeCorner.Value.x && 50f * scale <= freeCorner.Value.y;
            }

            if (!show)
            {
                // Hidden under an overlay; gone altogether once play starts.
                if (_banner != null && !Interruptible()) DropBanner();
                else if (_bannerVisible) { _banner.Hide(); _bannerVisible = false; }
                return;
            }

            if (_banner != null)
            {
                if (!_bannerVisible) { _banner.Show(); _bannerVisible = true; }
                return;
            }
            if (Time.realtimeSinceStartup < _bannerRetryAt
                || Application.internetReachability == NetworkReachability.NotReachable) return;

            var banner = new BannerView(UnitFor(p), AdSize.Banner, AdPosition.BottomRight);
            _banner = banner;
            _bannerVisible = true;
            _bannerLoaded = false;
            banner.OnBannerAdLoaded += () => OnMainThread(() =>
            {
                if (banner != _banner) return;
                _bannerLoaded = true;
                _bannerAttempt = 0;
                // A load makes the view visible again; honour a hide that came first.
                if (!_bannerVisible) banner.Hide();
            });
            banner.OnBannerAdLoadFailed += error => OnMainThread(() =>
            {
                if (banner != _banner) return;
                Track("failed", p, "load_" + error.GetCode());
                if (_bannerLoaded) return;   // a failed refresh keeps the ad on screen
                _bannerAttempt = Mathf.Min(_bannerAttempt + 1, 6);
                _bannerRetryAt = Time.realtimeSinceStartup + Mathf.Min(60f, Mathf.Pow(2f, _bannerAttempt));
                DropBanner();
            });
            banner.OnAdImpressionRecorded += () => OnMainThread(() => Track("impression", p));
            banner.OnAdPaid += v => OnMainThread(() => LogPaid(p, v));
            Track("request", p);
            banner.LoadAd(new AdRequest());
        }

        private void DropBanner()
        {
            _banner?.Destroy();
            _banner = null;
            _bannerVisible = false;
        }

        /// <summary>
        /// One logcat line and one Firebase event (ember_ad_request, _impression,
        /// _completed, _failed, _reward). The names avoid Firebase's reserved ad_*
        /// events. Android only: the analytics library ships with Firestore.
        /// </summary>
        private static void Track(string stage, AdPlacement p, string reason = null)
        {
            var format = MonetizationSettings.Format(p).ToString();
            Debug.Log($"[ADS] {stage} placement={p} format={format} reason={reason}");
            if (Application.isEditor || Application.platform != RuntimePlatform.Android) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var type = new AndroidJavaClass("com.google.firebase.analytics.FirebaseAnalytics");
                using var analytics = type.CallStatic<AndroidJavaObject>("getInstance", activity);
                using var bundle = new AndroidJavaObject("android.os.Bundle");
                bundle.Call("putString", "placement", p.ToString());
                bundle.Call("putString", "ad_format", format);
                if (reason != null) bundle.Call("putString", "reason", reason);
                analytics.Call("logEvent", "ember_ad_" + stage, bundle);
            }
            catch (Exception e) { Debug.LogWarning($"[ADS] analytics unavailable: {e.Message}"); }
        }

        /// <summary>One logcat line per paid impression, so each placement's earnings can be read off a test.</summary>
        private static void LogPaid(AdPlacement p, AdValue v) =>
            Debug.Log($"[ADS] paid placement={p} micros={v.Value} currency={v.CurrencyCode} precision={v.Precision}");

        #endregion

        #region IAP Integration

        private void InitializePurchasing()
        {
            if (IsInitialized()) return;

            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            builder.AddProduct(RemoveAdsId, ProductType.NonConsumable);
            builder.AddProduct(Coins100Id, ProductType.Consumable);

            UnityPurchasing.Initialize(this, builder);
        }

        private bool IsInitialized()
        {
            return _storeController != null && _storeExtensionProvider != null;
        }

        public void BuyRemoveAds()
        {
            BuyProductID(RemoveAdsId);
        }

        public void BuyCoins()
        {
            BuyProductID(Coins100Id);
        }

        private void BuyProductID(string productId)
        {
            if (IsInitialized())
            {
                Product product = _storeController.products.WithID(productId);

                if (product != null && product.availableToPurchase)
                {
                    Debug.Log($"Purchasing product asynchronously: '{product.definition.id}'");
                    _storeController.InitiatePurchase(product);
                }
                else
                {
                    Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase.");
                }
            }
        }
        
        public void RestorePurchases()
        {
            if (!IsInitialized()) return;
            
            if (Application.platform == RuntimePlatform.IPhonePlayer || 
                Application.platform == RuntimePlatform.OSXPlayer)
            {
                Debug.Log("RestorePurchases started ...");
                
                var apple = _storeExtensionProvider.GetExtension<IAppleExtensions>();
                apple.RestoreTransactions((result, message) => {
                    Debug.Log($"RestorePurchases continuing: {result}. If no further messages, no purchases available to restore. Message: {message}");
                });
            }
            else if (Application.platform == RuntimePlatform.Android)
            {
                // Google Play also restores owned items on initialisation; this is
                // the explicit path behind a "Restore purchases" button.
                _storeExtensionProvider.GetExtension<IGooglePlayStoreExtensions>()
                    .RestoreTransactions((ok, message) =>
                        Debug.Log($"RestorePurchases (Google Play): {ok} {message}"));
            }
            else
            {
                Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
            }
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _storeExtensionProvider = extensions;
            // The receipt is the truth, not PlayerPrefs: a reinstall or a new phone
            // gets Remove Ads back as soon as the store answers.
            var removeAds = controller.products.WithID(RemoveAdsId);
            if (removeAds != null && removeAds.hasReceipt && !HasRemovedAds)
            {
                Debug.Log("[MonetizationManager] Remove Ads restored from the store receipt.");
                HasRemovedAds = true;
            }
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            OnInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogError($"IAP Initialization Failed: {error}. Message: {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            if (String.Equals(args.purchasedProduct.definition.id, RemoveAdsId, StringComparison.Ordinal))
            {
                Debug.Log("Purchase Successful: Remove Ads");
                HasRemovedAds = true;
            }
            else if (String.Equals(args.purchasedProduct.definition.id, Coins100Id, StringComparison.Ordinal))
            {
                Debug.Log("Purchase Successful: 100 Coins");
                Wallet.Earn(100);
            }
            else
            {
                Debug.Log($"ProcessPurchase: FAIL. Unrecognized product: '{args.purchasedProduct.definition.id}'");
            }

            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            Debug.LogError($"Purchase failed - Product: '{product.definition.id}', PurchaseFailureReason: {failureReason}");
        }
        
        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            Debug.LogError($"Purchase failed - Product: '{product.definition.id}', FailureDescription: {failureDescription.message}");
        }
        
        #endregion
    }
}
