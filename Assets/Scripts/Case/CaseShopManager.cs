using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseShopManager : MonoBehaviour
{
    public static CaseShopManager Instance;

    [Header("Cases")]
    public CaseData[] cases;

    [Header("Result UI")]
    public GameObject resultRoot;
    public Image resultImage;
    public TextMeshProUGUI resultNameText;
    public Button closeButton;

    [Header("Slots")]
    public CaseSlotManager slotManager;

    private CaseData currentCase;
    private CaseReward selectedReward;
    private bool selectedNone;
    private bool caseOpening;
    private int currentCaseIndex = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        CaseShopManager existing = FindObjectOfType<CaseShopManager>();
        if (existing != null) return;

        GameObject gm = new GameObject("CaseShopManager (auto)");
        gm.AddComponent<CaseShopManager>();
        Debug.Log("[CASE] Bootstrap создал CaseShopManager.");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);  // ⚠️ ЖИВЁТ МЕЖДУ СЦЕНАМИ
    }

    private void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseCase);
        }

        if (resultRoot != null)
            resultRoot.SetActive(false);
    }

    public void OpenCase1() { OpenCase(0); }
    public void OpenCase2() { OpenCase(1); }
    public void OpenCase3() { OpenCase(2); }
    public void OpenCase4() { OpenCase(3); }

    public void OpenCase(int caseIndex)
    {
        if (caseOpening) return;

        if (cases == null || cases.Length == 0) return;
        if (caseIndex < 0 || caseIndex >= cases.Length) return;

        currentCase = cases[caseIndex];
        if (currentCase == null) return;

        bool isFree = false;

        if (slotManager != null && slotManager.slots != null)
        {
            foreach (CaseSlot slot in slotManager.slots)
            {
                if (slot == null) continue;
                if (slot.IsFreeModeForCase(caseIndex)) { isFree = true; break; }
            }
        }

        if (!isFree)
        {
            if (CoinManager.Instance == null) return;

            bool bought = CoinManager.Instance.TrySpendCoins(currentCase.price);
            if (!bought) return;
        }

        RollReward();

        caseOpening = true;
        currentCaseIndex = caseIndex;

        ShowResult();

        if (slotManager != null)
            slotManager.NotifyCaseOpened(caseIndex);
    }

    private void RollReward()
    {
        selectedReward = null;
        selectedNone = false;

        if (currentCase == null) { selectedNone = true; return; }

        float totalChance = Mathf.Max(0f, currentCase.noneChance);

        if (currentCase.rewards != null)
        {
            foreach (CaseReward reward in currentCase.rewards)
            {
                if (reward == null || reward.turret == null) continue;
                if (reward.chance <= 0f) continue;
                totalChance += reward.chance;
            }
        }

        if (totalChance <= 0f) { selectedNone = true; return; }

        float roll = Random.Range(0f, totalChance);
        float cur = 0f;

        cur += Mathf.Max(0f, currentCase.noneChance);
        if (roll < cur) { selectedNone = true; return; }

        if (currentCase.rewards != null)
        {
            foreach (CaseReward reward in currentCase.rewards)
            {
                if (reward == null || reward.turret == null) continue;
                if (reward.chance <= 0f) continue;

                cur += reward.chance;
                if (roll < cur) { selectedReward = reward; return; }
            }
        }

        selectedNone = true;
    }

    private void ShowResult()
    {
        if (resultRoot != null) resultRoot.SetActive(true);

        if (selectedNone || selectedReward == null || selectedReward.turret == null)
        {
            if (resultImage != null) resultImage.sprite = null;
            if (resultNameText != null) resultNameText.text = "Ничего не выпало";
            return;
        }

        TurretData turret = selectedReward.turret;

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.UnlockTurret(turret);

        if (resultImage != null) resultImage.sprite = turret.icon;
        if (resultNameText != null) resultNameText.text = turret.turretName;
    }

    public void CloseCase()
    {
        caseOpening = false;
        currentCaseIndex = -1;

        if (resultRoot != null)
            resultRoot.SetActive(false);
    }
}