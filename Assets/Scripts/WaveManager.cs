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
    // STATE
    // =========================================================

    public bool waveStarted = false;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        Instance = this;
    }

    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        currentWave = 1;
        waveStarted = false;

        ZombieSpawner.ResetSpawnerState();

        UpdateWaveText();
        UpdateAutoSkip();

        ShowStartButton();

        Debug.Log(
            "WAVE MANAGER: готова волна 1."
        );
    }

    // =========================================================
    // START WAVE
    // =========================================================

    public void StartWave()
    {
        if (waveStarted)
            return;

        if (
            currentWave >
            maxWaves
        )
        {
            Debug.Log(
                "WAVE MANAGER: все волны уже пройдены."
            );

            return;
        }

        waveStarted = true;

        HideStartButton();

        ZombieSpawner.ResetSpawnerState();

        // Очень важно:
        // новая волна должна начать отсчёт живых зомби заново
        if (GameManager.Instance != null)
        {
            GameManager.Instance.spawningFinished =
                false;
        }

        Debug.Log(
            "================================="
        );

        Debug.Log(
            "WAVE MANAGER: СТАРТ ВОЛНЫ " +
            currentWave +
            "/" +
            maxWaves
        );

        Debug.Log(
            "================================="
        );

        // =====================================================
        // ЗАПУСКАЕМ ВСЕ SPAWNER'Ы
        // =====================================================

        foreach (
            ZombieSpawner spawner
            in ZombieSpawner.AllSpawners
        )
        {
            if (spawner != null)
            {
                spawner.StartWave(
                    currentWave - 1
                );
            }
        }
    }

    // =========================================================
    // WAVE COMPLETED
    // =========================================================

    public void WaveCompleted()
    {
        if (!waveStarted)
            return;

        waveStarted = false;

        Debug.Log(
            "WAVE MANAGER: волна " +
            currentWave +
            " завершена."
        );

        // =====================================================
        // ПОСЛЕДНЯЯ ВОЛНА
        // =====================================================

        if (
            currentWave >=
            maxWaves
        )
        {
            currentWave =
                maxWaves + 1;

            UpdateWaveText();

            Debug.Log(
                "WAVE MANAGER: ВСЕ ВОЛНЫ ПРОЙДЕНЫ!"
            );

            if (GameManager.Instance != null)
            {
                GameManager.Instance.WinGame();
            }

            return;
        }

        // =====================================================
        // СЛЕДУЮЩАЯ ВОЛНА
        // =====================================================

        currentWave++;

        UpdateWaveText();

        if (autoSkip)
        {
            HideStartButton();

            Debug.Log(
                "WAVE MANAGER: Auto Skip → следующая волна."
            );

            Invoke(
                nameof(StartWave),
                1f
            );
        }
        else
        {
            Debug.Log(
                "WAVE MANAGER: показываем кнопку НАЧАТЬ."
            );

            ShowStartButton();
        }
    }

    // =========================================================
    // AUTO SKIP
    // =========================================================

    public void ToggleAutoSkip()
    {
        autoSkip =
            !autoSkip;

        UpdateAutoSkip();

        Debug.Log(
            "WAVE MANAGER: Auto Skip = " +
            autoSkip
        );
    }

    // =========================================================
    // AUTO SKIP UI
    // =========================================================

    private void UpdateAutoSkip()
    {
        if (autoSkipImage != null)
        {
            autoSkipImage.color =
                autoSkip
                    ? onColor
                    : offColor;
        }
    }

    // =========================================================
    // WAVE TEXT
    // =========================================================

    private void UpdateWaveText()
    {
        if (waveText == null)
            return;

        if (
            currentWave >
            maxWaves
        )
        {
            waveText.text =
                "Все волны пройдены";
        }
        else
        {
            waveText.text =
                "Волна: " +
                currentWave +
                "/" +
                maxWaves;
        }
    }

    // =========================================================
    // SHOW BUTTON
    // =========================================================

    private void ShowStartButton()
    {
        if (startButton == null)
        {
            Debug.LogError(
                "WAVE MANAGER: Start Button не назначен!"
            );

            return;
        }

        startButton.gameObject.SetActive(
            true
        );

        startButton.interactable =
            true;
    }

    // =========================================================
    // HIDE BUTTON
    // =========================================================

    private void HideStartButton()
    {
        if (startButton == null)
            return;

        startButton.gameObject.SetActive(
            false
        );
    }

    // =========================================================
    // RESET
    // =========================================================

    public void ResetWaves()
    {
        CancelInvoke();

        currentWave = 1;
        waveStarted = false;

        ZombieSpawner.ResetSpawnerState();

        UpdateWaveText();

        ShowStartButton();
    }
}