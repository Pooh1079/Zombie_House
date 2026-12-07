using UnityEngine;

public class GloryManager : MonoBehaviour
{
    private static GloryManager _instance;

    public static GloryManager Instance
    {
        get
        {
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

    [Header("World Unlock")]
    public int worldUnlockLevel = 5;

    [Header("Rewards")]
    public LevelReward[] rewards = new LevelReward[100];

    // =========================================================
    // DEV-ПОЛЕ: ВПИШИ УРОВЕНЬ И НАЖМИ ПРАВОЙ КНОПКОЙ → "DEV: Установить уровень"
    // =========================================================
    [Header("DEV — установить уровень")]
    [Tooltip("Впиши сюда уровень, затем правый клик на компоненте → 'DEV: Установить уровень'")]
    public int devLevelToSet = 1;

    private const string LEVEL_KEY = "GLORY_LEVEL";
    private const string XP_KEY = "GLORY_XP";
    private const string CLAIMED_KEY = "GLORY_CLAIMED_";
    private const string LEGENDARY_KEY = "GLORY_LEGENDARY_UNLOCKED";
    private const string DEV_BACKUP_LEVEL_KEY = "GLORY_DEV_BACKUP_LEVEL";
    private const string DEV_BACKUP_XP_KEY = "GLORY_DEV_BACKUP_XP";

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
    public bool IsWorldUnlocked() => currentLevel >= worldUnlockLevel;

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

    // =========================================================
    // DEV: УСТАНОВИТЬ УРОВЕНЬ ИЗ ИНСПЕКТОРА
    // Правый клик на компоненте GloryManager → "DEV: Установить уровень"
    // =========================================================

    [ContextMenu("DEV: Установить уровень")]
    public void DevApplyLevel()
    {
        currentLevel = Mathf.Clamp(devLevelToSet, 1, maxLevel);
        currentXP = 0;
        Save();
        OnGloryChanged?.Invoke();
        Debug.Log($"[GLORY-DEV] Уровень установлен: {currentLevel}");
    }

    [ContextMenu("DEV: Backup")]
    public void DevBackup()
    {
        PlayerPrefs.SetInt(DEV_BACKUP_LEVEL_KEY, currentLevel);
        PlayerPrefs.SetInt(DEV_BACKUP_XP_KEY, currentXP);
        PlayerPrefs.Save();
        Debug.Log($"[GLORY-DEV] Бэкап: level={currentLevel}");
    }

    [ContextMenu("DEV: Restore")]
    public void DevRestore()
    {
        if (!PlayerPrefs.HasKey(DEV_BACKUP_LEVEL_KEY))
        {
            Debug.LogWarning("[GLORY-DEV] Бэкапа нет!");
            return;
        }

        currentLevel = PlayerPrefs.GetInt(DEV_BACKUP_LEVEL_KEY, 1);
        currentXP = PlayerPrefs.GetInt(DEV_BACKUP_XP_KEY, 0);
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        if (currentXP < 0) currentXP = 0;

        Save();
        OnGloryChanged?.Invoke();
        Debug.Log($"[GLORY-DEV] Restore: level={currentLevel}");
    }

    [ContextMenu("DEV: Reset (1)")]
    public void DevReset()
    {
        currentLevel = 1;
        currentXP = 0;
        for (int i = 1; i <= maxLevel; i++)
            PlayerPrefs.DeleteKey(CLAIMED_KEY + i);
        PlayerPrefs.DeleteKey(LEGENDARY_KEY);
        Save();
        OnGloryChanged?.Invoke();
        Debug.Log("[GLORY-DEV] Сброс к 1.");
    }

    [ContextMenu("Сбросить всё")]
    public void ResetAll()
    {
        DevReset();
    }
}