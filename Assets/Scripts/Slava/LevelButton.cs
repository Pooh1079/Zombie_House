using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI levelText;      // номер уровня
    public TextMeshProUGUI rewardText;     // текст награды (+50 монет / турель / кейс)
    public Image rewardIcon;               // иконка (опционально)
    public Image backgroundImage;          // фон кнопки
    public Button button;

    [Header("Colors")]
    public Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 1f);   // ещё не достигнут
    public Color currentColor = new Color(0.2f, 0.5f, 1f, 1f);     // доступен для получения
    public Color claimedColor = new Color(0.2f, 0.8f, 0.3f, 1f);   // уже забрали

    private int level;

    public void Setup(int level, LevelReward reward, bool canClaim, bool claimed)
    {
        this.level = level;

        // Цифра уровня
        if (levelText != null)
            levelText.text = level.ToString();

        // Текст награды
        if (rewardText != null)
            rewardText.text = GetRewardText(reward);

        // Цвет фона
        if (backgroundImage != null)
        {
            if (claimed)
                backgroundImage.color = claimedColor;
            else if (canClaim)
                backgroundImage.color = currentColor;
            else
                backgroundImage.color = lockedColor;
        }

        // Кнопка активна только если можно забрать
        if (button != null)
        {
            button.interactable = canClaim;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    private string GetRewardText(LevelReward reward)
    {
        if (reward == null) return "";

        switch (reward.type)
        {
            case RewardType.Coins:
                return "+" + reward.coinsAmount;

            case RewardType.Turret:
                return reward.turret != null ? reward.turret.turretName : "Турель";

            case RewardType.Case:
                return "+" + reward.caseAmount + " кейс";

            case RewardType.FreeLegendary:
                return "Легенд. кейс";

            default:
                return "";
        }
    }

    private void OnClick()
    {
        if (GloryManager.Instance == null) return;
        GloryManager.Instance.ClaimReward(level);
    }
}