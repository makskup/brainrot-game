using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private const string BestScoreKey = "BestScore";
    private const string BestRoundKey = "BestRound";

    private static readonly int[] RoundTargets = { 80, 180, 320, 520, 780, 1100, 1500, 2000 };

    private enum RewardKind
    {
        None,
        Shake,
        Clean
    }

    public static ScoreManager Instance;
    public bool disableScore = false;

    private int score;
    public int Score
    {
        get => score;
        set
        {
            score = Mathf.Max(0, value);
            UpdateScoreText();
            RefreshRoundState(true);
            TrySaveBestProgress();
        }
    }

    private int bestScore;
    public int BestScore
    {
        get => bestScore;
        set
        {
            bestScore = Mathf.Max(0, value);
            UpdateBestScoreText();
        }
    }

    private int currentRound = 1;
    public int CurrentRound => currentRound;

    private int bestRound;
    public int BestRound => bestRound;

    private int lastCompletedRound;
    private bool roundStateReady;
    private bool continueUsed;
    private bool continueInProgress;
    private bool teaserShownThisRun;
    private bool rewardedBonusesUnlocked;
    private int nextRewardCheckRound;
    private int missedRewardChecks;
    private RewardKind nextReward = RewardKind.Shake;

    private BrainrotRoundProgressHud roundHud;
    private BrainrotTeaserPopup teaserPopup;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI currentRoundText;
    [SerializeField] private TextMeshProUGUI bestRoundText;
    [SerializeField] private TextMeshProUGUI roundProgressText;
    [SerializeField] private FruitController fruitController;
    [SerializeField] private GameOverUI gameOverUI;

    [Header("Rewarded continue")]
    [SerializeField] private int continueClearRepeats = 2;
    [SerializeField] private float continueClearDelay = 0.12f;
    [SerializeField] private float continueDangerLineMargin = 0.25f;

    [Header("Round rewards")]
    [SerializeField] private int roundRewardWarmupRounds = 2;
    [SerializeField] private int roundRewardCheckInterval = 2;
    [SerializeField, Range(0f, 1f)] private float roundRewardChance = 0.25f;
    [SerializeField] private int roundRewardGuaranteedAfterMisses = 3;
    [SerializeField] private int teaserRound = 20;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadLocalProgress();
    }

    private void Start()
    {
        UpdateScoreText();
        UpdateBestScoreText();
        UpdateBestRoundText();

        roundHud = BrainrotRoundProgressHud.CreateOrFind();
        teaserPopup = BrainrotTeaserPopup.CreateOrFind();
        RefreshRoundState(false);

        BrainrotYandexPlatform.LoadProgress(gameObject.name);
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("DroppedFruit"))
            return;

        if (fruitController != null && fruitController.isGameOver)
            return;

        Time.timeScale = 0f;
        if (fruitController != null)
            fruitController.isGameOver = true;

        BrainrotYandexPlatform.NotifyGameplayStopped();
        roundHud?.SetVisible(false);
        TrySaveBestProgress();

        if (gameOverUI != null)
        {
            int completedRound = GetCompletedRound(score);
            gameOverUI.ShowGameOverUI(score, completedRound, bestRound, CanOfferContinue(), RequestContinueWithRewarded);
        }
    }

    public void AddScore(int fruitLevel)
    {
        if (disableScore)
            return;

        int points = (fruitLevel + 1) * (fruitLevel + 2) / 2;
        Score += points;
    }

    public void NotifyRewardedBonusWatched()
    {
        if (rewardedBonusesUnlocked)
            return;

        rewardedBonusesUnlocked = true;
        int completedRound = GetCompletedRound(score);
        nextRewardCheckRound = completedRound + Mathf.Max(0, roundRewardWarmupRounds) + 1;
        missedRewardChecks = 0;
        nextReward = RewardKind.Shake;
    }

    public void OnYandexProgressLoaded(string payload)
    {
        if (!TryParseProgress(payload, out int cloudBestScore, out int cloudBestRound))
        {
            Debug.LogWarning("Invalid Yandex progress payload: " + payload);
            return;
        }

        bool cloudWasBetter = false;
        bool localWasBetter = false;

        if (cloudBestScore > bestScore)
        {
            BestScore = cloudBestScore;
            cloudWasBetter = true;
        }
        else if (bestScore > cloudBestScore)
        {
            localWasBetter = true;
        }

        if (cloudBestRound > bestRound)
        {
            bestRound = cloudBestRound;
            UpdateBestRoundText();
            cloudWasBetter = true;
        }
        else if (bestRound > cloudBestRound)
        {
            localWasBetter = true;
        }

        if (cloudWasBetter)
            SaveLocalProgress();

        if (localWasBetter)
            BrainrotYandexPlatform.SaveProgress(bestScore, bestRound);
    }

    public void OnYandexProgressLoadFailed(string message)
    {
        Debug.LogWarning("Yandex progress load failed: " + message);
    }

    private void LoadLocalProgress()
    {
        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        bestRound = PlayerPrefs.GetInt(BestRoundKey, 0);
    }

    private void RefreshRoundState(bool notifyCompletedRounds)
    {
        int completedRound = GetCompletedRound(score);
        currentRound = completedRound + 1;

        if (!roundStateReady)
        {
            lastCompletedRound = completedRound;
            roundStateReady = true;
        }
        else if (notifyCompletedRounds && completedRound > lastCompletedRound)
        {
            for (int round = lastCompletedRound + 1; round <= completedRound; round++)
                OnRoundCompleted(round);

            lastCompletedRound = completedRound;
        }

        if (currentRoundText != null)
            currentRoundText.text = "\u0420\u0430\u0443\u043D\u0434 " + currentRound;

        int previousTarget = currentRound <= 1 ? 0 : GetRoundTarget(currentRound - 1);
        int currentTarget = GetRoundTarget(currentRound);

        if (roundProgressText != null)
            roundProgressText.text = score + " / " + currentTarget;

        roundHud?.SetProgress(currentRound, score, previousTarget, currentTarget);
        TryShowTeaser(completedRound);
    }

    private void OnRoundCompleted(int completedRound)
    {
        RewardKind reward = TryGetReward(completedRound);
        GrantReward(reward);
        roundHud?.ShowCompleted(completedRound, GetRewardText(reward));
    }

    private void TryShowTeaser(int completedRound)
    {
        int neededCompletedRound = Mathf.Max(1, teaserRound) - 1;
        if (teaserShownThisRun || completedRound < neededCompletedRound)
            return;

        teaserShownThisRun = true;
        teaserPopup?.Show();
    }

    private RewardKind TryGetReward(int completedRound)
    {
        if (!rewardedBonusesUnlocked || completedRound < nextRewardCheckRound)
            return RewardKind.None;

        nextRewardCheckRound = completedRound + Mathf.Max(1, roundRewardCheckInterval);

        bool guaranteed = missedRewardChecks >= Mathf.Max(0, roundRewardGuaranteedAfterMisses);
        bool grantReward = guaranteed || Random.value <= Mathf.Clamp01(roundRewardChance);

        if (!grantReward)
        {
            missedRewardChecks++;
            return RewardKind.None;
        }

        RewardKind reward = nextReward;
        nextReward = nextReward == RewardKind.Shake ? RewardKind.Clean : RewardKind.Shake;
        missedRewardChecks = 0;
        return reward;
    }

    private bool CanOfferContinue()
    {
        return !continueUsed &&
               !continueInProgress &&
               AdManager.Instance != null &&
               AdManager.Instance.IsRewardedAvailable();
    }

    private void RequestContinueWithRewarded()
    {
        if (!CanOfferContinue())
        {
            gameOverUI?.SetContinueButtonInteractable(false);
            return;
        }

        continueInProgress = true;
        gameOverUI?.SetContinueButtonInteractable(false);

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(true);

        AdManager.Instance.ShowRewarded(OnContinueRewardedClosed);
    }

    private void OnContinueRewardedClosed(bool success)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(false);

        if (!success)
        {
            continueInProgress = false;
            gameOverUI?.SetContinueButtonInteractable(CanOfferContinue());
            return;
        }

        continueUsed = true;
        AdBreakTimer.Instance?.ResetTimer();
        StartCoroutine(ContinueRoutine());
    }

    private IEnumerator ContinueRoutine()
    {
        gameOverUI?.HideGameOverUI();
        Time.timeScale = 1f;

#if UNITY_2023_1_OR_NEWER
        ClearButtonBySprite clearLogic = FindFirstObjectByType<ClearButtonBySprite>();
#else
        ClearButtonBySprite clearLogic = FindObjectOfType<ClearButtonBySprite>();
#endif
        if (clearLogic != null)
            yield return clearLogic.ClearSpriteGroupsSequence(continueClearRepeats, continueClearDelay);

        RemoveDangerLineFruits();
        yield return null;

        if (fruitController != null)
            fruitController.isGameOver = false;

        roundHud?.SetVisible(true);
        BrainrotYandexPlatform.NotifyGameplayStarted();
        continueInProgress = false;
    }

    private void RemoveDangerLineFruits()
    {
        float dangerLineY = transform.position.y - continueDangerLineMargin;
        GameObject[] droppedFruits = GameObject.FindGameObjectsWithTag("DroppedFruit");

        foreach (GameObject droppedFruit in droppedFruits)
        {
            if (droppedFruit != null && droppedFruit.transform.position.y >= dangerLineY)
                Destroy(droppedFruit);
        }
    }

    private void GrantReward(RewardKind reward)
    {
        switch (reward)
        {
            case RewardKind.Shake:
#if UNITY_2023_1_OR_NEWER
                ShakeButtonController shakeButton = FindFirstObjectByType<ShakeButtonController>();
#else
                ShakeButtonController shakeButton = FindObjectOfType<ShakeButtonController>();
#endif
                shakeButton?.AddFreeUses(1);
                break;

            case RewardKind.Clean:
#if UNITY_2023_1_OR_NEWER
                CleanButtonController cleanButton = FindFirstObjectByType<CleanButtonController>();
#else
                CleanButtonController cleanButton = FindObjectOfType<CleanButtonController>();
#endif
                cleanButton?.AddFreeUses(1);
                break;
        }
    }

    private void TrySaveBestProgress()
    {
        bool changed = false;
        int completedRound = GetCompletedRound(score);

        if (score > bestScore)
        {
            BestScore = score;
            changed = true;
        }

        if (completedRound > bestRound)
        {
            bestRound = completedRound;
            UpdateBestRoundText();
            changed = true;
        }

        if (!changed)
            return;

        SaveLocalProgress();
        BrainrotYandexPlatform.SaveProgress(bestScore, bestRound);
    }

    private void SaveLocalProgress()
    {
        PlayerPrefs.SetInt(BestScoreKey, bestScore);
        PlayerPrefs.SetInt(BestRoundKey, bestRound);
        PlayerPrefs.Save();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    private void UpdateBestScoreText()
    {
        if (bestScoreText != null)
            bestScoreText.text = bestScore.ToString();
    }

    private void UpdateBestRoundText()
    {
        if (bestRoundText != null)
            bestRoundText.text = bestRound.ToString();
    }

    private static string GetRewardText(RewardKind reward)
    {
        switch (reward)
        {
            case RewardKind.Shake:
                return "+1 \u0432\u0441\u0442\u0440\u044F\u0445\u0438\u0432\u0430\u043D\u0438\u0435";
            case RewardKind.Clean:
                return "+1 \u043E\u0447\u0438\u0441\u0442\u043A\u0430";
            default:
                return string.Empty;
        }
    }

    private static bool TryParseProgress(string payload, out int parsedBestScore, out int parsedBestRound)
    {
        parsedBestScore = 0;
        parsedBestRound = 0;

        if (string.IsNullOrWhiteSpace(payload))
            return false;

        string[] parts = payload.Split('|');
        if (parts.Length < 2)
            return false;

        bool scoreParsed = int.TryParse(parts[0], out parsedBestScore);
        bool roundParsed = int.TryParse(parts[1], out parsedBestRound);
        parsedBestScore = Mathf.Max(0, parsedBestScore);
        parsedBestRound = Mathf.Max(0, parsedBestRound);

        return scoreParsed && roundParsed;
    }

    private static int GetCompletedRound(int value)
    {
        int completedRound = 0;
        while (value >= GetRoundTarget(completedRound + 1))
            completedRound++;

        return completedRound;
    }

    private static int GetRoundTarget(int round)
    {
        if (round <= 0)
            return 0;

        if (round <= RoundTargets.Length)
            return RoundTargets[round - 1];

        int target = RoundTargets[RoundTargets.Length - 1];
        for (int currentRound = RoundTargets.Length + 1; currentRound <= round; currentRound++)
        {
            int extraRoundIndex = currentRound - RoundTargets.Length;
            target += 450 + extraRoundIndex * 150;
        }

        return target;
    }
}
