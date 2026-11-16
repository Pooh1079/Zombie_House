using UnityEngine;

public class DefenseWall : MonoBehaviour
{
    [Header("Wall Health")]
    [Min(1f)]
    public float maxHealth = 100f;

    private float currentHealth;

    [Header("Zombie Attack")]
    [Tooltip("Урон, который стена наносит зомби. Для обычной стены оставь 0.")]
    public float damage = 0f;

    [Header("Attack Distance")]
    [Min(0.1f)]
    public float attackDistance = 0.8f;

    [Header("Build Cells")]
    [Tooltip("Сколько клеток занимает эта стена.")]
    [Min(1)]
    public int occupiedCells = 3;

    [Header("Destroy")]
    public bool destroyWhenBroken = true;

    private bool destroyed = false;

    public float CurrentHealth
    {
        get { return currentHealth; }
    }

    public bool IsDestroyed
    {
        get { return destroyed; }
    }

    private void Start()
    {
        currentHealth = maxHealth;

        Debug.Log(
            "WALL: создана " +
            gameObject.name +
            " | HP = " +
            currentHealth
        );
    }

    public void TakeDamage(float damageAmount)
    {
        if (destroyed)
            return;

        if (damageAmount <= 0f)
            return;

        currentHealth -= damageAmount;

        currentHealth =
            Mathf.Max(
                currentHealth,
                0f
            );

        Debug.Log(
            "WALL: " +
            gameObject.name +
            " получил " +
            damageAmount +
            " урона. HP = " +
            currentHealth
        );

        if (currentHealth <= 0f)
        {
            BreakWall();
        }
    }

    private void BreakWall()
    {
        if (destroyed)
            return;

        destroyed = true;

        Debug.Log(
            "WALL: " +
            gameObject.name +
            " УНИЧТОЖЕНА."
        );

        if (destroyWhenBroken)
        {
            Destroy(gameObject);
        }
    }
}