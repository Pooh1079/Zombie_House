using UnityEngine;

public enum QuestType
{
    KillZombies,
    KillSpecificZombie,
    KillBigZombies,
    KillBossZombie,
    KillArmoredZombie,
    DealDamage,
    SpendCoins,
    OpenCommonCase,
    OpenRareCase,
    OpenEpicCase,
    OpenLegendaryCase,
    PassEndlessWaves
}

[System.Serializable]
public class QuestDefinition
{
    public QuestType type;
    public int targetAmount = 5;
    [Range(0f, 100f)] public float spawnChance = 25f;
    public int xpReward = 5;
    public GameObject zombiePrefab;
    public Sprite cardSprite;
    public string customText;
}

[System.Serializable]
public class QuestData
{
    public QuestDefinition definition;
    public int currentProgress = 0;
    public GameObject manualZombiePrefab;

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