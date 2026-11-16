using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    [Header("Click Sound")]
    public AudioClip clickSound;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError(
                "ButtonSound: на объекте нет компонента Button!"
            );

            return;
        }

        button.onClick.AddListener(PlayClickSound);
    }

    private void PlayClickSound()
    {
        if (SoundManager.Instance == null)
        {
            Debug.LogWarning(
                "ButtonSound: SoundManager не найден!"
            );

            return;
        }

        if (clickSound == null)
        {
            Debug.LogWarning(
                "ButtonSound: Click Sound не назначен!"
            );

            return;
        }

        SoundManager.Instance.PlayClip(clickSound);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(
                PlayClickSound
            );
        }
    }
}