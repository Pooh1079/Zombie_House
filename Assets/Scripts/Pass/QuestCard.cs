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

        if (cardBackground != null && def.cardSprite != null)
            cardBackground.sprite = def.cardSprite;

        if (questText != null)
            questText.text = !string.IsNullOrEmpty(def.customText)
                ? def.customText
                : GetDefaultText(def, quest);

        if (progressText != null)
            progressText.text = $"{quest.currentProgress}/{def.targetAmount}";

        if (cardIcon != null)
        {
            Sprite icon = GetIcon(def);
            if (icon != null) { cardIcon.sprite = icon; cardIcon.gameObject.SetActive(true); }
            else cardIcon.gameObject.SetActive(false);
        }
    }

    private string GetDefaultText(QuestDefinition def, QuestData quest)
    {
        switch (def.type)
        {
            case QuestType.KillZombies: return $"Убить {def.targetAmount} зомби";
            case QuestType.KillSpecificZombie:
                {
                    GameObject target = quest.manualZombiePrefab != null
                        ? quest.manualZombiePrefab : def.zombiePrefab;
                    string name = target != null ? target.name.Replace("(Clone)", "").Trim() : "особого";
                    return $"Убить {def.targetAmount} × {name}";
                }
            case QuestType.KillBigZombies: return $"Убить {def.targetAmount} больших";
            case QuestType.KillBossZombie: return $"Убить босса ({def.targetAmount})";
            case QuestType.KillArmoredZombie: return $"Убить {def.targetAmount} в броне";
            case QuestType.DealDamage: return $"Нанести {def.targetAmount} урона";
            case QuestType.SpendCoins: return $"Потратить {def.targetAmount} монет";
            case QuestType.OpenCommonCase: return $"Открыть {def.targetAmount} Common";
            case QuestType.OpenRareCase: return $"Открыть {def.targetAmount} Rare";
            case QuestType.OpenEpicCase: return $"Открыть {def.targetAmount} Epic";
            case QuestType.OpenLegendaryCase: return $"Открыть {def.targetAmount} Legendary";
            case QuestType.PassEndlessWaves: return $"Пройти {def.targetAmount} волн";
            default: return "Квест";
        }
    }

    private Sprite GetIcon(QuestDefinition def)
    {
        switch (def.type)
        {
            case QuestType.KillZombies:
            case QuestType.KillBigZombies:
            case QuestType.KillArmoredZombie:
            case QuestType.KillSpecificZombie: return iconKillZombie;
            case QuestType.KillBossZombie: return iconKillBoss;
            case QuestType.DealDamage: return iconDamage;
            case QuestType.SpendCoins: return iconCoins;
            case QuestType.OpenCommonCase:
            case QuestType.OpenRareCase:
            case QuestType.OpenEpicCase:
            case QuestType.OpenLegendaryCase: return iconCase;
            case QuestType.PassEndlessWaves: return iconWaves;
            default: return null;
        }
    }
}