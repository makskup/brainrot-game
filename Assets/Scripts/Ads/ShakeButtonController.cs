using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShakeButtonController : MonoBehaviour
{
    [SerializeField] private Button shakeButton;
    [SerializeField] private AquariumSwing aquariumSwing;
    [SerializeField] private ShakeEffectsDisabler shakeDisabler;
    [SerializeField] private FruitController fruitController;

    [Header("Rewarded uses")]
    [SerializeField] private TextMeshProUGUI usesText;
    [SerializeField] private int startingFreeUses = 1;

    private const float FreeUsesFontSize = 24f;
    private const float RewardedAdFontSize = 16f;

    private int freeUsesLeft;
    private bool adRequestActive;

    private void Start()
    {
        freeUsesLeft = Mathf.Max(0, startingFreeUses);
        ResolveUsesText();
        UpdateUsesText();
    }

    public void AddFreeUses(int amount)
    {
        if (amount <= 0)
            return;

        freeUsesLeft += amount;
        UpdateUsesText();
    }

    public void OnShakeClicked()
    {
        if (adRequestActive)
            return;

        if (freeUsesLeft > 0)
        {
            freeUsesLeft--;
            UpdateUsesText();
            RunShake();
            return;
        }

        if (AdManager.Instance == null)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(true);

        adRequestActive = true;
        SetButtonEnabled(false);
        AdManager.Instance.ShowRewarded(OnRewardedClosed);
    }

    private void OnRewardedClosed(bool success)
    {
        adRequestActive = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.MuteAll(false);

        if (success)
        {
            ScoreManager.Instance?.NotifyRewardedBonusWatched();
            RunShake();
            AdBreakTimer.Instance?.ResetTimer();
        }

        SetButtonEnabled(true);
    }

    private void RunShake()
    {
        if (aquariumSwing != null)
            aquariumSwing.Shake();

        if (fruitController != null)
            fruitController.ShakeAquarium();

        if (shakeDisabler != null)
            shakeDisabler.DisableTemporarily();
    }

    private void ResolveUsesText()
    {
        if (usesText == null && shakeButton != null)
            usesText = shakeButton.GetComponentInChildren<TextMeshProUGUI>(true);
    }

    private void UpdateUsesText()
    {
        if (usesText == null)
            return;

        bool hasFreeUses = freeUsesLeft > 0;
        usesText.text = hasFreeUses ? freeUsesLeft.ToString() : "\u0420\u0435\u043A\u043B\u0430\u043C\u0430";
        usesText.enableAutoSizing = !hasFreeUses;
        usesText.fontSizeMin = hasFreeUses ? 18f : 10f;
        usesText.fontSizeMax = hasFreeUses ? FreeUsesFontSize : RewardedAdFontSize;
        usesText.fontSize = hasFreeUses ? FreeUsesFontSize : RewardedAdFontSize;
    }

    private void SetButtonEnabled(bool enabled)
    {
        if (shakeButton != null)
            shakeButton.interactable = enabled;
    }
}
