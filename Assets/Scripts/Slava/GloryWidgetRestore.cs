using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GloryWidgetRestorer : MonoBehaviour
{
    public static GloryWidgetRestorer Instance;

    [Header("Имя сцены главного меню")]
    public string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != mainMenuSceneName) return;

        GloryWidget existing = FindObjectOfType<GloryWidget>();
        if (existing != null)
        {
            Debug.Log("RESTORER: виджет уже есть.");
            return;
        }

        Debug.Log("RESTORER: создаю виджет.");
        CreateWidget();
    }

    private void CreateWidget()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("RESTORER: Canvas не найден!");
            return;
        }

        GameObject widgetGO = new GameObject("GloryWidget", typeof(RectTransform));
        widgetGO.transform.SetParent(canvas.transform, false);

        RectTransform widgetRT = widgetGO.GetComponent<RectTransform>();
        widgetRT.anchorMin = new Vector2(0f, 1f);
        widgetRT.anchorMax = new Vector2(0f, 1f);
        widgetRT.pivot = new Vector2(0f, 1f);
        widgetRT.anchoredPosition = new Vector2(300f, -50f);
        widgetRT.sizeDelta = new Vector2(400f, 120f);

        Image widgetBG = widgetGO.AddComponent<Image>();
        widgetBG.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

        Button openButton = widgetGO.AddComponent<Button>();
        openButton.targetGraphic = widgetBG;

        GameObject levelTextGO = new GameObject("LevelText", typeof(RectTransform));
        levelTextGO.transform.SetParent(widgetGO.transform, false);

        RectTransform levelRT = levelTextGO.GetComponent<RectTransform>();
        levelRT.anchorMin = new Vector2(0f, 1f);
        levelRT.anchorMax = new Vector2(1f, 1f);
        levelRT.pivot = new Vector2(0.5f, 1f);
        levelRT.anchoredPosition = new Vector2(0f, -5f);
        levelRT.sizeDelta = new Vector2(0f, 40f);

        TextMeshProUGUI levelText = levelTextGO.AddComponent<TextMeshProUGUI>();
        levelText.text = "Уровень: 1";
        levelText.alignment = TextAlignmentOptions.Center;
        levelText.fontSize = 28;
        levelText.color = Color.white;
        levelText.raycastTarget = false;

        GameObject barBG = new GameObject("ProgressBar", typeof(RectTransform));
        barBG.transform.SetParent(widgetGO.transform, false);

        RectTransform barRT = barBG.GetComponent<RectTransform>();
        barRT.anchorMin = new Vector2(0.5f, 0.5f);
        barRT.anchorMax = new Vector2(0.5f, 0.5f);
        barRT.pivot = new Vector2(0.5f, 0.5f);
        barRT.anchoredPosition = new Vector2(0f, -15f);
        barRT.sizeDelta = new Vector2(360f, 30f);

        Image barBGImage = barBG.AddComponent<Image>();
        barBGImage.color = new Color(0.35f, 0.35f, 0.35f, 1f);
        barBGImage.raycastTarget = false;

        GameObject fillGO = new GameObject("Fill", typeof(RectTransform));
        fillGO.transform.SetParent(barBG.transform, false);

        RectTransform fillRT = fillGO.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.one;
        fillRT.offsetMin = Vector2.zero;
        fillRT.offsetMax = Vector2.zero;

        Image fillImage = fillGO.AddComponent<Image>();
        fillImage.color = new Color(0.45f, 0.75f, 1f, 1f);
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = 0;
        fillImage.fillAmount = 0f;
        fillImage.raycastTarget = false;

        GameObject xpTextGO = new GameObject("XPText", typeof(RectTransform));
        xpTextGO.transform.SetParent(widgetGO.transform, false);

        RectTransform xpRT = xpTextGO.GetComponent<RectTransform>();
        xpRT.anchorMin = new Vector2(0f, 0f);
        xpRT.anchorMax = new Vector2(1f, 0f);
        xpRT.pivot = new Vector2(0.5f, 0f);
        xpRT.anchoredPosition = new Vector2(0f, 5f);
        xpRT.sizeDelta = new Vector2(0f, 30f);

        TextMeshProUGUI xpText = xpTextGO.AddComponent<TextMeshProUGUI>();
        xpText.text = "0 / 10";
        xpText.alignment = TextAlignmentOptions.Center;
        xpText.fontSize = 22;
        xpText.color = Color.white;
        xpText.raycastTarget = false;

        GloryWidget widget = widgetGO.AddComponent<GloryWidget>();
        widget.levelText = levelText;
        widget.progressFill = fillImage;
        widget.xpText = xpText;
        widget.openButton = openButton;
        widget.levelsSceneName = "GloryPanel";

        Debug.Log("RESTORER: виджет создан.");
    }
}