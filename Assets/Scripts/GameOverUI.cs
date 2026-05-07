using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject gameOverWindow;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI roundSummaryText;
    [SerializeField] private RawImage screenshot;
    [SerializeField] private Button retryButton;
    [SerializeField] private ButtonEffect retryButtonEffect;
    [SerializeField] private Button homeButton;
    [SerializeField] private ButtonEffect homeButtonEffect;

    [Header("Slide Effect")]
    [SerializeField] private float slideOffset;
    [SerializeField] private float slideDuration;
    [SerializeField] private Ease easeType;

    private Button continueButton;
    private TextMeshProUGUI continueButtonText;
    private Action continueClicked;

    private void Awake()
    {
        if (background != null)
            background.SetActive(false);

        if (gameOverWindow != null)
            gameOverWindow.SetActive(false);

        if (retryButton != null)
            retryButton.onClick.AddListener(ClickRetryButton);

        if (homeButton != null)
            homeButton.onClick.AddListener(ClickHomeButton);

        EnsureContinueButton();
        SetContinueAvailable(false, null);
    }

    public void ShowGameOverUI(int score)
    {
        ShowGameOverUI(score, 0, 0, false, null);
    }

    public void ShowGameOverUI(int score, int completedRound, int bestRound)
    {
        ShowGameOverUI(score, completedRound, bestRound, false, null);
    }

    public void ShowGameOverUI(int score, int completedRound, int bestRound, bool canContinue, Action onContinueClicked)
    {
        if (scoreText != null)
            scoreText.text = score.ToString();

        UpdateRoundSummary(completedRound, bestRound);
        SetContinueAvailable(canContinue, onContinueClicked);
        StartCoroutine(CaptureScreenshot());
    }

    public void HideGameOverUI()
    {
        if (gameOverWindow != null)
        {
            gameOverWindow.transform.DOKill();
            gameOverWindow.SetActive(false);
        }

        if (background != null)
            background.SetActive(false);

        SetContinueAvailable(false, null);
    }

    public void SetContinueButtonInteractable(bool interactable)
    {
        if (continueButton == null)
            return;

        continueButton.interactable = interactable;

        if (continueButtonText != null)
            continueButtonText.color = interactable ? Color.white : new Color(1f, 1f, 1f, 0.55f);
    }

    private IEnumerator CaptureScreenshot()
    {
        yield return new WaitForEndOfFrame();

        Texture2D screenTexture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenTexture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenTexture.Apply();

        if (screenshot != null)
            screenshot.texture = screenTexture;

        if (background != null)
            background.SetActive(true);

        SlideGameOverWindow();
    }

    private void SlideGameOverWindow()
    {
        if (gameOverWindow == null)
            return;

        gameOverWindow.SetActive(true);

        RectTransform rect = gameOverWindow.GetComponent<RectTransform>();
        if (rect == null)
            return;

        Vector2 originalPosition = rect.anchoredPosition;
        rect.anchoredPosition += Vector2.up * slideOffset;
        rect.DOAnchorPosY(originalPosition.y, slideDuration)
            .SetEase(easeType)
            .SetUpdate(true)
            .SetLink(gameOverWindow, LinkBehaviour.KillOnDestroy);
    }

    private void UpdateRoundSummary(int completedRound, int bestRound)
    {
        EnsureRoundSummaryText();
        if (roundSummaryText == null)
            return;

        roundSummaryText.text =
            "\u0420\u0430\u0443\u043D\u0434\u043E\u0432 \u043F\u0440\u043E\u0439\u0434\u0435\u043D\u043E: " + completedRound +
            "\n\u041B\u0443\u0447\u0448\u0438\u0439 \u0440\u0430\u0443\u043D\u0434: " + bestRound;
    }

    private void EnsureRoundSummaryText()
    {
        if (roundSummaryText != null)
            return;

        Transform parent = scoreText != null && scoreText.transform.parent != null
            ? scoreText.transform.parent
            : gameOverWindow.transform;

        GameObject textObject = new GameObject("RoundSummaryText");
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(560f, 96f);
        rect.anchoredPosition = scoreText != null
            ? scoreText.rectTransform.anchoredPosition + new Vector2(0f, -170f)
            : new Vector2(0f, -210f);

        roundSummaryText = textObject.AddComponent<TextMeshProUGUI>();
        roundSummaryText.alignment = TextAlignmentOptions.Center;
        roundSummaryText.enableAutoSizing = true;
        roundSummaryText.fontSizeMin = 22f;
        roundSummaryText.fontSizeMax = 34f;
        roundSummaryText.fontSize = 34f;
        roundSummaryText.fontStyle = FontStyles.Bold;
        roundSummaryText.color = new Color(0.25f, 0.21f, 0.21f, 1f);
        roundSummaryText.raycastTarget = false;
    }

    private void EnsureContinueButton()
    {
        if (continueButton != null || gameOverWindow == null)
            return;

        Transform parent = retryButton != null && retryButton.transform.parent != null
            ? retryButton.transform.parent
            : gameOverWindow.transform;

        GameObject buttonObject = new GameObject("ContinueRewardedButton");
        buttonObject.transform.SetParent(parent, false);

        RectTransform buttonRect = buttonObject.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(560f, 86f);
        buttonRect.anchoredPosition = retryButton != null
            ? retryButton.GetComponent<RectTransform>().anchoredPosition + new Vector2(0f, -112f)
            : new Vector2(0f, -320f);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.18f, 0.54f, 0.98f, 0.92f);

        continueButton = buttonObject.AddComponent<Button>();
        continueButton.targetGraphic = image;
        continueButton.onClick.AddListener(ClickContinueButton);

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 8f);
        textRect.offsetMax = new Vector2(-18f, -8f);

        continueButtonText = textObject.AddComponent<TextMeshProUGUI>();
        continueButtonText.text = "\u041F\u0440\u043E\u0434\u043E\u043B\u0436\u0438\u0442\u044C \u0437\u0430 \u0440\u0435\u043A\u043B\u0430\u043C\u0443";
        continueButtonText.alignment = TextAlignmentOptions.Center;
        continueButtonText.enableAutoSizing = true;
        continueButtonText.fontSizeMin = 22f;
        continueButtonText.fontSizeMax = 36f;
        continueButtonText.fontSize = 34f;
        continueButtonText.fontStyle = FontStyles.Bold;
        continueButtonText.color = Color.white;
        continueButtonText.raycastTarget = false;
    }

    private void SetContinueAvailable(bool available, Action onContinueClicked)
    {
        EnsureContinueButton();
        continueClicked = onContinueClicked;

        if (continueButton != null)
            continueButton.gameObject.SetActive(available);

        SetContinueButtonInteractable(available);
    }

    private void ClickContinueButton()
    {
        SetContinueButtonInteractable(false);
        AudioManager.Instance?.PlaySFX("Drop");
        continueClicked?.Invoke();
    }

    private void ClickRetryButton()
    {
        AudioManager.Instance?.PlaySFX("Drop");

        if (retryButtonEffect != null)
            retryButtonEffect.ClickEffect(() => SceneManager.LoadScene("Game"));
        else
            SceneManager.LoadScene("Game");
    }

    private void ClickHomeButton()
    {
        AudioManager.Instance?.PlaySFX("Drop");

        if (homeButtonEffect != null)
            homeButtonEffect.ClickEffect(() => SceneManager.LoadScene("Home"));
        else
            SceneManager.LoadScene("Home");
    }
}
