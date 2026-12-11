using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassLevelCircle : MonoBehaviour
{
    [Header("UI")]
    public Image circleImage;
    public TextMeshProUGUI levelText;
    public Image rewardIcon;
    public TextMeshProUGUI rewardText;
    public Button button;

    [Header("Спрайт по умолчанию")]
    public Sprite defaultSprite;

    [Header("Цвета")]
    public Color lockedColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    public Color availableColor = new Color(0.2f, 0.8f, 0.2f, 1f);
    public Color claimedColor = new Color(0.15f, 0.45f, 0.15f, 1f);
    public Color reachedColor = new Color(0.35f, 0.45f, 0.85f, 1f);

    private int level;

    public void Setup(int level, PassLevelReward reward, bool canClaim, bool claimed, bool reached)
    {
        this.level = level;

        if (levelText != null) levelText.text = level.ToString();

        if (rewardText != null)
        {
            rewardText.text = GetRewardText(reward);
            rewardText.color = Color.white;
        }

        if (rewardIcon != null)
        {
            Sprite icon = GetRewardIcon(reward);
            if (icon != null) { rewardIcon.sprite = icon; rewardIcon.gameObject.SetActive(true); }
            else rewardIcon.gameObject.SetActive(false);
        }

        if (circleImage != null)
        {
            if (defaultSprite != null) circleImage.sprite = defaultSprite;
            if (claimed) circleImage.color = claimedColor;
            else if (canClaim) circleImage.color = availableColor;
            else if (reached) circleImage.color = reachedColor;
            else circleImage.color = lockedColor;
        }

        if (button != null)
        {
            button.interactable = canClaim;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    private string GetRewardText(PassLevelReward reward)
    {
        if (reward == null) return "—";
        switch (reward.type)
        {
            case RewardType.Coins: return "+" + reward.coinsAmount;
            case RewardType.Turret: return reward.turret != null ? reward.turret.turretName : "Турель";
            case RewardType.Case: return "+" + reward.caseAmount + " кейс";
            case RewardType.FreeLegendary: return "ЛЕГА";
            default: return "";
        }
    }

    private Sprite GetRewardIcon(PassLevelReward reward)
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
        if (PassManager.Instance == null) return;
        PassManager.Instance.ClaimReward(level);

        if (PassSceneAutoSetup.Instance != null)
            PassSceneAutoSetup.Instance.RefreshAll();
    }
}