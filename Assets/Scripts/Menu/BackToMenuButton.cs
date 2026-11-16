using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenuButton : MonoBehaviour
{
    public string menuSceneName = "MainMenu";

    public void GoBack()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}