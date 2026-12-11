using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Настройки квестов")]
    public List<QuestDefinition> questPool = new List<QuestDefinition>();
    public List<QuestData> quests = new List<QuestData>();
    public System.Action OnQuestsChanged;

    private const string RESET_KEY = "QUEST_RESET_DATE";
    private const string PROGRESS_KEY = "QUEST_PROGRESS_";
    private const string DEF_KEY = "QUEST_DEF_";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        CheckDailyReset();
    }

    // ✅ ДОБАВЛЕНО (для вызова из QuestsPanel)
    public void ForceCheckReset()
    {
        CheckDailyReset();
    }

    private void CheckDailyReset()
    {
        string today = System.DateTime.Now.ToString("yyyyMMdd");
        string lastReset = PlayerPrefs.GetString(RESET_KEY, "");

        if (lastReset != today)
        {
            GenerateQuests();
            PlayerPrefs.SetString(RESET_KEY, today);
            PlayerPrefs.Save();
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
            int randomIndex = Random.Range(0, available.Count);
            QuestDefinition def = available[randomIndex];
            available.RemoveAt(randomIndex);

            QuestData q = new QuestData();
            q.definition = def;
            q.currentProgress = 0;
            quests.Add(q);
        }

        SaveQuests();
        OnQuestsChanged?.Invoke();
    }

    public void AddProgress(QuestType type, int amount = 1)
    {
        foreach (var quest in quests)
        {
            if (quest == null || quest.definition == null) continue;
            if (quest.IsCompleted) continue;
            if (quest.definition.type != type) continue;

            quest.currentProgress += amount;

            if (quest.IsCompleted)
            {
                if (PassManager.Instance != null)
                    PassManager.Instance.AddXP(10);
            }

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
        }
        PlayerPrefs.Save();
    }

    private void LoadQuests()
    {
        quests.Clear();
        for (int i = 0; i < 4; i++)
        {
            if (!PlayerPrefs.HasKey(DEF_KEY + i)) break;
            int defIndex = PlayerPrefs.GetInt(DEF_KEY + i, -1);
            if (defIndex < 0 || defIndex >= questPool.Count) continue;

            QuestData q = new QuestData();
            q.definition = questPool[defIndex];
            q.currentProgress = PlayerPrefs.GetInt(PROGRESS_KEY + i, 0);
            quests.Add(q);
        }
        if (quests.Count == 0) GenerateQuests();
        else OnQuestsChanged?.Invoke();
    }

    // ✅ ДОБАВЛЕНО (для таймера в QuestsPanel)
    public string GetTimeUntilReset()
    {
        var now = System.DateTime.Now;
        var next = now.Date.AddDays(1);
        var r = next - now;
        return string.Format("{0:00}:{1:00}:{2:00}", r.Hours, r.Minutes, r.Seconds);
    }
}