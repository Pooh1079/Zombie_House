using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StorageItem
{
    public CaseData caseData;
    public int amount = 1;
}

[System.Serializable]
public class StorageSaveData
{
    public List<StorageSaveItem> items = new List<StorageSaveItem>();
}

[System.Serializable]
public class StorageSaveItem
{
    public string caseName;
    public int amount;
}

public class StorageManager : MonoBehaviour
{
    public static StorageManager Instance;

    [Header("Items on Storage")]
    public List<StorageItem> items = new List<StorageItem>();

    public System.Action OnStorageChanged;

    private const string SAVE_KEY = "storage";
    private Dictionary<string, CaseData> caseDataCache = new Dictionary<string, CaseData>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        StorageManager existing = FindObjectOfType<StorageManager>();
        if (existing != null) return;

        GameObject gm = new GameObject("StorageManager (auto)");
        gm.AddComponent<StorageManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator Start()
    {
        yield return null;

        CacheCaseDataFromResources();
        Load();
    }

    // =========================================================
    // КЭШ CASE DATA
    // =========================================================
    private void CacheCaseDataFromResources()
    {
        caseDataCache.Clear();

        CaseData[] all = Resources.LoadAll<CaseData>("Cases");

        foreach (CaseData data in all)
        {
            if (data == null || string.IsNullOrEmpty(data.caseName)) continue;
            caseDataCache[data.caseName] = data;
            Debug.Log($"[STORAGE] Кэш: '{data.caseName}'");
        }

        Debug.Log($"[STORAGE] Загружено в кэш: {caseDataCache.Count} CaseData.");
    }

    // =========================================================
    // ADD
    // =========================================================
    public void AddCase(CaseData caseData, int amount)
    {
        if (caseData == null || amount <= 0) return;

        foreach (StorageItem item in items)
        {
            if (item.caseData == caseData)
            {
                item.amount += amount;
                Save();
                OnStorageChanged?.Invoke();
                Debug.Log($"[STORAGE] +{amount} '{caseData.caseName}', теперь {item.amount}");
                return;
            }
        }

        StorageItem newItem = new StorageItem();
        newItem.caseData = caseData;
        newItem.amount = amount;
        items.Add(newItem);

        Save();
        OnStorageChanged?.Invoke();
        Debug.Log($"[STORAGE] Новый '{caseData.caseName}' x{amount}");
    }

    // =========================================================
    // REMOVE
    // =========================================================
    public bool RemoveCase(CaseData caseData, int amount)
    {
        if (caseData == null || amount <= 0) return false;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].caseData == caseData)
            {
                if (items[i].amount < amount) return false;
                items[i].amount -= amount;
                if (items[i].amount <= 0) items.RemoveAt(i);

                Save();
                OnStorageChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public int GetAmount(CaseData caseData)
    {
        if (caseData == null) return 0;
        foreach (StorageItem item in items)
            if (item.caseData == caseData) return item.amount;
        return 0;
    }

    // =========================================================
    // SAVE
    // =========================================================
    private void Save()
    {
        StorageSaveData data = new StorageSaveData();

        foreach (StorageItem item in items)
        {
            if (item.caseData == null) continue;
            data.items.Add(new StorageSaveItem
            {
                caseName = item.caseData.caseName,
                amount = item.amount
            });
        }

        SaveSystem.Save(SAVE_KEY, data);
        Debug.Log($"[STORAGE] Save. Всего {data.items.Count} предметов.");
    }

    // =========================================================
    // LOAD
    // =========================================================
    private void Load()
    {
        items.Clear();

        StorageSaveData data = SaveSystem.Load<StorageSaveData>(SAVE_KEY);

        if (data == null || data.items == null)
        {
            Debug.Log("[STORAGE] Сохранений нет.");
            OnStorageChanged?.Invoke();
            return;
        }

        foreach (StorageSaveItem saveItem in data.items)
        {
            CaseData caseData = FindCaseDataByName(saveItem.caseName);

            if (caseData == null)
            {
                Debug.LogWarning($"[STORAGE] CaseData '{saveItem.caseName}' не найден!");
                continue;
            }

            StorageItem item = new StorageItem();
            item.caseData = caseData;
            item.amount = saveItem.amount;
            items.Add(item);

            Debug.Log($"[STORAGE] Загружен '{saveItem.caseName}' x{saveItem.amount}");
        }

        Debug.Log($"[STORAGE] Загружено {items.Count} предметов.");
        OnStorageChanged?.Invoke();
    }

    private CaseData FindCaseDataByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;

        if (caseDataCache.TryGetValue(name, out CaseData cached))
            return cached;

        if (CaseShopManager.Instance != null && CaseShopManager.Instance.cases != null)
        {
            foreach (CaseData data in CaseShopManager.Instance.cases)
                if (data != null && data.caseName == name)
                {
                    caseDataCache[name] = data;
                    return data;
                }
        }

        return null;
    }

    [ContextMenu("Очистить склад")]
    public void ClearStorage()
    {
        items.Clear();
        SaveSystem.Delete(SAVE_KEY);
        OnStorageChanged?.Invoke();
        Debug.Log("[STORAGE] Очищено.");
    }
}