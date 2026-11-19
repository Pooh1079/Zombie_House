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

        // ⚠ ПРИНУДИТЕЛЬНАЯ НАСТРОЙКА ПОЛОСКИ
        if (progressFill != null)
        {
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = 0;
            progressFill.color = fillColor;
            progressFill.raycastTarget = false;

            // Проверка Source Image
            if (progressFill.sprite == null)
            {
                Debug.LogWarning("[GLORY WIDGET] progressFill.sprite = NULL — назначаю белый квадрат.");
                progressFill.sprite = CreateWhiteSprite();
            }
        }
        else
        {
            Debug.LogError("[GLORY WIDGET] progressFill = NULL!");
        }

        if (progressBackground != null)
        {
            progressBackground.color = bgColor;
            progressBackground.type = Image.Type.Simple;
            progressBackground.raycastTarget = false;

            if (progressBackground.sprite == null)
            {
                progressBackground.sprite = CreateWhiteSprite();
                Debug.LogWarning("[GLORY WIDGET] progressBackground.sprite был NULL — назначен.");
            }
        }

        Refresh();
    }

    private void OnDisable()
    {
        // ❗ Не трогаем GloryManager.Instance в OnDisable —
        // при выгрузке сцены он уже может быть уничтожен.
        // Используем сохранённую ссылку _subscribedManager.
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

        if (levelText != null) levelText.text = "Уровень: " + level;
        if (xpText != null) xpText.text = (level >= maxLevel) ? "MAX" : (xp + " / " + needed);

        if (progressFill != null)
        {
            float progress = GloryManager.Instance.GetLevelProgress01();
            progressFill.fillAmount = progress;
            Debug.Log($"[GLORY WIDGET] Refresh: {xp}/{needed} → fillAmount={progress}");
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