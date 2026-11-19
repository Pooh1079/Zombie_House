using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseShopManager : MonoBehaviour
{
    public static CaseShopManager Instance;

    [Header("Cases")]
    public CaseData[] cases;

    [Header("Slots")]
    public CaseSlotManager slotManager;

    [Header("Money UI (в магазине)")]
    [Tooltip("Текст с количеством монет в магазине")]
    public TextMeshProUGUI coinsText;

    [Header("Purchase Dialog")]
    [Tooltip("Префаб или объект диалога подтверждения. Если null — создастся автоматически.")]
    public CasePurchaseDialog purchaseDialog;

    private bool caseOpening;
    private int currentCaseIndex = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        CaseShopManager existing = FindFirstObjectByType<CaseShopManager>();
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

        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        UpdateCoinsUI();
    }

    public void UpdateCoinsUI()
    {
        if (coinsText == null) return;

        int coins = (CoinManager.Instance != null)
            ? CoinManager.Instance.GetCoins()
            : 0;

        coinsText.text = coins.ToString();
    }

    public void OpenCase1() { OpenCase(0); }
    public void OpenCase2() { OpenCase(1); }
    public void OpenCase3() { OpenCase(2); }
    public void OpenCase4() { OpenCase(3); }

    /// <summary>
    /// При клике на кейс — НЕ открываем, а показываем диалог подтверждения.
    /// </summary>
    public void OpenCase(int caseIndex)
    {
        if (caseOpening) return;

        if (cases == null || cases.Length == 0)
        {
            Debug.LogWarning("[CASE] cases пуст!");
            return;
        }

        if (caseIndex < 0 || caseIndex >= cases.Length)
        {
            Debug.LogWarning($"[CASE] caseIndex {caseIndex} вне диапазона (0..{cases.Length - 1})");
            return;
        }

        CaseData currentCase = cases[caseIndex];
        if (currentCase == null)
        {
            Debug.LogWarning($"[CASE] cases[{caseIndex}] = null!");
            return;
        }

        // Бесплатный кейс (FREE MODE) — покупать не надо, сразу кладём в инвентарь
        bool isFree = false;

        if (slotManager != null && slotManager.slots != null)
        {
            foreach (CaseSlot slot in slotManager.slots)
            {
                if (slot == null) continue;
                if (slot.IsFreeModeForCase(caseIndex)) { isFree = true; break; }
            }
        }

        if (isFree)
        {
            ConfirmPurchase(currentCase, caseIndex, 0);
            return;
        }

        // Показываем диалог
        EnsureDialog();

        if (purchaseDialog == null)
        {
            Debug.LogError("[CASE] Не удалось создать диалог покупки!");
            return;
        }

        caseOpening = true;
        currentCaseIndex = caseIndex;

        purchaseDialog.Show(
            currentCase,
            onYes: () =>
            {
                caseOpening = false;
                ConfirmPurchase(currentCase, caseIndex, currentCase.price);
            },
            onNo: () =>
            {
                caseOpening = false;
                currentCaseIndex = -1;
                Debug.Log("[CASE] Покупка отменена.");
            }
        );
    }

    /// <summary>
    /// Вызывается после подтверждения (или для бесплатного кейса).
    /// Списывает деньги и кладёт кейс в StorageManager.
    /// </summary>
    private void ConfirmPurchase(CaseData currentCase, int caseIndex, int price)
    {
        if (price > 0)
        {
            if (CoinManager.Instance == null)
            {
                Debug.LogWarning("[CASE] CoinManager.Instance = null, не могу списать деньги!");
                return;
            }

            bool bought = CoinManager.Instance.TrySpendCoins(price);
            if (!bought)
            {
                Debug.Log($"[CASE] Не хватает денег. Цена: {price}, есть: {CoinManager.Instance.GetCoins()}");
                return;
            }

            UpdateCoinsUI();
        }

        // Кладём кейс в инвентарь (StorageManager)
        if (StorageManager.Instance != null)
        {
            StorageManager.Instance.AddCase(currentCase, 1);
            Debug.Log($"[CASE] Кейс '{currentCase.caseName}' добавлен в инвентарь.");
        }
        else
        {
            Debug.LogError("[CASE] StorageManager.Instance = null! Кейс не добавлен.");
        }

        // Уведомляем слоты (для FREE MODE счётчика)
        if (slotManager != null)
            slotManager.NotifyCaseOpened(caseIndex);

        currentCaseIndex = -1;
    }

    private void EnsureDialog()
    {
        if (purchaseDialog != null) return;

        purchaseDialog = FindFirstObjectByType<CasePurchaseDialog>();

        if (purchaseDialog == null)
        {
            GameObject go = new GameObject("CasePurchaseDialog");
            purchaseDialog = go.AddComponent<CasePurchaseDialog>();
            purchaseDialog.BuildUI();
        }
    }
}