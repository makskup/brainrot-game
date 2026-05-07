using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FruitController : MonoBehaviour
{
    [Header("Prefab & Spawn")]
    [SerializeField] private GameObject[] fruitPrefabs;
    [SerializeField] private Vector2 spawnPosition;
    public GameObject currentFruit;

    [Header("Input / Drag")]
    [SerializeField] private GameObject dropIndicatorLine;
    public float mouseRange = 3f;

    [Header("Next Fruit")]
    [SerializeField] private GameObject[] nextFruitPreviews;
    private int nextFruitIndex;

    [Header("Extra")]
    [SerializeField] private Button shakeButton;
    public bool isGameOver;

    private void Start()
    {
        BrainrotYandexPlatform.NotifyLoadingReady();
        BrainrotYandexPlatform.NotifyGameplayStarted();

        nextFruitIndex = Random.Range(0, fruitPrefabs.Length);
        SpawnAndPrepareNextFruit();
    }

    public void EvolveFruit(int index, Vector2 position)
    {
        GameObject evolvedFruit = Instantiate(fruitPrefabs[index], position, Quaternion.identity);
        evolvedFruit.AddComponent<Rigidbody2D>();
        evolvedFruit.GetComponent<CircleCollider2D>().enabled = true;
        evolvedFruit.tag = "DroppedFruit";

        AudioManager.Instance?.PlayVoice(fruitPrefabs[index].name);
        AudioManager.Instance?.PlaySFX("Pop");
    }

    public void DropCurrentFruit()
    {
        if (currentFruit == null)
            return;

        currentFruit.AddComponent<Rigidbody2D>();
        currentFruit.AddComponent<NextFruitActivator>().fruitController = this;
        currentFruit.GetComponent<CircleCollider2D>().enabled = true;

        SetIndicatorVisible(false);
        currentFruit = null;

        AudioManager.Instance?.PlaySFX("Drop");
        AdBreakTimer.Instance?.NotifyPlayerAction();
    }

    public void SpawnAndPrepareNextFruit()
    {
        SpawnFruit(nextFruitIndex);
        nextFruitIndex = Random.Range(0, fruitPrefabs.Length);
        UpdateNextFruitPreview(nextFruitIndex);
    }

    public int FruitCount => fruitPrefabs.Length;

    public void FollowPointer(Vector2 screenPos)
    {
        if (currentFruit == null || isGameOver)
            return;

        Vector2 world = Camera.main.ScreenToWorldPoint(screenPos);
        float x = Mathf.Clamp(world.x, -mouseRange, mouseRange);

        currentFruit.transform.position = new Vector2(x, currentFruit.transform.position.y);
        dropIndicatorLine.transform.position = new Vector2(x, dropIndicatorLine.transform.position.y);
    }

    public void SetIndicatorVisible(bool value)
    {
        if (dropIndicatorLine != null)
            dropIndicatorLine.SetActive(value);
    }

    public void ShakeAquarium()
    {
        const float force = 2.5f;
        foreach (GameObject droppedFruit in GameObject.FindGameObjectsWithTag("DroppedFruit"))
        {
            if (droppedFruit.TryGetComponent(out Rigidbody2D body))
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                body.AddForce(direction * force, ForceMode2D.Impulse);
            }
        }

        AudioManager.Instance?.PlaySFX("Shake");

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void SpawnFruit(int index)
    {
        if (currentFruit != null)
            return;

        float x = dropIndicatorLine.transform.position.x;
        Vector2 position = new Vector2(x, spawnPosition.y);
        currentFruit = Instantiate(fruitPrefabs[index], position, Quaternion.identity);
        SetIndicatorVisible(true);
    }

    private void UpdateNextFruitPreview(int index)
    {
        foreach (GameObject preview in nextFruitPreviews)
            preview.SetActive(false);

        if (index >= 0 && index < nextFruitPreviews.Length)
            nextFruitPreviews[index].SetActive(true);
    }
}
