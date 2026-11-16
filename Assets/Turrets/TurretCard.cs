using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretCard : MonoBehaviour
{
    public TurretData turretData;

    [Header("UI")]
    public Image background;
    public Image icon;
    public TMP_Text nameText;

    private Button button;

    // =========================================================
    // SETUP
    // =========================================================

    public void Setup(TurretData data)
    {
        turretData = data;

        button = GetComponent<Button>();

        if (background == null)
        {
            background = GetComponent<Image>();
        }

        if (button != null)
        {
            button.onClick.RemoveListener(ClickCard);
            button.onClick.AddListener(ClickCard);

            if (background != null)
            {
                button.targetGraphic = background;
            }
        }

        // -----------------------------------------------------
        // ICON
        // -----------------------------------------------------

        if (icon != null)
        {
            icon.sprite = turretData.icon;

            icon.enabled =
                turretData.icon != null;

            icon.preserveAspect = true;
            icon.raycastTarget = false;
        }

        // -----------------------------------------------------
        // NAME
        // -----------------------------------------------------

        if (nameText != null)
        {
            nameText.text =
                turretData.turretName;

            nameText.color =
                Color.black;

            nameText.fontStyle =
                FontStyles.Bold;

            nameText.raycastTarget =
                false;
        }

        UpdateRarityColor();
        UpdateSelectedVisual();
    }

    // =========================================================
    // CLICK
    // =========================================================

    private void ClickCard()
    {
        if (turretData == null)
            return;

        if (InventoryUI.Instance == null)
            return;

        bool selected =
            InventoryManager.Instance != null &&
            InventoryManager.Instance.IsTurretSelected(
                turretData
            );

        // -----------------------------------------------------
        // ЕСЛИ ТУРЕЛЬ УЖЕ ВЫБРАНА
        // -----------------------------------------------------
        // Повторный клик снимает её.

        if (selected)
        {
            InventoryUI.Instance.RemoveSelectedTurret(
                turretData
            );

            return;
        }

        // -----------------------------------------------------
        // ЕСЛИ НЕ ВЫБРАНА
        // -----------------------------------------------------
        // Обычный клик открывает информацию.

        InventoryUI.Instance.ShowTurretInfo(
            turretData
        );
    }

    // =========================================================
    // RARITY
    // =========================================================

    private void UpdateRarityColor()
    {
        if (background == null)
            return;

        if (turretData == null)
            return;

        Color color;

        switch (turretData.rarity)
        {
            case TurretRarity.Common:

                color = new Color(
                    0.85f,
                    0.85f,
                    0.85f,
                    1f
                );

                break;

            case TurretRarity.Rare:

                color = new Color(
                    0.35f,
                    0.60f,
                    1f,
                    1f
                );

                break;

            case TurretRarity.Epic:

                color = new Color(
                    0.70f,
                    0.35f,
                    1f,
                    1f
                );

                break;

            case TurretRarity.Legendary:

                color = new Color(
                    1f,
                    0.65f,
                    0.15f,
                    1f
                );

                break;

            case TurretRarity.Mythic:

                color = new Color(
                    1f,
                    0.25f,
                    0.45f,
                    1f
                );

                break;

            default:

                color = Color.white;

                break;
        }

        background.color = color;
    }

    // =========================================================
    // SELECTED VISUAL
    // =========================================================

    public void UpdateSelectedVisual()
    {
        if (background == null)
            return;

        if (turretData == null)
            return;

        bool selected =
            InventoryManager.Instance != null &&
            InventoryManager.Instance.IsTurretSelected(
                turretData
            );

        Color color =
            background.color;

        color.a =
            selected
                ? 0.45f
                : 1f;

        background.color =
            color;
    }
}