using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StoragePanel : MonoBehaviour
{
    public static StoragePanel Instance;

    [Header("Grid")]
    public Transform gridParent;

    [Header("Settings")]
    public int columns = 3;
    public int minSlots = 9;

    [Header("Slot Size")]
    public float slotWidth = 450f;
    public float slotHeight = 500f;
    public float spacingX = 30f;
    public float spacingY = 30f;
    public float paddingTop = 30f;
    public float paddingLeft = 50f;

    [Header("Colors")]
    public Color slotBgColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color emptyBgColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color amountColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Empty")]
    public GameObject emptyMessage;

    [Header("Result UI")]
    public GameObject resultRoot;
    public Image resultImage;
    public TextMeshProUGUI resultNameText;
    public Button resultCloseButton;

    private bool subscribed = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private IEnumerator Start()
    {
        int safety = 100;
        while (StorageManager.Instance == null && safety > 0)
        {
            safety--;
            yield return null;
        }

        if (resultRoot != null) resultRoot.SetActive(false);

        if (resultCloseButton != null)
        {
            resultCloseButton.onClick.RemoveAllListeners();
            resultCloseButton.onClick.AddListener(CloseResult);
        }

        if (StorageManager.Instance != null && !subscribed)
        {
            StorageManager.Instance.OnStorageChanged += Refresh;
            subscribed = true;
        }

        yield return null;
        Refresh();
    }

    private void OnDestroy()
    {
        if (subscribed && StorageManager.Instance != null)
        {
            StorageManager.Instance.OnStorageChanged -= Refresh;
            subscribed = false;
        }
    }

    public void Refresh()
    {
        if (gridParent == null) return;

        for (int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);

        List<StorageItem> items = StorageManager.Instance != null
            ? StorageManager.Instance.items
            : new List<StorageItem>();

        int totalSlots = Mathf.Max(items.Count, minSlots);
        int rows = Mathf.CeilToInt((float)totalSlots / columns);

        for (int i = 0; i < totalSlots; i++)
        {
            StorageItem item = (i < items.Count) ? items[i] : null;
            CreateSlot(item, i);
        }

        RectTransform contentRT = gridParent as RectTransform;
        if (contentRT != null)
        {
            float totalHeight = paddingTop * 2f
                + rows * slotHeight
                + (rows - 1) * spacingY;

            contentRT.sizeDelta = new Vector2(contentRT.sizeDelta.x, totalHeight);
        }

        if (emptyMessage != null)
            emptyMessage.SetActive(items.Count == 0);

        Debug.Log($"STORAGE PANEL: {totalSlots} слотов ({items.Count} с предметами)");
    }

    private void CreateSlot(StorageItem item, int index)
    {
        bool isEmpty = (item == null || item.caseData == null);

        int row = index / columns;
        int col = index % columns;

        GameObject slotGO = new GameObject($"Slot_{index}", typeof(RectTransform));
        slotGO.transform.SetParent(gridParent, false);

        RectTransform slotRT = slotGO.GetComponent<RectTransform>();
        slotRT.anchorMin = new Vector2(0f, 1f);
        slotRT.anchorMax = new Vector2(0f, 1f);
        slotRT.pivot = new Vector2(0f, 1f);

        slotRT.anchoredPosition = new Vector2(
            paddingLeft + col * (slotWidth + spacingX),
            -(paddingTop + row * (slotHeight + spacingY))
        );

        slotRT.sizeDelta = new Vector2(slotWidth, slotHeight);

        Image bg = slotGO.AddComponent<Image>();
        bg.color = isEmpty ? emptyBgColor : slotBgColor;
        bg.raycastTarget = !isEmpty;

        if (!isEmpty)
        {
            Button btn = slotGO.AddComponent<Button>();
            btn.targetGraphic = bg;

            CaseData caseData = item.caseData;
            btn.onClick.AddListener(() => OpenCase(caseData));
        }

        if (!isEmpty)
        {
            GameObject iconGO = new GameObject("Icon", typeof(RectTransform));
            iconGO.transform.SetParent(slotGO.transform, false);

            Image iconImg = iconGO.AddComponent<Image>();
            iconImg.raycastTarget = false;
            iconImg.preserveAspect = true;
            iconImg.sprite = item.caseData.caseIcon;

            RectTransform iconRT = iconGO.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0.5f, 1f);
            iconRT.anchorMax = new Vector2(0.5f, 1f);
            iconRT.pivot = new Vector2(0.5f, 1f);
            iconRT.anchoredPosition = new Vector2(0f, -30f);
            iconRT.sizeDelta = new Vector2(320f, 320f);
        }

        if (!isEmpty)
        {
            GameObject nameGO = new GameObject("Name", typeof(RectTransform));
            nameGO.transform.SetParent(slotGO.transform, false);

            TextMeshProUGUI nameTMP = nameGO.AddComponent<TextMeshProUGUI>();
            nameTMP.text = item.caseData.caseName;
            nameTMP.fontSize = 36;
            nameTMP.fontStyle = FontStyles.Bold;
            nameTMP.color = Color.white;
            nameTMP.alignment = TextAlignmentOptions.Center;
            nameTMP.raycastTarget = false;

            RectTransform nameRT = nameGO.GetComponent<RectTransform>();
            nameRT.anchorMin = new Vector2(0f, 0f);
            nameRT.anchorMax = new Vector2(1f, 0f);
            nameRT.pivot = new Vector2(0.5f, 0f);
            nameRT.anchoredPosition = new Vector2(0f, 90f);
            nameRT.sizeDelta = new Vector2(-40f, 60f);
        }

        if (!isEmpty)
        {
            GameObject amountGO = new GameObject("Amount", typeof(RectTransform));
            amountGO.transform.SetParent(slotGO.transform, false);

            TextMeshProUGUI amountTMP = amountGO.AddComponent<TextMeshProUGUI>();
            amountTMP.text = "x" + item.amount;
            amountTMP.fontSize = 48;
            amountTMP.fontStyle = FontStyles.Bold;
            amountTMP.color = amountColor;
            amountTMP.alignment = TextAlignmentOptions.BottomRight;
            amountTMP.raycastTarget = false;

            RectTransform amountRT = amountGO.GetComponent<RectTransform>();
            amountRT.anchorMin = new Vector2(1f, 0f);
            amountRT.anchorMax = new Vector2(1f, 0f);
            amountRT.pivot = new Vector2(1f, 0f);
            amountRT.anchoredPosition = new Vector2(-20f, 20f);
            amountRT.sizeDelta = new Vector2(150f, 70f);
        }
    }

    public void OpenCase(CaseData caseData)
    {
        if (caseData == null) return;

        int amount = StorageManager.Instance != null
            ? StorageManager.Instance.GetAmount(caseData)
            : 0;

        if (amount <= 0) return;

        if (StorageManager.Instance != null)
            StorageManager.Instance.RemoveCase(caseData, 1);

        CaseReward reward = RollRewardFromCase(caseData);
        ShowResult(reward);
    }

    private CaseReward RollRewardFromCase(CaseData caseData)
    {
        if (caseData == null) return null;

        float totalChance = Mathf.Max(0f, caseData.noneChance);

        if (caseData.rewards != null)
        {
            foreach (CaseReward reward in caseData.rewards)
            {
                if (reward == null || reward.turret == null) continue;
                if (reward.chance <= 0f) continue;
                totalChance += reward.chance;
            }
        }

        if (totalChance <= 0f) return null;

        float roll = Random.Range(0f, totalChance);
        float cur = 0f;

        cur += Mathf.Max(0f, caseData.noneChance);
        if (roll < cur) return null;

        if (caseData.rewards != null)
        {
            foreach (CaseReward reward in caseData.rewards)
            {
                if (reward == null || reward.turret == null) continue;
                if (reward.chance <= 0f) continue;

                cur += reward.chance;
                if (roll < cur) return reward;
            }
        }

        return null;
    }

    private void ShowResult(CaseReward reward)
    {
        if (resultRoot != null)
            resultRoot.SetActive(true);

        if (reward == null || reward.turret == null)
        {
            if (resultImage != null) resultImage.sprite = null;
            if (resultNameText != null) resultNameText.text = "Ничего не выпало";
            return;
        }

        TurretData turret = reward.turret;

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.UnlockTurret(turret);

        if (resultImage != null)
            resultImage.sprite = turret.icon;

        if (resultNameText != null)
            resultNameText.text = turret.turretName;
    }

    private void CloseResult()
    {
        if (resultRoot != null)
            resultRoot.SetActive(false);
    }
}