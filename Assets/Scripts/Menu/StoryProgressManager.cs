using UnityEngine;

public class StoryProgressManager : MonoBehaviour
{
    public static StoryProgressManager Instance;

    [Header("Story Settings")]
    public int maxStoryLevel = 10;

    private const string LEVEL_KEY = "STORY_CURRENT_LEVEL";
    private const string COMPLETED_KEY = "STORY_COMPLETED";
    private const string RUNS_KEY = "STORY_COMPLETED_RUNS";

    private int currentStoryLevel = 1;
    private bool storyCompleted = false;
    private int completedRuns = 0;

    public int CurrentStoryLevel
    {
        get
        {
            return currentStoryLevel;
        }
    }

    public bool StoryCompleted
    {
        get
        {
            return storyCompleted;
        }
    }

    public int CompletedRuns
    {
        get
        {
            return completedRuns;
        }
    }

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

        LoadProgress();
    }

    private void LoadProgress()
    {
        currentStoryLevel =
            PlayerPrefs.GetInt(
                LEVEL_KEY,
                1
            );

        storyCompleted =
            PlayerPrefs.GetInt(
                COMPLETED_KEY,
                0
            ) == 1;

        completedRuns =
            PlayerPrefs.GetInt(
                RUNS_KEY,
                0
            );

        currentStoryLevel =
            Mathf.Clamp(
                currentStoryLevel,
                1,
                maxStoryLevel
            );

        if (completedRuns < 0)
            completedRuns = 0;

        Debug.Log(
            "STORY: уровень " +
            currentStoryLevel +
            "/" +
            maxStoryLevel +
            " | Пройдено циклов: " +
            completedRuns +
            " | Завершено: " +
            storyCompleted
        );
    }

    public void CompleteCurrentLevel()
    {
        if (storyCompleted)
            return;

        if (currentStoryLevel < maxStoryLevel)
        {
            currentStoryLevel++;

            SaveProgress();

            Debug.Log(
                "STORY: следующий уровень → " +
                currentStoryLevel
            );
        }
        else
        {
            storyCompleted = true;

            completedRuns++;

            SaveProgress();

            Debug.Log(
                "STORY: ВСЕ 10 УРОВНЕЙ ПРОЙДЕНЫ!"
            );

            Debug.Log(
                "STORY: полный цикл №" +
                completedRuns
            );
        }
    }

    public void ResetStory()
    {
        currentStoryLevel = 1;

        storyCompleted = false;

        // ВАЖНО:
        // completedRuns НЕ сбрасываем.
        // Это общее количество полных прохождений.

        SaveProgress();

        Debug.Log(
            "STORY: ОБНОВЛЕНО → УРОВЕНЬ 1"
        );
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt(
            LEVEL_KEY,
            currentStoryLevel
        );

        PlayerPrefs.SetInt(
            COMPLETED_KEY,
            storyCompleted ? 1 : 0
        );

        PlayerPrefs.SetInt(
            RUNS_KEY,
            completedRuns
        );

        PlayerPrefs.Save();
    }

    public int GetCurrentLevel()
    {
        return currentStoryLevel;
    }

    public bool IsStoryCompleted()
    {
        return storyCompleted;
    }

    public int GetCompletedRuns()
    {
        return completedRuns;
    }
}