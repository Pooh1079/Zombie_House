using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    // =========================================================
    // INVENTORY
    // =========================================================

    [Header("Inventory")]
    public List<TurretData> unlockedTurrets =
        new List<TurretData>();

    // =========================================================
    // SELECTED
    // =========================================================

    [Header("Selected Turrets")]
    public List<TurretData> selectedTurrets =
        new List<TurretData>();

    [Header("Settings")]
    public int maxSelectedTurrets = 6;

    // =========================================================
    // STARTER
    // =========================================================

    [Header("Starter Turret")]
    [Tooltip("ID арбалета, который открыт с самого начала.")]
    public string starterTurretID = "crossbow";

    // =========================================================
    // STATE
    // =========================================================

    public bool DataLoaded { get; private set; }

    // Новая версия сохранения.
    private const string SAVE_KEY =
        "PLAYER_TURRET_SAVE_V2";

    // =========================================================
    // SAVE DATA
    // =========================================================

    [Serializable]
    private class InventorySaveData
    {
        public List<string> unlockedTurrets =
            new List<string>();

        public List<string> selectedTurrets =
            new List<string>();
    }

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // =========================================================
    // START
    // =========================================================

    private IEnumerator Start()
    {
        while (
            TurretDatabase.Instance == null
        )
        {
            yield return null;
        }

        LoadSavedData();
    }

    // =========================================================
    // LOAD
    // =========================================================

    public void LoadSavedData()
    {
        if (DataLoaded)
            return;

        unlockedTurrets.Clear();
        selectedTurrets.Clear();

        if (TurretDatabase.Instance == null)
        {
            Debug.LogError(
                "InventoryManager: TurretDatabase не найден!"
            );

            DataLoaded = false;
            return;
        }

        // =====================================================
        // НЕТ СОХРАНЕНИЯ
        // =====================================================

        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            Debug.Log(
                "Inventory: новое сохранение."
            );

            InitializeNewGame();

            Save();

            return;
        }

        // =====================================================
        // ЧИТАЕМ
        // =====================================================

        string json =
            PlayerPrefs.GetString(
                SAVE_KEY
            );

        if (string.IsNullOrEmpty(json))
        {
            InitializeNewGame();

            Save();

            return;
        }

        InventorySaveData data = null;

        try
        {
            data =
                JsonUtility.FromJson
                <InventorySaveData>(
                    json
                );
        }
        catch (Exception e)
        {
            Debug.LogError(
                "InventoryManager: ошибка чтения: " +
                e.Message
            );
        }

        if (data == null)
        {
            InitializeNewGame();

            Save();

            return;
        }

        if (data.unlockedTurrets == null)
        {
            data.unlockedTurrets =
                new List<string>();
        }

        if (data.selectedTurrets == null)
        {
            data.selectedTurrets =
                new List<string>();
        }

        // =====================================================
        // UNLOCKED
        // =====================================================

        foreach (
            string id
            in data.unlockedTurrets
        )
        {
            if (string.IsNullOrEmpty(id))
                continue;

            TurretData turret =
                TurretDatabase.Instance
                .FindByID(id);

            if (turret == null)
                continue;

            if (!unlockedTurrets.Contains(turret))
            {
                unlockedTurrets.Add(
                    turret
                );
            }
        }

        // =====================================================
        // SELECTED
        // =====================================================

        foreach (
            string id
            in data.selectedTurrets
        )
        {
            if (string.IsNullOrEmpty(id))
                continue;

            if (
                selectedTurrets.Count >=
                maxSelectedTurrets
            )
            {
                break;
            }

            TurretData turret =
                TurretDatabase.Instance
                .FindByID(id);

            if (turret == null)
                continue;

            if (
                !unlockedTurrets.Contains(
                    turret
                )
            )
            {
                continue;
            }

            if (
                selectedTurrets.Contains(
                    turret
                )
            )
            {
                continue;
            }

            selectedTurrets.Add(
                turret
            );
        }

        // =====================================================
        // ПРОВЕРЯЕМ АРБАЛЕТ
        // =====================================================

        TurretData starter =
            TurretDatabase.Instance
            .FindByID(
                starterTurretID
            );

        if (starter != null)
        {
            if (
                !unlockedTurrets.Contains(
                    starter
                )
            )
            {
                unlockedTurrets.Add(
                    starter
                );

                Save();
            }
        }
        else
        {
            Debug.LogError(
                "InventoryManager: не найден starterTurretID: " +
                starterTurretID
            );
        }

        DataLoaded = true;

        Debug.Log(
            "INVENTORY LOADED | unlocked = " +
            unlockedTurrets.Count +
            " | selected = " +
            selectedTurrets.Count
        );
    }

    // =========================================================
    // NEW GAME
    // =========================================================

    public void InitializeNewGame()
    {
        unlockedTurrets.Clear();
        selectedTurrets.Clear();

        if (
            TurretDatabase.Instance == null
        )
        {
            DataLoaded = false;
            return;
        }

        TurretData starter =
            TurretDatabase.Instance
            .FindByID(
                starterTurretID
            );

        if (starter == null)
        {
            Debug.LogError(
                "InventoryManager: Арбалет не найден. ID = " +
                starterTurretID
            );

            DataLoaded = true;
            return;
        }

        unlockedTurrets.Add(
            starter
        );

        // Автоматически выбираем арбалет
        // в первый слот.
        selectedTurrets.Add(
            starter
        );

        DataLoaded = true;

        Debug.Log(
            "НОВАЯ ИГРА: открыт только арбалет."
        );
    }

    // =========================================================
    // UNLOCK TURRET
    // =========================================================

    public bool UnlockTurret(
        TurretData turret
    )
    {
        if (turret == null)
        {
            Debug.LogError(
                "InventoryManager.UnlockTurret: turret = NULL"
            );

            return false;
        }

        if (string.IsNullOrEmpty(
            turret.turretID
        ))
        {
            Debug.LogError(
                "InventoryManager: у турели нет ID!"
            );

            return false;
        }

        if (!DataLoaded)
        {
            Debug.LogWarning(
                "InventoryManager: данные ещё не загружены."
            );

            return false;
        }

        if (
            unlockedTurrets.Contains(
                turret
            )
        )
        {
            Debug.Log(
                "Турель уже открыта: " +
                turret.turretName
            );

            return false;
        }

        unlockedTurrets.Add(
            turret
        );

        Save();

        Debug.Log(
            "================================="
        );

        Debug.Log(
            "ТУРЕЛЬ РАЗБЛОКИРОВАНА!"
        );

        Debug.Log(
            turret.turretName
        );

        Debug.Log(
            "================================="
        );

        return true;
    }

    // =========================================================
    // SELECT
    // =========================================================

    public bool SelectTurret(
        TurretData turret
    )
    {
        if (turret == null)
            return false;

        if (!DataLoaded)
            return false;

        if (
            !unlockedTurrets.Contains(
                turret
            )
        )
        {
            Debug.LogWarning(
                "Турель не разблокирована: " +
                turret.turretName
            );

            return false;
        }

        if (
            selectedTurrets.Contains(
                turret
            )
        )
        {
            return false;
        }

        if (
            selectedTurrets.Count >=
            maxSelectedTurrets
        )
        {
            Debug.LogWarning(
                "Все " +
                maxSelectedTurrets +
                " мест заняты!"
            );

            return false;
        }

        selectedTurrets.Add(
            turret
        );

        Save();

        return true;
    }

    // =========================================================
    // REMOVE
    // =========================================================

    public void RemoveTurret(
        TurretData turret
    )
    {
        if (turret == null)
            return;

        if (
            !selectedTurrets.Contains(
                turret
            )
        )
        {
            return;
        }

        selectedTurrets.Remove(
            turret
        );

        Save();
    }

    // =========================================================
    // GET SELECTED
    // =========================================================

    public TurretData GetSelectedTurret(
        int index
    )
    {
        if (index < 0)
            return null;

        if (
            index >=
            selectedTurrets.Count
        )
        {
            return null;
        }

        return selectedTurrets[index];
    }

    // =========================================================
    // IS SELECTED
    // =========================================================

    public bool IsTurretSelected(
        TurretData turret
    )
    {
        if (turret == null)
            return false;

        return selectedTurrets.Contains(
            turret
        );
    }

    // =========================================================
    // IS UNLOCKED
    // =========================================================

    public bool IsTurretUnlocked(
        TurretData turret
    )
    {
        if (turret == null)
            return false;

        return unlockedTurrets.Contains(
            turret
        );
    }

    // =========================================================
    // GET COUNTS
    // =========================================================

    public int GetSelectedCount()
    {
        return selectedTurrets.Count;
    }

    public int GetUnlockedCount()
    {
        return unlockedTurrets.Count;
    }

    // =========================================================
    // SAVE
    // =========================================================

    public void Save()
    {
        InventorySaveData data =
            new InventorySaveData();

        foreach (
            TurretData turret
            in unlockedTurrets
        )
        {
            if (turret == null)
                continue;

            if (
                string.IsNullOrEmpty(
                    turret.turretID
                )
            )
            {
                continue;
            }

            if (
                !data.unlockedTurrets
                .Contains(
                    turret.turretID
                )
            )
            {
                data.unlockedTurrets.Add(
                    turret.turretID
                );
            }
        }

        foreach (
            TurretData turret
            in selectedTurrets
        )
        {
            if (turret == null)
                continue;

            if (
                string.IsNullOrEmpty(
                    turret.turretID
                )
            )
            {
                continue;
            }

            if (
                !data.selectedTurrets
                .Contains(
                    turret.turretID
                )
            )
            {
                data.selectedTurrets.Add(
                    turret.turretID
                );
            }
        }

        string json =
            JsonUtility.ToJson(
                data
            );

        PlayerPrefs.SetString(
            SAVE_KEY,
            json
        );

        PlayerPrefs.Save();

        Debug.Log(
            "ИНВЕНТАРЬ СОХРАНЕН | unlocked = " +
            data.unlockedTurrets.Count +
            " | selected = " +
            data.selectedTurrets.Count
        );
    }

    // =========================================================
    // DELETE SAVE
    // =========================================================

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(
            SAVE_KEY
        );

        // Удаляем старую версию,
        // чтобы она больше не вмешивалась.
        PlayerPrefs.DeleteKey(
            "PLAYER_TURRET_SAVE_V1"
        );

        PlayerPrefs.Save();

        DataLoaded = false;

        unlockedTurrets.Clear();
        selectedTurrets.Clear();

        Debug.Log(
            "INVENTORY SAVE DELETED."
        );
    }

    // =========================================================
    // QUIT
    // =========================================================

    private void OnApplicationQuit()
    {
        Save();
    }
}