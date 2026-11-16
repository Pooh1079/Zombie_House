using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryBackButton : MonoBehaviour
{
    public void BackToMenu()
    {
        Debug.Log(
            "ВЫХОД ИЗ INVENTORY — СОХРАНЯЕМ ТУРЕЛИ"
        );

        if (InventoryManager.Instance == null)
        {
            Debug.LogError(
                "InventoryManager не найден! Невозможно сохранить Inventory."
            );

            return;
        }

        InventoryManager.Instance.Save();

        Debug.Log(
            "ТУРЕЛИ СОХРАНЕНЫ. Выбрано: " +
            InventoryManager.Instance.GetSelectedCount()
        );

        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}