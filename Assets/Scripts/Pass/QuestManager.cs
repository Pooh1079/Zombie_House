using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Пул доступных квестов")]
    public List<QuestDefinition> questPool = new List<QuestDefinition>();

    [Header("Активные квесты (4)")]
    public List<QuestData> quests = new List<QuestData>();

    [Header("Ручные префабы зомби для 'KillSpecificZombie'")]
    public List<GameObject> manualZombiePrefabs = new List<GameObject>();

    public System.Action OnQuestsChanged;

    private const string RESET_KEY = "QUEST_RESET_DATE";
    private const string PROGRESS_KEY = "QUEST_PROGRESS_";
    private const string DEF_KEY = "QUEST_DEF_";
    private const string ZOMBIE_NAME_KEY = "QUEST_ZOMBIE_NAME_";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        CheckDailyReset();
    }

    public void ForceCheckReset() => CheckDailyReset();

    private void CheckDailyReset()
    {
        string today = System.DateTime.Now.ToString("yyyyMMdd");
        string lastReset = PlayerPrefs.GetString(RESET_KEY, "");

        if (lastReset != today)
        {
            GenerateQuests();
            PlayerPrefs.SetString(RESET_KEY, today);
            PlayerPrefs.Save();
            Debug.Log("[QUEST] Новый день — квесты сгенерированы.");
        }
        else
        {
            LoadQuests();
        }
    }

    private void GenerateQuests()
    {
        quests.Clear();
        List<QuestDefinition> available = new List<QuestDefinition>(questPool);

        for (int i = 0; i < 4; i++)
        {
            if (available.Count == 0) break;
            QuestDefinition def = PickWeighted(available);
            if (def == null) break;
            available.Remove(def);

            QuestData q = new QuestData();
            q.definition = def;
            q.currentProgress = 0;

            if (def.type == QuestType.KillSpecificZombie &&
                def.zombiePrefab == null &&
                manualZombiePrefabs != null && manualZombiePrefabs.Count > 0)
            {
                q.manualZombiePrefab = manualZombiePrefabs[Random.Range(0, manualZombiePrefabs.Count)];
            }
            quests.Add(q);
        }

        SaveQuests();
        OnQuestsChanged?.Invoke();
    }

    private QuestDefinition PickWeighted(List<QuestDefinition> pool)
    {
        float total = 0f;
        foreach (var d in pool) if (d != null && d.spawnChance > 0f) total += d.spawnChance;
        if (total <= 0f) return null;

        float roll = Random.Range(0f, total), cur = 0f;
        foreach (var d in pool)
        {
            if (d == null || d.spawnChance <= 0f) continue;
            cur += d.spawnChance;
            if (roll < cur) return d;
        }
        return pool[pool.Count - 1];
    }

    public void AddProgress(QuestType type, int amount = 1, GameObject zombiePrefab = null)
    {
        foreach (var quest in quests)
        {
            if (quest == null || quest.definition == null) continue;
            if (quest.IsCompleted) continue;
            if (quest.definition.type != type) continue;

            if (type == QuestType.KillSpecificZombie)
            {
                GameObject target = quest.manualZombiePrefab != null
                    ? quest.manualZombiePrefab
                    : quest.definition.zombiePrefab;
                if (target == null || zombiePrefab == null) continue;

                string a = target.name.Replace("(Clone)", "").Trim();
                string b = zombiePrefab.name.Replace("(Clone)", "").Trim();
                if (a != b) continue;
            }

            quest.currentProgress += amount;

            if (quest.IsCompleted && PassManager.Instance != null)
                PassManager.Instance.AddXP(quest.definition.xpReward);

            SaveQuests();
            OnQuestsChanged?.Invoke();
            return;
        }
    }

    private void SaveQuests()
    {
        for (int i = 0; i < quests.Count; i++)
        {
            PlayerPrefs.SetInt(PROGRESS_KEY + i, quests[i].currentProgress);
            PlayerPrefs.SetInt(DEF_KEY + i, questPool.IndexOf(quests[i].definition));
            PlayerPrefs.SetString(ZOMBIE_NAME_KEY + i,
                quests[i].manualZombiePrefab != null ? quests[i].manualZombiePrefab.name : "");
        }
        PlayerPrefs.Save();
    }

    private void LoadQuests()
    {
        quests.Clear();
        for (int i = 0; i < 4; i++)
        {
            string defKey = DEF_KEY + i;
            if (!PlayerPrefs.HasKey(defKey)) break;
            int defIndex = PlayerPrefs.GetInt(defKey, -1);
            if (defIndex < 0 || defIndex >= questPool.Count) continue;

            QuestData q = new QuestData();
            q.definition = questPool[defIndex];
            q.currentProgress = PlayerPrefs.GetInt(PROGRESS_KEY + i, 0);

            string zName = PlayerPrefs.GetString(ZOMBIE_NAME_KEY + i, "");
            if (!string.IsNullOrEmpty(zName) && manualZombiePrefabs != null)
                foreach (var p in manualZombiePrefabs)
                    if (p != null && p.name == zName) { q.manualZombiePrefab = p; break; }

            quests.Add(q);
        }

        if (quests.Count == 0) GenerateQuests();
        else OnQuestsChanged?.Invoke();
    }

    [ContextMenu("Сбросить квесты")]
    public void ForceReset()
    {
        GenerateQuests();
        PlayerPrefs.SetString(RESET_KEY, System.DateTime.Now.ToString("yyyyMMdd"));
        PlayerPrefs.Save();
    }

    public string GetTimeUntilReset()
    {
        var now = System.DateTime.Now;
        var next = now.Date.AddDays(1);
        var r = next - now;
        return string.Format("{0:00}:{1:00}:{2:00}", r.Hours, r.Minutes, r.Seconds);
    }
}