using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class PassSceneAutoSetup : MonoBehaviour
{
    public static PassSceneAutoSetup Instance;

    [Header("Префаб кружка (можно оставить пустым)")]
    public GameObject levelCirclePrefab;

    [Header("Спрайт кружка (по умолчанию)")]
    public Sprite defaultCircleSprite;

    [Header("Фон (на весь экран)")]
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

    [Header("Кнопка Квестов")]
    public Sprite questsButtonSprite;
    public Color questsButtonColor = new Color(0.8f, 0.4f, 0.9f, 1f);

    [Header("Кнопка Магазина")]
    public Sprite shopButtonSprite;
    public Color shopButtonColor = new Color(0.2f, 0.7f, 0.3f, 1f);

    private RectTransform content;
    private ScrollRect scrollRect;
    private Canvas canvas;
    private Image lineBg;
    private Image lineFill;
    private readonly List<PassLevelCircle> circles = new List<PassLevelCircle>();
    private bool subscribed = false;
    private int _lastKnownLevel = -1;

    private const string ALLOWED_SCENE = "PassScene";

    private void Awake()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != ALLOWED_SCENE)
            CleanupPassMenuUI();
    }

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != ALLOWED_SCENE)
        {
            Debug.LogWarning($"[PASS SETUP] Скрипт в сцене '{currentScene}', а должен быть в '{ALLOWED_SCENE}'. Отключаюсь.");
            enabled = false;
            return;
        }

        if (PassManager.Instance == null)
        {
            Debug.LogError("[PASS SETUP] PassManager.Instance == null!");
            return;
        }

        if (!subscribed)
        {
            PassManager.Instance.OnPassChanged += RefreshAll;
            subscribed = true;
        }

        EnsureEventSystem();

        canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject cgo = new GameObject("PassCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
        }

        CleanupOldObjects(canvas);
        BuildScene(canvas);
        RefreshAll();
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
            Debug.Log("[PASS SETUP] Создал EventSystem (его не было в сцене)");
        }
    }

    private void Update()
    {
        if (PassManager.Instance == null) return;

        int currentLevel = PassManager.Instance.GetLevel();
        if (currentLevel != _lastKnownLevel)
        {
            _lastKnownLevel = currentLevel;
            RefreshAll();
        }
    }

    private void CleanupPassMenuUI()
    {
        string[] names = { "PassBackground", "PassScroll", "PassTopBar", "PassBackButton", "PassQuestsButton", "PassShopButton" };
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Canvas c in canvases)
        {
            if (c == null) continue;
            foreach (string n in names)
            {
                Transform t = c.transform.Find(n);
                if (t != null) Destroy(t.gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        if (subscribed && PassManager.Instance != null)
            PassManager.Instance.OnPassChanged -= RefreshAll;
    }

    private void CleanupOldObjects(Canvas canvas)
    {
        string[] names = { "PassBackground", "PassScroll", "PassTopBar", "PassBackButton", "PassQuestsButton", "PassShopButton" };
        foreach (var n in names)
        {
            var t = canvas.transform.Find(n);
            if (t != null) Destroy(t.gameObject);
        }
    }

    private void BuildScene(Canvas canvas)
    {
        BuildBackground(canvas);
        BuildTopBar(canvas);
        BuildScroll(canvas);
        BuildLine();
        BuildCircles();
        RefreshAll();
    }

    private void BuildBackground(Canvas canvas)
    {
        GameObject bg = new GameObject("PassBackground", typeof(RectTransform), typeof(Image));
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

    // === ВЕРХНЯЯ ПАНЕЛЬ (ПОЛОСКА С КНОПКАМИ) ===
    private void BuildTopBar(Canvas canvas)
    {
        GameObject topBar = new GameObject("PassTopBar", typeof(RectTransform), typeof(Image));
        topBar.transform.SetParent(canvas.transform, false);

        RectTransform rt = topBar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -180f);
        rt.offsetMax = new Vector2(0f, 0f);
        rt.anchoredPosition = Vector2.zero;

        Image bg = topBar.GetComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        bg.raycastTarget = false;

        // Кнопка Выход (только картинка)
        CreateTopButton(topBar.transform, "PassBackButton", backButtonSprite, new Color(0.9f, 0.2f, 0.2f, 1f),
            new Vector2(0f, 0.5f), new Vector2(0f, 0f), GoBack);

        // Кнопка Квесты (только картинка)
        CreateTopButton(topBar.transform, "PassQuestsButton", questsButtonSprite, questsButtonColor,
            new Vector2(0.5f, 0.5f), new Vector2(-220f, 0f), OnQuestsClicked);

        // Кнопка Магазин (только картинка)
        CreateTopButton(topBar.transform, "PassShopButton", shopButtonSprite, shopButtonColor,
            new Vector2(0.5f, 0.5f), new Vector2(220f, 0f), OnShopClicked);
    }

    private void CreateTopButton(Transform parent, string name, Sprite sprite, Color color,
        Vector2 anchor, Vector2 anchoredPos, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400f, 120f);
        rt.anchoredPosition = anchoredPos;

        Image img = go.GetComponent<Image>();
        if (sprite != null)
        {
            img.sprite = sprite;
            img.color = Color.white;
            img.preserveAspect = false;
        }
        else
        {
            img.color = color;
        }

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);
    }

    // === ПРОКРУТКА ===
    private void BuildScroll(Canvas canvas)
    {
        GameObject scrollGo = new GameObject("PassScroll", typeof(RectTransform), typeof(ScrollRect));
        scrollGo.transform.SetParent(canvas.transform, false);

        RectTransform srt = scrollGo.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0f, 0f);
        srt.anchorMax = new Vector2(1f, 1f);
        srt.pivot = new Vector2(0.5f, 0.5f);
        srt.offsetMin = new Vector2(0f, 200f);
        srt.offsetMax = new Vector2(0f, -200f);

        scrollRect = scrollGo.GetComponent<ScrollRect>();
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;
        scrollRect.scrollSensitivity = 60f;

        GameObject viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        viewportGo.transform.SetParent(scrollGo.transform, false);
        RectTransform vrt = viewportGo.GetComponent<RectTransform>();
        vrt.anchorMin = Vector2.zero;
        vrt.anchorMax = Vector2.one;
        vrt.offsetMin = Vector2.zero;
        vrt.offsetMax = Vector2.zero;

        Image vImg = viewportGo.GetComponent<Image>();
        vImg.color = new Color(0f, 0f, 0f, 0.001f);
        vImg.raycastTarget = true;

        scrollRect.viewport = vrt;

        GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewportGo.transform, false);
        content = contentGo.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 0.5f);
        content.anchorMax = new Vector2(0f, 0.5f);
        content.pivot = new Vector2(0f, 0.5f);
        content.anchoredPosition = Vector2.zero;

        HorizontalLayoutGroup hlg = contentGo.GetComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.spacing = spacing;
        hlg.padding = new RectOffset(sidePadding, sidePadding, 0, 0);
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        ContentSizeFitter fitter = contentGo.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

        scrollRect.content = content;
    }

    private void BuildLine()
    {
        if (content == null) return;

        int max = PassManager.Instance.GetMaxLevel();
        float step = circleSize + spacing;
        float totalWidth = sidePadding * 2 + step * (max - 1) + circleSize;

        GameObject bgGo = new GameObject("LineBg", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(content, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.5f);
        bgRt.anchorMax = new Vector2(0f, 0.5f);
        bgRt.pivot = new Vector2(0f, 0.5f);
        bgRt.sizeDelta = new Vector2(totalWidth, lineHeight);
        bgRt.anchoredPosition = new Vector2(-sidePadding, 0f);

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
        fillRt.anchoredPosition = new Vector2(-sidePadding, 0f);

        lineFill = fillGo.GetComponent<Image>();
        lineFill.color = lineFilledColor;
        lineFill.type = Image.Type.Filled;
        lineFill.fillMethod = Image.FillMethod.Horizontal;
        lineFill.fillOrigin = 0;
        lineFill.fillAmount = 0f;
        lineFill.raycastTarget = false;
    }

    // === КРУЖКИ (создаются ВСЕГДА, даже без префаба) ===
    private void BuildCircles()
    {
        if (content == null) return;

        circles.Clear();

        int max = PassManager.Instance.GetMaxLevel();

        for (int i = 0; i < max; i++)
        {
            GameObject go;

            if (levelCirclePrefab != null)
            {
                go = Instantiate(levelCirclePrefab, content);
            }
            else
            {
                // ✅ Если префаба нет — создаём кружок сами
                go = new GameObject("Circle_" + (i + 1),
                    typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(content, false);

                // Image
                Image img = go.GetComponent<Image>();
                img.color = Color.gray;

                // Level Text
                GameObject textGO = new GameObject("LevelText",
                    typeof(RectTransform), typeof(TextMeshProUGUI));
                textGO.transform.SetParent(go.transform, false);
                RectTransform textRT = textGO.GetComponent<RectTransform>();
                textRT.anchorMin = Vector2.zero;
                textRT.anchorMax = Vector2.one;
                textRT.offsetMin = Vector2.zero;
                textRT.offsetMax = Vector2.zero;
                TextMeshProUGUI tmp = textGO.GetComponent<TextMeshProUGUI>();
                tmp.text = (i + 1).ToString();
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.fontSize = 40;
                tmp.color = Color.white;
                tmp.raycastTarget = false;

                // Reward Text
                GameObject rewardGO = new GameObject("RewardText",
                    typeof(RectTransform), typeof(TextMeshProUGUI));
                rewardGO.transform.SetParent(go.transform, false);
                RectTransform rewardRT = rewardGO.GetComponent<RectTransform>();
                rewardRT.anchorMin = new Vector2(0f, 0f);
                rewardRT.anchorMax = new Vector2(1f, 0f);
                rewardRT.pivot = new Vector2(0.5f, 0f);
                rewardRT.sizeDelta = new Vector2(0f, 60f);
                rewardRT.anchoredPosition = new Vector2(0f, 10f);
                TextMeshProUGUI rewardTmp = rewardGO.GetComponent<TextMeshProUGUI>();
                rewardTmp.alignment = TextAlignmentOptions.Center;
                rewardTmp.fontSize = 20;
                rewardTmp.color = Color.white;
                rewardTmp.raycastTarget = false;

                // PassLevelCircle
                PassLevelCircle c = go.AddComponent<PassLevelCircle>();
                c.circleImage = img;
                c.levelText = tmp;
                c.rewardText = rewardTmp;
                c.button = go.GetComponent<Button>();
                if (defaultCircleSprite != null) c.defaultSprite = defaultCircleSprite;
            }

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(circleSize, circleSize);

            PassLevelCircle circle = go.GetComponent<PassLevelCircle>();
            if (circle == null) circle = go.AddComponent<PassLevelCircle>();
            if (defaultCircleSprite != null) circle.defaultSprite = defaultCircleSprite;

            circles.Add(circle);
        }

        Transform tBg = content.Find("LineBg");
        Transform tFill = content.Find("LineFill");
        if (tBg != null) tBg.SetAsFirstSibling();
        if (tFill != null) tFill.SetSiblingIndex(1);
    }

    private void OnQuestsClicked()
    {
        Debug.Log("[PASS] Открыть Квесты!");
        if (QuestsPanel.Instance != null)
        {
            QuestsPanel.Instance.Show();
        }
        else
        {
            Debug.LogWarning("[PASS] QuestsPanel не найден в сцене!");
        }
    }

    private void OnShopClicked()
    {
        Debug.Log("[PASS] Открыть Магазин!");
    }

    public void RefreshAll()
    {
        if (PassManager.Instance == null) return;

        int playerLevel = PassManager.Instance.GetLevel();
        int max = PassManager.Instance.GetMaxLevel();

        _lastKnownLevel = playerLevel;

        for (int i = 0; i < circles.Count; i++)
        {
            int levelNum = i + 1;
            PassLevelReward reward = PassManager.Instance.GetRewardForLevel(levelNum);
            bool claimed = PassManager.Instance.IsRewardClaimed(levelNum);
            bool canClaim = PassManager.Instance.CanClaim(levelNum);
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

    private void GoBack()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        string target = backSceneName;

        if (string.IsNullOrWhiteSpace(target) || target == currentScene)
            target = "MainMenu";

        if (!Application.CanStreamedLevelBeLoaded(target)) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(target);
    }
}