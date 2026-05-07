using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class FruitInputHandler : MonoBehaviour
{
    [SerializeField] private FruitController fruitController;

    private PlayerControls controls;
    private bool pressQueued, releaseQueued;
    private bool isDragging;

    /*────────── Инициализация ──────────*/
    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        controls = new PlayerControls();
        controls.Gameplay.Tap.started  += _ => pressQueued   = true;
        controls.Gameplay.Tap.canceled += _ => releaseQueued = true;

        SceneManager.sceneLoaded += (_, __) =>
#if UNITY_2023_1_OR_NEWER
            fruitController = Object.FindFirstObjectByType<FruitController>();
#else
            fruitController = Object.FindObjectOfType<FruitController>();
#endif
    }

    void OnEnable()  => controls.Enable();
    void OnDisable() => controls.Disable();

    /*────────── Главный цикл ──────────*/
    void Update()
    {
        /*––– PRESS –––*/
        if (pressQueued)
        {
            pressQueued = false;

            if (EventSystem.current.IsPointerOverGameObject())           return;
            if (fruitController == null || fruitController.isGameOver)   return;

            isDragging = true;
            fruitController.SetIndicatorVisible(true);
        }

        /*––– DRAG –––*/
        if (isDragging && fruitController?.currentFruit != null)
        {
            Vector2 pos = Pointer.current.position.ReadValue();
            fruitController.FollowPointer(pos);
        }

        /*––– RELEASE –––*/
        if (releaseQueued)
        {
            releaseQueued = false;
            if (!isDragging) return;        // не наш drag
            isDragging = false;

            bool overUI = EventSystem.current.IsPointerOverGameObject();

            if (!overUI && fruitController?.currentFruit != null && !fruitController.isGameOver)
            {
                fruitController.DropCurrentFruit();        // линия гаснет внутри
            }
            else
            {
                fruitController.SetIndicatorVisible(false); // отпустили над UI
            }
        }
    }
}
