using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HomeUI : MonoBehaviour
{
    private const string GameTitle = "Итальянские Мемы\nБрейнрот: Мердж";

    [SerializeField] private Button startButton;
    [SerializeField] private ButtonEffect buttonEffect;

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(ClickStartButton);
    }

    private void Start()
    {
        EnsureTitleText();
        BrainrotYandexPlatform.NotifyLoadingReady();
        BrainrotYandexPlatform.NotifyGameplayStopped();

        if (buttonEffect != null)
            buttonEffect.FloatingEffect();
    }

    public void ClickStartButton()
    {
        AudioManager.Instance?.PlaySFX("Drop");

        if (buttonEffect != null)
            buttonEffect.ClickEffect(() => SceneManager.LoadScene("Game"));
        else
            SceneManager.LoadScene("Game");
    }

    private void EnsureTitleText()
    {
        TextMeshProUGUI titleText = GameObject.Find("TitleText (TMP)")?.GetComponent<TextMeshProUGUI>();
        Canvas canvas = GetComponentInParent<Canvas>();

        if (titleText == null && canvas != null)
        {
            GameObject titleObject = new GameObject("TitleText (TMP)");
            titleObject.transform.SetParent(canvas.transform, false);
            titleText = titleObject.AddComponent<TextMeshProUGUI>();
        }

        if (titleText == null)
            return;

        titleText.gameObject.SetActive(true);
        titleText.text = GameTitle;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.enableAutoSizing = true;
        titleText.fontSize = 66f;
        titleText.fontSizeMin = 42f;
        titleText.fontSizeMax = 66f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.lineSpacing = -14f;
        titleText.enableVertexGradient = false;
        titleText.color = Color.white;
        titleText.outlineColor = Color.black;
        titleText.outlineWidth = 0.12f;
        titleText.raycastTarget = false;

        RectTransform rect = titleText.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 18f);
        rect.sizeDelta = new Vector2(1320f, 180f);
        titleText.transform.SetAsLastSibling();
    }
}
