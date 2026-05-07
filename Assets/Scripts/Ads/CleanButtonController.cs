using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CleanButtonController : MonoBehaviour
{
    [SerializeField] private Button cleanButton;
    [SerializeField] private ClearButtonBySprite clearLogic;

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

    public void OnCleanClicked()
    {
        if (adRequestActive)
            return;

        if (freeUsesLeft > 0)
        {
            freeUsesLeft--;
            UpdateUsesText();
            RunClean();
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
            RunClean();
            AdBreakTimer.Instance?.ResetTimer();

            if (clearLogic == null)
                SetButtonEnabled(true);

            return;
        }

        SetButtonEnabled(true);
    }

    private void RunClean()
    {
        if (clearLogic != null)
            clearLogic.InvokeClear();
    }

    private void ResolveUsesText()
    {
        if (usesText == null && cleanButton != null)
            usesText = cleanButton.GetComponentInChildren<TextMeshProUGUI>(true);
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
        if (cleanButton != null)
            cleanButton.interactable = enabled;
    }
}
