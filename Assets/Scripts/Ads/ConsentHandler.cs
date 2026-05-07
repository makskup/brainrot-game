using UnityEngine;

public class ConsentHandler : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (AdManager.Instance != null)
            AdManager.Instance.Initialize();
    }
}
