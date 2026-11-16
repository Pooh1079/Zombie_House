using UnityEngine;
using TMPro;

public class TurretUpgradePanel : MonoBehaviour
{
    public static TurretUpgradePanel Instance;

    [Header("UI")]
    public GameObject panel;

    public TMP_Text turretNameText;

    public TMP_Text upgradeText;

    public TMP_Text sellText;

    private Turret currentTurret;


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        Instance = this;

        if (panel != null)
            panel.SetActive(false);
    }


    // =========================================================
    // OPEN
    // =========================================================

    public void Open(
        Turret turret
    )
    {
        if (turret == null)
            return;

        if (turret.levels == null ||
            turret.levels.Count == 0)
        {
            return;
        }

        currentTurret =
            turret;

        if (panel != null)
            panel.SetActive(true);

        UpdatePanel();
    }


    // =========================================================
    // UPDATE PANEL
    // =========================================================

    private void UpdatePanel()
    {
        if (currentTurret == null)
            return;

        if (currentTurret.levels == null ||
            currentTurret.levels.Count == 0)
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
            currentTurret.levels[levelIndex];


        // -----------------------------------------------------
        // NAME
        // -----------------------------------------------------

        if (turretNameText != null)
        {
            string turretName =
                currentTurret.turretData != null
                    ? currentTurret.turretData.turretName
                    : currentTurret.name;

            turretNameText.text =
                turretName +
                " LV " +
                (levelIndex + 1);
        }


        // -----------------------------------------------------
        // UPGRADE
        // -----------------------------------------------------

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
                    "УЛУЧШИТЬ: " +
                    price +
                    "$";
            }
            else
            {
                upgradeText.text =
                    "MAX";
            }
        }


        // -----------------------------------------------------
        // SELL
        // -----------------------------------------------------

        if (sellText != null)
        {
            sellText.text =
                "ПРОДАТЬ: " +
                level.sellPrice +
                "$";
        }


        // -----------------------------------------------------
        // RANGE
        // -----------------------------------------------------

        currentTurret.ShowRange();


        // -----------------------------------------------------
        // ROTATION BUTTON
        // -----------------------------------------------------

        currentTurret.ShowRotationButton();
    }


    // =========================================================
    // UPGRADE
    // =========================================================

    public void Upgrade()
    {
        if (currentTurret == null)
            return;

        if (currentTurret.levels == null ||
            currentTurret.levels.Count == 0)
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


        // Цена СЛЕДУЮЩЕГО уровня.
        int price =
            currentTurret.levels[
                currentTurret.currentLevel + 1
            ].upgradePrice;


        // -----------------------------------------------------
        // Ищем MoneyManager.
        // -----------------------------------------------------

        MoneyManager money =
            FindFirstObjectByType<MoneyManager>();

        if (money == null)
        {
            Debug.LogError(
                "TurretUpgradePanel: MoneyManager не найден!"
            );

            return;
        }


        // -----------------------------------------------------
        // СНАЧАЛА списываем деньги.
        // Если денег нет — ничего больше не делаем.
        // -----------------------------------------------------

        bool paid =
            money.SpendMoney(price);

        if (!paid)
        {
            Debug.Log(
                "TurretUpgradePanel: недостаточно денег."
            );

            return;
        }


        // -----------------------------------------------------
        // Только после успешной оплаты прокачиваем.
        // -----------------------------------------------------

        currentTurret.Upgrade();


        // Обновляем UI.
        UpdatePanel();
    }


    // =========================================================
    // SELL
    // =========================================================

    public void Sell()
    {
        if (currentTurret == null)
            return;

        if (currentTurret.levels == null ||
            currentTurret.levels.Count == 0)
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
            currentTurret.levels[levelIndex];


        // -----------------------------------------------------
        // Возвращаем деньги.
        // -----------------------------------------------------

        MoneyManager money =
            FindFirstObjectByType<MoneyManager>();

        if (money != null)
        {
            money.AddMoney(
                Mathf.Max(
                    0,
                    level.sellPrice
                )
            );
        }
        else
        {
            Debug.LogError(
                "TurretUpgradePanel: MoneyManager не найден!"
            );
        }


        // -----------------------------------------------------
        // Удаляем BuildBlock возле турели.
        // -----------------------------------------------------

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                currentTurret.transform.position,
                0.3f
            );

        foreach (
            Collider2D hit
            in hits
        )
        {
            if (hit == null)
                continue;

            BuildBlock block =
                hit.GetComponent<BuildBlock>();

            if (block != null)
            {
                Destroy(
                    block.gameObject
                );
            }
        }


        // -----------------------------------------------------
        // Убираем UI и кнопку.
        // -----------------------------------------------------

        currentTurret.HideRotationButton();
        currentTurret.HideRange();


        // -----------------------------------------------------
        // Уничтожаем турель.
        // -----------------------------------------------------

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

        if (panel != null)
            panel.SetActive(false);

        currentTurret = null;
    }
}