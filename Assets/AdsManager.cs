using System;
using System.Collections;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }  // Singleton instance

    [Header("Ad Unit IDs (Test)")]
#if UNITY_ANDROID
    [SerializeField] private string bannerId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] private string interstitialId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] private string rewardedId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IOS
    [SerializeField] private string bannerId = "ca-app-pub-3940256099942544/2934735716";
    [SerializeField] private string interstitialId = "ca-app-pub-3940256099942544/4411468910";
    [SerializeField] private string rewardedId = "ca-app-pub-3940256099942544/1712485313";
#else
    [SerializeField] private string bannerId = "unused";
    [SerializeField] private string interstitialId = "unused";
    [SerializeField] private string rewardedId = "unused";
#endif

    private BannerView banner;
    private bool bannerLoaded;

    private InterstitialAd interstitial;
    private RewardedAd rewarded;

    public event Action RewardedClosed, InterstitialClosed;

    public bool IsRewardedReady => rewarded != null && rewarded.CanShowAd();
    public bool IsInterstitialReady => interstitial != null && interstitial.CanShowAd();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        MobileAds.Initialize(initStatus => { });
    }

    void Start()
    {
        LoadRewarded(); // ÊÃßÏ ãä ÊÍãíá ÇáÅÚáÇä ÇáãßÇİÆ ÚäÏ ÈÏÇíÉ ÇáãÔåÏ
        LoadInterstitial(); // ÊÍãíá ÇáÅÚáÇä ÇáÈíäí ÚäÏ ÈÏÇíÉ ÇáãÔåÏ
    }

    void OnDestroy()
    {
        DestroyBanner();
        interstitial?.Destroy(); interstitial = null;
        rewarded?.Destroy(); rewarded = null;
    }

    // ================= BANNER =================
    public void LoadBanner()
    {
        EnsureBanner();
        bannerLoaded = false;
        banner.LoadAd(new AdRequest());
    }

    public void ShowBanner()
    {
        if (banner != null && bannerLoaded) banner.Show();
        else Debug.Log("Banner not ready yet.");
    }

    public void HideBanner() { banner?.Hide(); }

    public void DestroyBanner()
    {
        if (banner != null) { banner.Destroy(); banner = null; bannerLoaded = false; }
    }

    private void EnsureBanner()
    {
        if (banner != null) return;

        banner = new BannerView(bannerId, AdSize.Banner, AdPosition.Top);

        banner.OnBannerAdLoaded += () => { bannerLoaded = true; Debug.Log("Banner loaded"); };
        banner.OnBannerAdLoadFailed += (LoadAdError e) => { bannerLoaded = false; Debug.LogError("Banner load failed: " + e); };
    }

    // ================= INTERSTITIAL =================
    public void LoadInterstitial()
    {
        interstitial?.Destroy(); interstitial = null;

        InterstitialAd.Load(interstitialId, new AdRequest(),
            (ad, error) =>
            {
                if (error != null || ad == null) { Debug.LogError("Interstitial load failed: " + error); return; }
                interstitial = ad;

                interstitial.OnAdFullScreenContentClosed += () => {
                    InterstitialClosed?.Invoke();
                    InterstitialClosed = null;
                    interstitial.Destroy(); interstitial = null;
                };
                interstitial.OnAdFullScreenContentFailed += (_) => {
                    interstitial?.Destroy(); interstitial = null;
                };

                Debug.Log("Interstitial loaded");
            });
    }

    public void ShowInterstitial()
    {
        if (IsInterstitialReady) interstitial.Show();
        else Debug.Log("Interstitial not ready.");
    }

    // ================= REWARDED =================
    public void LoadRewarded()
    {
        rewarded?.Destroy(); rewarded = null;

        RewardedAd.Load(rewardedId, new AdRequest(),
            (ad, error) =>
            {
                if (error != null || ad == null) { Debug.LogError("Rewarded load failed: " + error); return; }
                rewarded = ad;

                rewarded.OnAdFullScreenContentClosed += () => {
                    RewardedClosed?.Invoke();
                    RewardedClosed = null;
                    rewarded.Destroy(); rewarded = null;
                };
                rewarded.OnAdFullScreenContentFailed += (_) => {
                    rewarded?.Destroy(); rewarded = null;
                };

                Debug.Log("Rewarded loaded");
            });
    }

    public void ShowRewarded()
    {
        if (IsRewardedReady)
        {
            rewarded.Show(reward => { Debug.Log($"Reward: {reward.Amount} {reward.Type}"); });
        }
        else Debug.Log("Rewarded not ready.");
    }

    public bool TryShowRewarded(Action onClosed = null)
    {
        if (!IsRewardedReady) return false;
        if (onClosed != null) RewardedClosed += onClosed;
        rewarded.Show(r => { });
        return true;
    }
}
