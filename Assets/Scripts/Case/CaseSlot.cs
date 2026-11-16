using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseSlot : MonoBehaviour
{
    [Header("UI")]
    public Image backgroundImage;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI priceText;
    public GameObject emptyVisual;
    public TextMeshProUGUI caseNameText;
    public Transform buttonSpawnPoint;

    [Header("Rarity Colors (фон слота)")]
    public Color commonColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color rareColor = new Color(0.2f, 0.4f, 1f, 1f);
    public Color epicColor = new Color(0.6f, 0.2f, 0.9f, 1f);
    public Color legendaryColor = new Color(1f, 0.8f, 0.1f, 1f);

    [HideInInspector] public int slotIndex;

    public int CaseIndex => caseIndex;

    private SlotState state;
    private long endUnixTime;
    private int caseIndex = -1;
    private TurretRarity rarity;

    private CaseSlotManager manager;
    private bool initialized = false;
    private GameObject spawnedButton;

    // =========================================================
    // FREE CASES
    // =========================================================
    private bool isFreeMode = false;
    private int freeCount = 0;

    private SlotState prevState;
    private long prevEndUnixTime;
    private int prevCaseIndex = -1;
    private TurretRarity prevRarity;

    // =========================================================
    // INIT
    // =========================================================
    public void Init(CaseSlotManager mgr, int index)
    {
        manager = mgr;
        slotIndex = index;

        Debug.Log($"Slot {slotIndex}: Init начат");

        Load();
        initialized = true;
    }

    // =========================================================
    // SAVE / LOAD
    // =========================================================
    private string Key(string name) => "Slot" + slotIndex + "_" + name;

    private void Save()
    {
        PlayerPrefs.SetInt(Key("State"), (int)state);
        PlayerPrefs.SetString(Key("EndTime"), endUnixTime.ToString());
        PlayerPrefs.SetInt(Key("CaseIndex"), caseIndex);
        PlayerPrefs.SetInt(Key("Rarity"), (int)rarity);

        PlayerPrefs.SetInt(Key("FreeMode"), isFreeMode ? 1 : 0);
        PlayerPrefs.SetInt(Key("FreeCount"), freeCount);
        PlayerPrefs.SetInt(Key("PrevState"), (int)prevState);
        PlayerPrefs.SetString(Key("PrevEndTime"), prevEndUnixTime.ToString());
        PlayerPrefs.SetInt(Key("PrevCaseIndex"), prevCaseIndex);
        PlayerPrefs.SetInt(Key("PrevRarity"), (int)prevRarity);

        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(Key("State")))
        {
            Debug.Log($"Slot {slotIndex}: сохранений нет → спавним кейс");
            SpawnCase();
            return;
        }

        state = (SlotState)PlayerPrefs.GetInt(Key("State"), 0);
        long.TryParse(PlayerPrefs.GetString(Key("EndTime"), "0"), out endUnixTime);
        caseIndex = PlayerPrefs.GetInt(Key("CaseIndex"), -1);
        rarity = (TurretRarity)PlayerPrefs.GetInt(Key("Rarity"), 0);

        isFreeMode = PlayerPrefs.GetInt(Key("FreeMode"), 0) == 1;
        freeCount = PlayerPrefs.GetInt(Key("FreeCount"), 0);
        prevState = (SlotState)PlayerPrefs.GetInt(Key("PrevState"), 0);
        long.TryParse(PlayerPrefs.GetString(Key("PrevEndTime"), "0"), out prevEndUnixTime);
        prevCaseIndex = PlayerPrefs.GetInt(Key("PrevCaseIndex"), -1);
        prevRarity = (TurretRarity)PlayerPrefs.GetInt(Key("PrevRarity"), 0);

        Debug.Log($"Slot {slotIndex}: загружено state={state}, caseIndex={caseIndex}, free={isFreeMode}, count={freeCount}");

        if (isFreeMode && freeCount > 0)
        {
            SpawnButton();
            RefreshUI();
            return;
        }

        int safety = 100;
        while (GetRemainingSeconds() <= 0 && safety > 0)
        {
            safety--;
            SpawnCase();
        }

        if (caseIndex >= 0)
            SpawnButton();

        RefreshUI();
    }

    // =========================================================
    // LOGIC
    // =========================================================
    private void SpawnCase()
    {
        if (manager == null)
        {
            Debug.LogError($"Slot {slotIndex}: manager == null!");
            return;
        }

        if (isFreeMode) return;

        state = SlotState.Occupied;
        endUnixTime = NowUnix() + (long)manager.GetRandomLifeMinutes() * 60L;

        rarity = manager.RollRarity();
        caseIndex = manager.GetRandomCaseIndexByRarity(rarity);

        // ФИКС: если rarity был Legendary, но кейс заменён на Epic — синхронизируем
        if (rarity == TurretRarity.Legendary && caseIndex == manager.epicCaseIndex)
            rarity = TurretRarity.Epic;

        SpawnButton();
        Save();
        RefreshUI();
    }

    // =========================================================
    // FREE MODE
    // =========================================================
    public void StartFreeCases(int newCaseIndex, int amount, CaseData data)
    {
        if (amount <= 0) return;

        if (isFreeMode)
        {
            freeCount += amount;
            SpawnButton();
            Save();
            RefreshUI();
            return;
        }

        prevState = state;
        prevEndUnixTime = endUnixTime;
        prevCaseIndex = caseIndex;
        prevRarity = rarity;

        isFreeMode = true;
        freeCount = amount;

        caseIndex = newCaseIndex;
        rarity = GetRarityForCase(newCaseIndex);
        endUnixTime = long.MaxValue;

        SpawnButton();
        Save();
        RefreshUI();

        Debug.Log($"Slot {slotIndex}: FREE MODE — {freeCount} кейсов {data?.caseName}");
    }

    private TurretRarity GetRarityForCase(int idx)
    {
        if (manager == null) return TurretRarity.Common;

        if (idx == manager.commonCaseIndex) return TurretRarity.Common;
        if (idx == manager.rareCaseIndex) return TurretRarity.Rare;
        if (idx == manager.epicCaseIndex) return TurretRarity.Epic;
        if (idx == manager.legendaryCaseIndex) return TurretRarity.Legendary;

        return TurretRarity.Common;
    }

    // =========================================================
    // ПРОВЕРКА ДЛЯ CaseShopManager
    // =========================================================
    public bool IsFreeModeForCase(int targetCaseIndex)
    {
        return isFreeMode && caseIndex == targetCaseIndex && freeCount > 0;
    }

    // =========================================================
    // SPAWN / DESTROY BUTTON
    // =========================================================
    private void SpawnButton()
    {
        DestroyButton();

        if (manager == null) return;

        GameObject prefab = manager.GetButtonPrefab(rarity);
        if (prefab == null)
        {
            Debug.LogError($"Slot {slotIndex}: prefab для {rarity} не назначен!");
            return;
        }

        if (buttonSpawnPoint == null)
        {
            Debug.LogError($"Slot {slotIndex}: buttonSpawnPoint не назначен!");
            return;
        }

        spawnedButton = Instantiate(prefab, buttonSpawnPoint);

        RectTransform rt = spawnedButton.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
        }

        CaseSlotButton btn = spawnedButton.GetComponent<CaseSlotButton>();
        if (btn == null)
            btn = spawnedButton.GetComponentInChildren<CaseSlotButton>(true);

        if (btn == null)
        {
            btn = spawnedButton.AddComponent<CaseSlotButton>();

            Image[] images = spawnedButton.GetComponentsInChildren<Image>(true);
            if (images.Length > 0 && btn.caseIcon == null)
                btn.caseIcon = images[images.Length - 1];

            TextMeshProUGUI[] texts = spawnedButton.GetComponentsInChildren<TextMeshProUGUI>(true);
            if (texts.Length > 0 && btn.caseNameText == null)
                btn.caseNameText = texts[0];
        }

        Button unityButton = spawnedButton.GetComponent<Button>();
        if (unityButton == null)
            unityButton = spawnedButton.GetComponentInChildren<Button>(true);

        if (unityButton != null)
        {
            unityButton.onClick.RemoveAllListeners();
            CaseSlotButton finalBtn = btn;
            unityButton.onClick.AddListener(() => finalBtn.OnClick());
        }

        CaseData data = manager.GetCaseData(caseIndex);
        btn.Setup(caseIndex, data, rarity);
    }

    private void DestroyButton()
    {
        if (spawnedButton != null)
        {
            Destroy(spawnedButton);
            spawnedButton = null;
        }
    }

    // =========================================================
    // UI
    // =========================================================
    private void RefreshUI()
    {
        if (emptyVisual != null) emptyVisual.SetActive(true);

        if (backgroundImage != null)
            backgroundImage.color = GetRarityColor(rarity);

        CaseData data = (manager != null) ? manager.GetCaseData(caseIndex) : null;

        if (priceText != null)
        {
            if (isFreeMode)
                priceText.text = "FREE x" + freeCount;
            else
                priceText.text = (data != null) ? data.price.ToString() : "0";
        }

        if (caseNameText != null)
        {
            if (isFreeMode)
                caseNameText.text = (data != null) ? data.caseName + " (FREE)" : "FREE";
            else
                caseNameText.text = (data != null) ? data.caseName : "";
        }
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

    // =========================================================
    // UPDATE
    // =========================================================
    private void Update()
    {
        if (!initialized) return;
        if (manager == null) return;

        if (isFreeMode)
        {
            if (timerText != null)
                timerText.text = "FREE x" + freeCount;

            return;
        }

        long remaining = GetRemainingSeconds();

        if (remaining <= 0)
        {
            SpawnCase();
            return;
        }

        if (timerText != null)
        {
            TimeSpan t = TimeSpan.FromSeconds(remaining);
            if (t.TotalHours >= 1)
                timerText.text = string.Format("{0:00}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);
            else
                timerText.text = string.Format("{0:00}:{1:00}", t.Minutes, t.Seconds);
        }
    }

    // =========================================================
    // OPEN CALLBACK
    // =========================================================
    public void OnCaseOpened(int openedCaseIndex)
    {
        if (!isFreeMode) return;
        if (openedCaseIndex != caseIndex) return;

        freeCount--;

        Debug.Log($"Slot {slotIndex}: FREE — открыт, осталось {freeCount}");

        if (freeCount <= 0)
        {
            isFreeMode = false;
            freeCount = 0;

            state = prevState;
            endUnixTime = prevEndUnixTime;
            caseIndex = prevCaseIndex;
            rarity = prevRarity;

            Debug.Log($"Slot {slotIndex}: FREE MODE END — восстанавливаю кейс {caseIndex}");

            if (caseIndex < 0 || GetRemainingSeconds() <= 0)
                SpawnCase();
            else
                SpawnButton();

            Save();
            RefreshUI();
        }
        else
        {
            SpawnButton();
            Save();
            RefreshUI();
        }
    }

    private long NowUnix() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    private long GetRemainingSeconds() => endUnixTime - NowUnix();
}