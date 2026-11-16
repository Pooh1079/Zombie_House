using UnityEngine;
using TMPro;

public class TurretUI : MonoBehaviour
{
    public static TurretUI Instance;


    // =========================================================
    // PANEL
    // =========================================================

    [Header("Panel")]

    public GameObject panel;


    // =========================================================
    // TEXT
    // =========================================================

    [Header("Text")]

    public TMP_Text nameText;

    public TMP_Text statsText;

    public TMP_Text upgradeText;

    public TMP_Text sellText;


    private Turret currentTurret;


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);

            return;
        }

        Instance = this;

        if (panel != null)
        {
            panel.SetActive(false);
        }
    }


    // =========================================================
    // OPEN
    // =========================================================

    public void Open(
        Turret turret
    )
    {
        if (turret == null)
        {
            return;
        }

        if (
            turret.levels == null ||
            turret.levels.Count == 0
        )
        {
            Debug.LogWarning(
                "TurretUI: у турели нет уровней."
            );

            return;
        }

        currentTurret =
            turret;

        if (panel != null)
        {
            panel.SetActive(true);
        }

        UpdateUI();

        currentTurret.ShowRange();

        currentTurret.ShowRotationButton();
    }


    // =========================================================
    // UPDATE UI
    // =========================================================

    private void UpdateUI()
    {
        if (currentTurret == null)
        {
            return;
        }

        if (
            currentTurret.levels == null ||
            currentTurret.levels.Count == 0
        )
        {
            return;
        }

        int levelIndex =
            Mathf.Clamp(
                currentTurret.currentLevel,
                0,
                currentTurret.levels.Count - 1
            );

        TurretLevel level =
            currentTurret.levels[
                levelIndex
            ];


        // =====================================================
        // NAME
        // =====================================================

        if (nameText != null)
        {
            if (
                currentTurret.turretData != null &&
                !string.IsNullOrEmpty(
                    currentTurret
                        .turretData
                        .turretName
                )
            )
            {
                nameText.text =
                    currentTurret
                        .turretData
                        .turretName;
            }
            else
            {
                nameText.text =
                    currentTurret
                        .gameObject
                        .name;
            }
        }


        // =====================================================
        // STATS
        // =====================================================

        if (statsText != null)
        {
            float shotDelay =
                level.fireRate > 0f
                    ? 1f / level.fireRate
                    : 0f;


            string text =
                "УРОВЕНЬ: " +
                (levelIndex + 1) +
                "\n\n" +

                "УРОН: " +
                level.damage.ToString("0.##") +
                "\n" +

                "РАДИУС: " +
                level.range.ToString("0.##") +
                "\n" +

                "FIRE RATE: " +
                level.fireRate.ToString("0.##") +
                " выстр./сек" +
                "\n" +

                "ИНТЕРВАЛ: " +
                shotDelay.ToString("0.##") +
                " сек" +
                "\n" +

                "HP: " +
                level.maxHP.ToString("0.##");


            // =================================================
            // SEPARATE VISUAL
            // =================================================

            if (level.useSeparateVisual)
            {
                text +=
                    "\n\n" +
                    "ВИЗУАЛ: НИЗ + ВЕРХ";
            }


            // =================================================
            // AOE
            // =================================================

            if (level.splashEnabled)
            {
                text +=
                    "\n\n" +
                    "AOE" +
                    "\nРадиус: " +
                    level.splashRadius.ToString("0.##") +
                    "\nДоп. урон: " +
                    level.splashDamage.ToString("0.##");

                if (
                    level.useSeparateSplashProjectile &&
                    level.splashProjectilePrefab != null
                )
                {
                    text +=
                        "\nОтдельный снаряд" +
                        "\nРадиус снаряда: " +
                        level.splashProjectileRadius
                            .ToString("0.##") +
                        "\nУрон снаряда: " +
                        level.splashProjectileDamage
                            .ToString("0.##");
                }
            }


            // =================================================
            // POISON
            // =================================================

            if (level.poisonEnabled)
            {
                text +=
                    "\n\n" +
                    "ЯД" +
                    "\nУрон/тик: " +
                    level.poisonDamage +
                    "\nРадиус: " +
                    level.poisonRadius.ToString("0.##") +
                    "\nДлительность: " +
                    level.poisonDuration.ToString("0.##") +
                    " сек" +
                    "\nТик: " +
                    level.poisonTickInterval.ToString("0.##") +
                    " сек";

                if (
                    level.useSeparatePoisonProjectile &&
                    level.poisonProjectilePrefab != null
                )
                {
                    text +=
                        "\nОтдельный снаряд" +
                        "\nРадиус: " +
                        level.poisonProjectileRadius
                            .ToString("0.##") +
                        "\nДоп. урон: " +
                        level.poisonProjectileDamage
                            .ToString("0.##");
                }
            }


            // =================================================
            // STUN
            // =================================================

            if (
                level.stunDuration > 0f
            )
            {
                text +=
                    "\n\n" +
                    "STUN" +
                    "\nДлительность: " +
                    level.stunDuration.ToString("0.##") +
                    " сек";
            }


            // =================================================
            // ARC
            // =================================================

            if (
                level.useProjectileArc
            )
            {
                text +=
                    "\n\n" +
                    "ДУГОВОЙ СНАРЯД" +
                    "\nВысота: " +
                    level.projectileArcHeight
                        .ToString("0.##");
            }


            statsText.text =
                text;
        }


        // =====================================================
        // UPGRADE
        // =====================================================

        if (upgradeText != null)
        {
            if (
                levelIndex <
                currentTurret.levels.Count - 1
            )
            {
                int price =
                    currentTurret.levels[
                        levelIndex + 1
                    ].upgradePrice;

                upgradeText.text =
                    "УЛУЧШИТЬ\n$" +
                    price;
            }
            else
            {
                upgradeText.text =
                    "МАКС. УРОВЕНЬ";
            }
        }


        // =====================================================
        // SELL
        // =====================================================

        if (sellText != null)
        {
            sellText.text =
                "ПРОДАТЬ\n$" +
                level.sellPrice;
        }
    }


    // =========================================================
    // UPGRADE
    // =========================================================

    public void Upgrade()
    {
        if (currentTurret == null)
        {
            return;
        }

        if (
            currentTurret.levels == null ||
            currentTurret.levels.Count == 0
        )
        {
            return;
        }

        if (
            currentTurret.currentLevel >=
            currentTurret.levels.Count - 1
        )
        {
            return;
        }

        int price =
            currentTurret.levels[
                currentTurret.currentLevel + 1
            ].upgradePrice;


        MoneyManager money =
            FindFirstObjectByType<
                MoneyManager
            >();

        if (money == null)
        {
            Debug.LogError(
                "TurretUI: MoneyManager не найден!"
            );

            return;
        }


        if (!money.SpendMoney(price))
        {
            Debug.Log(
                "TurretUI: недостаточно денег."
            );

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
        if (currentTurret == null)
        {
            return;
        }

        if (
            currentTurret.levels == null ||
            currentTurret.levels.Count == 0
        )
        {
            return;
        }

        int levelIndex =
            Mathf.Clamp(
                currentTurret.currentLevel,
                0,
                currentTurret.levels.Count - 1
            );

        TurretLevel level =
            currentTurret.levels[
                levelIndex
            ];


        MoneyManager money =
            FindFirstObjectByType<
                MoneyManager
            >();

        if (money != null)
        {
            money.AddMoney(
                Mathf.Max(
                    0,
                    level.sellPrice
                )
            );
        }


        Collider2D[] nearby =
            Physics2D.OverlapCircleAll(
                currentTurret.transform.position,
                0.7f
            );


        foreach (
            Collider2D collider
            in nearby
        )
        {
            if (collider == null)
            {
                continue;
            }

            BuildBlock block =
                collider.GetComponent<
                    BuildBlock
                >();

            if (block != null)
            {
                Destroy(
                    block.gameObject
                );
            }
        }


        currentTurret.HideRotationButton();

        currentTurret.HideRange();

        Destroy(
            currentTurret.gameObject
        );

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

        if (panel != null)
        {
            panel.SetActive(false);
        }
    }


    // =========================================================
    // REFRESH
    // =========================================================

    public void Refresh()
    {
        if (currentTurret == null)
        {
            return;
        }

        if (
            !currentTurret
                .gameObject
                .activeInHierarchy
        )
        {
            Close();

            return;
        }

        UpdateUI();
    }
}