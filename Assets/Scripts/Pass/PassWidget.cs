using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PassWidget : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI levelText;
    public Image progressFill;
    public Image progressBackground;
    public TextMeshProUGUI xpText;
    public Button openButton;

    [Header("Scene")]
    public string passSceneName = "PassScene";

    [Header("Colors")]
    public Color fillColor = new Color(0.3f, 0.65f, 1f, 1f);
    public Color bgColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private bool subscribed = false;

    private void Start()
    {
        StartCoroutine(InitRoutine());
    }

    private IEnumerator InitRoutine()
    {
        int safety = 100;
        while (PassManager.Instance == null && safety > 0)
        {
            safety--;
            yield return null;
        }

        if (PassManager.Instance == null)
        {
            GameObject pm = new GameObject("PassManager (auto)");
            pm.AddComponent<PassManager>();
            yield return null;
        }

        if (!subscribed)
        {
            PassManager.Instance.OnPassChanged += Refresh;
            subscribed = true;
        }

        if (openButton != null)
        {
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OpenPass);
        }

        if (progressFill != null)
        {
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = 0;
            progressFill.color = fillColor;
            progressFill.raycastTarget = false;

            if (progressFill.sprite == null)
                progressFill.sprite = CreateWhiteSprite();
        }

        if (progressBackground != null)
        {
            progressBackground.color = bgColor;
            progressBackground.type = Image.Type.Simple;
            progressBackground.raycastTarget = false;

            if (progressBackground.sprite == null)
                progressBackground.sprite = CreateWhiteSprite();
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (subscribed && PassManager.Instance != null)
        {
            PassManager.Instance.OnPassChanged -= Refresh;
            subscribed = false;
        }
    }

    private void Refresh()
    {
        if (PassManager.Instance == null) return;

        int level = PassManager.Instance.GetLevel();
        int xp = PassManager.Instance.GetCurrentXP();
        int needed = PassManager.Instance.GetXPForNextLevel();
        int maxLevel = PassManager.Instance.GetMaxLevel();

        if (levelText != null) levelText.text = "Пасс: " + level;
        if (xpText != null) xpText.text = (level >= maxLevel) ? "MAX" : (xp + " / " + needed);

        if (progressFill != null)
        {
            progressFill.fillAmount = PassManager.Instance.GetLevelProgress01();
            Debug.Log($"[PASS WIDGET] Refresh: {xp}/{needed} → fillAmount={progressFill.fillAmount}");
        }
    }

    private void OpenPass()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(passSceneName);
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