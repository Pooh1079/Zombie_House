using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUI : MonoBehaviour
{
    public static TurretUI Instance;

    [Header("Panel")]
    public GameObject panel;

    [Header("Text")]
    public TMP_Text nameText;
    public TMP_Text statsText;
    public TMP_Text upgradeText;
    public TMP_Text sellText;

    [Header("Buttons")]
    public Button upgradeButton;
    public Button sellButton;
    public Button closeButton;

    [Header("Auto-find by name (если поля пустые)")]
    public string panelName = "TurretPanel";
    public string nameTextName = "NameText";
    public string statsTextName = "StatsText";
    public string upgradeTextName = "UpgradeText";
    public string sellTextName = "SellText";
    public string upgradeButtonName = "UpgradeButton";
    public string sellButtonName = "SellButton";
    public string closeButtonName = "CloseButton";

    private Turret currentTurret;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        AutoFindReferences();
        HookButtons();

        if (panel != null)
            panel.SetActive(false);
    }

    private void AutoFindReferences()
    {
        if (panel == null)
        {
            Transform t = FindDeepChild(transform, panelName);
            if (t != null) panel = t.gameObject;
        }

        Transform searchRoot = panel != null ? panel.transform : transform;

        if (nameText == null) { Transform t = FindDeepChild(searchRoot, nameTextName); if (t != null) nameText = t.GetComponent<TMP_Text>(); }
        if (statsText == null) { Transform t = FindDeepChild(searchRoot, statsTextName); if (t != null) statsText = t.GetComponent<TMP_Text>(); }
        if (upgradeText == null) { Transform t = FindDeepChild(searchRoot, upgradeTextName); if (t != null) upgradeText = t.GetComponent<TMP_Text>(); }
        if (sellText == null) { Transform t = FindDeepChild(searchRoot, sellTextName); if (t != null) sellText = t.GetComponent<TMP_Text>(); }

        if (upgradeButton == null) { Transform t = FindDeepChild(searchRoot, upgradeButtonName); if (t != null) upgradeButton = t.GetComponent<Button>(); }
        if (sellButton == null) { Transform t = FindDeepChild(searchRoot, sellButtonName); if (t != null) sellButton = t.GetComponent<Button>(); }
        if (closeButton == null) { Transform t = FindDeepChild(searchRoot, closeButtonName); if (t != null) closeButton = t.GetComponent<Button>(); }
    }

    private void HookButtons()
    {
        if (upgradeButton != null) { upgradeButton.onClick.RemoveAllListeners(); upgradeButton.onClick.AddListener(Upgrade); }
        if (sellButton != null) { sellButton.onClick.RemoveAllListeners(); sellButton.onClick.AddListener(Sell); }
        if (closeButton != null) { closeButton.onClick.RemoveAllListeners(); closeButton.onClick.AddListener(Close); }
    }

    private Transform FindDeepChild(Transform parent, string name)
    {
        if (parent == null) return null;
        if (parent.name == name) return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform result = FindDeepChild(parent.GetChild(i), name);
            if (result != null) return result;
        }
        return null;
    }

    public void Open(Turret turret)
    {
        if (turret == null) return;
        if (turret.levels == null || turret.levels.Count == 0) return;

        currentTurret = turret;

        if (panel != null) panel.SetActive(true);

        UpdateUI();
        currentTurret.ShowRange();
        currentTurret.ShowRotationButton();
    }

    private void UpdateUI()
    {
        if (currentTurret == null) return;
        if (currentTurret.levels == null || currentTurret.levels.Count == 0) return;

        int levelIndex = Mathf.Clamp(currentTurret.currentLevel, 0, currentTurret.levels.Count - 1);
        TurretLevel level = currentTurret.levels[levelIndex];

        // NAME
        if (nameText != null)
        {
            if (currentTurret.turretData != null && !string.IsNullOrEmpty(currentTurret.turretData.turretName))
                nameText.text = currentTurret.turretData.turretName;
            else
                nameText.text = currentTurret.gameObject.name;
        }

        // STATS (ТОЛЬКО НУЖНОЕ)
        if (statsText != null)
        {
            float shotDelay = level.fireRate > 0f ? 1f / level.fireRate : 0f;

            string text = "УРОВЕНЬ: " + (levelIndex + 1) + "\n\n" +
                          "Damage: " + level.damage.ToString("0.##") + "\n" +
                          "Range: " + level.range.ToString("0.##") + "\n" +
                          "Cooldown: " + shotDelay.ToString("0.##") + "s";

            if (level.splashEnabled)
            {
                text += "\n\n<b>Splash:</b>\n" +
                        "  Radius: " + level.splashRadius.ToString("0.##") + "\n" +
                        "  Damage: " + level.splashDamage.ToString("0.##");
            }

            if (level.poisonEnabled)
            {
                text += "\n\n<b>Toxic:</b>\n" +
                        "  Damage: " + level.poisonDamage + "\n" +
                        "  Duration: " + level.poisonDuration.ToString("0.##") + "s";
            }

            if (level.hammerAOEEnabled)
            {
                text += "\n\n<b>AOE:</b>\n" +
                        "  Angle: " + level.hammerAOEAngle.ToString("0") + "°";
            }

            statsText.text = text;
        }

        // UPGRADE
        if (upgradeText != null)
        {
            if (levelIndex < currentTurret.levels.Count - 1)
            {
                int price = currentTurret.levels[levelIndex + 1].upgradePrice;
                upgradeText.text = "УЛУЧШИТЬ\n$" + price;
            }
            else
            {
                upgradeText.text = "МАКС. УРОВЕНЬ";
            }
        }

        // SELL
        if (sellText != null)
            sellText.text = "ПРОДАТЬ\n$" + level.sellPrice;
    }

    public void Upgrade()
    {
        if (currentTurret == null) return;
        if (currentTurret.levels == null || currentTurret.levels.Count == 0) return;
        if (currentTurret.currentLevel >= currentTurret.levels.Count - 1) return;

        int price = currentTurret.levels[currentTurret.currentLevel + 1].upgradePrice;

        MoneyManager money = FindFirstObjectByType<MoneyManager>();
        if (money == null) return;

        if (!money.SpendMoney(price)) return;

        currentTurret.Upgrade();
        UpdateUI();
        currentTurret.ShowRange();
        currentTurret.ShowRotationButton();
    }

    public void Sell()
    {
        if (currentTurret == null) return;
        if (currentTurret.levels == null || currentTurret.levels.Count == 0) return;

        int levelIndex = Mathf.Clamp(currentTurret.currentLevel, 0, currentTurret.levels.Count - 1);
        TurretLevel level = currentTurret.levels[levelIndex];

        MoneyManager money = FindFirstObjectByType<MoneyManager>();
        if (money != null) money.AddMoney(Mathf.Max(0, level.sellPrice));

        Collider2D[] nearby = Physics2D.OverlapCircleAll(currentTurret.transform.position, 0.7f);
        foreach (Collider2D collider in nearby)
        {
            if (collider == null) continue;
            BuildBlock block = collider.GetComponent<BuildBlock>();
            if (block != null) Destroy(block.gameObject);
        }

        currentTurret.HideRotationButton();
        currentTurret.HideRange();
        currentTurret.HideSelectionCircle(); // Скрываем кружок при продаже
        Destroy(currentTurret.gameObject);
        currentTurret = null;
        Close();
    }

    public void Close()
    {
        if (currentTurret != null)
        {
            currentTurret.HideRotationButton();
            currentTurret.HideRange();
            currentTurret.HideSelectionCircle(); // ✅ Скрываем кружок при закрытии
        }

        currentTurret = null;
        if (panel != null) panel.SetActive(false);
    }

    public void Refresh()
    {
        if (currentTurret == null) return;
        if (!currentTurret.gameObject.activeInHierarchy)
        {
            Close();
            return;
        }
        UpdateUI();
    }
}