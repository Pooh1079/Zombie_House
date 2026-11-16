using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildTurretSlot : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TMP_Text priceText;

    private TurretData turretData;
    private Button button;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        button =
            GetComponent<Button>();

        if (icon == null)
        {
            Transform iconTransform =
                transform.Find("Icon");

            if (iconTransform != null)
            {
                icon =
                    iconTransform.GetComponent<Image>();
            }
        }

        if (priceText == null)
        {
            Transform priceTransform =
                transform.Find("PriceText");

            if (priceTransform != null)
            {
                priceText =
                    priceTransform.GetComponent<TMP_Text>();
            }
        }

        if (button != null)
        {
            button.onClick.RemoveListener(
                Build
            );

            button.onClick.AddListener(
                Build
            );
        }
    }

    // =========================================================
    // SETUP
    // =========================================================

    public void Setup(
        TurretData data
    )
    {
        turretData =
            data;

        if (turretData == null)
        {
            ClearSlot();
            return;
        }

        if (button != null)
        {
            button.interactable =
                true;
        }

        if (icon != null)
        {
            icon.sprite =
                turretData.icon;

            icon.enabled =
                turretData.icon != null;

            icon.preserveAspect =
                true;

            icon.raycastTarget =
                false;
        }

        if (priceText != null)
        {
            priceText.text =
                turretData.buildPrice.ToString();

            priceText.raycastTarget =
                false;
        }
    }

    // =========================================================
    // BUILD
    // =========================================================

    public void Build()
    {
        if (turretData == null)
        {
            Debug.Log(
                "В этом слоте нет турели!"
            );

            return;
        }

        if (turretData.turretPrefab == null)
        {
            Debug.LogError(
                "У турели '" +
                turretData.turretName +
                "' не назначен turretPrefab!"
            );

            return;
        }

        if (BuildSystem.Instance == null)
        {
            Debug.LogError(
                "BuildSystem не найден!"
            );

            return;
        }

        BuildSystem.Instance.StartBuilding(
            turretData.turretPrefab,
            turretData.buildPrice
        );

        BuildMenu menu =
            FindObjectOfType<BuildMenu>();

        if (menu != null &&
            menu.buildPanel != null)
        {
            menu.buildPanel.SetActive(false);
        }

        Debug.Log(
            "НАЧАТО СТРОИТЕЛЬСТВО: " +
            turretData.turretName
        );
    }

    // =========================================================
    // CLEAR
    // =========================================================

    public void ClearSlot()
    {
        turretData =
            null;

        if (button != null)
        {
            button.interactable =
                false;
        }

        if (icon != null)
        {
            icon.sprite =
                null;

            icon.enabled =
                false;
        }

        if (priceText != null)
        {
            priceText.text =
                "";
        }
    }

    // =========================================================
    // GET
    // =========================================================

    public TurretData GetTurretData()
    {
        return turretData;
    }
}