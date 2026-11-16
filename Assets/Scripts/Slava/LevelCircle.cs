using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelCircle : MonoBehaviour
{
    [Header("UI")]
    public Image circleImage;
    public TextMeshProUGUI levelText;
    public Image rewardIcon;
    public TextMeshProUGUI rewardText;
    public Button button;

    [Header("Спрайт (передаётся из GlorySceneAutoSetup)")]
    public Sprite defaultSprite;

    [Header("Colors")]
    public Color lockedColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    public Color availableColor = new Color(0.2f, 0.8f, 0.2f, 1f);
    public Color claimedColor = new Color(0.15f, 0.45f, 0.15f, 1f);

    [Header("Auto UI")]
    public float rewardTextHeight = 40f;
    public float rewardTextOffsetY = 10f;
    public float rewardFontSize = 26f;
    public float rewardIconSize = 60f;

    private int level;

    public void Setup(int level, LevelReward reward, bool canClaim, bool claimed, bool reached)
    {
        this.level = level;

        EnsureAutoUI();

        // ⚠️ СВОЙ СПРАЙТ
        if (circleImage != null && defaultSprite != null)
            circleImage.sprite = defaultSprite;

        if (levelText != null)
            levelText.text = level.ToString();

        if (rewardText != null)
        {
            rewardText.text = GetRewardText(reward);
            rewardText.color = GetRewardColor(reward);
            rewardText.gameObject.SetActive(true);
        }

        if (rewardIcon != null)
        {
            Sprite icon = GetRewardIcon(reward);
            if (icon != null)
            {
                rewardIcon.sprite = icon;
                rewardIcon.gameObject.SetActive(true);
            }
            else
            {
                rewardIcon.gameObject.SetActive(false);
            }
        }

        // Цвет
        if (circleImage != null)
        {
            if (claimed)
                circleImage.color = claimedColor;
            else if (canClaim)
                circleImage.color = availableColor;
            else
                circleImage.color = lockedColor;
        }

        if (button != null)
        {
            button.interactable = canClaim;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    private void EnsureAutoUI()
    {
        if (circleImage == null)
            circleImage = GetComponent<Image>();

        if (levelText == null)
        {
            GameObject go = new GameObject("AutoLevelText", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            levelText = go.AddComponent<TextMeshProUGUI>();
            levelText.alignment = TextAlignmentOptions.Center;
            levelText.fontSize = 40;
            levelText.fontStyle = FontStyles.Bold;
            levelText.color = Color.white;
            levelText.raycastTarget = false;
        }

        if (rewardText == null)
        {
            GameObject go = new GameObject("AutoRewardText", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, rewardTextOffsetY);
            rt.sizeDelta = new Vector2(260f, rewardTextHeight);

            rewardText = go.AddComponent<TextMeshProUGUI>();
            rewardText.alignment = TextAlignmentOptions.Center;
            rewardText.fontSize = rewardFontSize;
            rewardText.fontStyle = FontStyles.Bold;
            rewardText.color = Color.white;
            rewardText.raycastTarget = false;
        }

        if (button == null)
        {
            button = GetComponent<Button>();
            if (button == null && circleImage != null)
                button = gameObject.AddComponent<Button>();
            if (button != null && circleImage != null)
                button.targetGraphic = circleImage;
        }
    }

    private string GetRewardText(LevelReward reward)
    {
        if (reward == null) return "—";

        switch (reward.type)
        {
            case RewardType.Coins: return "+" + reward.coinsAmount;
            case RewardType.Turret: return reward.turret != null ? reward.turret.turretName : "Турель";
            case RewardType.Case: return "+" + reward.caseAmount + " кейс";
            case RewardType.FreeLegendary: return "Легендарка!";
            default: return "—";
        }
    }

    private Color GetRewardColor(LevelReward reward)
    {
        if (reward == null) return new Color(0.6f, 0.6f, 0.6f, 1f);

        switch (reward.type)
        {
            case RewardType.Coins: return new Color(1f, 0.85f, 0.2f, 1f);
            case RewardType.Turret: return new Color(0.4f, 0.9f, 1f, 1f);
            case RewardType.Case: return new Color(0.8f, 0.5f, 1f, 1f);
            case RewardType.FreeLegendary: return new Color(1f, 0.4f, 0.2f, 1f);
            default: return Color.white;
        }
    }

    private Sprite GetRewardIcon(LevelReward reward)
    {
        if (reward == null) return null;

        switch (reward.type)
        {
            case RewardType.Turret: return reward.turret != null ? reward.turret.icon : null;
            case RewardType.Case: return reward.caseData != null ? reward.caseData.caseIcon : null;
            default: return null;
        }
    }

    private void OnClick()
    {
        if (GloryManager.Instance == null) return;

        Debug.Log($"[LEVELCIRCLE] Клик на уровень {level}");

        GloryManager.Instance.ClaimReward(level);
    }
}