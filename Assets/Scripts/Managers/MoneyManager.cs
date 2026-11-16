using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    [Header("Money")]
    public int money = 200;

    [Header("UI")]
    public TextMeshProUGUI moneyText;

    [Header("Popup")]
    public GameObject moneyPopupPrefab;
    public Transform popupPoint;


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

    private void Start()
    {
        UpdateMoney();
    }


    // =========================================================
    // SPEND
    // =========================================================

    public bool SpendMoney(int amount)
    {
        if (amount <= 0)
            return true;

        Debug.Log(
            "СПИСАНИЕ ДЕНЕГ: " +
            amount
        );

        if (money < amount)
        {
            Debug.Log(
                "НЕДОСТАТОЧНО ДЕНЕГ! " +
                "Есть: " +
                money +
                ", нужно: " +
                amount
            );

            return false;
        }

        money -= amount;

        UpdateMoney();

        CreatePopup(
            "-" + amount + "₽",
            Color.red
        );

        return true;
    }


    // =========================================================
    // ADD
    // =========================================================

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        Debug.Log(
            "ДОБАВЛЕНИЕ ДЕНЕГ: " +
            amount
        );

        money += amount;

        UpdateMoney();

        CreatePopup(
            "+" + amount + "₽",
            Color.yellow
        );
    }


    // =========================================================
    // UI
    // =========================================================

    private void UpdateMoney()
    {
        if (moneyText != null)
        {
            moneyText.text =
                "$ " + money;
        }
    }


    // =========================================================
    // POPUP
    // =========================================================

    private void CreatePopup(
        string textValue,
        Color color
    )
    {
        if (moneyPopupPrefab == null)
            return;

        if (popupPoint == null)
            return;

        GameObject obj =
            Instantiate(
                moneyPopupPrefab,
                popupPoint.position,
                Quaternion.identity
            );

        MoneyPopup popup =
            obj.GetComponent<MoneyPopup>();

        if (popup != null)
        {
            popup.Show(
                textValue,
                color
            );
        }
    }
}