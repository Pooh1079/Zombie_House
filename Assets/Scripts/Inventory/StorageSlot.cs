using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StorageSlot : MonoBehaviour
{
    [Header("UI (создаётся автоматически)")]
    public Image backgroundImage;
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI amountText;
    public Button button;

    private StorageItem item;

    public void Setup(StorageItem storageItem)
    {
        item = storageItem;

        if (item == null || item.caseData == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        // Размер слота — 200×250
        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
            rt.sizeDelta = new Vector2(200f, 250f);

        // Иконка
        if (iconImage != null)
        {
            iconImage.sprite = item.caseData.caseIcon;
            iconImage.preserveAspect = true;
        }

        // Название
        if (nameText != null)
            nameText.text = item.caseData.caseName;

        // Количество
        if (amountText != null)
            amountText.text = "x" + item.amount;

        // Кнопка
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }

        Debug.Log($"STORAGE SLOT: {item.caseData.caseName} x{item.amount}");
    }

    private void OnClick()
    {
        if (item == null || item.caseData == null) return;

        if (StoragePanel.Instance != null)
            StoragePanel.Instance.OpenCase(item.caseData);
    }
}