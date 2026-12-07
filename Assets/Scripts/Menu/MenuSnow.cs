using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Снег в меню: белые пиксели падают сверху вниз.
/// Вешается на пустой GameObject в Canvas (или создаёт свой Canvas).
/// Не ломает существующий UI — рисует поверх, но ниже кнопок (sortingOrder = 5).
/// </summary>
public class MenuSnow : MonoBehaviour
{
    [Header("Настройки снега")]
    [Tooltip("Сколько снежинок на экране")]
    public int snowflakeCount = 120;

    [Tooltip("Минимальный размер снежинки (в пикселях)")]
    public int minSize = 2;

    [Tooltip("Максимальный размер снежинки (в пикселях)")]
    public int maxSize = 6;

    [Tooltip("Минимальная скорость падения (пикселей в секунду)")]
    public float minSpeed = 30f;

    [Tooltip("Максимальная скорость падения")]
    public float maxSpeed = 120f;

    [Tooltip("Боковое качание (0 = нет)")]
    public float swayAmount = 15f;

    [Tooltip("Скорость качания")]
    public float swaySpeed = 1.5f;

    [Tooltip("Цвет снега")]
    public Color snowColor = Color.white;

    [Tooltip("Прозрачность снега (0-1)")]
    [Range(0f, 1f)]
    public float snowAlpha = 0.85f;

    [Tooltip("Sorting order — ниже UI кнопок, но выше фона")]
    public int sortingOrder = 5;

    [Tooltip("Создать свой Canvas? Если false — использует родительский Canvas.")]
    public bool createOwnCanvas = true;

    private Canvas canvas;
    private RectTransform canvasRect;
    private readonly List<Snowflake> flakes = new List<Snowflake>();
    private Sprite pixelSprite;

    private class Snowflake
    {
        public RectTransform rect;
        public float speed;
        public float swayPhase;
        public float swaySpeed;
    }

    private void Start()
    {
        // Создаём белый пиксель-спрайт
        pixelSprite = CreateWhitePixelSprite();

        if (createOwnCanvas)
        {
            CreateCanvas();
        }
        else
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("[SNOW] Canvas не найден! Включи createOwnCanvas.");
                return;
            }
            canvasRect = canvas.GetComponent<RectTransform>();
        }

        SpawnSnowflakes();
    }

    private void CreateCanvas()
    {
        GameObject canvasGO = new GameObject("SnowCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasRect = canvasGO.GetComponent<RectTransform>();
    }

    private void SpawnSnowflakes()
    {
        if (canvasRect == null) return;

        float halfW = canvasRect.rect.width * 0.5f;
        float halfH = canvasRect.rect.height * 0.5f;

        for (int i = 0; i < snowflakeCount; i++)
        {
            GameObject flakeGO = new GameObject("Snowflake",
                typeof(RectTransform), typeof(Image));
            flakeGO.transform.SetParent(canvas.transform, false);

            RectTransform rt = flakeGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            int size = Random.Range(minSize, maxSize + 1);
            rt.sizeDelta = new Vector2(size, size);

            Image img = flakeGO.GetComponent<Image>();
            img.sprite = pixelSprite;
            img.color = new Color(snowColor.r, snowColor.g, snowColor.b, snowAlpha);
            img.raycastTarget = false;

            // Случайная стартовая позиция
            float x = Random.Range(-halfW, halfW);
            float y = Random.Range(-halfH, halfH);
            rt.anchoredPosition = new Vector2(x, y);

            Snowflake flake = new Snowflake
            {
                rect = rt,
                speed = Random.Range(minSpeed, maxSpeed),
                swayPhase = Random.Range(0f, Mathf.PI * 2f),
                swaySpeed = Random.Range(0.5f, 1.5f) * swaySpeed
            };

            flakes.Add(flake);
        }

        Debug.Log($"[SNOW] Создано снежинок: {flakes.Count}");
    }

    private void Update()
    {
        if (canvasRect == null) return;

        float halfH = canvasRect.rect.height * 0.5f;
        float halfW = canvasRect.rect.width * 0.5f;

        for (int i = 0; i < flakes.Count; i++)
        {
            Snowflake flake = flakes[i];
            if (flake.rect == null) continue;

            Vector2 pos = flake.rect.anchoredPosition;

            // Падение вниз
            pos.y -= flake.speed * Time.deltaTime;

            // Качание в стороны
            flake.swayPhase += Time.deltaTime * flake.swaySpeed;
            float sway = Mathf.Sin(flake.swayPhase) * swayAmount * Time.deltaTime;
            pos.x += sway;

            // Если упала ниже экрана — респавним сверху
            if (pos.y < -halfH - 10f)
            {
                pos.y = halfH + 10f;
                pos.x = Random.Range(-halfW, halfW);
                flake.swayPhase = Random.Range(0f, Mathf.PI * 2f);
            }

            // Если вышла за края по X — заворачиваем
            if (pos.x > halfW + 10f) pos.x = -halfW - 10f;
            else if (pos.x < -halfW - 10f) pos.x = halfW + 10f;

            flake.rect.anchoredPosition = pos;
        }
    }

    private Sprite CreateWhitePixelSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        tex.filterMode = FilterMode.Point;

        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}