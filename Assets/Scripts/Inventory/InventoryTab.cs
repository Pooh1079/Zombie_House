using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryTab : MonoBehaviour
{
    public static InventoryTab Instance;

    [Header("Кнопки вкладок")]
    public InventoryTabButton inventoryButton;
    public InventoryTabButton petsButton;
    public InventoryTabButton storageButton;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        HighlightOnly(currentScene);
    }

    public void HighlightOnly(string sceneName)
    {
        if (inventoryButton != null)
            inventoryButton.SetActive(sceneName == "Inventory");

        if (petsButton != null)
            petsButton.SetActive(sceneName == "InventoryPet");

        if (storageButton != null)
            storageButton.SetActive(sceneName == "InventoryStorage");
    }
}