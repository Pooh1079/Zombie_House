using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseSlotButton : MonoBehaviour
{
    [Header("UI")]
    public Image buttonBackground;   // фон кнопки (меняет цвет по редкости)
    public Image caseIcon;           // иконка кейса (отдельный Image!)
    public TextMeshProUGUI caseNameText;
    public TextMeshProUGUI priceText; // ✅ ЦЕНА

    [Header("Rarity Colors")]
    public Color commonColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color rareColor = new Color(0.2f, 0.4f, 1f, 1f);
    public Color epicColor = new Color(0.6f, 0.2f, 0.9f, 1f);
    public Color legendaryColor = new Color(1f, 0.8f, 0.1f, 1f);

    private int caseIndex = -1;

    public void Setup(int index, CaseData data, TurretRarity rarity)
    {
        caseIndex = index;

        // =====================================================
        // ФОН (цвет по редкости)
        // =====================================================
        if (buttonBackground != null)
            buttonBackground.color = GetRarityColor(rarity);

        // =====================================================
        // ИКОНКА КЕЙСА
        // =====================================================
        if (caseIcon != null)
        {
            if (data != null && data.caseIcon != null)
            {
                caseIcon.sprite = data.caseIcon;
                caseIcon.enabled = true;
                caseIcon.preserveAspect = true;
            }
            else
            {
                caseIcon.sprite = null;
                caseIcon.enabled = false;
                Debug.LogWarning($"[CaseSlotButton] У CaseData '{data?.caseName}' нет caseIcon!");
            }
        }

        // =====================================================
        // НАЗВАНИЕ
        // =====================================================
        if (caseNameText != null)
        {
            caseNameText.text = (data != null && !string.IsNullOrEmpty(data.caseName))
                ? data.caseName
                : "Кейс";
        }

        // =====================================================
        // ЦЕНА
        // =====================================================
        if (priceText != null)
        {
            priceText.text = (data != null)
                ? data.price.ToString() + "$"
                : "?";
        }
    }

    public void OnClick()
    {
        if (caseIndex < 0) return;
        if (CaseShopManager.Instance == null) return;

        CaseShopManager.Instance.OpenCase(caseIndex);
    }

    private Color GetRarityColor(TurretRarity r)
    {
        switch (r)
        {
            case TurretRarity.Common: return commonColor;
            case TurretRarity.Rare: return rareColor;
            case TurretRarity.Epic: return epicColor;
            case TurretRarity.Legendary: return legendaryColor;
            default: return commonColor;
        }
    }
}