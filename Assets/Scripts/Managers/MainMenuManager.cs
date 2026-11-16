using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scenes")]
    public string inventorySceneName = "Inventory";
    public string petsSceneName = "InventoryPet";
    public string storageSceneName = "InventoryStorage";
    public string mainMenuSceneName = "MainMenu";

    // =========================================================
    // INVENTORY TABS
    // =========================================================

    public void OpenInventory()
    {
        Debug.Log("MAIN MENU: открываю Инвентарь");
        Time.timeScale = 1f;
        SceneManager.LoadScene(inventorySceneName);
    }

    public void OpenPets()
    {
        Debug.Log("MAIN MENU: открываю Питомцев");
        Time.timeScale = 1f;
        SceneManager.LoadScene(petsSceneName);
    }

    public void OpenStorage()
    {
        Debug.Log("MAIN MENU: открываю Склад");
        Time.timeScale = 1f;
        SceneManager.LoadScene(storageSceneName);
    }

    // =========================================================
    // BACK
    // =========================================================

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}