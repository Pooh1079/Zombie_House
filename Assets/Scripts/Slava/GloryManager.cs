using UnityEngine;

public class GloryManager : MonoBehaviour
{
    private static GloryManager _instance;

    public static GloryManager Instance
    {
        get
        {
            // ❗ НЕ создаём лениво — иначе при выгрузке сцены
            // получаем "Some objects were not cleaned up: GloryManager".
            // Просто ищем в сцене. Если нет — вернём null.
            if (_instance == null)
                _instance = FindFirstObjectByType<GloryManager>();

            return _instance;
        }
    }

    [Header("XP")]
    public int maxLevel = 100;
    public int xpPerWin = 5;
    public int xpPerLoss = 5;
    public int baseXP = 10;
    public int xpGrowthPerLevel = 5;

    [Header("Rewards (заполни в инспекторе!)")]
    public LevelReward[] rewards = new LevelReward[100];

    private const string LEVEL_KEY = "GLORY_LEVEL";
    private const string XP_KEY = "GLORY_XP";
    private const string CLAIMED_KEY = "GLORY_CLAIMED_";
    private const string LEGENDARY_KEY = "GLORY_LEGENDARY_UNLOCKED";

    private int currentLevel = 1;
    private int currentXP = 0;

    public System.Action OnGloryChanged;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        // DontDestroyOnLoad работает только для root-объектов.
        // Если GloryManager лежит внутри Canvas или другого родителя — отвязываем.
        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        EnsureRewardsArray();
        Load();
    }

    private void EnsureRewardsArray()
    {
        if (rewards == null || rewards.Length < maxLevel)
        {
            var old = rewards;
            rewards = new LevelReward[maxLevel];
            if (old != null)
                for (int i = 0; i < Mathf.Min(old.Length, maxLevel); i++)
                    rewards[i] = old[i];
        }

        for (int i = 0; i < rewards.Length; i++)
            if (rewards[i] == null) rewards[i] = new LevelReward();
    }

    public int GetLevel() => currentLevel;
    public int GetCurrentXP() => currentXP;
    public int GetMaxLevel() => maxLevel;

    public int GetXPForNextLevel()
    {
        if (currentLevel >= maxLevel) return 0;
        return baseXP + (currentLevel - 1) * xpGrowthPerLevel;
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
        CheckLevelUp();
        Save();
        OnGloryChanged?.Invoke();
    }

    public void RemoveXP(int amount)
    {
        if (amount <= 0) return;
        currentXP -= amount;
        if (currentXP < 0) currentXP = 0;
        Save();
        OnGloryChanged?.Invoke();
    }

    private void CheckLevelUp()
    {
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
    }

    public LevelReward GetRewardForLevel(int level)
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

        LevelReward reward = GetRewardForLevel(level);
        if (reward == null || !reward.IsConfigured()) return;

        ApplyReward(reward);

        PlayerPrefs.SetInt(CLAIMED_KEY + level, 1);
        PlayerPrefs.Save();
        OnGloryChanged?.Invoke();
    }

    private void ApplyReward(LevelReward reward)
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
                PlayerPrefs.SetInt(LEGENDARY_KEY, 1);
                PlayerPrefs.Save();
                break;
        }
    }

    public bool IsLegendaryUnlocked()
    {
        return PlayerPrefs.GetInt(LEGENDARY_KEY, 0) == 1;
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
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        if (currentXP < 0) currentXP = 0;
    }

    [ContextMenu("Сбросить всё")]
    public void ResetAll()
    {
        currentLevel = 1;
        currentXP = 0;
        for (int i = 1; i <= maxLevel; i++)
            PlayerPrefs.DeleteKey(CLAIMED_KEY + i);
        PlayerPrefs.DeleteKey(LEGENDARY_KEY);
        PlayerPrefs.Save();
        OnGloryChanged?.Invoke();
    }
}