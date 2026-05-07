using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ClearButtonBySprite : MonoBehaviour
{
    [SerializeField] private Button clearBtn;
    [SerializeField] private float vanishDuration = 0.15f;
    [SerializeField] private string fruitTag = "DroppedFruit";
    [SerializeField] private float muteDuration = 1.5f;
    [SerializeField] private int groupsPerClear = 3;

    public void InvokeClear()
    {
        StartCoroutine(ClearGroupsRoutine(true));
    }

    public IEnumerator ClearSpriteGroupsSequence(int repeats, float delayBetweenClears)
    {
        int count = Mathf.Max(0, repeats);
        if (count == 0)
            yield break;

        SetButtonEnabled(false);
        SetScoringAndVoiceMuted(true);

        for (int i = 0; i < count; i++)
        {
            yield return ClearGroupsRoutine(false);

            if (delayBetweenClears > 0f && i < count - 1)
                yield return new WaitForSecondsRealtime(delayBetweenClears);
        }

        yield return new WaitForSecondsRealtime(muteDuration);
        SetScoringAndVoiceMuted(false);
        SetButtonEnabled(true);
    }

    private IEnumerator ClearGroupsRoutine(bool restoreWhenDone)
    {
        SetButtonEnabled(false);
        SetScoringAndVoiceMuted(true);

        List<CollisionHandler> targets = FindTargets()
            .GroupBy(handler => handler.GetComponent<SpriteRenderer>().sprite)
            .OrderByDescending(group => group.Count())
            .Take(Mathf.Max(1, groupsPerClear))
            .SelectMany(group => group)
            .ToList();

        foreach (CollisionHandler target in targets)
            StartCoroutine(Vanish(target.gameObject));

        if (targets.Count > 0 && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("Pop");

        yield return new WaitForSecondsRealtime(vanishDuration + 0.05f);

        if (!restoreWhenDone)
            yield break;

        SetButtonEnabled(true);
        yield return new WaitForSecondsRealtime(muteDuration);
        SetScoringAndVoiceMuted(false);
    }

    private IEnumerable<CollisionHandler> FindTargets()
    {
#if UNITY_2023_1_OR_NEWER
        CollisionHandler[] handlers = FindObjectsByType<CollisionHandler>(FindObjectsSortMode.None);
#else
        CollisionHandler[] handlers = FindObjectsOfType<CollisionHandler>();
#endif
        return handlers.Where(handler =>
            handler != null &&
            handler.CompareTag(fruitTag) &&
            handler.GetComponent<Rigidbody2D>() != null &&
            handler.GetComponent<NextFruitActivator>() == null &&
            handler.GetComponent<SpriteRenderer>() != null);
    }

    private IEnumerator Vanish(GameObject target)
    {
        if (target == null)
            yield break;

        SpriteRenderer spriteRenderer = target.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Destroy(target);
            yield break;
        }

        Material material = spriteRenderer.material;
        float progress = 0f;
        float speed = 1f / Mathf.Max(0.01f, vanishDuration);

        while (progress < 1f)
        {
            progress += Time.unscaledDeltaTime * speed;
            material.SetFloat("_vanish", progress);
            yield return null;
        }

        Destroy(target);
    }

    private void SetScoringAndVoiceMuted(bool muted)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.disableHeroSpawnSound = muted;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.disableScore = muted;
    }

    private void SetButtonEnabled(bool enabled)
    {
        if (clearBtn != null)
            clearBtn.interactable = enabled;
    }
}
