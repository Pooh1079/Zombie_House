using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Вешается на каждую Button автоматически из GlobalButtonSound.
/// Всегда играет глобальный clickSound при клике — даже если на кнопке
/// уже висит свой ButtonSound / ButtonSoundExisting с другим клипом.
/// </summary>
[RequireComponent(typeof(Button))]
public class GlobalButtonClickSound : MonoBehaviour
{
    public AudioClip clickSound;
    public float volume = 1f;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(PlayClick);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayClick);
    }

    private void PlayClick()
    {
        if (clickSound == null) return;

        float finalVolume = Mathf.Clamp01(volume);

        // Громкость кнопок из SoundManager (если он есть)
        if (SoundManager.Instance != null)
            finalVolume *= Mathf.Clamp01(SoundManager.Instance.buttonVolume);

        if (finalVolume <= 0.001f) return;

        if (SoundManager.Instance != null)
        {
            // ✅ Вот правильный метод из твоего SoundManager
            SoundManager.Instance.PlayClip(clickSound);
        }
        else
        {
            // Fallback, если SoundManager нет
            AudioSource.PlayClipAtPoint(
                clickSound,
                Camera.main != null
                    ? Camera.main.transform.position
                    : Vector3.zero,
                finalVolume
            );
        }
    }
}