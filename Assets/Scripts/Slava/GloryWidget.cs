using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GloryWidget : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI levelText;
    public Image progressFill;
    public Image progressBackground;
    public TextMeshProUGUI xpText;
    public Button openButton;

    [Header("Scene")]
    public string levelsSceneName = "GloryMenu";

    [Header("Colors")]
    public Color fillColor = new Color(0.3f, 0.65f, 1f, 1f);
    public Color bgColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private bool subscribed = false;
    private GloryManager _subscribedManager;
    private int _lastKnownLevel = -1;

    private void Start()
    {
        StartCoroutine(InitRoutine());
    }

    private IEnumerator InitRoutine()
    {
        int safety = 100;
        while (GloryManager.Instance == null && safety > 0)
        {
            safety--;
            yield return null;
        }

        if (GloryManager.Instance == null)
        {
            Debug.LogError("[GLORY WIDGET] GloryManager не появился!");
            yield break;
        }

        if (!subscribed)
        {
            _subscribedManager = GloryManager.Instance;
            _subscribedManager.OnGloryChanged += Refresh;
            subscribed = true;
        }

        if (openButton != null)
        {
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OpenLevels);
        }

        if (progressFill != null)
        {
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = 0;
            progressFill.color = fillColor;
            progressFill.raycastTarget = false;

            if (progressFill.sprite == null)
            {
                progressFill.sprite = CreateWhiteSprite();
            }
        }

        if (progressBackground != null)
        {
            progressBackground.color = bgColor;
            progressBackground.type = Image.Type.Simple;
            progressBackground.raycastTarget = false;

            if (progressBackground.sprite == null)
            {
                progressBackground.sprite = CreateWhiteSprite();
            }
        }

        Refresh();
    }

    private void Update()
    {
        // Принудительное обновление: если уровень изменился (например, через DEV),
        // а OnGloryChanged не сработал — обновляем здесь.
        if (GloryManager.Instance == null) return;

        int currentLevel = GloryManager.Instance.GetLevel();
        if (currentLevel != _lastKnownLevel)
        {
            _lastKnownLevel = currentLevel;
            Refresh();
        }
    }

    private void OnDisable()
    {
        if (subscribed && _subscribedManager != null)
        {
            _subscribedManager.OnGloryChanged -= Refresh;
            subscribed = false;
            _subscribedManager = null;
        }
    }

    private void Refresh()
    {
        if (GloryManager.Instance == null) return;

        int level = GloryManager.Instance.GetLevel();
        int xp = GloryManager.Instance.GetCurrentXP();
        int needed = GloryManager.Instance.GetXPForNextLevel();
        int maxLevel = GloryManager.Instance.GetMaxLevel();

        _lastKnownLevel = level;

        if (levelText != null) levelText.text = "Уровень: " + level;
        if (xpText != null) xpText.text = (level >= maxLevel) ? "MAX" : (xp + " / " + needed);

        if (progressFill != null)
        {
            float progress = GloryManager.Instance.GetLevelProgress01();
            progressFill.fillAmount = progress;
        }
    }

    private void OpenLevels()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelsSceneName);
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