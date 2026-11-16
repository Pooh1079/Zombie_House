using UnityEngine;
using TMPro;

public class CoinsUI : MonoBehaviour
{
    [Header("Coins Text")]
    public TextMeshProUGUI coinsText;

    private void Start()
    {
        Refresh();
    }

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (coinsText == null)
            return;

        if (CoinManager.Instance == null)
        {
            coinsText.text = "Монеты: 0";
            return;
        }

        coinsText.text =
            "Монеты: " +
            CoinManager.Instance.GetCoins();
    }
}