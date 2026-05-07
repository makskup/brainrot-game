using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrainrotRoundProgressHud : MonoBehaviour
{
    private TextMeshProUGUI roundText;
    private TextMeshProUGUI progressText;
    private TextMeshProUGUI teaserText;
    private CanvasGroup rootGroup;
    private CanvasGroup popupGroup;
    private TextMeshProUGUI popupTitleText;
    private TextMeshProUGUI popupRewardText;
    private Coroutine popupRoutine;

    public static BrainrotRoundProgressHud CreateOrFind()
    {
#if UNITY_2023_1_OR_NEWER
        BrainrotRoundProgressHud existing = FindFirstObjectByType<BrainrotRoundProgressHud>();
#else
        BrainrotRoundProgressHud existing = FindObjectOfType<BrainrotRoundProgressHud>();
#endif
        if (existing != null)
            return existing;

        GameObject canvasObject = new GameObject("BrainrotRoundHudCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 3;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        canvasObject.AddComponent<GraphicRaycaster>();

        BrainrotRoundProgressHud hud = canvasObject.AddComponent<BrainrotRoundProgressHud>();
        hud.Build(canvas.transform);
        return hud;
    }

    public void SetVisible(bool visible)
    {
        if (rootGroup == null)
            return;

        rootGroup.alpha = visible ? 1f : 0f;
        rootGroup.blocksRaycasts = false;
        rootGroup.interactable = false;
    }

    public void SetProgress(int currentRound, int score, int previousTarget, int currentTarget)
    {
        if (roundText == null || progressText == null)
            return;

        roundText.text = "\u0420\u0430\u0443\u043D\u0434 " + currentRound;
        progressText.text = score + " / " + currentTarget;
    }

    public void ShowCompleted(int completedRound, string rewardText)
    {
        if (popupGroup == null)
            return;

        if (popupRoutine != null)
            StopCoroutine(popupRoutine);

        popupTitleText.text = "\u0420\u0430\u0443\u043D\u0434 \u043F\u0440\u043E\u0439\u0434\u0435\u043D! " + completedRound;
        popupRewardText.text = rewardText;
        popupRewardText.gameObject.SetActive(!string.IsNullOrWhiteSpace(rewardText));
        popupRoutine = StartCoroutine(PopupRoutine());
    }

    private void Build(Transform parent)
    {
        rootGroup = CreatePanel(parent, "BrainrotRoundPanel", new Vector2(292f, 70f), new Vector2(0.5f, 1f), Vector2.zero, new Color(0.09f, 0.19f, 0.14f, 0.76f));

        roundText = CreateText(rootGroup.transform, "RoundText", 30f, 16f, FontStyles.Bold, new Color(1f, 0.85f, 0.30f, 1f), new Vector2(0f, 10f), new Vector2(252f, 32f));
        progressText = CreateText(rootGroup.transform, "ProgressText", 22f, 16f, FontStyles.Bold, Color.white, new Vector2(0f, -18f), new Vector2(252f, 26f));
        teaserText = CreateText(rootGroup.transform, "TeaserText", 18f, 14f, FontStyles.Bold, new Color(1f, 0.85f, 0.30f, 0.92f), new Vector2(0f, -54f), new Vector2(360f, 26f));
        teaserText.text = "\u0421\u0435\u043A\u0440\u0435\u0442: \u0440\u0430\u0443\u043D\u0434 20";

        popupGroup = CreatePanel(parent, "BrainrotRoundPopup", new Vector2(620f, 178f), new Vector2(0.5f, 0.5f), Vector2.zero, new Color(0.05f, 0.07f, 0.06f, 0.84f));
        popupGroup.alpha = 0f;
        popupGroup.transform.localScale = Vector3.one * 0.9f;

        popupTitleText = CreateText(popupGroup.transform, "PopupTitle", 46f, 24f, FontStyles.Bold, new Color(1f, 0.82f, 0.28f, 1f), new Vector2(0f, 34f), new Vector2(560f, 58f));
        popupRewardText = CreateText(popupGroup.transform, "PopupReward", 34f, 20f, FontStyles.Bold, Color.white, new Vector2(0f, -34f), new Vector2(560f, 54f));
    }

    private static CanvasGroup CreatePanel(Transform parent, string name, Vector2 size, Vector2 anchor, Vector2 position, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = panel.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        CanvasGroup group = panel.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        return group;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, float maxSize, float minSize, FontStyles style, Color color, Vector2 position, Vector2 size)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = minSize;
        text.fontSizeMax = maxSize;
        text.fontSize = maxSize;
        text.fontStyle = style;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private IEnumerator PopupRoutine()
    {
        popupGroup.alpha = 0f;
        popupGroup.transform.localScale = Vector3.one * 0.9f;

        const float fadeIn = 0.18f;
        for (float elapsed = 0f; elapsed < fadeIn; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / fadeIn;
            popupGroup.alpha = progress;
            popupGroup.transform.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, progress);
            yield return null;
        }

        popupGroup.alpha = 1f;
        popupGroup.transform.localScale = Vector3.one;
        yield return new WaitForSecondsRealtime(1.15f);

        const float fadeOut = 0.32f;
        for (float elapsed = 0f; elapsed < fadeOut; elapsed += Time.unscaledDeltaTime)
        {
            popupGroup.alpha = 1f - elapsed / fadeOut;
            yield return null;
        }

        popupGroup.alpha = 0f;
        popupRoutine = null;
    }
}
