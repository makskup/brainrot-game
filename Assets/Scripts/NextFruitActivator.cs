using UnityEngine;

public class NextFruitActivator : MonoBehaviour
{
    public FruitController fruitController;

    private void OnCollisionEnter2D(Collision2D other)
    {
        gameObject.tag = "DroppedFruit";
        fruitController.SpawnAndPrepareNextFruit();

        Destroy(this);
    }
}
