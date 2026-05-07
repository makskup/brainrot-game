using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadController : MonoBehaviour
{
    [SerializeField] private Image progressBarFill;
    [SerializeField] private float loadSeconds = 1.5f;
    [SerializeField] private string nextScene = "Home";
    [SerializeField] private float sdkWaitTimeout = 10f;

    private bool loadFinished;
    private bool sdkFinished;

    private void Start()
    {
        if (AdManager.Instance != null)
            AdManager.Instance.Initialize();

        StartCoroutine(FillProgressRoutine());
        StartCoroutine(WaitForSdkRoutine());
    }

    private IEnumerator FillProgressRoutine()
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, loadSeconds);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            if (progressBarFill != null)
                progressBarFill.fillAmount = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }

        if (progressBarFill != null)
            progressBarFill.fillAmount = 1f;

        loadFinished = true;
        TryOpenNextScene();
    }

    private IEnumerator WaitForSdkRoutine()
    {
        float elapsed = 0f;
        while ((AdManager.Instance == null || !AdManager.Instance.IsInitialized) && elapsed < sdkWaitTimeout)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        sdkFinished = true;
        TryOpenNextScene();
    }

    private void TryOpenNextScene()
    {
        if (loadFinished && sdkFinished)
            SceneManager.LoadScene(nextScene);
    }
}
