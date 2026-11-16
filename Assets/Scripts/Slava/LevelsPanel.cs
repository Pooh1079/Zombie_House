using UnityEngine;
using UnityEngine.UI;

public class LevelsPanel : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject levelCirclePrefab;

    [Header("Content")]
    public Transform content;

    [Header("Line")]
    public Image filledLine;
    public Image backgroundLine;

    [Header("Line Settings")]
    public float lineHeight = 20f;
    public float linePadding = 0f;

    [Header("Sizes")]
    public float circleWidth = 150f;
    public float spacing = 60f;
    public float sidePadding = 50f;

    [Header("Colors")]
    public Color filledColor = new Color(0.45f, 0.75f, 1f, 1f);
    public Color bgColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        if (content == null || levelCirclePrefab == null || GloryManager.Instance == null)
        {
            Debug.LogError("LEVELS: что-то не назначено (content / prefab / GloryManager)!");
            return;
        }

        foreach (Transform child in content)
            Destroy(child.gameObject);

        int maxLevel = GloryManager.Instance.GetMaxLevel();
        int current = GloryManager.Instance.GetLevel();

        float step = circleWidth + spacing;

        for (int i = 1; i <= maxLevel; i++)
        {
            GameObject obj = Instantiate(levelCirclePrefab, content);

            RectTransform rt = obj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0f, 0.5f);
                rt.anchorMax = new Vector2(0f, 0.5f);
                rt.pivot = new Vector2(0f, 0.5f);

                float x = sidePadding + (i - 1) * step;
                rt.anchoredPosition = new Vector2(x, 0f);
                rt.sizeDelta = new Vector2(circleWidth, circleWidth);
            }

            LevelCircle circle = obj.GetComponent<LevelCircle>();
            if (circle == null) continue;

            LevelReward reward = GloryManager.Instance.GetRewardForLevel(i);
            bool canClaim = GloryManager.Instance.CanClaim(i);
            bool claimed = GloryManager.Instance.IsRewardClaimed(i);
            bool reached = current >= i;

            circle.Setup(i, reward, canClaim, claimed, reached);
        }

        float totalWidth = sidePadding * 2f + maxLevel * circleWidth + (maxLevel - 1) * spacing;

        RectTransform contentRT = content as RectTransform;
        if (contentRT != null)
        {
            contentRT.anchorMin = new Vector2(0f, 0.5f);
            contentRT.anchorMax = new Vector2(0f, 0.5f);
            contentRT.pivot = new Vector2(0f, 0.5f);
            contentRT.anchoredPosition = new Vector2(0f, 0f);
            contentRT.sizeDelta = new Vector2(totalWidth, circleWidth);
        }

        SetupLine(backgroundLine, totalWidth, bgColor, false, 0f);
        SetupLine(filledLine, totalWidth, filledColor, true, GetProgress(current, maxLevel));

        Debug.Log($"LEVELS: создано {maxLevel} кружков, ширина {totalWidth}");
    }

    private void SetupLine(Image line, float width, Color color, bool filled, float fillAmount)
    {
        if (line == null) return;

        line.color = color;

        RectTransform rt = line.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 0f);
            rt.sizeDelta = new Vector2(width, lineHeight);
        }

        if (filled)
        {
            line.type = Image.Type.Filled;
            line.fillMethod = Image.FillMethod.Horizontal;
            line.fillOrigin = 0;
            line.fillAmount = Mathf.Clamp01(fillAmount);
        }
        else
        {
            line.type = Image.Type.Simple;
        }
    }

    private float GetProgress(int current, int max)
    {
        if (max <= 1) return 1f;
        return (float)(current - 1) / (max - 1);
    }
}