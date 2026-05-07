using UnityEngine;
using System.Collections;

public class ShakeEffectsDisabler : MonoBehaviour
{
    [SerializeField] private float disableDuration = 1.5f;

    public void DisableTemporarily()
    {
        StartCoroutine(DisableRoutine());
    }

    private IEnumerator DisableRoutine()
    {
        // Отключаем звуки появления героев и начисление очков
        AudioManager.Instance.disableHeroSpawnSound = true;
        ScoreManager.Instance.disableScore = true;

        yield return new WaitForSeconds(disableDuration);

        // Возвращаем всё обратно
        AudioManager.Instance.disableHeroSpawnSound = false;
        ScoreManager.Instance.disableScore = false;
    }
}
