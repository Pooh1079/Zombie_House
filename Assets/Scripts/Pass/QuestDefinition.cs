using UnityEngine;

public enum QuestType
{
    KillChristmasZombies,   // Убить новогодних зомби
    PlayMinutes,            // Поиграть 5-45 минут
    OpenChristmasCases,     // Открыть новогодние кейсы
    PassChristmasLevels     // Пройти уровни в новогоднем режиме
}

[System.Serializable]
public class QuestDefinition
{
    public QuestType type;
    public int targetAmount = 5;
    public string customText; // Если нужно переопределить текст
}

[System.Serializable]
public class QuestData
{
    public QuestDefinition definition;
    public int currentProgress = 0;

    public bool IsCompleted => definition != null && currentProgress >= definition.targetAmount;
}

[System.Serializable]
public class PassLevelReward
{
    public RewardType type = RewardType.Coins;
    public int coinsAmount = 50;
    public TurretData turret;
    public CaseData caseData;
    public int caseAmount = 1;
}