using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestCard : MonoBehaviour
{
    [Header("UI")]
    public Image cardBackground;
    public Image cardIcon;
    public TextMeshProUGUI questText;
    public TextMeshProUGUI progressText;

    [Header("Иконки по типу (опционально)")]
    public Sprite iconKillZombie;
    public Sprite iconKillBoss;
    public Sprite iconDamage;
    public Sprite iconCoins;
    public Sprite iconCase;
    public Sprite iconWaves;

    public void Setup(QuestData quest)
    {
        if (quest == null || quest.definition == null) return;
        QuestDefinition def = quest.definition;

        if (questText != null)
            questText.text = !string.IsNullOrEmpty(def.customText)
                ? def.customText
                : GetDefaultText(def);

        if (progressText != null)
            progressText.text = $"{quest.currentProgress}/{def.targetAmount}";

        if (cardIcon != null)
        {
            Sprite icon = GetIcon(def);
            if (icon != null) { cardIcon.sprite = icon; cardIcon.gameObject.SetActive(true); }
            else cardIcon.gameObject.SetActive(false);
        }
    }

    private string GetDefaultText(QuestDefinition def)
    {
        switch (def.type)
        {
            case QuestType.KillChristmasZombies: return $"Убить {def.targetAmount} новогодних зомби";
            case QuestType.PlayMinutes: return $"Поиграть {def.targetAmount} минут";
            case QuestType.OpenChristmasCases: return $"Открыть {def.targetAmount} новогодних кейсов";
            case QuestType.PassChristmasLevels: return $"Пройти {def.targetAmount} уровней в новогоднем режиме";
            default: return "Квест";
        }
    }

    private Sprite GetIcon(QuestDefinition def)
    {
        switch (def.type)
        {
            case QuestType.KillChristmasZombies: return iconKillZombie;
            case QuestType.PlayMinutes: return iconDamage;
            case QuestType.OpenChristmasCases: return iconCase;
            case QuestType.PassChristmasLevels: return iconWaves;
            default: return null;
        }
    }
}