using System.Collections;
using UnityEngine;

public class CaseSlotManager : MonoBehaviour
{
    public static CaseSlotManager Instance;

    [Header("Slots")]
    public CaseSlot[] slots;

    [Header("Shop")]
    public CaseShopManager shopManager;

    [Header("Button Prefabs")]
    public GameObject commonButtonPrefab;
    public GameObject rareButtonPrefab;
    public GameObject epicButtonPrefab;
    public GameObject legendaryButtonPrefab;

    [Header("Rarity Chances (percent)")]
    [Range(0f, 100f)] public float commonChance = 50f;
    [Range(0f, 100f)] public float rareChance = 30f;
    [Range(0f, 100f)] public float epicChance = 19f;
    [Range(0f, 100f)] public float legendaryChance = 1f;

    [Header("Appear Time")]
    public int appearMin = 15;
    public int appearMax = 45;

    [Header("Life Time")]
    public int lifeMin = 15;
    public int lifeMax = 45;

    [Header("Rarity -> Case Index Mapping")]
    public int commonCaseIndex = 0;
    public int rareCaseIndex = 1;
    public int epicCaseIndex = 2;
    public int legendaryCaseIndex = 3;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private IEnumerator Start()
    {
        yield return null;

        if (slots == null || slots.Length == 0) yield break;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
                slots[i].Init(this, i);
        }
    }

    public int GetRandomAppearMinutes()
    {
        int steps = (appearMax - appearMin) / 5 + 1;
        if (steps < 1) steps = 1;
        return appearMin + Random.Range(0, steps) * 5;
    }

    public int GetRandomLifeMinutes()
    {
        int steps = (lifeMax - lifeMin) / 5 + 1;
        if (steps < 1) steps = 1;
        return lifeMin + Random.Range(0, steps) * 5;
    }

    public TurretRarity RollRarity()
    {
        float total = commonChance + rareChance + epicChance + legendaryChance;
        if (total <= 0f) return TurretRarity.Common;

        float roll = Random.Range(0f, total);
        if (roll < commonChance) return TurretRarity.Common;
        roll -= commonChance;
        if (roll < rareChance) return TurretRarity.Rare;
        roll -= rareChance;
        if (roll < epicChance) return TurretRarity.Epic;
        return TurretRarity.Legendary;
    }

    public int GetRandomCaseIndexByRarity(TurretRarity r)
    {
        if (r == TurretRarity.Legendary)
        {
            if (GloryManager.Instance != null && !GloryManager.Instance.IsLegendaryUnlocked())
                r = TurretRarity.Epic;
        }

        switch (r)
        {
            case TurretRarity.Common: return commonCaseIndex;
            case TurretRarity.Rare: return rareCaseIndex;
            case TurretRarity.Epic: return epicCaseIndex;
            case TurretRarity.Legendary: return legendaryCaseIndex;
            default: return commonCaseIndex;
        }
    }

    public CaseData GetCaseData(int index)
    {
        if (shopManager == null) return null;
        if (shopManager.cases == null) return null;
        if (index < 0 || index >= shopManager.cases.Length) return null;
        return shopManager.cases[index];
    }

    public GameObject GetButtonPrefab(TurretRarity r)
    {
        switch (r)
        {
            case TurretRarity.Common: return commonButtonPrefab;
            case TurretRarity.Rare: return rareButtonPrefab;
            case TurretRarity.Epic: return epicButtonPrefab;
            case TurretRarity.Legendary: return legendaryButtonPrefab;
            default: return commonButtonPrefab;
        }
    }

    public void NotifyCaseOpened(int caseIndex)
    {
        if (slots == null) return;

        foreach (CaseSlot slot in slots)
        {
            if (slot == null) continue;
            slot.OnCaseOpened(caseIndex);
        }
    }
}