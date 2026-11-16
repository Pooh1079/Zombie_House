using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private const string COINS_KEY =
        "PLAYER_COINS_V1";

    [Header("Starting Coins")]
    [Min(0)]
    public int startingCoins = 0;

    public int Coins
    {
        get;
        private set;
    }

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadCoins();
    }

    // =========================================================
    // LOAD
    // =========================================================

    private void LoadCoins()
    {
        Coins =
            PlayerPrefs.GetInt(
                COINS_KEY,
                startingCoins
            );

        Coins = Mathf.Max(
            0,
            Coins
        );

        Debug.Log(
            "COINS: загружено = " +
            Coins
        );
    }

    // =========================================================
    // ADD
    // =========================================================

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        Coins += amount;

        SaveCoins();

        Debug.Log(
            "COINS: +" +
            amount +
            " | ВСЕГО = " +
            Coins
        );
    }

    // =========================================================
    // SPEND
    // =========================================================

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0)
            return false;

        if (Coins < amount)
        {
            Debug.Log(
                "COINS: недостаточно денег. " +
                "Есть: " +
                Coins +
                " | Нужно: " +
                amount
            );

            return false;
        }

        Coins -= amount;

        SaveCoins();

        Debug.Log(
            "COINS: -" +
            amount +
            " | ВСЕГО = " +
            Coins
        );

        return true;
    }

    // =========================================================
    // GET
    // =========================================================

    public int GetCoins()
    {
        return Coins;
    }

    // =========================================================
    // SAVE
    // =========================================================

    private void SaveCoins()
    {
        PlayerPrefs.SetInt(
            COINS_KEY,
            Coins
        );

        PlayerPrefs.Save();
    }

    // =========================================================
    // RESET
    // =========================================================

    public void ResetCoins()
    {
        Coins =
            Mathf.Max(
                0,
                startingCoins
            );

        SaveCoins();

        Debug.Log(
            "COINS: сброшено → " +
            Coins
        );
    }
}