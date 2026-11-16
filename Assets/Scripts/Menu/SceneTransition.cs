using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [Header("Fade Settings")]
    public float fadeOutDuration = 0.5f;
    public float fadeInDuration = 0.5f;
    public Color fadeColor = Color.black;

    private Image fadeImage;
    private bool isTransitioning = false;

    // =========================================================
    // АВТОСОЗДАНИЕ
    // =========================================================
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        SceneTransition existing = FindObjectOfType<SceneTransition>();

        if (existing != null)
        {
            Instance = existing;
            DontDestroyOnLoad(existing.gameObject);
            existing.SubscribeToSceneLoaded();
            Debug.Log("[TRANSITION] Bootstrap нашёл в сцене.");
            return;
        }

        GameObject go = new GameObject("SceneTransition");
        go.AddComponent<SceneTransition>();
        Debug.Log("[TRANSITION] Bootstrap создал SceneTransition.");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CreateFadeCanvas();

        SubscribeToSceneLoaded();

        // Первичное осветление (при старте игры)
        StartCoroutine(FadeInRoutine());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void SubscribeToSceneLoaded()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // =========================================================
    // КАНВАС
    // =========================================================
    private void CreateFadeCanvas()
    {
        GameObject canvasGO = new GameObject("FadeCanvas");
        canvasGO.transform.SetParent(transform);

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject imageGO = new GameObject("FadeImage");
        imageGO.transform.SetParent(canvasGO.transform, false);

        fadeImage = imageGO.AddComponent<Image>();
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
        fadeImage.raycastTarget = true;

        RectTransform rt = imageGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // =========================================================
    // ПЕРЕХВАТ ЗАГРУЗКИ
    // =========================================================
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[TRANSITION] Сцена загружена: '{scene.name}'");

        // Осветление после загрузки
        StopAllCoroutines();
        StartCoroutine(FadeInRoutine());
    }

    // =========================================================
    // ПЕРВИЧНЫЙ FADE-IN (при старте)
    // =========================================================
    private IEnumerator FadeInRoutine()
    {
        if (fadeImage != null)
        {
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
            fadeImage.raycastTarget = true;
        }

        yield return null;
        yield return null;

        Debug.Log("[TRANSITION] Осветление...");
        yield return Fade(1f, 0f, fadeInDuration);

        if (fadeImage != null)
            fadeImage.raycastTarget = false;

        isTransitioning = false;
    }

    // =========================================================
    // ПЕРЕХОД (используй это ВЕЗДЕ вместо SceneManager.LoadScene)
    // =========================================================
    public void LoadScene(string sceneName)
    {
        if (isTransitioning)
        {
            Debug.LogWarning("[TRANSITION] Уже в процессе — игнорирую.");
            return;
        }

        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isTransitioning = true;

        if (fadeImage == null) CreateFadeCanvas();

        fadeImage.raycastTarget = true;

        // =====================================================
        // ПЛАВНОЕ ЗАТЕМНЕНИЕ СТАРОЙ СЦЕНЫ
        // =====================================================
        Debug.Log("[TRANSITION] Затемнение старой сцены...");
        yield return Fade(0f, 1f, fadeOutDuration);

        // =====================================================
        // ЗАГРУЗКА
        // =====================================================
        Debug.Log($"[TRANSITION] Загружаю сцену: '{sceneName}'");
        SceneManager.LoadScene(sceneName);
    }

    // =========================================================
    // FADE
    // =========================================================
    private IEnumerator Fade(float from, float to, float duration)
    {
        if (fadeImage == null) yield break;

        float t = 0f;
        Color c = fadeImage.color;
        c.a = from;
        fadeImage.color = c;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / duration);

            c.a = Mathf.Lerp(from, to, progress);
            fadeImage.color = c;

            yield return null;
        }

        c.a = to;
        fadeImage.color = c;
    }
}