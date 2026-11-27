using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class EndlessZombieData
{
    [Header("Zombie")]
    public GameObject zombiePrefab;

    [Header("Unlock")]
    [Min(1)]
    public int unlockWave = 1;

    [Header("Spawn Weight")]
    [Min(0f)]
    public float weight = 1f;
}

public class EndlessManager : MonoBehaviour
{
    public static EndlessManager Instance;

    [Header("Spawners")]
    public List<ZombieSpawner> spawners = new List<ZombieSpawner>();

    [Header("Late Game Spawners (с 30 волны)")]
    public List<ZombieSpawner> lateGameSpawners = new List<ZombieSpawner>();

    [Header("Zombie Types")]
    public List<EndlessZombieData> zombieTypes = new List<EndlessZombieData>();

    [Header("Wave Settings")]
    public int currentWave = 1;
    [Min(1)] public int startingZombies = 5;
    [Min(0)] public int zombiesAddedPerWave = 2;
    [Min(0f)] public float delayBetweenSpawns = 0.8f;

    [Header("Spread Progression")]
    public int spreadLevel0Until = 5;
    public int spreadLevel1Until = 12;
    public int spreadLevel2Until = 16;

    [Header("XP per wave")]
    [Min(1)] public int xpPerWave = 1;

    [Header("Auto Skip (старый — сам жмёт 'Начать')")]
    public bool autoSkip = false;
    [Min(0f)] public float autoSkipDelay = 1f;

    [Header("Auto Skip UI")]
    public Image autoSkipImage;
    public Color autoSkipOnColor = Color.green;
    public Color autoSkipOffColor = Color.red;

    // =========================================================
    // НОВОЕ: ПАНЕЛЬ ПРОПУСКА ВОЛНЫ
    // =========================================================

    [Header("Skip Wave Panel")]
    public GameObject skipPanel;
    public TextMeshProUGUI skipText;
    public Button skipYesButton;
    public Button skipNoButton;

    [Header("Skip Settings")]
    [Tooltip("Доля убитых зомби, после которой появляется панель. 0.7 = 70%.")]
    [Range(0.1f, 1f)] public float skipThreshold = 0.7f;

    [Header("Endless Coins")]
    [Min(0)] public int coinsPerWave = 100;

    [Header("Reward UI")]
    public TextMeshProUGUI rewardText;

    [Header("UI")]
    public TextMeshProUGUI waveText;
    public Button startWaveButton;

    [Header("Endless Game Over")]
    public GameObject gameOverPanel;

    [Header("State")]
    public bool waveStarted = false;

    private bool spawning = false;
    private bool lateGameSpawnersActivated = false;

    private Coroutine spawnCoroutine;
    private Coroutine autoSkipCoroutine;
    private HashSet<GameObject> currentWaveZombies = new HashSet<GameObject>();

    // ✅ Новые счётчики для авто-скипа
    private int plannedThisWave = 0;
    private int killedThisWave = 0;
    private bool skipPanelShownThisWave = false;
    private bool skipConfirmedThisWave = false;

    // =========================================================
    // AWAKE
    // =========================================================
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (skipYesButton != null)
        {
            skipYesButton.onClick.RemoveAllListeners();
            skipYesButton.onClick.AddListener(OnSkipYes);
        }

        if (skipNoButton != null)
        {
            skipNoButton.onClick.RemoveAllListeners();
            skipNoButton.onClick.AddListener(OnSkipNo);
        }
    }

    // =========================================================
    // START
    // =========================================================
    private void Start()
    {
        Time.timeScale = 1f;

        currentWave = 1;
        waveStarted = false;
        spawning = false;
        lateGameSpawnersActivated = false;

        currentWaveZombies.Clear();
        plannedThisWave = 0;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (rewardText != null) rewardText.text = "";
        HideSkipPanel();

        foreach (ZombieSpawner spawner in lateGameSpawners)
        {
            if (spawner == null) continue;
            spawner.gameObject.SetActive(false);
        }

        UpdateWaveText();
        UpdateAutoSkipUI();
        ShowStartButton();

        Debug.Log("ENDLESS: готова первая волна.");
    }

    // =========================================================
    // UPDATE
    // =========================================================
    private void Update()
    {
        if (!waveStarted) return;

        RemoveDestroyedZombies();
        CheckSkipThreshold();
        CheckWaveFinished();
    }

    // =========================================================
    // START WAVE
    // =========================================================
    public void StartEndlessWave()
    {
        if (waveStarted) return;
        if (spawning) return;

        if (spawners == null || spawners.Count == 0)
        {
            Debug.LogError("ENDLESS: Spawners не назначены!");
            return;
        }

        if (zombieTypes == null || zombieTypes.Count == 0)
        {
            Debug.LogError("ENDLESS: Zombie Types не назначены!");
            return;
        }

        GameObject testZombie = GetRandomZombiePrefab();
        if (testZombie == null)
        {
            Debug.LogError("ENDLESS: на волне " + currentWave + " нет доступных зомби!");
            return;
        }

        currentWaveZombies.Clear();
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        waveStarted = true;
        spawning = true;

        HideStartButton();
        HideSkipPanel();
        UpdateWaveText();

        if (rewardText != null) rewardText.text = "";

        UpdateSpreadForWave();

        int zombieCount = startingZombies + ((currentWave - 1) * zombiesAddedPerWave);

        plannedThisWave = zombieCount;

        Debug.Log("=================================");
        Debug.Log("ENDLESS: НАЧАЛО ВОЛНЫ " + currentWave);
        Debug.Log("ENDLESS: количество зомби = " + zombieCount);
        Debug.Log("AUTO SKIP: " + autoSkip);
        Debug.Log("=================================");

        spawnCoroutine = StartCoroutine(SpawnWaveRoutine(zombieCount));
    }

    // =========================================================
    // SPREAD
    // =========================================================
    private void UpdateSpreadForWave()
    {
        int level;

        if (currentWave <= spreadLevel0Until) level = 0;
        else if (currentWave <= spreadLevel1Until) level = 1;
        else if (currentWave <= spreadLevel2Until) level = 2;
        else level = 3;

        foreach (ZombieSpawner spawner in ZombieSpawner.AllSpawners)
        {
            if (spawner != null)
                spawner.SetSpread(level);
        }

        Debug.Log($"ENDLESS: волна {currentWave} → spread = {level}");
    }

    // =========================================================
    // SPAWN ROUTINE
    // =========================================================
    private IEnumerator SpawnWaveRoutine(int zombieCount)
    {
        for (int i = 0; i < zombieCount; i++)
        {
            SpawnOneZombie();
            yield return new WaitForSeconds(delayBetweenSpawns);
        }

        spawning = false;
        spawnCoroutine = null;

        Debug.Log("ENDLESS: все зомби волны " + currentWave + " заспавнены.");
        CheckWaveFinished();
    }

    private void SpawnOneZombie()
    {
        List<ZombieSpawner> validSpawners = new List<ZombieSpawner>();

        foreach (ZombieSpawner spawner in spawners)
        {
            if (spawner != null && spawner.spawnPoint != null && spawner.gameObject.activeInHierarchy)
                validSpawners.Add(spawner);
        }

        if (validSpawners.Count == 0)
        {
            Debug.LogError("ENDLESS: нет рабочего Spawner!");
            return;
        }

        GameObject selectedZombiePrefab = GetRandomZombiePrefab();
        if (selectedZombiePrefab == null)
        {
            Debug.LogError("ENDLESS: не удалось выбрать зомби!");
            return;
        }

        ZombieSpawner selectedSpawner = validSpawners[Random.Range(0, validSpawners.Count)];

        Vector3 spawnPos = selectedSpawner.spawnPoint.position;

        float radius = 0f;
        if (selectedSpawner.spreadRadius != null &&
            selectedSpawner.spreadLevel >= 0 &&
            selectedSpawner.spreadLevel < selectedSpawner.spreadRadius.Length)
        {
            radius = selectedSpawner.spreadRadius[selectedSpawner.spreadLevel];
        }

        if (radius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            spawnPos += new Vector3(offset.x, offset.y, 0f);
        }

        GameObject zombieObject = Instantiate(selectedZombiePrefab, spawnPos, Quaternion.identity);

        if (zombieObject == null)
        {
            Debug.LogError("ENDLESS: Instantiate вернул null.");
            return;
        }

        currentWaveZombies.Add(zombieObject);
    }

    private void RemoveDestroyedZombies()
    {
        List<GameObject> destroyed = new List<GameObject>();

        foreach (GameObject zombie in currentWaveZombies)
            if (zombie == null) destroyed.Add(zombie);

        foreach (GameObject zombie in destroyed)
        {
            currentWaveZombies.Remove(zombie);
            killedThisWave++; // ✅ увеличиваем счётчик убийств
        }
    }

    // =========================================================
    // ПРОВЕРКА ПОРОГА 70%
    // =========================================================
    private void CheckSkipThreshold()
    {
        if (!waveStarted) return;
        if (skipPanelShownThisWave) return;
        if (skipConfirmedThisWave) return;
        if (plannedThisWave <= 0) return;

        int threshold = Mathf.FloorToInt(plannedThisWave * skipThreshold);

        if (killedThisWave < threshold) return;

        if (autoSkip)
        {
            Debug.Log("[ENDLESS] autoSkip=true → авто-пропуск волны.");
            SkipWave();
            return;
        }

        skipPanelShownThisWave = true;
        ShowSkipPanel();
    }

    private void ShowSkipPanel()
    {
        if (skipPanel == null) return;

        if (skipText != null)
            skipText.text = "Пропустить волну?";

        skipPanel.SetActive(true);
        Debug.Log("[ENDLESS] Панель пропуска показана.");
    }

    private void HideSkipPanel()
    {
        if (skipPanel == null) return;
        skipPanel.SetActive(false);
    }

    public void OnSkipYes()
    {
        skipConfirmedThisWave = true;
        HideSkipPanel();
        Debug.Log("[ENDLESS] Игрок нажал ДА — пропускаю волну.");
        SkipWave();
    }

    public void OnSkipNo()
    {
        HideSkipPanel();
        Debug.Log("[ENDLESS] Игрок нажал НЕТ — продолжаю волну.");
    }

    // =========================================================
    // ПРОПУСК ВОЛНЫ (зомби НЕ убиваем!)
    // =========================================================
    private void SkipWave()
    {
        if (!waveStarted) return;

        // Останавливаем спавн
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        spawning = false;
        waveStarted = false;
        skipConfirmedThisWave = true;

        Debug.Log("[ENDLESS] Волна пропущена (зомби остались на поле). Переход к следующей.");

        // Переходим к следующей волне (логика завершения)
        CompleteWave();
    }

    // =========================================================
    // CHECK WAVE
    // =========================================================
    private void CheckWaveFinished()
    {
        if (!waveStarted) return;
        if (spawning) return;

        RemoveDestroyedZombies();

        if (currentWaveZombies.Count > 0) return;

        CompleteWave();
    }

    private void CompleteWave()
    {
        int completedWave = currentWave;

        waveStarted = false;

        Debug.Log("=================================");
        Debug.Log("ENDLESS: ВОЛНА " + completedWave + " ПРОЙДЕНА!");
        Debug.Log("=================================");

        GiveWaveReward(completedWave);

        if (GloryManager.Instance != null)
            GloryManager.Instance.AddXP(xpPerWave);

        currentWave++;

        if (currentWave >= 30)
            ActivateLateGameSpawners();

        UpdateWaveText();
        HideSkipPanel();

        if (autoSkip)
        {
            HideStartButton();

            if (autoSkipCoroutine != null)
                StopCoroutine(autoSkipCoroutine);

            autoSkipCoroutine = StartCoroutine(StartNextWaveAfterDelay());
        }
        else
        {
            ShowStartButton();
        }
    }

    // =========================================================
    // +4 СПАВНЕРА
    // =========================================================
    private void ActivateLateGameSpawners()
    {
        if (lateGameSpawnersActivated) return;
        lateGameSpawnersActivated = true;

        Debug.Log("ENDLESS: активирую поздние спавнеры (30+)!");

        foreach (ZombieSpawner spawner in lateGameSpawners)
        {
            if (spawner == null) continue;

            spawner.gameObject.SetActive(true);

            if (!spawners.Contains(spawner))
                spawners.Add(spawner);

            Debug.Log($"ENDLESS: активирован спавнер {spawner.name}");
        }
    }

    // =========================================================
    // AUTO SKIP (старый — сам жмёт "Начать")
    // =========================================================
    private IEnumerator StartNextWaveAfterDelay()
    {
        yield return new WaitForSeconds(autoSkipDelay);

        autoSkipCoroutine = null;

        if (gameOverPanel != null && gameOverPanel.activeSelf)
            yield break;

        StartEndlessWave();
    }

    public void ToggleAutoSkip()
    {
        autoSkip = !autoSkip;
        UpdateAutoSkipUI();
        Debug.Log("ENDLESS: AUTO SKIP = " + autoSkip);
    }

    private void UpdateAutoSkipUI()
    {
        if (autoSkipImage != null)
            autoSkipImage.color = autoSkip ? autoSkipOnColor : autoSkipOffColor;
    }

    // =========================================================
    // RANDOM ZOMBIE
    // =========================================================
    private GameObject GetRandomZombiePrefab()
    {
        List<EndlessZombieData> available = new List<EndlessZombieData>();
        float totalWeight = 0f;

        foreach (EndlessZombieData zombieData in zombieTypes)
        {
            if (zombieData == null) continue;
            if (zombieData.zombiePrefab == null) continue;
            if (currentWave < zombieData.unlockWave) continue;
            if (zombieData.weight <= 0f) continue;

            available.Add(zombieData);
            totalWeight += zombieData.weight;
        }

        if (available.Count == 0) return null;

        float roll = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        foreach (EndlessZombieData zombieData in available)
        {
            currentWeight += zombieData.weight;
            if (roll <= currentWeight)
                return zombieData.zombiePrefab;
        }

        return available[available.Count - 1].zombiePrefab;
    }

    // =========================================================
    // REWARD
    // =========================================================
    private void GiveWaveReward(int completedWave)
    {
        int reward = Mathf.Max(0, coinsPerWave);
        if (reward <= 0) return;

        if (CoinManager.Instance == null)
        {
            Debug.LogError("ENDLESS: CoinManager НЕ НАЙДЕН!");

            if (rewardText != null)
                rewardText.text = "Награда: +" + reward + " монет";

            return;
        }

        CoinManager.Instance.AddCoins(reward);
        Debug.Log("ENDLESS: за волну " + completedWave + " выдано +" + reward + " монет.");

        if (rewardText != null)
            rewardText.text = "Волна пройдена! +" + reward + " монет";
    }

    // =========================================================
    // BUTTONS
    // =========================================================
    private void ShowStartButton()
    {
        if (startWaveButton == null)
        {
            Debug.LogError("ENDLESS: Start Wave Button не назначен!");
            return;
        }

        startWaveButton.gameObject.SetActive(true);
        startWaveButton.interactable = true;
    }

    private void HideStartButton()
    {
        if (startWaveButton == null) return;
        startWaveButton.gameObject.SetActive(false);
    }

    private void UpdateWaveText()
    {
        if (waveText == null) return;
        waveText.text = "Волна: " + currentWave;
    }

    // =========================================================
    // LOSE
    // =========================================================
    public void LoseGame()
    {
        Debug.Log("ENDLESS: ПОРАЖЕНИЕ!");

        waveStarted = false;
        spawning = false;

        if (spawnCoroutine != null) { StopCoroutine(spawnCoroutine); spawnCoroutine = null; }
        if (autoSkipCoroutine != null) { StopCoroutine(autoSkipCoroutine); autoSkipCoroutine = null; }

        StopAllCoroutines();
        Time.timeScale = 0f;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (startWaveButton != null) startWaveButton.gameObject.SetActive(false);
        HideSkipPanel();

        if (rewardText != null)
            rewardText.text = "Пройдено волн: " + Mathf.Max(0, currentWave - 1);
    }

    // =========================================================
    // RESTART / BACK
    // =========================================================
    public void RestartEndless()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void StopEndless()
    {
        if (spawnCoroutine != null) { StopCoroutine(spawnCoroutine); spawnCoroutine = null; }
        if (autoSkipCoroutine != null) { StopCoroutine(autoSkipCoroutine); autoSkipCoroutine = null; }

        StopAllCoroutines();

        spawning = false;
        waveStarted = false;

        currentWaveZombies.Clear();

        ShowStartButton();
        HideSkipPanel();
        Time.timeScale = 1f;

        Debug.Log("ENDLESS: режим остановлен.");
    }

    // =========================================================
    // GETTERS
    // =========================================================
    public int GetAliveZombies()
    {
        RemoveDestroyedZombies();
        return currentWaveZombies.Count;
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }
}