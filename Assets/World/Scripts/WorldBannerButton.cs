using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WorldBannerButton : MonoBehaviour
{
    [Header("UI")]
    public Button button;
    public TextMeshProUGUI labelText;

    [Header("Настройки")]
    public int worldUnlockLevel = 5;
    public string lockedText = "🔒 Откроется на 5 уровне";

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }

        if (GloryManager.Instance != null)
            GloryManager.Instance.OnGloryChanged += Refresh;

        Refresh();
    }

    private void OnDestroy()
    {
        if (GloryManager.Instance != null)
            GloryManager.Instance.OnGloryChanged -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        RefreshLabel();
    }

    private void Refresh()
    {
        bool unlocked = GloryManager.Instance != null
            && GloryManager.Instance.GetLevel() >= worldUnlockLevel;

        if (button != null)
            button.interactable = unlocked;

        if (labelText != null)
        {
            if (unlocked)
                RefreshLabel();
            else
                labelText.text = lockedText;
        }

        gameObject.SetActive(unlocked);
    }

    private void RefreshLabel()
    {
        if (labelText == null) return;
        if (WorldManager.Instance == null) return;

        labelText.text = WorldManager.Instance.GetLevelText();
    }

    private void OnClick()
    {
        if (GloryManager.Instance == null) return;
        if (GloryManager.Instance.GetLevel() < worldUnlockLevel) return;

        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.LoadNextWorldLevel();
        }
        else
        {
            Debug.LogError("[WORLD] WorldManager.Instance = null! " +
                "Добавь WorldManager в сцену MainMenu.");
        }
    }
}