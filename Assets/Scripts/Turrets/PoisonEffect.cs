using UnityEngine;

public class PoisonEffect : MonoBehaviour
{
    private int poisonDamage;
    private float poisonDuration;
    private float poisonTickInterval;

    private float remainingTime;
    private float tickTimer;

    private bool active;


    // =====================================================
    // START POISON
    // =====================================================

    public void StartPoison(
        int damage,
        float duration,
        float tickInterval
    )
    {
        poisonDamage =
            Mathf.Max(0, damage);

        poisonDuration =
            Mathf.Max(0f, duration);

        poisonTickInterval =
            Mathf.Max(0.1f, tickInterval);

        remainingTime =
            poisonDuration;

        tickTimer = 0f;

        active = true;
    }


    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        if (!active)
            return;

        if (poisonDamage <= 0)
        {
            active = false;
            return;
        }

        if (remainingTime <= 0f)
        {
            active = false;
            return;
        }

        remainingTime -=
            Time.deltaTime;

        tickTimer +=
            Time.deltaTime;

        if (tickTimer >= poisonTickInterval)
        {
            tickTimer -=
                poisonTickInterval;

            ApplyPoisonDamage();
        }
    }


    // =====================================================
    // DAMAGE
    // =====================================================

    private void ApplyPoisonDamage()
    {
        Zombie zombie =
            GetComponent<Zombie>();

        if (zombie == null)
        {
            active = false;
            return;
        }

        zombie.TakeDamage(
            poisonDamage
        );
    }
}