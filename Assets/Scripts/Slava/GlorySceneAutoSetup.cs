using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GlorySceneAutoSetup : MonoBehaviour
{
    [Header("Префаб кружка")]
    public GameObject levelCirclePrefab;

    [Header("Спрайт кружка (по умолчанию)")]
    public Sprite defaultCircleSprite;

    [Header("Фон")]
    public Sprite backgroundSprite;
    public Color backgroundColor = new Color(0.12f, 0.12f, 0.18f, 1f);

    [Header("Размеры")]
    public int circleSize = 260;
    public int spacing = 120;
    public int sidePadding = 200;
    public int lineHeight = 32;
    public int viewportHeight = 800;
    public int contentExtraHeight = 400;

    [Header("Цвета линии")]
    public Color lineFilledColor = new Color(0.3f, 0.65f, 1f, 1f);
    public Color lineBgColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    [Header("Кнопка назад")]
    public Sprite backButtonSprite;
    public string backSceneName = "MainMenu";

    private RectTransform content;
    private ScrollRect scrollRect;
    private Canvas canvas;
    private Image lineBg;
    private Image lineFill;
    private readonly List<LevelCircle> circles = new List<LevelCircle>();
    private bool subscribed = false;

    private void Start()
    {
        if (GloryManager.Instance == null)
        {
            Debug.LogError("[GLORY SETUP] GloryManager.Instance == null!");
            return;
        }

        if (!subscribed)
        {
            GloryManager.Instance.OnGloryChanged += RefreshAll;
            subscribed = true;
        }

        canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject cgo = new GameObject("GloryCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                new GameObject("EventSystem",
                    typeof(UnityEngine.EventSystems.EventSystem),
                    typeof(UnityEngine.EventSystems.StandaloneInputModule));
            }
        }

        CleanupOldObjects(canvas);
        BuildScene(canvas);
        RefreshAll();
    }

    private void OnDestroy()
    {
        if (subscribed && GloryManager.Instance != null)
            GloryManager.Instance.OnGloryChanged -= RefreshAll;
    }

    private void CleanupOldObjects(Canvas canvas)
    {
        string[] names = { "GloryBackground", "GloryScroll", "GloryBackButton" };
        foreach (var n in names)
        {
            var t = canvas.transform.Find(n);
            if (t != null) Destroy(t.gameObject);
        }
    }

    private void BuildScene(Canvas canvas)
    {
        BuildBackground(canvas);
        BuildScroll(canvas);
        BuildLine();
        BuildCircles();
        BuildBackButton(canvas);
    }

    private void BuildBackground(Canvas canvas)
    {
        GameObject bg = new GameObject("GloryBackground",
            typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(canvas.transform, false);
        bg.transform.SetAsFirstSibling();

        RectTransform rt = bg.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = bg.GetComponent<Image>();
        img.raycastTarget = false;

        if (backgroundSprite != null)
        {
            img.sprite = backgroundSprite;
            img.type = Image.Type.Simple;
            img.preserveAspect = false;
            img.color = Color.white;
        }
        else
        {
            img.color = backgroundColor;
        }
    }

    private void BuildScroll(Canvas canvas)
    {
        GameObject scrollGo = new GameObject("GloryScroll",
            typeof(RectTransform), typeof(ScrollRect));
        scrollGo.transform.SetParent(canvas.transform, false);

        RectTransform srt = scrollGo.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0f, 0.5f);
        srt.anchorMax = new Vector2(1f, 0.5f);
        srt.pivot = new Vector2(0.5f, 0.5f);
        srt.sizeDelta = new Vector2(0f, viewportHeight);
        srt.anchoredPosition = Vector2.zero;

        scrollRect = scrollGo.GetComponent<ScrollRect>();
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;
        scrollRect.scrollSensitivity = 60f;

        GameObject viewportGo = new GameObject("Viewport",
            typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        viewportGo.transform.SetParent(scrollGo.transform, false);
        RectTransform vrt = viewportGo.GetComponent<RectTransform>();
        vrt.anchorMin = Vector2.zero;
        vrt.anchorMax = Vector2.one;
        vrt.offsetMin = Vector2.zero;
        vrt.offsetMax = Vector2.zero;

        Image vImg = viewportGo.GetComponent<Image>();
        vImg.color = new Color(0f, 0f, 0f, 0.001f);

        scrollRect.viewport = vrt;

        GameObject contentGo = new GameObject("Content", typeof(RectTransform));
        contentGo.transform.SetParent(viewportGo.transform, false);
        content = contentGo.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 0.5f);
        content.anchorMax = new Vector2(0f, 0.5f);
        content.pivot = new Vector2(0f, 0.5f);
        content.anchoredPosition = Vector2.zero;

        scrollRect.content = content;
    }

    private void BuildLine()
    {
        if (content == null) return;

        int max = GloryManager.Instance.GetMaxLevel();
        float step = circleSize + spacing;
        float totalWidth = sidePadding * 2 + step * (max - 1) + circleSize;

        GameObject bgGo = new GameObject("LineBg", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(content, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.5f);
        bgRt.anchorMax = new Vector2(0f, 0.5f);
        bgRt.pivot = new Vector2(0f, 0.5f);
        bgRt.sizeDelta = new Vector2(totalWidth, lineHeight);
        bgRt.anchoredPosition = new Vector2(0f, 0f);

        lineBg = bgGo.GetComponent<Image>();
        lineBg.color = lineBgColor;
        lineBg.raycastTarget = false;

        GameObject fillGo = new GameObject("LineFill", typeof(RectTransform), typeof(Image));
        fillGo.transform.SetParent(content, false);
        RectTransform fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.anchorMin = new Vector2(0f, 0.5f);
        fillRt.anchorMax = new Vector2(0f, 0.5f);
        fillRt.pivot = new Vector2(0f, 0.5f);
        fillRt.sizeDelta = new Vector2(totalWidth, lineHeight);
        fillRt.anchoredPosition = new Vector2(0f, 0f);

        lineFill = fillGo.GetComponent<Image>();
        lineFill.color = lineFilledColor;
        lineFill.type = Image.Type.Filled;
        lineFill.fillMethod = Image.FillMethod.Horizontal;
        lineFill.fillOrigin = 0;
        lineFill.fillAmount = 0f;
        lineFill.raycastTarget = false;
    }

    private void BuildCircles()
    {
        if (levelCirclePrefab == null)
        {
            Debug.LogError("[GLORY SETUP] Не задан levelCirclePrefab!");
            return;
        }
        if (content == null) return;

        circles.Clear();

        int max = GloryManager.Instance.GetMaxLevel();
        float step = circleSize + spacing;
        float totalWidth = sidePadding * 2 + step * (max - 1) + circleSize;
        float totalHeight = circleSize + contentExtraHeight;
        content.sizeDelta = new Vector2(totalWidth, totalHeight);

        for (int i = 0; i < max; i++)
        {
            GameObject go = Instantiate(levelCirclePrefab, content);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(circleSize, circleSize);
            rt.anchoredPosition = new Vector2(sidePadding + step * i + circleSize * 0.5f, 0f);

            LevelCircle c = go.GetComponent<LevelCircle>();
            if (c == null) c = go.AddComponent<LevelCircle>();
            if (defaultCircleSprite != null) c.defaultSprite = defaultCircleSprite;

            circles.Add(c);
        }

        Transform tBg = content.Find("LineBg");
        Transform tFill = content.Find("LineFill");
        if (tBg != null) tBg.SetSiblingIndex(0);
        if (tFill != null) tFill.SetSiblingIndex(1);
        for (int i = 0; i < circles.Count; i++)
            circles[i].transform.SetSiblingIndex(2 + i);
    }

    private void BuildBackButton(Canvas canvas)
    {
        GameObject go = new GameObject("GloryBackButton",
            typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(140f, 140f);
        rt.anchoredPosition = new Vector2(40f, -40f);

        Image img = go.GetComponent<Image>();
        if (backButtonSprite != null)
        {
            img.sprite = backButtonSprite;
            img.color = Color.white;
            img.preserveAspect = true;
        }
        else
        {
            img.color = new Color(0.15f, 0.55f, 0.95f, 1f);
        }
        img.raycastTarget = true;

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(GoBack);
    }

    private void GoBack()
    {
        Debug.Log($"[GLORY] Кнопка Назад нажата. Загружаю сцену '{backSceneName}'...");

        if (!Application.CanStreamedLevelBeLoaded(backSceneName))
        {
            Debug.LogError($"[GLORY] Сцены '{backSceneName}' НЕТ в Build Settings! " +
                           "File → Build Settings → перетащи MainMenu в Scenes In Build.");
            return;
        }

        SceneManager.LoadScene(backSceneName);
    }

    private void RefreshAll()
    {
        if (GloryManager.Instance == null) return;

        int playerLevel = GloryManager.Instance.GetLevel();
        int max = GloryManager.Instance.GetMaxLevel();

        for (int i = 0; i < circles.Count; i++)
        {
            int levelNum = i + 1;
            LevelReward reward = GloryManager.Instance.GetRewardForLevel(levelNum);
            bool claimed = GloryManager.Instance.IsRewardClaimed(levelNum);
            bool canClaim = GloryManager.Instance.CanClaim(levelNum);
            bool reached = playerLevel >= levelNum;
            circles[i].Setup(levelNum, reward, canClaim, claimed, reached);
        }

        if (lineFill != null)
        {
            float fill01;
            if (max <= 1) fill01 = 1f;
            else fill01 = Mathf.Clamp01((float)(playerLevel - 1) / (max - 1));
            lineFill.fillAmount = fill01;
        }
    }
}