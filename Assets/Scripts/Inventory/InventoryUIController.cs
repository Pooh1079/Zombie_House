using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryUIController : MonoBehaviour
{
    [Header("Кнопки вкладок")]
    public Button inventoryTabButton;
    public Button petsTabButton;
    public Button storageTabButton;

    [Header("Кнопка Выход")]
    public Button exitButton;

    [Header("Цвета вкладок")]
    public Color activeColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color inactiveColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    [Header("Сцены")]
    public string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        // Подписка на кнопки вкладок
        if (inventoryTabButton != null)
        {
            inventoryTabButton.onClick.RemoveAllListeners();
            inventoryTabButton.onClick.AddListener(() => LoadScene("Inventory"));
        }

        if (petsTabButton != null)
        {
            petsTabButton.onClick.RemoveAllListeners();
            petsTabButton.onClick.AddListener(() => LoadScene("InventoryPet"));
        }

        if (storageTabButton != null)
        {
            storageTabButton.onClick.RemoveAllListeners();
            storageTabButton.onClick.AddListener(() => LoadScene("InventoryStorage"));
        }

        // Кнопка Выход
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(() => LoadScene(mainMenuSceneName));
        }

        // Подсветка активной вкладки
        HighlightActiveTab();
    }

    private void HighlightActiveTab()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        SetTabActive(inventoryTabButton, currentScene == "Inventory");
        SetTabActive(petsTabButton, currentScene == "InventoryPet");
        SetTabActive(storageTabButton, currentScene == "InventoryStorage");
    }

    private void SetTabActive(Button button, bool isActive)
    {
        if (button == null) return;

        Image img = button.GetComponent<Image>();
        if (img != null)
            img.color = isActive ? activeColor : inactiveColor;

        button.interactable = !isActive;
    }

    private void LoadScene(string sceneName)
    {
        Debug.Log($"INVENTORY: загружаю сцену '{sceneName}'");
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}