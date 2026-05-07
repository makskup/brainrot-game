using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    public bool IsInitialized { get; private set; }

    private const string BridgeObjectName = "BrainrotYandexBridge";

    private Action interstitialClosed;
    private Action<bool> rewardedClosed;
    private bool rewardWasGranted;
    private bool interstitialActive;
    private bool rewardedActive;
    private bool initializationStarted;
    private bool platformPauseActive;
    private bool timeScaleWasPaused;
    private float timeScaleBeforePause = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateBridge()
    {
        if (Instance != null)
            return;

        GameObject bridge = new GameObject(BridgeObjectName);
        bridge.AddComponent<AdManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameObject.name = BridgeObjectName;
        DontDestroyOnLoad(gameObject);
        Initialize();
    }

    public void Initialize()
    {
        if (IsInitialized || initializationStarted)
            return;

        initializationStarted = true;
        BrainrotYandexPlatform.Initialize(BridgeObjectName);

#if !UNITY_WEBGL || UNITY_EDITOR
        OnYandexSdkReady(BrainrotYandexPlatform.Language);
#endif
    }

    public void ShowInterstitial(Action onClosed = null)
    {
        if (!IsInitialized || interstitialActive || rewardedActive)
        {
            onClosed?.Invoke();
            return;
        }

        interstitialActive = true;
        interstitialClosed = onClosed;
        BrainrotYandexPlatform.NotifyGameplayStopped();
        BrainrotYandexPlatform.ShowInterstitial(BridgeObjectName);
    }

    public void ShowRewarded(Action<bool> onFinished)
    {
        if (!IsInitialized || rewardedActive || interstitialActive)
        {
            onFinished?.Invoke(false);
            return;
        }

        rewardedActive = true;
        rewardWasGranted = false;
        rewardedClosed = onFinished;
        BrainrotYandexPlatform.NotifyGameplayStopped();
        BrainrotYandexPlatform.ShowRewarded(BridgeObjectName);
    }

    public bool IsRewardedAvailable()
    {
        return IsInitialized;
    }

    public void OnYandexSdkReady(string language)
    {
        initializationStarted = false;
        BrainrotYandexPlatform.SetLanguage(language);
        BrainrotYandexPlatform.MarkInitialized();
        IsInitialized = true;
        Debug.Log("[AdManager] Yandex SDK ready, lang=" + BrainrotYandexPlatform.Language);
    }

    public void OnYandexSdkError(string message)
    {
        initializationStarted = false;
        BrainrotYandexPlatform.SetLanguage(null);
        BrainrotYandexPlatform.MarkInitialized();
        IsInitialized = true;
        Debug.LogWarning("[AdManager] Yandex SDK failed, local fallback enabled: " + message);
    }

    public void OnInterstitialFinished(string wasShown)
    {
        Debug.Log("[AdManager] Interstitial finished, shown=" + wasShown);
        interstitialActive = false;

        Action callback = interstitialClosed;
        interstitialClosed = null;
        callback?.Invoke();

        ResumeGameplaySignalIfNeeded();
    }

    public void OnRewardedReward(string _)
    {
        rewardWasGranted = true;
        Debug.Log("[AdManager] Rewarded video granted reward.");
    }

    public void OnRewardedFinished(string wasShown)
    {
        bool success = rewardWasGranted;
        Debug.Log("[AdManager] Rewarded finished, shown=" + wasShown + ", success=" + success);

        rewardedActive = false;
        rewardWasGranted = false;

        Action<bool> callback = rewardedClosed;
        rewardedClosed = null;
        callback?.Invoke(success);

        ResumeGameplaySignalIfNeeded();
    }

    public void OnYandexPause(string _)
    {
        if (platformPauseActive)
            return;

        platformPauseActive = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(true);

        if (SceneManager.GetActiveScene().name != "Game")
            return;

        if (AdBreakTimer.Instance != null && AdBreakTimer.Instance.IsAdSequenceRunning)
            return;

        if (!Mathf.Approximately(Time.timeScale, 0f))
        {
            timeScaleWasPaused = true;
            timeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
        }
    }

    public void OnYandexResume(string _)
    {
        if (!platformPauseActive)
            return;

        platformPauseActive = false;

        bool adSequenceRunning = AdBreakTimer.Instance != null && AdBreakTimer.Instance.IsAdSequenceRunning;

        if (!adSequenceRunning && AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(false);

        if (timeScaleWasPaused && !adSequenceRunning)
            Time.timeScale = timeScaleBeforePause;

        if (!adSequenceRunning)
            ResumeGameplaySignalIfNeeded();

        timeScaleWasPaused = false;
        timeScaleBeforePause = 1f;
    }

    private void ResumeGameplaySignalIfNeeded()
    {
        if (SceneManager.GetActiveScene().name != "Game")
            return;

        if (Mathf.Approximately(Time.timeScale, 0f))
            return;

#if UNITY_2023_1_OR_NEWER
        FruitController fruitController = FindFirstObjectByType<FruitController>();
#else
        FruitController fruitController = FindObjectOfType<FruitController>();
#endif
        if (fruitController != null && !fruitController.isGameOver)
            BrainrotYandexPlatform.NotifyGameplayStarted();
    }
}
