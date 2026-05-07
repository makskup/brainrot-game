using System.Runtime.InteropServices;
using UnityEngine;

public static class BrainrotYandexPlatform
{
    public static string Language { get; private set; } = "ru";

    private static bool sdkReady;
    private static bool loadingReadySent;
    private static bool gameplayActive;
    private static bool loadingReadyQueued;
    private static bool gameplayStartQueued;

    public static void Initialize(string callbackObjectName)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_Init(callbackObjectName);
#else
        SetLanguage("ru");
#endif
    }

    public static void SetLanguage(string language)
    {
        Language = string.IsNullOrWhiteSpace(language) ? "ru" : language;
    }

    public static void MarkInitialized()
    {
        if (sdkReady)
            return;

        sdkReady = true;
        FlushQueuedSignals();
    }

    public static void NotifyLoadingReady()
    {
        if (loadingReadySent)
            return;

        if (!sdkReady)
        {
            loadingReadyQueued = true;
            return;
        }

        loadingReadySent = true;
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_LoadingReady();
#endif
    }

    public static void NotifyGameplayStarted()
    {
        if (gameplayActive)
            return;

        gameplayActive = true;

        if (!sdkReady)
        {
            gameplayStartQueued = true;
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_GameplayStart();
#endif
    }

    public static void NotifyGameplayStopped()
    {
        if (!gameplayActive && !gameplayStartQueued)
            return;

        gameplayActive = false;
        gameplayStartQueued = false;

        if (!sdkReady)
            return;

#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_GameplayStop();
#endif
    }

    public static void ShowInterstitial(string callbackObjectName)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_ShowInterstitial(callbackObjectName);
#else
        SendToObject(callbackObjectName, "OnInterstitialFinished", "0");
#endif
    }

    public static void ShowRewarded(string callbackObjectName)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_ShowRewarded(callbackObjectName);
#else
        SendToObject(callbackObjectName, "OnRewardedReward", string.Empty);
        SendToObject(callbackObjectName, "OnRewardedFinished", "1");
#endif
    }

    public static void LoadProgress(string callbackObjectName)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_LoadProgress(callbackObjectName);
#endif
    }

    public static void SaveProgress(int bestScore, int bestRound)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        BRY_SaveProgress(bestScore, bestRound);
#endif
    }

    private static void FlushQueuedSignals()
    {
        if (loadingReadyQueued && !loadingReadySent)
        {
            loadingReadyQueued = false;
            NotifyLoadingReady();
        }

        if (gameplayStartQueued)
        {
            gameplayStartQueued = false;
#if UNITY_WEBGL && !UNITY_EDITOR
            BRY_GameplayStart();
#endif
        }
    }

    private static void SendToObject(string objectName, string methodName, string value)
    {
        GameObject target = GameObject.Find(objectName);
        if (target != null)
            target.SendMessage(methodName, value, SendMessageOptions.DontRequireReceiver);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void BRY_Init(string callbackObjectName);

    [DllImport("__Internal")]
    private static extern void BRY_LoadingReady();

    [DllImport("__Internal")]
    private static extern void BRY_GameplayStart();

    [DllImport("__Internal")]
    private static extern void BRY_GameplayStop();

    [DllImport("__Internal")]
    private static extern void BRY_ShowInterstitial(string callbackObjectName);

    [DllImport("__Internal")]
    private static extern void BRY_ShowRewarded(string callbackObjectName);

    [DllImport("__Internal")]
    private static extern void BRY_LoadProgress(string callbackObjectName);

    [DllImport("__Internal")]
    private static extern void BRY_SaveProgress(int bestScore, int bestRound);
#else
    private static void BRY_Init(string callbackObjectName) { }
    private static void BRY_LoadingReady() { }
    private static void BRY_GameplayStart() { }
    private static void BRY_GameplayStop() { }
    private static void BRY_ShowInterstitial(string callbackObjectName) { }
    private static void BRY_ShowRewarded(string callbackObjectName) { }
    private static void BRY_LoadProgress(string callbackObjectName) { }
    private static void BRY_SaveProgress(int bestScore, int bestRound) { }
#endif
}
