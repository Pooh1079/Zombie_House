using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("Inventory Grid")]
    public Transform turretGrid;

    [Header("Info Panel")]
    public GameObject infoPanel;
    public Image infoIcon;
    public TMP_Text infoName;
    public TMP_Text infoRarity;
    public TMP_Text infoPrice;

    [Header("Loadout")]
    public Image[] loadoutSlots = new Image[6];

    [Header("Paging")]
    public int cardsPerPage = 6;

    public Button upButton;
    public Button downButton;

    private List<TurretData> visibleTurrets =
        new List<TurretData>();

    private int currentPage = 0;

    private TurretData currentTurret;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // =========================================================
    // START
    // =========================================================

    private IEnumerator Start()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }

        // ∆‰∏Ï InventoryManager

        while (
            InventoryManager.Instance == null ||
            !InventoryManager.Instance.DataLoaded
        )
        {
            yield return null;
        }

        // ∆‰∏Ï TurretDatabase

        while (TurretDatabase.Instance == null)
        {
            yield return null;
        }

        ResetPaging();

        RefreshInventory();

        RefreshLoadout();
    }

    // =========================================================
    // REFRESH INVENTORY
    // =========================================================

    public void RefreshInventory()
    {
        if (turretGrid == null)
        {
            Debug.LogError(
                "InventoryUI: turretGrid ÌÂ Ì‡ÁÌ‡˜ÂÌ!"
            );

            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError(
                "InventoryUI: InventoryManager ÌÂ Ì‡È‰ÂÌ!"
            );

            return;
        }

        visibleTurrets.Clear();

        foreach (
            TurretData turret
            in InventoryManager.Instance.unlockedTurrets
        )
        {
            if (turret == null)
                continue;

            visibleTurrets.Add(turret);
        }

        // -----------------------------------------------------
        // —Œ–“»–Œ¬ ¿ œŒ –≈ƒ Œ—“»
        // -----------------------------------------------------

        visibleTurrets.Sort(
            delegate (
                TurretData a,
                TurretData b
            )
            {
                return
                    ((int)a.rarity)
                    .CompareTo(
                        (int)b.rarity
                    );
            }
        );

        // -----------------------------------------------------
        // ”ƒ¿Àﬂ≈Ã —“¿–€≈  ¿–“Œ◊ »
        // -----------------------------------------------------

        for (
            int i = turretGrid.childCount - 1;
            i >= 0;
            i--
        )
        {
            Destroy(
                turretGrid.GetChild(i).gameObject
            );
        }

        // -----------------------------------------------------
        // —Œ«ƒ¿®Ã  ¿–“Œ◊ » “≈ ”Ÿ≈… —“–¿Õ»÷€
        // -----------------------------------------------------

        int start =
            currentPage *
            cardsPerPage;

        int end =
            Mathf.Min(
                start + cardsPerPage,
                visibleTurrets.Count
            );

        for (
            int i = start;
            i < end;
            i++
        )
        {
            CreateTurretCard(
                visibleTurrets[i]
            );
        }

        UpdatePagingButtons();
    }

    // =========================================================
    // CREATE CARD
    // =========================================================

    private void CreateTurretCard(
        TurretData turret
    )
    {
        if (turret == null)
            return;

        // -----------------------------------------------------
        // CARD OBJECT
        // -----------------------------------------------------

        GameObject cardObject =
            new GameObject(
                "TurretCard_" +
                turret.turretName
            );

        cardObject.transform.SetParent(
            turretGrid,
            false
        );

        RectTransform cardRect =
            cardObject.AddComponent<RectTransform>();

        Image background =
            cardObject.AddComponent<Image>();

        Button button =
            cardObject.AddComponent<Button>();

        TurretCard card =
            cardObject.AddComponent<TurretCard>();

        button.targetGraphic =
            background;

        // -----------------------------------------------------
        // ICON
        // -----------------------------------------------------

        GameObject iconObject =
            new GameObject(
                "Icon"
            );

        iconObject.transform.SetParent(
            cardObject.transform,
            false
        );

        RectTransform iconRect =
            iconObject.AddComponent<RectTransform>();

        Image icon =
            iconObject.AddComponent<Image>();

        icon.sprite =
            turret.icon;

        icon.enabled =
            turret.icon != null;

        icon.preserveAspect =
            true;

        icon.raycastTarget =
            false;

        iconRect.anchorMin =
            new Vector2(
                0.08f,
                0.25f
            );

        iconRect.anchorMax =
            new Vector2(
                0.92f,
                0.92f
            );

        iconRect.offsetMin =
            Vector2.zero;

        iconRect.offsetMax =
            Vector2.zero;

        // -----------------------------------------------------
        // NAME
        // -----------------------------------------------------

        GameObject nameObject =
            new GameObject(
                "NameText"
            );

        nameObject.transform.SetParent(
            cardObject.transform,
            false
        );

        RectTransform nameRect =
            nameObject.AddComponent<RectTransform>();

        TextMeshProUGUI nameText =
            nameObject.AddComponent<TextMeshProUGUI>();

        if (TMP_Settings.defaultFontAsset != null)
        {
            nameText.font =
                TMP_Settings.defaultFontAsset;
        }

        nameText.text =
            turret.turretName;

        nameText.fontSize =
            18f;

        nameText.color =
            Color.black;

        nameText.fontStyle =
            FontStyles.Bold;

        nameText.alignment =
            TextAlignmentOptions.Center;

        nameText.enableWordWrapping =
            true;

        nameText.raycastTarget =
            false;

        nameRect.anchorMin =
            new Vector2(
                0.03f,
                0.02f
            );

        nameRect.anchorMax =
            new Vector2(
                0.97f,
                0.25f
            );

        nameRect.offsetMin =
            Vector2.zero;

        nameRect.offsetMax =
            Vector2.zero;

        // -----------------------------------------------------
        // œ≈–≈ƒ¿®Ã UI ¬ TurretCard
        // -----------------------------------------------------

        card.background =
            background;

        card.icon =
            icon;

        card.nameText =
            nameText;

        card.Setup(
            turret
        );
    }

    // =========================================================
    // SHOW INFO
    // =========================================================

    public void ShowTurretInfo(
        TurretData turret
    )
    {
        if (turret == null)
            return;

        currentTurret =
            turret;

        if (infoPanel != null)
        {
            infoPanel.SetActive(true);
        }

        if (infoIcon != null)
        {
            infoIcon.sprite =
                turret.icon;

            infoIcon.enabled =
                turret.icon != null;

            infoIcon.preserveAspect =
                true;
        }

        if (infoName != null)
        {
            infoName.text =
                turret.turretName;
        }

        if (infoRarity != null)
        {
            infoRarity.text =
                turret.rarity.ToString();
        }

        if (infoPrice != null)
        {
            infoPrice.text =
                turret.buildPrice.ToString();
        }
    }

    // =========================================================
    // SELECT CURRENT TURRET
    // =========================================================

    public void SelectCurrentTurret()
    {
        if (currentTurret == null)
        {
            Debug.LogWarning(
                "—Ì‡˜‡Î‡ ‚˚·ÂË Í‡ÚÓ˜ÍÛ ÚÛÂÎË."
            );

            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError(
                "InventoryManager ÌÂ Ì‡È‰ÂÌ!"
            );

            return;
        }

        bool selected =
            InventoryManager.Instance.SelectTurret(
                currentTurret
            );

        if (!selected)
            return;

        RefreshLoadout();

        RefreshCardVisuals();

        Debug.Log(
            "¬€¡–¿ÕŒ “”–≈À≈…: " +
            InventoryManager.Instance.GetSelectedCount()
        );
    }

    // =========================================================
    // REMOVE SELECTED TURRET
    // =========================================================
    // ¬˚Á˚‚‡ÂÚÒˇ TurretCard ÔË ÔÓ‚ÚÓÌÓÏ Ì‡Ê‡ÚËË
    // Ì‡ ÛÊÂ ‚˚·‡ÌÌÛ˛ ÚÛÂÎ¸.

    public void RemoveSelectedTurret(
        TurretData turret
    )
    {
        if (turret == null)
            return;

        if (InventoryManager.Instance == null)
        {
            Debug.LogError(
                "InventoryManager ÌÂ Ì‡È‰ÂÌ!"
            );

            return;
        }

        if (!InventoryManager.Instance.IsTurretSelected(turret))
        {
            return;
        }

        InventoryManager.Instance.RemoveTurret(
            turret
        );

        RefreshLoadout();

        RefreshCardVisuals();

        Debug.Log(
            "“”–≈À‹ —Õﬂ“¿ »« ¬€¡Œ–¿: " +
            turret.turretName
        );
    }

    // =========================================================
    // REFRESH LOADOUT
    // =========================================================

    public void RefreshLoadout()
    {
        if (InventoryManager.Instance == null)
            return;

        if (loadoutSlots == null)
            return;

        for (
            int i = 0;
            i < loadoutSlots.Length;
            i++
        )
        {
            if (loadoutSlots[i] == null)
                continue;

            TurretData turret =
                InventoryManager.Instance
                    .GetSelectedTurret(i);

            if (turret == null)
            {
                loadoutSlots[i].sprite =
                    null;

                loadoutSlots[i].enabled =
                    false;

                continue;
            }

            loadoutSlots[i].sprite =
                turret.icon;

            loadoutSlots[i].enabled =
                turret.icon != null;

            loadoutSlots[i].preserveAspect =
                true;
        }
    }

    // =========================================================
    // REFRESH CARD VISUALS
    // =========================================================

    public void RefreshCardVisuals()
    {
        if (turretGrid == null)
            return;

        for (
            int i = 0;
            i < turretGrid.childCount;
            i++
        )
        {
            TurretCard card =
                turretGrid
                    .GetChild(i)
                    .GetComponent<TurretCard>();

            if (card != null)
            {
                card.UpdateSelectedVisual();
            }
        }
    }

    // =========================================================
    // RESET PAGING
    // =========================================================

    public void ResetPaging()
    {
        currentPage = 0;
    }

    // =========================================================
    // NEXT PAGE
    // =========================================================

    public void NextPage()
    {
        int maxPage =
            Mathf.Max(
                0,
                Mathf.CeilToInt(
                    (float)visibleTurrets.Count /
                    cardsPerPage
                ) - 1
            );

        if (currentPage >= maxPage)
            return;

        currentPage++;

        RefreshInventory();
    }

    // =========================================================
    // PREVIOUS PAGE
    // =========================================================

    public void PreviousPage()
    {
        if (currentPage <= 0)
            return;

        currentPage--;

        RefreshInventory();
    }

    // =========================================================
    // PAGING BUTTONS
    // =========================================================

    private void UpdatePagingButtons()
    {
        int maxPage =
            Mathf.Max(
                0,
                Mathf.CeilToInt(
                    (float)visibleTurrets.Count /
                    cardsPerPage
                ) - 1
            );

        if (upButton != null)
        {
            upButton.interactable =
                currentPage > 0;
        }

        if (downButton != null)
        {
            downButton.interactable =
                currentPage < maxPage;
        }
    }
}