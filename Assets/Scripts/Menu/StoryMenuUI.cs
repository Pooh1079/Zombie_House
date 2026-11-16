using UnityEngine;
using TMPro;

public class StoryMenuUI : MonoBehaviour
{
    [Header("Story UI")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI refreshText;

    private void Start()
    {
        UpdateUI();
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (StoryProgressManager.Instance == null)
        {
            if (levelText != null)
                levelText.text = "Уровень: 1/10";

            if (refreshText != null)
                refreshText.text = "Пройдено циклов: 0";

            return;
        }

        int level =
            StoryProgressManager.Instance.GetCurrentLevel();

        int completedRuns =
            StoryProgressManager.Instance.GetCompletedRuns();

        bool completed =
            StoryProgressManager.Instance.IsStoryCompleted();

        if (levelText != null)
        {
            if (completed)
            {
                levelText.text =
                    "Все 10 уровней пройдены!";
            }
            else
            {
                levelText.text =
                    "Уровень: " +
                    level +
                    "/10";
            }
        }

        if (refreshText != null)
        {
            refreshText.text =
                "Пройдено циклов: " +
                completedRuns;
        }
    }
}