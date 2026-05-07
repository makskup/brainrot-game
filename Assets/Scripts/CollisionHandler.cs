using UnityEngine;
using System.Collections;
using System;

public class CollisionHandler : MonoBehaviour
{
    private FruitController fruitController;

    private int currentLevel = 0;
    private bool[] evolutionStatuse = new bool[11];
    
    public int CurrentLevel => currentLevel;

    private void Awake()
    {
        currentLevel = int.Parse(GetComponent<SpriteRenderer>().sprite.name);
        for(int i = 0; i < currentLevel; i++)
        {
            evolutionStatuse[i] = true;
        }
    }

    void Start()
    {
        fruitController = FindFirstObjectByType<FruitController>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        CollisionHandler otherHandler = other.gameObject.GetComponent<CollisionHandler>();
        if (otherHandler != null && currentLevel == otherHandler.currentLevel && !evolutionStatuse[currentLevel] && !otherHandler.evolutionStatuse[currentLevel])
        {
            evolutionStatuse[currentLevel] = true;
            otherHandler.evolutionStatuse[currentLevel] = true;
            
            ScoreManager.Instance.AddScore(currentLevel);

            Vector2 spawnPosition = (transform.position + other.transform.position) / 2;

            Debug.Log($"{currentLevel + 1} QWERTY");
            
            int nextLevel = (currentLevel + 1) % fruitController.FruitCount;
            fruitController.EvolveFruit(nextLevel, spawnPosition);
            //fruitController.EvolveFruit(currentLevel + 1, spawnPosition);

            StartCoroutine(VanishEffect(gameObject));
            StartCoroutine(VanishEffect(other.gameObject));
        }
    }
    
    private IEnumerator VanishEffect(GameObject fruit)
    {
        Material material = fruit.GetComponent<SpriteRenderer>().material;

        float vanishProgress = 0f;
        material.SetFloat("_vanish", vanishProgress);

        float vanishDuration = 0.1f;
        float vanishSpeed = 1f / vanishDuration;

        while (vanishProgress < 1f)
        {
            vanishProgress += Time.deltaTime * vanishSpeed;
            material.SetFloat("_vanish", vanishProgress);
            yield return null;
        }
        
        Destroy(fruit);
    }

}
