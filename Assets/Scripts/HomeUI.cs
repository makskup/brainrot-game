using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private ButtonEffect buttonEffect;

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(ClickStartButton);
    }

    private void Start()
    {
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
}
