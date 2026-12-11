using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance;

    [Header("World Scenes (12)")]
    public string[] worldScenes = new string[]
    {
        "World1", "World2", "World3", "World4",
        "World5", "World6", "World7", "World8",
        "World9", "World10", "World11", "World12"
    };

    [Header("Scene Difficulties")]
    public WorldDifficulty[] sceneDifficulties = new WorldDifficulty[]
    {
        WorldDifficulty.Easy,       // World1
        WorldDifficulty.Easy,       // World2
        WorldDifficulty.Easy,       // World3
        WorldDifficulty.Medium,     // World4
        WorldDifficulty.Medium,     // World5
        WorldDifficulty.Medium,     // World6
        WorldDifficulty.Hard,       // World7
        WorldDifficulty.Hard,       // World8
        WorldDifficulty.Hard,       // World9
        WorldDifficulty.UltraHard,  // World10
        WorldDifficulty.None,       // World11
        WorldDifficulty.None,       // World12
    };

    [Header("Unlock Rules")]
    public int easyUnlockLevel = 1;
    public int mediumUnlockLevel = 3;
    public int hardUnlockLevel = 5;
    public int ultraHardUnlockLevel = 9;

    [Header("Spawn Weights (None реже)")]
    [Tooltip("Вес для обычных сцен (Easy/Medium/Hard/UltraHard)")]
    public int normalWeight = 3;

    [Tooltip("Вес для None сцен (реже = меньше значение)")]
    public int noneWeight = 1;

    private const string WORLD_LEVEL_KEY = "WORLD_LEVEL";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);
    }

    public int GetWorldLevel()
    {
        return PlayerPrefs.GetInt(WORLD_LEVEL_KEY, 1);
    }

    public void IncrementWorldLevel()
    {
        int level = GetWorldLevel() + 1;
        PlayerPrefs.SetInt(WORLD_LEVEL_KEY, level);
        PlayerPrefs.Save();
        Debug.Log($"[WORLD] Уровень повышен до: {level}");
    }

    public void ResetWorldLevel()
    {
        PlayerPrefs.SetInt(WORLD_LEVEL_KEY, 1);
        PlayerPrefs.Save();
    }

    public string GetLevelText()
    {
        return $"Уровень: {GetWorldLevel()}";
    }

    public string GetSceneForLevel(int level)
    {
        if (worldScenes == null || worldScenes.Length == 0)
        {
            Debug.LogError("[WORLD] worldScenes пуст!");
            return null;
        }

        List<int> availableIndices = new List<int>();

        for (int i = 0; i < worldScenes.Length; i++)
        {
            WorldDifficulty diff = GetSceneDifficulty(i);
            if (IsDifficultyUnlocked(diff, level))
                availableIndices.Add(i);
        }

        if (availableIndices.Count == 0)
        {
            Debug.LogWarning($"[WORLD] Уровень {level}: нет доступных сцен!");
            return worldScenes[0];
        }

        // ✅ ВЗВЕШЕННЫЙ ВЫБОР (None реже)
        List<int> weightedIndices = new List<int>();

        foreach (int idx in availableIndices)
        {
            WorldDifficulty diff = GetSceneDifficulty(idx);
            int weight = (diff == WorldDifficulty.None) ? noneWeight : normalWeight;

            for (int w = 0; w < weight; w++)
                weightedIndices.Add(idx);
        }

        int pick = weightedIndices[Random.Range(0, weightedIndices.Count)];
        return worldScenes[pick];
    }

    public WorldDifficulty GetSceneDifficulty(int sceneIndex)
    {
        if (sceneDifficulties == null || sceneDifficulties.Length == 0)
            return WorldDifficulty.None;

        if (sceneIndex < 0 || sceneIndex >= sceneDifficulties.Length)
            return WorldDifficulty.None;

        return sceneDifficulties[sceneIndex];
    }

    private bool IsDifficultyUnlocked(WorldDifficulty diff, int level)
    {
        switch (diff)
        {
            case WorldDifficulty.None: return true;
            case WorldDifficulty.Easy: return level >= easyUnlockLevel;
            case WorldDifficulty.Medium: return level >= mediumUnlockLevel;
            case WorldDifficulty.Hard: return level >= hardUnlockLevel;
            case WorldDifficulty.UltraHard: return level >= ultraHardUnlockLevel;
            default: return true;
        }
    }

    public void LoadNextWorldLevel()
    {
        int level = GetWorldLevel();
        string scene = GetSceneForLevel(level);

        if (string.IsNullOrEmpty(scene))
        {
            Debug.LogError("[WORLD] Сцена не выбрана!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"[WORLD] Сцены '{scene}' НЕТ в Build Settings!");
            return;
        }

        Debug.Log($"[WORLD] Уровень {level} → сцена {scene}");
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}