using System.Collections.Generic;
using System.Text;
using System.Runtime.CompilerServices;
using UnityEngine;
using AdPieUnityPlugin;

public class DebugUtil
{
    public static void Log(string message = "", [CallerMemberName] string memberName = "", [CallerLineNumber] int line = 0)
        => Debug.Log($"[{memberName}:{line}] {message}");
}

public class AdPieSample : MonoBehaviour
{
    // --- Configuration ---
#if UNITY_ANDROID
    private const string MEDIA_ID = "57342d1b7174ea39844cac10";
    private const string ID_BANNER = "57342e0d7174ea39844cac13";
    private const string ID_INTERSTITIAL = "57342e3d7174ea39844cac14";
    private const string ID_RV = "58f99962affeaa4201970fa6";
#elif UNITY_IOS || UNITY_IPHONE
    private const string MEDIA_ID = "57342d787174ea39844cac11";
    private const string ID_BANNER = "57342fdd7174ea39844cac15";
    private const string ID_INTERSTITIAL = "573430057174ea39844cac16";
    private const string ID_RV = "61de726d65a17f71c7896827";
#else
    private const string MEDIA_ID = "";
    private const string ID_BANNER = "";
    private const string ID_INTERSTITIAL = "";
    private const string ID_RV = "";
#endif

    // --- Ad Objects ---
    private AdView adView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    // --- GUI & Log ---
    private Vector2 scrollPos, logScrollPos;
    private StringBuilder logBuilder = new StringBuilder();
    private readonly List<string> buttons = new List<string> {
        "Load Banner", "Destroy Banner",
        "Load Interstitial", "Show Interstitial",
        "Load RV", "Show RV"
    };

    void Start()
    {
        DebugUtil.Log($"App Start / Platform: {Application.platform}");
        Application.logMessageReceived += HandleLog;

        AdPieSDK.Instance.DebugEnabled(true);
        AdPieSDK.Instance.Initialize(MEDIA_ID);
        DebugUtil.Log($"Initialized MediaID: {MEDIA_ID}");
    }

    void OnDestroy()
    {
        Application.logMessageReceived -= HandleLog;
        DestroyBanner();
        if (interstitialAd != null) interstitialAd.Destroy();
        if (rewardedAd != null) rewardedAd.Destroy();
    }

    void Update()
    {
        if (Application.platform == RuntimePlatform.Android && Input.GetKeyUp(KeyCode.Escape))
            Application.Quit();
    }

    // --- Logic ---

    void LoadBanner()
    {
        DestroyBanner();

        adView = new AdView(ID_BANNER, AdView.POSITION_BOTTOM, 320, 50);
        adView.OnAdLoaded += () => DebugUtil.Log("Banner Loaded");
        adView.OnAdFailedToLoad += (code) => DebugUtil.Log($"Banner Failed: {code}");
        adView.OnAdClicked += () => DebugUtil.Log("Banner Clicked");

        adView.Load();
        DebugUtil.Log("Banner Load Requested");
    }

    void DestroyBanner()
    {
        if (adView == null) return;
        adView.Destroy();
        adView = null;
        DebugUtil.Log("Banner Destroyed");
    }

    void LoadInterstitial()
    {
        if (interstitialAd != null) interstitialAd.Destroy();

        interstitialAd = new InterstitialAd(ID_INTERSTITIAL);
        interstitialAd.OnAdLoaded += () => DebugUtil.Log("Interstitial Loaded");
        interstitialAd.OnAdFailedToLoad += (code) => DebugUtil.Log($"Interstitial - Load Failed {code}");
        interstitialAd.OnAdFailedToShow += () => DebugUtil.Log($"Interstitial - Show Failed");
        interstitialAd.OnAdClicked += () => DebugUtil.Log("Interstitial Clicked");
        interstitialAd.OnAdShown += () => DebugUtil.Log("Interstitial Shown");
        interstitialAd.OnAdDismissed += () => DebugUtil.Log("Interstitial Dismissed");

        interstitialAd.Load();
        DebugUtil.Log("Interstitial Load Requested");
    }

    void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.IsLoaded()) interstitialAd.Show();
        else DebugUtil.Log("Interstitial not ready.");
    }

    void LoadRV()
    {
        if (rewardedAd != null) rewardedAd.Destroy();

        rewardedAd = new RewardedAd(ID_RV);
        rewardedAd.OnRewardedAdLoaded += RewardedAd_OnRewardedAdLoaded;
        rewardedAd.OnRewardedAdFailedToLoad += RewardedAd_OnRewardedAdFailedToLoad;
        rewardedAd.OnRewardedAdShown += RewardedAd_OnRewardedAdShown;
        rewardedAd.OnRewardedAdClicked += RewardedAd_OnRewardedAdClicked;
        rewardedAd.OnRewardedAdFailedToShow += RewardedAd_OnRewardedAdFailedToShow;
        rewardedAd.OnRewardedAdEarnedReward += RewardedAd_OnRewardedAdEarnedReward;
        rewardedAd.OnRewardedAdClosed += RewardedAd_OnRewardedAdClosed;

        rewardedAd.Load();
        DebugUtil.Log("RV Load Requested");
    }

    void ShowRV()
    {
        if (rewardedAd != null && rewardedAd.IsLoaded()) rewardedAd.Show();
        else DebugUtil.Log("RV not ready.");
    }

    private void RewardedAd_OnRewardedAdLoaded() => DebugUtil.Log("RV Loaded");

    private void RewardedAd_OnRewardedAdFailedToLoad(int errorCode) => DebugUtil.Log($"RV Load Failed: {errorCode}");

    private void RewardedAd_OnRewardedAdShown() => DebugUtil.Log("RV Shown");

    private void RewardedAd_OnRewardedAdClicked() => DebugUtil.Log("RV Clicked");

    private void RewardedAd_OnRewardedAdFailedToShow() => DebugUtil.Log("RV Show Failed");

    private void RewardedAd_OnRewardedAdEarnedReward() => DebugUtil.Log("Reward Earned");

    private void RewardedAd_OnRewardedAdClosed() => DebugUtil.Log("RV Closed");

    // --- GUI & Logging ---

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        logBuilder.Insert(0, $"[{type}] {logString}\n");
        if (logBuilder.Length > 10000) logBuilder.Length = 10000;
    }

    void OnGUI()
    {
        Rect safeArea = Screen.safeArea;
        float btnHeight = Screen.height * 0.1f;
        float btnWidth = Screen.width * 0.4f;
        int fontSize = Mathf.Max(20, (int)(0.03f * Screen.width));

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) { fontSize = fontSize };

        // Button Area
        GUILayout.BeginArea(new Rect(safeArea.x, safeArea.y, safeArea.width, safeArea.height * 0.65f));
        scrollPos = GUILayout.BeginScrollView(scrollPos);
        GUILayout.BeginVertical();
        GUILayout.Space(safeArea.height * 0.02f);

        for (int i = 0; i < buttons.Count; i += 2)
        {
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(buttons[i], btnStyle, GUILayout.Width(btnWidth), GUILayout.Height(btnHeight)))
            {
                HandleButtonClick(buttons[i]);
            }

            GUILayout.Space(Screen.width * 0.02f);

            if (i + 1 < buttons.Count)
            {
                if (GUILayout.Button(buttons[i + 1], btnStyle, GUILayout.Width(btnWidth), GUILayout.Height(btnHeight)))
                {
                    HandleButtonClick(buttons[i + 1]);
                }
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.Space(Screen.height * 0.01f);
        }
        GUILayout.EndVertical();
        GUILayout.EndScrollView();
        GUILayout.EndArea();

        // Log Area
        float logY = safeArea.y + (safeArea.height * 0.65f) + (safeArea.height * 0.02f);
        Rect logArea = new Rect(safeArea.x, logY, safeArea.width, safeArea.height * 0.3f);

        GUI.Box(logArea, "Log Viewer");
        GUILayout.BeginArea(new Rect(logArea.x + 10, logArea.y + 30, logArea.width - 20, logArea.height - 40));
        logScrollPos = GUILayout.BeginScrollView(logScrollPos);

        GUIStyle logStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(fontSize * 0.9f), wordWrap = true, richText = true };
        GUILayout.Label(logBuilder.ToString(), logStyle);

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    void HandleButtonClick(string label)
    {
        DebugUtil.Log($"{label} Clicked");
        switch (label)
        {
            case "Load Banner": LoadBanner(); break;
            case "Destroy Banner": DestroyBanner(); break;
            case "Load Interstitial": LoadInterstitial(); break;
            case "Show Interstitial": ShowInterstitial(); break;
            case "Load RV": LoadRV(); break;
            case "Show RV": ShowRV(); break;
        }
    }
}
