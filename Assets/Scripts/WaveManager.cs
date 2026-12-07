using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Waves")]
    [Min(1)] public int maxWaves = 5;
    [Min(1)] public int currentWave = 1;

    [Header("UI")]
    public TextMeshProUGUI waveText;
    public Button startButton;

    [Header("Auto Skip")]
    public bool autoSkip = false;
    public Image autoSkipImage;
    public Color onColor = Color.green;
    public Color offColor = Color.red;

    [Header("Skip Wave Panel")]
    public GameObject skipPanel;
    public TextMeshProUGUI skipText;
    public Button skipYesButton;
    public Button skipNoButton;

    [Header("Skip Settings")]
    [Range(0.1f, 1f)] public float skipThreshold = 0.7f;

    public bool waveStarted = false;
    public int killedThisWave = 0;

    private bool skipPanelShownThisWave = false;
    private bool skipConfirmedThisWave = false;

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

    private void Start()
    {
        currentWave = 1;
        waveStarted = false;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        ZombieSpawnManager.ResetSpawnerState();

        UpdateWaveText();
        UpdateAutoSkip();
        ShowStartButton();
        HideSkipPanel();

        Debug.Log("WAVE MANAGER: готова волна 1.");
    }

    public void StartWave()
    {
        if (waveStarted) return;
        if (currentWave > maxWaves) { Debug.Log("WAVE MANAGER: все волны пройдены."); return; }

        waveStarted = true;
        HideStartButton();
        HideSkipPanel();

        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;
        killedThisWave = 0;

        ZombieSpawnManager.ResetSpawnerState();

        int planned = ZombieSpawnManager.CalculatePlannedForWave(currentWave - 1);

        if (GameManager.Instance != null)
            GameManager.Instance.spawningFinished = false;

        Debug.Log("=================================");
        Debug.Log($"WAVE MANAGER: СТАРТ ВОЛНЫ {currentWave}/{maxWaves} | Запланировано зомби: {planned}");
        Debug.Log("=================================");

        foreach (ZombieSpawnManager spawner in ZombieSpawnManager.AllSpawners)
        {
            if (spawner != null)
                spawner.StartWave(currentWave - 1);
        }
    }

    public void CheckSkipThreshold()
    {
        if (!waveStarted) return;
        if (skipPanelShownThisWave) return;
        if (skipConfirmedThisWave) return;

        int planned = ZombieSpawnManager.CalculatePlannedForWave(currentWave - 1);
        if (planned <= 0) return;

        int threshold = Mathf.FloorToInt(planned * skipThreshold);
        Debug.Log($"[WAVE] CheckSkip: killed={killedThisWave}, threshold={threshold}");

        if (killedThisWave < threshold) return;

        if (autoSkip) { SkipWave(); return; }

        skipPanelShownThisWave = true;
        ShowSkipPanel();
    }

    private void ShowSkipPanel()
    {
        if (skipPanel == null) return;
        if (skipText != null) skipText.text = "Пропустить волну?";
        skipPanel.SetActive(true);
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
        SkipWave();
    }

    public void OnSkipNo()
    {
        HideSkipPanel();
    }

    private void SkipWave()
    {
        if (!waveStarted) return;

        foreach (ZombieSpawnManager spawner in ZombieSpawnManager.AllSpawners)
            if (spawner != null) spawner.StopAllCoroutines();

        waveStarted = false;
        skipConfirmedThisWave = true;
        WaveCompleted();
    }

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
            Invoke(nameof(StartWave), 1f);
        }
        else
        {
            ShowStartButton();
        }
    }

    public void ToggleAutoSkip()
    {
        autoSkip = !autoSkip;
        UpdateAutoSkip();
    }

    private void UpdateAutoSkip()
    {
        if (autoSkipImage != null)
            autoSkipImage.color = autoSkip ? onColor : offColor;
    }

    private void UpdateWaveText()
    {
        if (waveText == null) return;
        waveText.text = currentWave > maxWaves
            ? "Все волны пройдены"
            : $"Волна: {currentWave}/{maxWaves}";
    }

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

    public void ResetWaves()
    {
        CancelInvoke();
        currentWave = 1;
        waveStarted = false;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmedThisWave = false;

        ZombieSpawnManager.ResetSpawnerState();
        HideSkipPanel();
        UpdateWaveText();
        ShowStartButton();
    }
}