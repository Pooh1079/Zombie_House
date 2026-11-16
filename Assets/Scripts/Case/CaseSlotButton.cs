using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseSlotButton : MonoBehaviour
{
    [Header("UI")]
    public Image buttonBackground;
    public Image caseIcon;
    public TextMeshProUGUI caseNameText;

    [Header("Rarity Colors")]
    public Color commonColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color rareColor = new Color(0.2f, 0.4f, 1f, 1f);
    public Color epicColor = new Color(0.6f, 0.2f, 0.9f, 1f);
    public Color legendaryColor = new Color(1f, 0.8f, 0.1f, 1f);

    private int caseIndex = -1;

    public void Setup(int index, CaseData data, TurretRarity rarity)
    {
        caseIndex = index;

        if (buttonBackground != null)
            buttonBackground.color = GetRarityColor(rarity);

        if (caseIcon != null && data != null)
            caseIcon.sprite = data.caseIcon;

        if (caseNameText != null && data != null)
            caseNameText.text = data.caseName;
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