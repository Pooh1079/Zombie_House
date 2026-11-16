using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryResetButton : MonoBehaviour
{
    public void ResetStoryAndPlay()
    {
        if (StoryProgressManager.Instance == null)
        {
            Debug.LogError(
                "StoryResetButton: StoryProgressManager не найден!"
            );

            return;
        }

        StoryProgressManager.Instance.ResetStory();

        GameManager.gameEnded = false;

        Time.timeScale = 1f;

        Debug.Log(
            "STORY: ОБНОВЛЕНО → УРОВЕНЬ 1"
        );

        SceneManager.LoadScene(
            "Battleground1"
        );
    }
}