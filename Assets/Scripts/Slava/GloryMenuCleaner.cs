using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Гарантированно убирает наложение UI GloryMenu на MainMenu.
/// Вешается на ЛЮБОЙ объект в MainMenu (например, на GloryManager или пустой Cleaner).
/// При загрузке MainMenu — удаляет все объекты GloryBackground / GloryScroll / GloryBackButton,
/// где бы они ни находились (на любом канвасе, включая DontDestroyOnLoad).
/// </summary>
public class GloryMenuCleaner : MonoBehaviour
{
    [Tooltip("Имя сцены, в которой нужно чистить наложение GloryMenu")]
    public string targetSceneName = "MainMenu";

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // На случай, если сцена уже загружена до подписки
        TryClean();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == targetSceneName)
            TryClean();
    }

    private void TryClean()
    {
        if (SceneManager.GetActiveScene().name != targetSceneName)
            return;

        string[] names = { "GloryBackground", "GloryScroll", "GloryBackButton" };

        // Ищем по ВСЕМ канвасам, включая DontDestroyOnLoad
        Canvas[] canvases = FindObjectsByType<Canvas>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        int removed = 0;

        foreach (Canvas c in canvases)
        {
            if (c == null) continue;

            foreach (string n in names)
            {
                Transform t = c.transform.Find(n);
                if (t != null)
                {
                    Debug.Log($"[GLORY CLEANER] Удаляю '{n}' с канваса '{c.name}' в сцене '{targetSceneName}'");
                    Destroy(t.gameObject);
                    removed++;
                }
            }
        }

        // Дополнительно: ищем по всей сцене (на случай, если UI не привязан к канвасу)
        GameObject[] allObjects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        foreach (GameObject go in allObjects)
        {
            if (go == null) continue;
            if (System.Array.IndexOf(names, go.name) >= 0)
            {
                Debug.Log($"[GLORY CLEANER] Удаляю '{go.name}' (не привязан к канвасу)");
                Destroy(go);
                removed++;
            }
        }

        if (removed > 0)
            Debug.Log($"[GLORY CLEANER] Удалено объектов: {removed}");
        else
            Debug.Log("[GLORY CLEANER] Наложений GloryMenu не найдено — чисто.");
    }
}