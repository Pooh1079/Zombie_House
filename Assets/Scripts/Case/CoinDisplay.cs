using UnityEngine;
using TMPro;

/// <summary>
/// Вешается на TextMeshProUGUI, который показывает количество монет.
/// Автоматически обновляется при изменении CoinManager.Coins.
/// Работает в любой сцене (и в меню, и в магазине).
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinDisplay : MonoBehaviour
{
    [Tooltip("Добавлять '$' в конце?")]
    public bool addDollarSign = false;

    [Tooltip("Формат: например, {0} или {0:N0} (с разделителями тысяч)")]
    public string format = "{0}";

    private TextMeshProUGUI text;
    private int lastCoins = -1;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        // Простая проверка каждые несколько кадров — надёжнее, чем события,
        // т.к. CoinManager не имеет OnCoinsChanged.
        if (CoinManager.Instance == null) return;

        int current = CoinManager.Instance.GetCoins();
        if (current != lastCoins)
            Refresh();
    }

    public void Refresh()
    {
        if (text == null) text = GetComponent<TextMeshProUGUI>();
        if (text == null) return;

        int coins = (CoinManager.Instance != null)
            ? CoinManager.Instance.GetCoins()
            : 0;

        lastCoins = coins;

        string s = string.Format(format, coins);
        if (addDollarSign) s += "$";

        text.text = s;
    }
}