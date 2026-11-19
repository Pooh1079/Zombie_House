using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    // =========================================================
    // WAVES
    // =========================================================

    [Header("Waves")]
    [Min(1)]
    public int maxWaves = 5;

    [Min(1)]
    public int currentWave = 1;

    // =========================================================
    // UI
    // =========================================================

    [Header("UI")]
    public TextMeshProUGUI waveText;
    public Button startButton;

    // =========================================================
    // AUTO SKIP
    // =========================================================

    [Header("Auto Skip")]
    public bool autoSkip = false;
    public Image autoSkipImage;
    public Color onColor = Color.green;
    public Color offColor = Color.red;

    // =========================================================
    // ПАНЕЛЬ ПРОПУСКА ВОЛНЫ
    // =========================================================

    [Header("Skip Wave Panel (назначай в сцене)")]
    public GameObject skipPanel;
    public TextMeshProUGUI skipText;
    public Button skipYesButton;
    public Button skipNoButton;

    [Header("Skip Settings")]
    [Tooltip("Доля убитых зомби, после которой появляется панель. 0.7 = 70%.")]
    [Range(0.1f, 1f)]
    public float skipThreshold = 0.7f;

    // =========================================================
    // STATE
    // =========================================================

    public bool waveStarted = false;

    /// <summary>Сколько зомби убито ИМЕННО В ЭТОЙ ВОЛНЕ (сбрасывается в StartWave).</summary>
    public int killedThisWave = 0;

    private bool skipPanelShownThisWave = false;
    private bool skipConfirmedThisWave = false;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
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
        currentWave = 1;
        waveStarted = false;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        ZombieSpawner.ResetSpawnerState();

        UpdateWaveText();
        UpdateAutoSkip();
        ShowStartButton();
        HideSkipPanel();

        Debug.Log("WAVE MANAGER: готова волна 1.");
    }

    // =========================================================
    // START WAVE
    // =========================================================

    public void StartWave()
    {
        if (waveStarted) return;

        if (currentWave > maxWaves)
        {
            Debug.Log("WAVE MANAGER: все волны уже пройдены.");
            return;
        }

        waveStarted = true;

        HideStartButton();
        HideSkipPanel();

        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;
        killedThisWave = 0; // ✅ сброс счётчика убийств в волне

        ZombieSpawner.ResetSpawnerState();

        int planned = ZombieSpawner.CalculatePlannedForWave(currentWave - 1);
        ZombieSpawner.totalPlannedThisWave = planned;

        if (GameManager.Instance != null)
            GameManager.Instance.spawningFinished = false;

        Debug.Log("=================================");
        Debug.Log($"WAVE MANAGER: СТАРТ ВОЛНЫ {currentWave}/{maxWaves} | Запланировано зомби: {planned}");
        Debug.Log("=================================");

        foreach (ZombieSpawner spawner in ZombieSpawner.AllSpawners)
        {
            if (spawner != null)
                spawner.StartWave(currentWave - 1);
        }
    }

    // =========================================================
    // ПРОВЕРКА ПОРОГА 70%
    // Вызывается из GameManager.ZombieKilled()
    // =========================================================

    public void CheckSkipThreshold()
    {
        if (!waveStarted) return;
        if (skipPanelShownThisWave) return;
        if (skipConfirmedThisWave) return;

        int totalPlanned = ZombieSpawner.totalPlannedThisWave;
        if (totalPlanned <= 0) return;

        int threshold = Mathf.FloorToInt(totalPlanned * skipThreshold);

        Debug.Log($"[WAVE] CheckSkipThreshold: killedThisWave={killedThisWave}, threshold={threshold} (70% от {totalPlanned})");

        if (killedThisWave < threshold) return;

        if (autoSkip)
        {
            Debug.Log("[WAVE] autoSkip=true → авто-пропуск волны.");
            SkipWave();
            return;
        }

        skipPanelShownThisWave = true;
        ShowSkipPanel();
    }

    // =========================================================
    // ПАНЕЛЬ ПРОПУСКА
    // =========================================================

    private void ShowSkipPanel()
    {
        if (skipPanel == null) return;

        if (skipText != null)
            skipText.text = "Пропустить волну?";

        skipPanel.SetActive(true);
        Debug.Log("[WAVE] Панель пропуска показана.");
    }

    private void HideSkipPanel()
    {
        if (skipPanel == null) return;
        skipPanel.SetActive(false);
    }

    // =========================================================
    // КНОПКИ ПАНЕЛИ
    // =========================================================

    public void OnSkipYes()
    {
        skipConfirmedThisWave = true;
        HideSkipPanel();
        Debug.Log("[WAVE] Игрок нажал ДА — пропускаю волну.");
        SkipWave();
    }

    public void OnSkipNo()
    {
        HideSkipPanel();
        Debug.Log("[WAVE] Игрок нажал НЕТ — продолжаю волну.");
    }

    // =========================================================
    // ПРОПУСК ВОЛНЫ (ЗОМБИ НЕ УБИВАЮТСЯ!)
    // =========================================================

    private void SkipWave()
    {
        if (!waveStarted) return;

        // Останавливаем спавн всех спавнеров (новая волна начнётся с новыми зомби)
        foreach (ZombieSpawner spawner in ZombieSpawner.AllSpawners)
        {
            if (spawner != null)
                spawner.StopAllCoroutines();
        }

        // ❗ ЗОМБИ НЕ УБИВАЕМ — они остаются на поле, игрок их добивает.
        // aliveZombies в GameManager НЕ трогаем.

        waveStarted = false;
        skipConfirmedThisWave = true;

        Debug.Log("[WAVE] Волна пропущена (зомби остались на поле). Переход к следующей.");

        WaveCompleted();
    }

    // =========================================================
    // WAVE COMPLETED
    // =========================================================

    public void WaveCompleted()
    {
        if (!waveStarted && !skipConfirmedThisWave) return;

        waveStarted = false;
        skipConfirmedThisWave = false;

        HideSkipPanel();

        Debug.Log($"WAVE MANAGER: волна {currentWave} завершена.");

        if (currentWave >= maxWaves)
        {
            currentWave = maxWaves + 1;
            UpdateWaveText();
            Debug.Log("WAVE MANAGER: ВСЕ ВОЛНЫ ПРОЙДЕНЫ!");

            if (GameManager.Instance != null)
                GameManager.Instance.WinGame();

            return;
        }

        currentWave++;
        UpdateWaveText();

        if (autoSkip)
        {
            HideStartButton();
            Debug.Log("WAVE MANAGER: Auto Skip → следующая волна.");
            Invoke(nameof(StartWave), 1f);
        }
        else
        {
            Debug.Log("WAVE MANAGER: показываем кнопку НАЧАТЬ.");
            ShowStartButton();
        }
    }

    // =========================================================
    // AUTO SKIP
    // =========================================================

    public void ToggleAutoSkip()
    {
        autoSkip = !autoSkip;
        UpdateAutoSkip();
        Debug.Log("WAVE MANAGER: Auto Skip = " + autoSkip);
    }

    private void UpdateAutoSkip()
    {
        if (autoSkipImage != null)
            autoSkipImage.color = autoSkip ? onColor : offColor;
    }

    // =========================================================
    // WAVE TEXT
    // =========================================================

    private void UpdateWaveText()
    {
        if (waveText == null) return;

        if (currentWave > maxWaves)
            waveText.text = "Все волны пройдены";
        else
            waveText.text = "Волна: " + currentWave + "/" + maxWaves;
    }

    // =========================================================
    // SHOW / HIDE BUTTON
    // =========================================================

    private void ShowStartButton()
    {
        if (startButton == null)
        {
            Debug.LogError("WAVE MANAGER: Start Button не назначен!");
            return;
        }

        startButton.gameObject.SetActive(true);
        startButton.interactable = true;
    }

    private void HideStartButton()
    {
        if (startButton == null) return;
        startButton.gameObject.SetActive(false);
    }

    // =========================================================
    // RESET
    // =========================================================

    public void ResetWaves()
    {
        CancelInvoke();

        currentWave = 1;
        waveStarted = false;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        ZombieSpawner.ResetSpawnerState();
        HideSkipPanel();
        UpdateWaveText();
        ShowStartButton();
    }
}