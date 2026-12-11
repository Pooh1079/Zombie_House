using UnityEngine;

public class PassManager : MonoBehaviour
{
    public static PassManager Instance;

    [Header("Settings")]
    public int maxLevel = 30;
    [Header("Rewards (30 уровней)")]
    public PassLevelReward[] rewards = new PassLevelReward[30];

    private const string LEVEL_KEY = "PASS_LEVEL";
    private const string XP_KEY = "PASS_XP";
    private const string CLAIMED_KEY = "PASS_CLAIMED_";
    private const string COOKIES_KEY = "PASS_COOKIES";

    private int currentLevel = 1;
    private int currentXP = 0;
    private int cookies = 0;

    public System.Action OnPassChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureRewardsArray();
        Load();
    }

    private void EnsureRewardsArray()
    {
        if (rewards == null || rewards.Length < maxLevel)
        {
            var old = rewards;
            rewards = new PassLevelReward[maxLevel];
            if (old != null)
                for (int i = 0; i < Mathf.Min(old.Length, maxLevel); i++)
                    rewards[i] = old[i];
        }
        for (int i = 0; i < rewards.Length; i++)
            if (rewards[i] == null) rewards[i] = new PassLevelReward();
    }

    public int GetLevel() => currentLevel;
    public int GetCurrentXP() => currentXP;
    public int GetMaxLevel() => maxLevel;
    public int GetCookies() => cookies;

    public void AddCookies(int amount)
    {
        cookies += amount;
        PlayerPrefs.SetInt(COOKIES_KEY, cookies);
        PlayerPrefs.Save();
        OnPassChanged?.Invoke();
    }

    public bool SpendCookies(int amount)
    {
        if (cookies >= amount)
        {
            cookies -= amount;
            PlayerPrefs.SetInt(COOKIES_KEY, cookies);
            PlayerPrefs.Save();
            OnPassChanged?.Invoke();
            return true;
        }
        return false;
    }

    public int GetXPForNextLevel()
    {
        if (currentLevel >= maxLevel) return 0;

        // Логика твоего баланса XP
        if (currentLevel < 5) return 5;
        if (currentLevel < 15) return 10;
        return 20;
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

        int safety = 200;
        while (currentLevel < maxLevel && safety > 0)
        {
            safety--;
            int needed = GetXPForNextLevel();
            if (needed <= 0) break;
            if (currentXP < needed) break;
            currentXP -= needed;
            currentLevel++;
        }

        if (currentLevel >= maxLevel) currentXP = 0;

        Save();
        OnPassChanged?.Invoke();
    }

    public PassLevelReward GetRewardForLevel(int level)
    {
        EnsureRewardsArray();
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
            case RewardType.FreeLegendary:
                // Если нужно что-то особенное
                break;
        }
    }

    private void Save()
    {
        PlayerPrefs.SetInt(LEVEL_KEY, currentLevel);
        PlayerPrefs.SetInt(XP_KEY, currentXP);
        PlayerPrefs.SetInt(COOKIES_KEY, cookies);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        currentLevel = PlayerPrefs.GetInt(LEVEL_KEY, 1);
        currentXP = PlayerPrefs.GetInt(XP_KEY, 0);
        cookies = PlayerPrefs.GetInt(COOKIES_KEY, 0);
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        if (currentXP < 0) currentXP = 0;
    }
}