using UnityEngine;

public class GameSaveSystem : MonoBehaviour
{
    public static GameSaveSystem Instance;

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
    // INVENTORY SAVE
    // =========================================================

    public void SaveAll()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning(
                "GameSaveSystem: InventoryManager не найден."
            );

            return;
        }

        InventoryManager.Instance.Save();

        Debug.Log(
            "GameSaveSystem: общий save выполнен."
        );
    }

    public void LoadAll()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning(
                "GameSaveSystem: InventoryManager не найден."
            );

            return;
        }

        InventoryManager.Instance.LoadSavedData();
    }

    public void DeleteSave()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.DeleteSave();
        }

        Debug.Log(
            "Сохранение Inventory удалено."
        );
    }

    // =========================================================
    // TURRET SAVE
    // =========================================================
    // Оставляем эти методы для совместимости.
    // Turret больше НЕ загружает отсюда уровень.

    public int GetSavedTurretLevel(string turretID)
    {
        if (string.IsNullOrEmpty(turretID))
            return 0;

        string key =
            "TURRET_LEVEL_" + turretID;

        return PlayerPrefs.GetInt(
            key,
            0
        );
    }

    public float GetSavedTurretHP(string turretID)
    {
        if (string.IsNullOrEmpty(turretID))
            return -1f;

        string key =
            "TURRET_HP_" + turretID;

        if (!PlayerPrefs.HasKey(key))
            return -1f;

        return PlayerPrefs.GetFloat(
            key,
            -1f
        );
    }

    public void SaveTurretState(
        string turretID,
        int level,
        float hp
    )
    {
        if (string.IsNullOrEmpty(turretID))
            return;

        string levelKey =
            "TURRET_LEVEL_" + turretID;

        string hpKey =
            "TURRET_HP_" + turretID;

        PlayerPrefs.SetInt(
            levelKey,
            level
        );

        PlayerPrefs.SetFloat(
            hpKey,
            hp
        );

        PlayerPrefs.Save();

        Debug.Log(
            "СОХРАНЕНО СОСТОЯНИЕ ТУРЕЛИ: " +
            turretID +
            " | LV " +
            (level + 1) +
            " | HP " +
            hp
        );
    }

    // =========================================================
    // APPLICATION QUIT
    // =========================================================

    private void OnApplicationQuit()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.Save();
        }
    }
}