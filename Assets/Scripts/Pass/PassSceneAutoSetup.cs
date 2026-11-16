using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassSceneAutoSetup : MonoBehaviour
{
    public static PassSceneAutoSetup Instance;

    [Header("Скролл")]
    public RectTransform content;          // Content внутри ScrollView (Horizontal Layout Group НЕ нужен)
    public GameObject circlePrefab;         // префаб с PassLevelCircle (размер ~120x120)

    [Header("Линия прогресса")]
    [Tooltip("Спрайт белого прямоугольника 1x1 (или любой белый)")]
    public Sprite lineSprite;               // если null — создам сам
    public float circleSpacing = 220f;      // расстояние между центрами кружков
    public float lineThickness = 24f;       // толщина линии
    public float sidePadding = 120f;        // отступ слева/справа

    [Header("Цвета линии")]
    public Color lineBgColor = new Color(0.25f, 0.25f, 0.25f, 1f);   // серая
    public Color lineFillColor = new Color(0.3f, 0.65f, 1f, 1f);        // синяя

    [Header("Шапка сверху")]
    public TextMeshProUGUI levelHeaderText;
    public TextMeshProUGUI xpText;
    public Image progressFill;               // маленький заполняющийся бар в шапке (опционально)

    private Image lineBackground;
    private Image lineFill;
    private readonly List<PassLevelCircle> circles = new List<PassLevelCircle>();
    private bool subscribed = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (PassManager.Instance == null)
            new GameObject("PassManager (auto)").AddComponent<PassManager>();

        if (!subscribed)
        {
            PassManager.Instance.OnPassChanged += RefreshAll;
            subscribed = true;
        }

        Build();
        RefreshAll();
    }

    private void OnDestroy()
    {
        if (subscribed && PassManager.Instance != null)
            PassManager.Instance.OnPassChanged -= RefreshAll;
    }

    // ========== Построение всей ленты ==========
    private void Build()
    {
        if (content == null || circlePrefab == null)
        {
            Debug.LogError("[PASS SETUP] Не задан content или circlePrefab!");
            return;
        }

        // чистим старое
        for (int i = content.childCount - 1; i >= 0; i--)
            Destroy(content.GetChild(i).gameObject);
        circles.Clear();

        if (lineSprite == null) lineSprite = CreateWhiteSprite();

        int max = PassManager.Instance.GetMaxLevel();
        float totalWidth = sidePadding * 2 + circleSpacing * (max - 1);

        // Content — растягиваем по ширине
        content.sizeDelta = new Vector2(totalWidth, content.sizeDelta.y);
        content.anchorMin = new Vector2(0f, 0.5f);
        content.anchorMax = new Vector2(0f, 0.5f);
        content.pivot = new Vector2(0f, 0.5f);

        // === Серая линия (фон) ===
        lineBackground = CreateLine("LineBackground",
            new Vector2(sidePadding, 0f),
            new Vector2(totalWidth - sidePadding, lineThickness),
            lineBgColor);
        lineBackground.type = Image.Type.Simple;
        lineBackground.sprite = lineSprite;
        lineBackground.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        lineBackground.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        lineBackground.rectTransform.pivot = new Vector2(0f, 0.5f);
        lineBackground.rectTransform.sizeDelta = new Vector2(totalWidth - sidePadding * 2, lineThickness);
        lineBackground.rectTransform.anchoredPosition = new Vector2(sidePadding, 0f);

        // === Синяя заливка (Filled Horizontal) ===
        lineFill = CreateLine("LineFill",
            Vector2.zero, Vector2.zero, lineFillColor);
        lineFill.sprite = lineSprite;
        lineFill.type = Image.Type.Filled;
        lineFill.fillMethod = Image.FillMethod.Horizontal;
        lineFill.fillOrigin = 0;
        lineFill.fillAmount = 0f;
        lineFill.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        lineFill.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        lineFill.rectTransform.pivot = new Vector2(0f, 0.5f);
        lineFill.rectTransform.sizeDelta = new Vector2(totalWidth - sidePadding * 2, lineThickness);
        lineFill.rectTransform.anchoredPosition = new Vector2(sidePadding, 0f);

        // === Кружки ===
        for (int i = 0; i < max; i++)
        {
            int levelNum = i + 1;

            GameObject go = Instantiate(circlePrefab, content);
            RectTransform rt = go.GetComponent<RectTransform>();

            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(sidePadding + circleSpacing * i, 0f);

            PassLevelCircle circle = go.GetComponent<PassLevelCircle>();
            if (circle != null) circles.Add(circle);
        }

        // кружки должны быть ПОВЕРХ линии
        lineBackground.transform.SetAsFirstSibling();
        lineFill.transform.SetSiblingIndex(1);
        for (int i = 0; i < circles.Count; i++)
            circles[i].transform.SetAsLastSibling();
    }

    private Image CreateLine(string name, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(content, false);

        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;

        return img;
    }

    // ========== Обновление состояния ==========
    public void RefreshAll()
    {
        if (PassManager.Instance == null) return;

        int playerLevel = PassManager.Instance.GetLevel();
        int max = PassManager.Instance.GetMaxLevel();

        // состояние кружков
        for (int i = 0; i < circles.Count; i++)
        {
            int levelNum = i + 1;
            PassLevelReward reward = PassManager.Instance.GetRewardForLevel(levelNum);
            bool claimed = PassManager.Instance.IsRewardClaimed(levelNum);
            bool canClaim = PassManager.Instance.CanClaim(levelNum);
            bool reached = playerLevel >= levelNum;

            circles[i].Setup(levelNum, reward, canClaim, claimed, reached);
        }

        // заливка линии
        if (lineFill != null)
        {
            float fill01;
            if (max <= 1) fill01 = 1f;
            else
            {
                // позиция = текущий уровень + дробный прогресс внутри уровня - 1
                float progressInside = PassManager.Instance.GetLevelProgress01();
                fill01 = Mathf.Clamp01(((playerLevel - 1) + progressInside) / (max - 1));
            }
            lineFill.fillAmount = fill01;
        }

        // шапка
        if (levelHeaderText != null)
            levelHeaderText.text = "Уровень пасса: " + playerLevel;

        if (xpText != null)
        {
            xpText.text = (playerLevel >= max)
                ? "MAX"
                : PassManager.Instance.GetCurrentXP() + " / " + PassManager.Instance.GetXPForNextLevel();
        }

        if (progressFill != null)
            progressFill.fillAmount = PassManager.Instance.GetLevelProgress01();

        // автоскролл к текущему уровню при первом открытии
        AutoScrollToCurrent();
    }

    private void AutoScrollToCurrent()
    {
        if (content == null) return;

        ScrollRect sr = content.GetComponentInParent<ScrollRect>();
        if (sr == null) return;

        int max = PassManager.Instance.GetMaxLevel();
        int lvl = Mathf.Clamp(PassManager.Instance.GetLevel(), 1, max);
        float totalWidth = sidePadding * 2 + circleSpacing * (max - 1);
        float viewportWidth = ((RectTransform)sr.viewport).rect.width;
        float contentScrollable = Mathf.Max(0f, totalWidth - viewportWidth);

        if (contentScrollable <= 0f) return;

        float targetX = sidePadding + circleSpacing * (lvl - 1);
        float normalized = Mathf.Clamp01((targetX - viewportWidth * 0.5f) / contentScrollable);
        sr.horizontalNormalizedPosition = normalized;
    }

    private Sprite CreateWhiteSprite()
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] colors = new Color[16];
        for (int i = 0; i < 16; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }
}