using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrainrotTeaserPopup : MonoBehaviour
{
    private const string ImageResource = "BrainrotSecret/teaser";
    private const string Title = "\u0421\u0435\u043A\u0440\u0435\u0442\u043D\u0430\u044F \u0441\u0446\u0435\u043D\u0430 \u0411\u0440\u0435\u0439\u043D\u0440\u043E\u0442";
    private const string Description = "\u042D\u0442\u043E \u0442\u043E\u043B\u044C\u043A\u043E \u043D\u0430\u0447\u0430\u043B\u043E.\n\u0414\u0430\u043B\u044C\u0448\u0435 \u0411\u0440\u0435\u0439\u043D\u0440\u043E\u0442 \u0441\u0442\u0430\u043D\u0435\u0442 \u0435\u0449\u0435 \u0441\u0442\u0440\u0430\u043D\u043D\u0435\u0435.";
    private const string Continue = "\u041F\u0440\u043E\u0434\u043E\u043B\u0436\u0438\u0442\u044C";

    private CanvasGroup rootGroup;
    private Action closedCallback;
    private float previousTimeScale = 1f;
    private bool showing;

    public static BrainrotTeaserPopup CreateOrFind()
    {
#if UNITY_2023_1_OR_NEWER
        BrainrotTeaserPopup existing = FindFirstObjectByType<BrainrotTeaserPopup>();
#else
        BrainrotTeaserPopup existing = FindObjectOfType<BrainrotTeaserPopup>();
#endif
        if (existing != null)
            return existing;

        GameObject canvasObject = new GameObject("BrainrotTeaserCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        canvasObject.AddComponent<GraphicRaycaster>();

        BrainrotTeaserPopup popup = canvasObject.AddComponent<BrainrotTeaserPopup>();
        popup.Build(canvas.transform);
        popup.SetVisible(false);
        return popup;
    }

    public void Show(Action onClosed = null)
    {
        if (showing || rootGroup == null)
            return;

        showing = true;
        closedCallback = onClosed;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        SetVisible(true);
    }

    private void Close()
    {
        if (!showing)
            return;

        showing = false;
        SetVisible(false);
        Time.timeScale = previousTimeScale;
        previousTimeScale = 1f;

        Action callback = closedCallback;
        closedCallback = null;
        callback?.Invoke();
    }

    private void Build(Transform parent)
    {
        rootGroup = CreateOverlay(parent);
        CanvasGroup card = CreateCard(rootGroup.transform);

        CreateText(card.transform, "Title", Title, 42f, 24f, FontStyles.Bold, new Color(1f, 0.84f, 0.28f, 1f), new Vector2(0f, 302f), new Vector2(900f, 72f));
        CreateImage(card.transform);
        CreateText(card.transform, "Description", Description, 31f, 20f, FontStyles.Bold, Color.white, new Vector2(0f, -244f), new Vector2(900f, 96f));
        CreateButton(card.transform);
    }

    private static CanvasGroup CreateOverlay(Transform parent)
    {
        GameObject overlay = new GameObject("BrainrotTeaserOverlay");
        overlay.transform.SetParent(parent, false);

        RectTransform rect = overlay.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = overlay.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.78f);
        image.raycastTarget = true;

        CanvasGroup group = overlay.AddComponent<CanvasGroup>();
        group.blocksRaycasts = true;
        group.interactable = true;
        return group;
    }

    private static CanvasGroup CreateCard(Transform parent)
    {
        GameObject card = new GameObject("BrainrotTeaserCard");
        card.transform.SetParent(parent, false);

        RectTransform rect = card.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(980f, 820f);

        Image image = card.AddComponent<Image>();
        image.color = new Color(0.06f, 0.08f, 0.07f, 0.96f);
        image.raycastTarget = true;

        CanvasGroup group = card.AddComponent<CanvasGroup>();
        group.blocksRaycasts = true;
        group.interactable = true;
        return group;
    }

    private void CreateImage(Transform parent)
    {
        GameObject imageObject = new GameObject("TeaserImage");
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = imageObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 42f);
        rect.sizeDelta = new Vector2(860f, 484f);

        Image image = imageObject.AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>(ImageResource);
        image.preserveAspect = true;
        image.color = Color.white;
        image.raycastTarget = false;

        if (image.sprite == null)
            Debug.LogWarning("Brainrot teaser image was not found in Resources/" + ImageResource);
    }

    private void CreateButton(Transform parent)
    {
        GameObject buttonObject = new GameObject("ContinueButton");
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -352f);
        rect.sizeDelta = new Vector2(330f, 74f);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.20f, 0.56f, 0.98f, 0.96f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(Close);

        CreateText(buttonObject.transform, "Text", Continue, 34f, 18f, FontStyles.Bold, Color.white, Vector2.zero, new Vector2(300f, 54f));
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string value, float maxSize, float minSize, FontStyles style, Color color, Vector2 position, Vector2 size)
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
        text.text = value;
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

    private void SetVisible(bool visible)
    {
        rootGroup.alpha = visible ? 1f : 0f;
        rootGroup.blocksRaycasts = visible;
        rootGroup.interactable = visible;
    }
}
