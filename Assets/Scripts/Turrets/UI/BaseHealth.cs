using UnityEngine;
using TMPro;

public class BaseHealth : MonoBehaviour
{
    [Header("Base Health")]
    public float maxHealth = 100f;

    private float currentHealth;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    private bool destroyed = false;

    private void Start()
    {
        currentHealth = maxHealth;

        UpdateText();
    }

    public void TakeDamage(float damage)
    {
        if (destroyed)
            return;

        if (damage <= 0f)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Max(
            currentHealth,
            0f
        );

        Debug.Log(
            "Дом получил урон: " +
            damage +
            " HP осталось: " +
            currentHealth
        );

        UpdateText();

        if (currentHealth <= 0f)
        {
            DestroyBase();
        }
    }

    private void UpdateText()
    {
        if (healthText != null)
        {
            healthText.text =
                "Дом: " +
                currentHealth +
                "/" +
                maxHealth;
        }
    }

    private void DestroyBase()
    {
        if (destroyed)
            return;

        destroyed = true;

        Debug.Log(
            "================================="
        );

        Debug.Log(
            "ДОМ УНИЧТОЖЕН!"
        );

        Debug.Log(
            "ENDLESS: вызываем поражение."
        );

        Debug.Log(
            "================================="
        );

        // Endless
        if (EndlessManager.Instance != null)
        {
            EndlessManager.Instance.LoseGame();
        }
        else
        {
            Debug.LogWarning(
                "BaseHealth: EndlessManager не найден!"
            );

            // Старый GameManager оставляем как запасной вариант
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseGame();
            }
        }

        // Скрываем дом
        gameObject.SetActive(false);
    }
}