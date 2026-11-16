using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryTabButton : MonoBehaviour
{
    [Header("UI")]
    public Image background;
    public Button button;

    [Header("Scene")]
    public string targetSceneName = "Inventory";

    [Header("Colors")]
    public Color activeColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color inactiveColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (background == null)
            background = GetComponent<Image>();
    }

    private void Start()
    {
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    public void SetActive(bool isActive)
    {
        if (background != null)
            background.color = isActive ? activeColor : inactiveColor;

        if (button != null)
            button.interactable = !isActive;
    }

    private void OnClick()
    {
        if (string.IsNullOrEmpty(targetSceneName)) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(targetSceneName);
    }
}