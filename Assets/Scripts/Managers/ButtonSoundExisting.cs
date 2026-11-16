using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundExisting : MonoBehaviour
{
    public AudioClip clickSound;

    private Button button;

    private void Awake()
    {
        button =
            GetComponent<Button>();

        if (button == null)
            return;

        button.onClick.AddListener(
            PlayClickSound
        );
    }

    private void PlayClickSound()
    {
        if (SoundManager.Instance == null)
            return;

        if (clickSound == null)
            return;

        SoundManager.Instance.PlayClip(
            clickSound
        );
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