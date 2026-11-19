using UnityEngine;
using UnityEngine.UI;

public class GlobalButtonSound : MonoBehaviour
{
    public static GlobalButtonSound Instance;

    [Header("Click Sound")]
    public AudioClip clickSound;

    [Header("Settings")]
    public bool playOnEveryButton = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // DontDestroyOnLoad работает только для root-объектов.
        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        AttachToAllButtons();
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(
        UnityEngine.SceneManagement.Scene scene,
        UnityEngine.SceneManagement.LoadSceneMode mode
    )
    {
        AttachToAllButtons();
    }

    public void AttachToAllButtons()
    {
        if (!playOnEveryButton) return;

        Button[] buttons = FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Button button in buttons)
        {
            if (button == null) continue;
            AttachGlobalClickSound(button);
        }

        Debug.Log("GLOBAL BUTTON SOUND: найдено кнопок = " + buttons.Length);
    }

    private void AttachGlobalClickSound(Button button)
    {
        if (button == null) return;

        GlobalButtonClickSound globalSound =
            button.GetComponent<GlobalButtonClickSound>();

        if (globalSound == null)
            globalSound = button.gameObject.AddComponent<GlobalButtonClickSound>();

        globalSound.clickSound = clickSound;
    }
}