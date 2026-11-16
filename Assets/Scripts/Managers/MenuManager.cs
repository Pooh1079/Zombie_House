using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // =========================================================
    // SELECT MENU
    // =========================================================

    public void OpenSelectMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SelectMenu");
    }

    // =========================================================
    // STORY
    // =========================================================

    public void OpenStory()
    {
        if (StoryProgressManager.Instance == null)
        {
            Debug.LogError("MenuManager: StoryProgressManager не найден!");
            return;
        }

        Time.timeScale = 1f;

        int level = StoryProgressManager.Instance.GetCurrentLevel();

        if (StoryProgressManager.Instance.IsStoryCompleted())
        {
            Debug.Log("STORY: история полностью пройдена.");
            return;
        }

        level = Mathf.Clamp(level, 1, 10);

        string sceneName = "Battleground" + level;

        Debug.Log("STORY: заходим в уровень " + level);
        SceneManager.LoadScene(sceneName);
    }

    // =========================================================
    // ENDLESS
    // =========================================================

    public void OpenEndless()
    {
        Time.timeScale = 1f;
        Debug.Log("ENDLESS: открываю бесконечный режим.");
        SceneManager.LoadScene("Endless");
    }

    // =========================================================
    // SHOP
    // =========================================================

    public void OpenShop()
    {
        Time.timeScale = 1f;
        Debug.Log("SHOP: открываю магазин.");
        SceneManager.LoadScene("Shop");
    }

    // =========================================================
    // INVENTORY
    // =========================================================

    public void OpenInventory()
    {
        Time.timeScale = 1f;
        Debug.Log("INVENTORY: открываю инвентарь.");
        SceneManager.LoadScene("Inventory");
    }

    public void OpenPets()
    {
        Time.timeScale = 1f;
        Debug.Log("PETS: открываю питомцев.");
        SceneManager.LoadScene("InventoryPet");
    }

    public void OpenStorage()
    {
        Time.timeScale = 1f;
        Debug.Log("STORAGE: открываю склад.");
        SceneManager.LoadScene("InventoryStorage");
    }

    // =========================================================
    // MAIN MENU
    // =========================================================

    public void OpenMainMenu()
    {
        Time.timeScale = 1f;
        Debug.Log("MENU: возвращаюсь в Main Menu.");
        SceneManager.LoadScene("MainMenu");
    }

    // =========================================================
    // OLD
    // =========================================================

    public void OpenBattleground()
    {
        OpenStory();
    }

    public void BackToMainMenu()
    {
        OpenMainMenu();
    }
}