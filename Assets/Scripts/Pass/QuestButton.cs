using UnityEngine;
using UnityEngine.UI;

public class QuestButton : MonoBehaviour
{
    public Button button;
    public QuestsPanel panel;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
    }

    private void OnClick()
    {
        if (panel == null) panel = FindObjectOfType<QuestsPanel>();
        if (panel == null)
        {
            Debug.LogWarning("[QUEST BUTTON] QuestsPanel не найден в сцене!");
            return;
        }
        panel.Show();
    }
}