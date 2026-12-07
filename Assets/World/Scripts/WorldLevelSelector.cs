using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldLevelSelector : MonoBehaviour
{
    public static WorldLevelSelector Instance;

    [Header("World Scenes")]
    public string[] worldScenes = new string[]
    {
        "World1", "World2", "World3", "World4",
        "World5", "World6", "World7", "World8",
        "World9", "World10", "World11", "World12"
    };

    [Header("Unlock Rules (по уровню)")]
    public int easyUnlockLevel = 1;
    public int mediumUnlockLevel = 3;
    public int hardUnlockLevel = 5;
    public int ultraHardUnlockLevel = 9;

    private const string WORLD_PROGRESS_KEY = "WORLD_LEVEL_PROGRESS";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // =========================================================
    // ПРОГРЕСС (уровень)
    // =========================================================
    public int GetProgress()
    {
        return PlayerPrefs.GetInt(WORLD_PROGRESS_KEY, 1);
    }

    public void IncrementProgress()
    {
        int p = GetProgress() + 1;
        PlayerPrefs.SetInt(WORLD_PROGRESS_KEY, p);
        PlayerPrefs.Save();
        Debug.Log($"[WORLD] Прогресс: {p}");
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt(WORLD_PROGRESS_KEY, 1);
        PlayerPrefs.Save();
    }

    public string GetProgressText()
    {
        return $"Уровень: {GetProgress()}";
    }

    // =========================================================
    // СЛОЖНОСТЬ ПО УРОВНЮ
    // =========================================================
    private WorldDifficulty GetDifficultyForLevel(int level)
    {
        if (level >= ultraHardUnlockLevel) return WorldDifficulty.UltraHard;
        if (level >= hardUnlockLevel) return WorldDifficulty.Hard;
        if (level >= mediumUnlockLevel) return WorldDifficulty.Medium;
        return WorldDifficulty.Easy;
    }

    // =========================================================
    // ВЫБОР СЦЕНЫ (по сложности уровня, имена World1..World12)
    // =========================================================
    public string GetSceneForLevel(int level)
    {
        if (worldScenes == null || worldScenes.Length == 0)
        {
            Debug.LogError("[WORLD] worldScenes пуст!");
            return null;
        }

        WorldDifficulty diff = GetDifficultyForLevel(level);

        int startIndex = 0;
        int endIndex = 0;

        switch (diff)
        {
            case WorldDifficulty.Easy:
                startIndex = 0; endIndex = 2;   // World1..World3
                break;
            case WorldDifficulty.Medium:
                startIndex = 3; endIndex = 5;   // World4..World6
                break;
            case WorldDifficulty.Hard:
                startIndex = 6; endIndex = 8;   // World7..World9
                break;
            case WorldDifficulty.UltraHard:
                startIndex = 9; endIndex = 9;   // World10
                break;
            default:
                startIndex = 10; endIndex = 11; // World11..World12 (None)
                break;
        }

        endIndex = Mathf.Min(endIndex, worldScenes.Length - 1);

        int pick = Random.Range(startIndex, endIndex + 1);
        return worldScenes[pick];
    }

    // =========================================================
    // ЗАГРУЗКА СЛЕДУЮЩЕГО УРОВНЯ
    // =========================================================
    public void LoadNextWorldLevel()
    {
        int level = GetProgress();
        string scene = GetSceneForLevel(level);

        if (string.IsNullOrEmpty(scene))
        {
            Debug.LogError("[WORLD] Сцена не выбрана!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"[WORLD] Сцены '{scene}' НЕТ в Build Settings! Добавь её туда.");
            return;
        }

        Debug.Log($"[WORLD] Уровень {level} → сложность {GetDifficultyForLevel(level)} → сцена {scene}");
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}