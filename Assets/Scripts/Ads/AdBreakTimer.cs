using System.Collections;
using TMPro;
using UnityEngine;

public class AdBreakTimer : MonoBehaviour
{
    public static AdBreakTimer Instance { get; private set; }

    [Header("Interstitial timer")]
    [SerializeField] private float interval = 180f;
    [SerializeField] private float warningSeconds = 2f;

    [Header("Overlay")]
    [SerializeField] private CanvasGroup adsOverlay;
    [SerializeField] private TMP_Text timerText;

    private float timeLeft;
    private bool adWaitingForAction;
    private bool sequenceRunning;
    private float timeScaleBeforeAd = 1f;

    public bool IsAdSequenceRunning => sequenceRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (adsOverlay == null)
            adsOverlay = GetComponentInChildren<CanvasGroup>(true);

        if (timerText == null)
            timerText = GetComponentInChildren<TMP_Text>(true);

        SetOverlay(false);
        ResetTimer();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (sequenceRunning || adWaitingForAction)
            return;

        timeLeft -= Time.unscaledDeltaTime;
        if (timeLeft <= 0f)
            adWaitingForAction = true;
    }

    public void ResetTimer()
    {
        timeLeft = Mathf.Max(1f, interval);
        adWaitingForAction = false;
    }

    public void NotifyPlayerAction()
    {
        if (!adWaitingForAction || sequenceRunning)
            return;

        StartInterstitialSequence();
    }

    private void StartInterstitialSequence()
    {
        if (sequenceRunning)
            return;

        sequenceRunning = true;
        adWaitingForAction = false;
        StartCoroutine(InterstitialRoutine());
    }

    private IEnumerator InterstitialRoutine()
    {
        if (AdManager.Instance == null)
        {
            ResetTimer();
            sequenceRunning = false;
            yield break;
        }

        timeScaleBeforeAd = Time.timeScale;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(true);

        SetOverlay(true);

        for (int value = Mathf.CeilToInt(warningSeconds); value > 0; value--)
        {
            if (timerText != null)
                timerText.text = GetWarningText(value);

            yield return new WaitForSecondsRealtime(1f);
        }

        bool adClosed = false;
        AdManager.Instance.ShowInterstitial(() => adClosed = true);

        while (!adClosed)
            yield return null;

        SetOverlay(false);

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(false);

        Time.timeScale = timeScaleBeforeAd;
        timeScaleBeforeAd = 1f;

        if (CanSignalGameplayStart())
            BrainrotYandexPlatform.NotifyGameplayStarted();

        ResetTimer();
        sequenceRunning = false;
    }

    private void SetOverlay(bool visible)
    {
        if (adsOverlay != null)
        {
            adsOverlay.alpha = visible ? 1f : 0f;
            adsOverlay.blocksRaycasts = visible;
            adsOverlay.interactable = visible;
        }

        if (!visible && timerText != null)
            timerText.text = string.Empty;
    }

    private bool CanSignalGameplayStart()
    {
#if UNITY_2023_1_OR_NEWER
        FruitController fruitController = FindFirstObjectByType<FruitController>();
#else
        FruitController fruitController = FindObjectOfType<FruitController>();
#endif
        return fruitController != null && !fruitController.isGameOver;
    }

    private string GetWarningText(int seconds)
    {
        return "\u0420\u0435\u043A\u043B\u0430\u043C\u043D\u0430\u044F \u043F\u0430\u0443\u0437\u0430 " + seconds + "...";
    }
}
