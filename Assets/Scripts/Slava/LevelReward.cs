using UnityEngine;

public enum RewardType
{
    None = 0,       // не настроено — ничего не выдаёт
    Coins = 1,
    Turret = 2,
    Case = 3,
    FreeLegendary = 4
}

[System.Serializable]
public class LevelReward
{
    [Header("Тип награды")]
    [Tooltip("None = награда не настроена, ничего не выдаётся")]
    public RewardType type = RewardType.None;

    [Header("Монеты")]
    [Min(0)] public int coinsAmount = 0;

    [Header("Турель")]
    public TurretData turret;

    [Header("Кейс")]
    public CaseData caseData;
    [Min(0)] public int caseAmount = 0;

    [Header("Бесплатная легендарка")]
    public bool unlockFreeLegendary = false;

    public bool IsConfigured()
    {
        switch (type)
        {
            case RewardType.Coins: return coinsAmount > 0;
            case RewardType.Turret: return turret != null;
            case RewardType.Case: return caseData != null && caseAmount > 0;
            case RewardType.FreeLegendary: return true;
            default: return false;
        }
    }
}