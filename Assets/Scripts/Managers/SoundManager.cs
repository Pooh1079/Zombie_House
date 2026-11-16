
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicAudioSource;
    public AudioSource buttonAudioSource;

    [Header("Music")]
    public List<AudioClip> soundClips = new List<AudioClip>();

    [Tooltip("Индекс музыки из списка soundClips")]
    public int musicIndex = 0;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 1f;

    [Range(0f, 1f)]
    public float buttonVolume = 1f;

    [Header("Loop Music")]
    public bool loopMusic = true;

    private const string MUSIC_VOLUME_KEY = "MUSIC_VOLUME";
    private const string BUTTON_VOLUME_KEY = "BUTTON_VOLUME";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    private void Start()
    {
        StartMusic();
    }

    // =========================================================
    // MUSIC
    // =========================================================

    public void StartMusic()
    {
        if (musicAudioSource == null)
        {
            Debug.LogError(
                "SoundManager: Music AudioSource не назначен!"
            );

            return;
        }

        if (soundClips == null || soundClips.Count == 0)
        {
            Debug.LogWarning(
                "SoundManager: список soundClips пуст!"
            );

            return;
        }

        if (musicIndex < 0)
            musicIndex = 0;

        if (musicIndex >= soundClips.Count)
            musicIndex = soundClips.Count - 1;

        AudioClip music = soundClips[musicIndex];

        if (music == null)
        {
            Debug.LogWarning(
                "SoundManager: музыка с индексом " +
                musicIndex +
                " не назначена!"
            );

            return;
        }

        musicAudioSource.clip = music;

        musicAudioSource.volume =
            musicVolume;

        musicAudioSource.loop =
            loopMusic;

        musicAudioSource.playOnAwake =
            false;

        musicAudioSource.Play();
    }

    public void StopMusic()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.Stop();
        }
    }

    public void RestartMusic()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.Stop();
        }

        StartMusic();
    }

    // =========================================================
    // MUSIC INDEX
    // =========================================================

    public void SetMusicIndex(int newIndex)
    {
        if (soundClips == null ||
            soundClips.Count == 0)
        {
            return;
        }

        if (newIndex < 0)
            newIndex = 0;

        if (newIndex >= soundClips.Count)
            newIndex = soundClips.Count - 1;

        musicIndex = newIndex;

        RestartMusic();
    }

    // =========================================================
    // LOOP
    // =========================================================

    public void SetLoop(bool enabled)
    {
        loopMusic = enabled;

        if (musicAudioSource != null)
        {
            musicAudioSource.loop =
                loopMusic;
        }
    }

    // =========================================================
    // BUTTON / EFFECT SOUNDS
    // =========================================================

    public void PlaySound(int index)
    {
        if (buttonAudioSource == null)
        {
            Debug.LogError(
                "SoundManager: Button AudioSource не назначен!"
            );

            return;
        }

        if (soundClips == null)
            return;

        if (index < 0 ||
            index >= soundClips.Count)
        {
            Debug.LogWarning(
                "SoundManager: неправильный индекс звука: " +
                index
            );

            return;
        }

        AudioClip clip =
            soundClips[index];

        if (clip == null)
            return;

        buttonAudioSource.PlayOneShot(
            clip,
            buttonVolume
        );
    }

    public void PlayClip(AudioClip clip)
    {
        if (buttonAudioSource == null)
        {
            Debug.LogError(
                "SoundManager: Button AudioSource не назначен!"
            );

            return;
        }

        if (clip == null)
            return;

        buttonAudioSource.PlayOneShot(
            clip,
            buttonVolume
        );
    }

    public void StopSound()
    {
        if (buttonAudioSource != null)
        {
            buttonAudioSource.Stop();
        }
    }

    // =========================================================
    // VOLUME
    // =========================================================

    public void SetMusicVolume(float newVolume)
    {
        musicVolume =
            Mathf.Clamp01(newVolume);

        if (musicAudioSource != null)
        {
            musicAudioSource.volume =
                musicVolume;
        }

        PlayerPrefs.SetFloat(
            MUSIC_VOLUME_KEY,
            musicVolume
        );

        PlayerPrefs.Save();
    }

    public void SetButtonVolume(float newVolume)
    {
        buttonVolume =
            Mathf.Clamp01(newVolume);

        PlayerPrefs.SetFloat(
            BUTTON_VOLUME_KEY,
            buttonVolume
        );

        PlayerPrefs.Save();
    }

    // Старый метод для совместимости
    public void SetVolume(float newVolume)
    {
        SetMusicVolume(newVolume);
    }

    // =========================================================
    // LOAD SETTINGS
    // =========================================================

    private void LoadSettings()
    {
        musicVolume =
            PlayerPrefs.GetFloat(
                MUSIC_VOLUME_KEY,
                0.7f
            );

        buttonVolume =
            PlayerPrefs.GetFloat(
                BUTTON_VOLUME_KEY,
                0.7f
            );
    }
}
