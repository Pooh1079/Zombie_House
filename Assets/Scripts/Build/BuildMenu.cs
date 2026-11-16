using UnityEngine;

public class BuildMenu : MonoBehaviour
{
    [Header("Build UI")]
    public GameObject buildPanel;

    public void OpenBuild()
    {
        if (GameManager.gameEnded)
            return;

        if (buildPanel == null)
        {
            Debug.LogError(
                "BuildMenu: buildPanel не назначен!"
            );

            return;
        }

        // ≈сли меню уже открыто Ч
        // закрываем его и размораживаем игру
        if (buildPanel.activeSelf)
        {
            CloseBuild();
            return;
        }

        // ≈сли меню закрыто Ч
        // открываем его и замораживаем игру
        buildPanel.SetActive(true);

        BuildTurretSlots slots =
            buildPanel.GetComponentInChildren<BuildTurretSlots>(true);

        if (slots != null)
        {
            slots.Refresh();
        }

        Time.timeScale = 0f;

        Debug.Log("BUILD MENU: ќ“ –џ“ќ");
    }

    public void CloseBuild()
    {
        if (buildPanel != null)
        {
            buildPanel.SetActive(false);
        }

        if (!GameManager.gameEnded)
        {
            Time.timeScale = 1f;
        }

        Debug.Log("BUILD MENU: «ј –џ“ќ");
    }
}