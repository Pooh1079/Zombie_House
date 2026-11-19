using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider buttonSlider;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // DontDestroyOnLoad работает только для root-объектов.
        // Если SettingsManager лежит внутри Canvas или другого родителя — отвязываем.
        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadSettings();

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (buttonSlider != null)
        {
            buttonSlider.onValueChanged.AddListener(SetButtonVolume);
        }
    }

    // =========================================================
    // MUSIC
    // =========================================================

    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp01(value);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetMusicVolume(value);
        }
    }

    // =========================================================
    // BUTTON SOUNDS
    // =========================================================

    public void SetButtonVolume(float value)
    {
        value = Mathf.Clamp01(value);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetButtonVolume(value);
        }
    }

    // =========================================================
    // LOAD
    // =========================================================

    private void LoadSettings()
    {
        float musicVolume = 0.7f;
        float buttonVolume = 0.7f;

        if (SoundManager.Instance != null)
        {
            musicVolume = SoundManager.Instance.musicVolume;
            buttonVolume = SoundManager.Instance.buttonVolume;
        }
        else
        {
            musicVolume = PlayerPrefs.GetFloat(
                "MUSIC_VOLUME",
                0.7f
            );

            buttonVolume = PlayerPrefs.GetFloat(
                "BUTTON_VOLUME",
                0.7f
            );
        }

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(
                musicVolume
            );
        }

        if (buttonSlider != null)
        {
            buttonSlider.SetValueWithoutNotify(
                buttonVolume
            );
        }
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                SetMusicVolume
            );
        }

        if (buttonSlider != null)
        {
            buttonSlider.onValueChanged.RemoveListener(
                SetButtonVolume
            );
        }
    }
}