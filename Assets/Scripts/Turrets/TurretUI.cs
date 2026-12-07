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
    [Tooltip("Имена объектов в иерархии для автопоиска")]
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

    // =========================================================
    // АВТОПОИСК
    // =========================================================
    private void AutoFindReferences()
    {
        // Панель
        if (panel == null)
        {
            Transform t = FindDeepChild(transform, panelName);
            if (t != null) panel = t.gameObject;
        }

        // Если панель найдена, ищем элементы ВНУТРИ неё
        Transform searchRoot = panel != null ? panel.transform : transform;

        if (nameText == null)
        {
            Transform t = FindDeepChild(searchRoot, nameTextName);
            if (t != null) nameText = t.GetComponent<TMP_Text>();
        }

        if (statsText == null)
        {
            Transform t = FindDeepChild(searchRoot, statsTextName);
            if (t != null) statsText = t.GetComponent<TMP_Text>();
        }

        if (upgradeText == null)
        {
            Transform t = FindDeepChild(searchRoot, upgradeTextName);
            if (t != null) upgradeText = t.GetComponent<TMP_Text>();
        }

        if (sellText == null)
        {
            Transform t = FindDeepChild(searchRoot, sellTextName);
            if (t != null) sellText = t.GetComponent<TMP_Text>();
        }

        // Кнопки
        if (upgradeButton == null)
        {
            Transform t = FindDeepChild(searchRoot, upgradeButtonName);
            if (t != null) upgradeButton = t.GetComponent<Button>();
        }

        if (sellButton == null)
        {
            Transform t = FindDeepChild(searchRoot, sellButtonName);
            if (t != null) sellButton = t.GetComponent<Button>();
        }

        if (closeButton == null)
        {
            Transform t = FindDeepChild(searchRoot, closeButtonName);
            if (t != null) closeButton = t.GetComponent<Button>();
        }
    }

    private void HookButtons()
    {
        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(Upgrade);
        }

        if (sellButton != null)
        {
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(Sell);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }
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

    // =========================================================
    // OPEN
    // =========================================================
    public void Open(Turret turret)
    {
        if (turret == null) return;
        if (turret.levels == null || turret.levels.Count == 0)
        {
            Debug.LogWarning("TurretUI: у турели нет уровней.");
            return;
        }

        currentTurret = turret;

        if (panel != null)
            panel.SetActive(true);

        UpdateUI();
        currentTurret.ShowRange();
        currentTurret.ShowRotationButton();
    }

    // =========================================================
    // UPDATE UI
    // =========================================================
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

        // STATS
        if (statsText != null)
        {
            float shotDelay = level.fireRate > 0f ? 1f / level.fireRate : 0f;

            string text =
                "УРОВЕНЬ: " + (levelIndex + 1) + "\n\n" +
                "УРОН: " + level.damage.ToString("0.##") + "\n" +
                "РАДИУС: " + level.range.ToString("0.##") + "\n" +
                "FIRE RATE: " + level.fireRate.ToString("0.##") + " выстр./сек" + "\n" +
                "ИНТЕРВАЛ: " + shotDelay.ToString("0.##") + " сек" + "\n" +
                "HP: " + level.maxHP.ToString("0.##");

            if (level.useSeparateVisual) text += "\n\nВИЗУАЛ: НИЗ + ВЕРХ";

            if (level.splashEnabled)
            {
                text += "\n\nAOE" +
                    "\nРадиус: " + level.splashRadius.ToString("0.##") +
                    "\nДоп. урон: " + level.splashDamage.ToString("0.##");

                if (level.useSeparateSplashProjectile && level.splashProjectilePrefab != null)
                {
                    text += "\nОтдельный снаряд" +
                        "\nРадиус снаряда: " + level.splashProjectileRadius.ToString("0.##") +
                        "\nУрон снаряда: " + level.splashProjectileDamage.ToString("0.##");
                }
            }

            if (level.poisonEnabled)
            {
                text += "\n\nЯД" +
                    "\nУрон/тик: " + level.poisonDamage +
                    "\nРадиус: " + level.poisonRadius.ToString("0.##") +
                    "\nДлительность: " + level.poisonDuration.ToString("0.##") + " сек" +
                    "\nТик: " + level.poisonTickInterval.ToString("0.##") + " сек";

                if (level.useSeparatePoisonProjectile && level.poisonProjectilePrefab != null)
                {
                    text += "\nОтдельный снаряд" +
                        "\nРадиус: " + level.poisonProjectileRadius.ToString("0.##") +
                        "\nДоп. урон: " + level.poisonProjectileDamage.ToString("0.##");
                }
            }

            if (level.stunDuration > 0f)
                text += "\n\nSTUN\nДлительность: " + level.stunDuration.ToString("0.##") + " сек";

            if (level.useProjectileArc)
                text += "\n\nДУГОВОЙ СНАРЯД\nВысота: " + level.projectileArcHeight.ToString("0.##");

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

    // =========================================================
    // UPGRADE
    // =========================================================
    public void Upgrade()
    {
        if (currentTurret == null) return;
        if (currentTurret.levels == null || currentTurret.levels.Count == 0) return;
        if (currentTurret.currentLevel >= currentTurret.levels.Count - 1) return;

        int price = currentTurret.levels[currentTurret.currentLevel + 1].upgradePrice;

        MoneyManager money = FindFirstObjectByType<MoneyManager>();
        if (money == null)
        {
            Debug.LogError("TurretUI: MoneyManager не найден!");
            return;
        }

        if (!money.SpendMoney(price))
        {
            Debug.Log("TurretUI: недостаточно денег.");
            return;
        }

        currentTurret.Upgrade();
        UpdateUI();
        currentTurret.ShowRange();
        currentTurret.ShowRotationButton();
    }

    // =========================================================
    // SELL
    // =========================================================
    public void Sell()
    {
        if (currentTurret == null) return;
        if (currentTurret.levels == null || currentTurret.levels.Count == 0) return;

        int levelIndex = Mathf.Clamp(currentTurret.currentLevel, 0, currentTurret.levels.Count - 1);
        TurretLevel level = currentTurret.levels[levelIndex];

        MoneyManager money = FindFirstObjectByType<MoneyManager>();
        if (money != null)
            money.AddMoney(Mathf.Max(0, level.sellPrice));

        Collider2D[] nearby = Physics2D.OverlapCircleAll(currentTurret.transform.position, 0.7f);
        foreach (Collider2D collider in nearby)
        {
            if (collider == null) continue;
            BuildBlock block = collider.GetComponent<BuildBlock>();
            if (block != null) Destroy(block.gameObject);
        }

        currentTurret.HideRotationButton();
        currentTurret.HideRange();
        Destroy(currentTurret.gameObject);
        currentTurret = null;
        Close();
    }

    // =========================================================
    // CLOSE
    // =========================================================
    public void Close()
    {
        if (currentTurret != null)
        {
            currentTurret.HideRotationButton();
            currentTurret.HideRange();
        }

        currentTurret = null;
        if (panel != null) panel.SetActive(false);
    }

    // =========================================================
    // REFRESH
    // =========================================================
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