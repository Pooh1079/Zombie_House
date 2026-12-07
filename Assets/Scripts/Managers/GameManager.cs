using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool gameEnded = false;

    [Header("Game Mode")]
    public bool storyMode = true;

    [Header("Zombie Statistics")]
    public int killedZombies = 0;
    public int aliveZombies = 0;
    public bool spawningFinished = false;

    [Header("Victory Reward")]
    [Min(0)] public int rewardCoins = 100;
    public TextMeshProUGUI rewardText;

    [Header("Win / Lose UI")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Build UI")]
    public GameObject buildButton;
    public GameObject buildPanel;

    [Header("Story UI")]
    public TextMeshProUGUI storyLevelText;

    private bool gameFinished = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        gameEnded = false;
        gameFinished = false;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        gameEnded = false;
        gameFinished = false;

        killedZombies = 0;
        aliveZombies = 0;
        spawningFinished = false;

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        UpdateStoryText();
        UpdateRewardText();

        Debug.Log("GAME MANAGER: сцена запущена.");
    }

    // =========================================================
    // ЗОМБИ
    // =========================================================
    public void ZombieSpawned()
    {
        if (gameFinished) return;

        aliveZombies++;

        Debug.Log($"GAME MANAGER: ZombieSpawned | Alive = {aliveZombies}");
    }

    public void ZombieKilled()
    {
        if (gameFinished) return;

        if (aliveZombies > 0) aliveZombies--;
        killedZombies++;

        if (WaveManager.Instance != null)
            WaveManager.Instance.killedThisWave++;

        Debug.Log($"GAME MANAGER: ZombieKilled | Killed = {killedZombies} | Alive = {aliveZombies}");

        if (WaveManager.Instance != null)
            WaveManager.Instance.CheckSkipThreshold();

        CheckWaveOrGameFinished();
    }

    public void ZombieDead()
    {
        ZombieKilled();
    }

    // =========================================================
    // ВСЕ СПАВНЕРЫ ЗАКОНЧИЛИ
    // =========================================================
    public void SpawningFinished()
    {
        if (gameFinished) return;

        spawningFinished = true;

        Debug.Log("GAME MANAGER: spawningFinished = TRUE");

        CheckWaveOrGameFinished();
    }

    // =========================================================
    // ПРОВЕРКА КОНЦА ВОЛНЫ / ИГРЫ
    // =========================================================
    private void CheckWaveOrGameFinished()
    {
        if (gameFinished) return;
        if (!spawningFinished) return;
        if (aliveZombies > 0) return;

        Debug.Log("GAME MANAGER: все зомби текущей волны уничтожены.");

        if (WaveManager.Instance != null)
        {
            int currentWave = WaveManager.Instance.currentWave;
            int maxWaves = WaveManager.Instance.maxWaves;

            if (currentWave >= maxWaves)
            {
                spawningFinished = false;
                WinGame();
                return;
            }

            spawningFinished = false;
            WaveManager.Instance.WaveCompleted();
            return;
        }

        spawningFinished = false;
        WinGame();
    }

    // =========================================================
    // ПОБЕДА
    // =========================================================
    public void WinGame()
    {
        if (gameFinished) return;

        gameFinished = true;
        gameEnded = true;

        Time.timeScale = 0f;

        GiveVictoryReward();

        if (buildButton != null) buildButton.SetActive(false);
        if (buildPanel != null) buildPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);

        if (storyMode && StoryProgressManager.Instance != null)
            StoryProgressManager.Instance.CompleteCurrentLevel();

        if (GloryManager.Instance != null)
            GloryManager.Instance.AddXP(GloryManager.Instance.xpPerWin);

        // ✅ НОВОЕ: повышаем уровень World (только если мы в режиме World)
        if (WorldManager.Instance != null)
        {
            WorldManager.Instance.IncrementWorldLevel();
            Debug.Log($"[WORLD] Уровень повышен до: {WorldManager.Instance.GetWorldLevel()}");
        }

        Debug.Log("=================================");
        Debug.Log("ПОБЕДА!");
        Debug.Log("=================================");
    }

    private void GiveVictoryReward()
    {
        int reward = Mathf.Max(0, rewardCoins);

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(reward);
            Debug.Log($"GAME MANAGER: +{reward} монет.");
        }

        UpdateRewardText();
    }

    private void UpdateRewardText()
    {
        if (rewardText == null) return;
        rewardText.text = "Награда: +" + rewardCoins + " монет";
    }

    private void UpdateStoryText()
    {
        if (storyLevelText == null) return;

        if (StoryProgressManager.Instance == null)
        {
            storyLevelText.text = "Уровень: 1/10";
            return;
        }

        int level = StoryProgressManager.Instance.GetCurrentLevel();
        bool completed = StoryProgressManager.Instance.IsStoryCompleted();

        storyLevelText.text = completed
            ? "История пройдена"
            : "Уровень: " + level + "/10";
    }

    // =========================================================
    // ПОРАЖЕНИЕ
    // =========================================================
    public void LoseGame()
    {
        if (gameFinished) return;

        gameFinished = true;
        gameEnded = true;

        Time.timeScale = 0f;

        if (buildButton != null) buildButton.SetActive(false);
        if (buildPanel != null) buildPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);

        if (GloryManager.Instance != null)
            GloryManager.Instance.RemoveXP(GloryManager.Instance.xpPerLoss);

        Debug.Log("GAME MANAGER: ПОРАЖЕНИЕ!");
    }

    // =========================================================
    // НАВИГАЦИЯ
    // =========================================================
    public void NextLevel()
    {
        gameEnded = false;
        Time.timeScale = 1f;

        int nextLevel = 1;

        if (StoryProgressManager.Instance != null)
            nextLevel = StoryProgressManager.Instance.GetCurrentLevel();

        nextLevel = Mathf.Clamp(nextLevel, 1, 10);

        SceneManager.LoadScene("Battleground" + nextLevel);
    }

    public void RestartLevel()
    {
        gameEnded = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        gameEnded = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}