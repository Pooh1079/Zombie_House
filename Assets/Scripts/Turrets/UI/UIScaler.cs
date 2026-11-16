using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIScaler : MonoBehaviour
{
    // Ссылка на эталон: iPhone 12 Pro Max (428×926 pt)
    // На этом разрешении UI выглядит идеально
    private const float REFERENCE_WIDTH = 1080f;
    private const float REFERENCE_HEIGHT = 1920f;

    [Header("Настройки масштабирования")]
    [Tooltip("Минимальный scale (для очень маленьких экранов)")]
    public float minScale = 0.7f;

    [Tooltip("Максимальный scale (для больших экранов)")]
    public float maxScale = 1.5f;

    [Tooltip("Дополнительный множитель (для подгонки под твой UI)")]
    public float extraMultiplier = 1f;

    [Header("Debug")]
    public bool logOnStart = true;

    private static UIScaler instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        ApplyToAllCanvas();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToAllCanvas();
    }

    // =========================================================
    // ПРИМЕНИТЬ КО ВСЕМ CANVAS В СЦЕНЕ
    // =========================================================
    public void ApplyToAllCanvas()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);

        float scale = CalculateScale();

        foreach (Canvas canvas in canvases)
        {
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) continue;

            // Всегда используем Scale With Screen Size
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(REFERENCE_WIDTH, REFERENCE_HEIGHT);

            // Match:
            // 0 = по ширине, 1 = по высоте, 0.5 = оба
            // 0.5 — самый универсальный для мобилок
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Дополнительный scale (для точной подгонки)
            scaler.referencePixelsPerUnit = 100f * scale * extraMultiplier;

            if (logOnStart)
            {
                Debug.Log($"UIScaler: Canvas [{canvas.name}] настроен. Scale = {scale}");
            }
        }
    }

    // =========================================================
    // РАСЧЁТ МАСШТАБА
    // =========================================================
    private float CalculateScale()
    {
        float screenW = Screen.width;
        float screenH = Screen.height;

        // Отношение текущего экрана к эталону
        float widthRatio = screenW / REFERENCE_WIDTH;
        float heightRatio = screenH / REFERENCE_HEIGHT;

        // Берём МИНИМУМ (чтобы UI не вылезал за экран)
        float ratio = Mathf.Min(widthRatio, heightRatio);

        // Ограничиваем
        ratio = Mathf.Clamp(ratio, minScale, maxScale);

        return ratio;
    }

    // =========================================================
    // РУЧНОЙ ПЕРЕСЧЁТ (если нужно вручную)
    // =========================================================
    public void Refresh()
    {
        ApplyToAllCanvas();
    }
}