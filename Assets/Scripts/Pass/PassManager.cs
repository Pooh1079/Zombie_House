using UnityEngine;

public class PassManager : MonoBehaviour
{
    public static PassManager Instance;

    [Header("Settings")]
    public int maxLevel = 25;
    public int xpPerQuest = 5;

    [Header("Rewards (25 уровней)")]
    public PassLevelReward[] rewards = new PassLevelReward[25];

    private const string LEVEL_KEY = "PASS_LEVEL";
    private const string XP_KEY = "PASS_XP";
    private const string CLAIMED_KEY = "PASS_CLAIMED_";

    private int currentLevel = 1;
    private int currentXP = 0;

    public System.Action OnPassChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public int GetLevel() => currentLevel;
    public int GetCurrentXP() => currentXP;
    public int GetMaxLevel() => maxLevel;

    public int GetXPForNextLevel()
    {
        if (currentLevel >= maxLevel) return 0;
        return xpPerQuest;
    }

    public float GetLevelProgress01()
    {
        int needed = GetXPForNextLevel();
        if (needed <= 0) return 1f;
        return Mathf.Clamp01((float)currentXP / needed);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;

        while (currentLevel < maxLevel && currentXP >= GetXPForNextLevel())
        {
            currentXP -= GetXPForNextLevel();
            currentLevel++;
        }

        if (currentLevel >= maxLevel) currentXP = 0;

        Save();
        OnPassChanged?.Invoke();
    }

    public PassLevelReward GetRewardForLevel(int level)
    {
        int index = level - 1;
        if (index < 0 || index >= rewards.Length) return null;
        return rewards[index];
    }

    public bool IsRewardClaimed(int level)
    {
        return PlayerPrefs.GetInt(CLAIMED_KEY + level, 0) == 1;
    }

    public bool CanClaim(int level)
    {
        return currentLevel >= level && !IsRewardClaimed(level);
    }

    public void ClaimReward(int level)
    {
        if (!CanClaim(level)) return;

        PassLevelReward reward = GetRewardForLevel(level);
        if (reward == null) return;

        ApplyReward(reward);

        PlayerPrefs.SetInt(CLAIMED_KEY + level, 1);
        PlayerPrefs.Save();
        OnPassChanged?.Invoke();
    }

    private void ApplyReward(PassLevelReward reward)
    {
        switch (reward.type)
        {
            case RewardType.Coins:
                if (reward.coinsAmount > 0 && CoinManager.Instance != null)
                    CoinManager.Instance.AddCoins(reward.coinsAmount);
                break;
            case RewardType.Turret:
                if (reward.turret != null && InventoryManager.Instance != null)
                    InventoryManager.Instance.UnlockTurret(reward.turret);
                break;
            case RewardType.Case:
                if (reward.caseData != null && StorageManager.Instance != null)
                    StorageManager.Instance.AddCase(reward.caseData, reward.caseAmount);
                break;
        }
    }

    private void Save()
    {
        PlayerPrefs.SetInt(LEVEL_KEY, currentLevel);
        PlayerPrefs.SetInt(XP_KEY, currentXP);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        currentLevel = PlayerPrefs.GetInt(LEVEL_KEY, 1);
        currentXP = PlayerPrefs.GetInt(XP_KEY, 0);
    }
}