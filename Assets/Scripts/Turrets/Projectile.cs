using UnityEngine;

public class Projectile : MonoBehaviour
{
    // =========================================================
    // MOVEMENT
    // =========================================================

    [Header("Movement")]

    public float speed = 8f;


    // =========================================================
    // ARC
    // =========================================================

    [Header("Arc")]

    public float defaultArcHeight = 1.5f;


    // =========================================================
    // TARGET
    // =========================================================

    private Transform target;


    // =========================================================
    // DAMAGE
    // =========================================================

    private float damage;


    // =========================================================
    // ARC
    // =========================================================

    private float arcHeight;

    private bool useProjectileArc;


    // =========================================================
    // SPLASH
    // =========================================================

    private bool splashEnabled;

    private float splashRadius;

    private float splashDamage;


    // =========================================================
    // POISON
    // =========================================================

    private bool poisonEnabled;

    private float poisonRadius;

    private int poisonDamage;

    private float poisonDuration;

    private float poisonTickInterval;


    // =========================================================
    // SPLASH VISUAL
    // =========================================================

    private GameObject splashPrefab;

    private bool showSplashPreview;


    // =========================================================
    // EFFECT PROJECTILE
    // =========================================================

    private bool effectProjectile;

    private bool effectSplash;

    private bool effectPoison;

    private float effectDamage;

    private float effectRadius;

    private int effectPoisonDamage;

    private float effectPoisonDuration;

    private float effectPoisonTickInterval;


    // =========================================================
    // MOVEMENT DATA
    // =========================================================

    private Vector3 startPosition;

    private Vector3 fixedTargetPosition;

    private float flightTime;

    private float currentTime;

    private bool initialized;


    // =========================================================
    // MAIN SET TARGET
    // =========================================================

    public void SetTarget(
        Transform newTarget,
        float newDamage,

        bool newUseProjectileArc,
        float newArcHeight,

        bool newSplashEnabled,
        float newSplashRadius,
        float newSplashDamage,

        bool newPoisonEnabled,
        float newPoisonRadius,
        int newPoisonDamage,
        float newPoisonDuration,
        float newPoisonTickInterval,

        GameObject newSplashPrefab,
        bool newShowSplashPreview
    )
    {
        effectProjectile = false;

        target =
            newTarget;

        damage =
            newDamage;

        useProjectileArc =
            newUseProjectileArc;

        arcHeight =
            useProjectileArc
                ? Mathf.Max(
                    0f,
                    newArcHeight
                )
                : 0f;


        splashEnabled =
            newSplashEnabled;

        splashRadius =
            Mathf.Max(
                0f,
                newSplashRadius
            );

        splashDamage =
            Mathf.Max(
                0f,
                newSplashDamage
            );


        poisonEnabled =
            newPoisonEnabled;

        poisonRadius =
            Mathf.Max(
                0f,
                newPoisonRadius
            );

        poisonDamage =
            Mathf.Max(
                0,
                newPoisonDamage
            );

        poisonDuration =
            Mathf.Max(
                0f,
                newPoisonDuration
            );

        poisonTickInterval =
            Mathf.Max(
                0.1f,
                newPoisonTickInterval
            );


        splashPrefab =
            newSplashPrefab;

        showSplashPreview =
            newShowSplashPreview;


        InitializeFlight();
    }


    // =========================================================
    // OLD COMPATIBLE SET TARGET
    // =========================================================

    public void SetTarget(
        Transform newTarget,
        float newDamage,

        bool newUseProjectileArc,
        float newArcHeight,

        bool newSplashEnabled,
        float newSplashRadius,

        bool newPoisonEnabled,
        int newPoisonDamage,
        float newPoisonDuration,
        float newPoisonTickInterval
    )
    {
        SetTarget(
            newTarget,
            newDamage,

            newUseProjectileArc,
            newArcHeight,

            newSplashEnabled,
            newSplashRadius,
            0f,

            newPoisonEnabled,
            0f,
            newPoisonDamage,
            newPoisonDuration,
            newPoisonTickInterval,

            null,
            false
        );
    }


    // =========================================================
    // EFFECT PROJECTILE
    // =========================================================

    public void SetEffectTarget(
        Transform newTarget,

        bool newUseProjectileArc,
        float newArcHeight,

        bool newSplash,
        float newSplashRadius,
        float newSplashDamage,

        bool newPoison,
        float newPoisonRadius,
        int newPoisonDamage,
        float newPoisonDuration,
        float newPoisonTickInterval
    )
    {
        effectProjectile = true;

        effectSplash =
            newSplash;

        effectPoison =
            newPoison;

        effectDamage =
            Mathf.Max(
                0f,
                newSplashDamage
            );

        effectRadius =
            Mathf.Max(
                0f,
                newSplashRadius
            );

        effectPoisonDamage =
            Mathf.Max(
                0,
                newPoisonDamage
            );

        effectPoisonDuration =
            Mathf.Max(
                0f,
                newPoisonDuration
            );

        effectPoisonTickInterval =
            Mathf.Max(
                0.1f,
                newPoisonTickInterval
            );

        target =
            newTarget;

        useProjectileArc =
            newUseProjectileArc;

        arcHeight =
            useProjectileArc
                ? Mathf.Max(
                    0f,
                    newArcHeight
                )
                : 0f;

        InitializeFlight();
    }


    // =========================================================
    // INITIALIZE
    // =========================================================

    private void InitializeFlight()
    {
        if (target == null)
        {
            initialized = false;

            Destroy(gameObject);

            return;
        }

        startPosition =
            transform.position;

        fixedTargetPosition =
            target.position;

        float distance =
            Vector3.Distance(
                startPosition,
                fixedTargetPosition
            );

        flightTime =
            Mathf.Max(
                0.05f,
                distance /
                Mathf.Max(
                    speed,
                    0.01f
                )
            );

        currentTime = 0f;

        initialized = true;
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        if (!initialized)
        {
            return;
        }


        // =====================================================
        // TARGET VALIDATION
        // =====================================================

        if (
            !effectProjectile &&
            !splashEnabled
        )
        {
            if (target == null)
            {
                Destroy(gameObject);

                return;
            }

            Zombie zombie =
                GetZombie(
                    target
                );

            if (
                zombie == null ||
                !zombie.enabled ||
                !zombie.gameObject.activeInHierarchy
            )
            {
                Destroy(gameObject);

                return;
            }
        }


        // =====================================================
        // TIME
        // =====================================================

        currentTime +=
            Time.deltaTime;

        float t =
            Mathf.Clamp01(
                currentTime /
                flightTime
            );


        // =====================================================
        // TARGET POSITION
        // =====================================================

        Vector3 targetPosition;

        if (
            splashEnabled ||
            effectProjectile
        )
        {
            targetPosition =
                fixedTargetPosition;
        }
        else
        {
            targetPosition =
                target.position;
        }


        // =====================================================
        // MOVEMENT
        // =====================================================

        Vector3 position =
            Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );


        // =====================================================
        // ARC
        // =====================================================

        float arc =
            4f *
            arcHeight *
            t *
            (1f - t);

        position.y += arc;

        transform.position =
            position;


        // =====================================================
        // ROTATION
        // =====================================================

        float nextT =
            Mathf.Clamp01(
                t + 0.01f
            );

        Vector3 nextPosition =
            Vector3.Lerp(
                startPosition,
                targetPosition,
                nextT
            );

        float nextArc =
            4f *
            arcHeight *
            nextT *
            (1f - nextT);

        nextPosition.y +=
            nextArc;

        Vector3 direction =
            nextPosition -
            transform.position;

        if (
            direction.sqrMagnitude >
            0.0001f
        )
        {
            float angle =
                Mathf.Atan2(
                    direction.y,
                    direction.x
                ) *
                Mathf.Rad2Deg;

            transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    angle
                );
        }


        // =====================================================
        // HIT
        // =====================================================

        if (t >= 1f)
        {
            HitTarget();
        }
    }


    // =========================================================
    // HIT TARGET
    // =========================================================

    private void HitTarget()
    {
        if (effectProjectile)
        {
            HitEffectProjectile();

            Destroy(gameObject);

            return;
        }


        // =====================================================
        // MAIN PROJECTILE
        // =====================================================

        if (target == null)
        {
            Destroy(gameObject);

            return;
        }

        Vector3 hitPosition =
            splashEnabled
                ? fixedTargetPosition
                : target.position;

        Zombie mainZombie =
            GetZombie(
                target
            );


        // =====================================================
        // MAIN DAMAGE
        // =====================================================

        if (mainZombie != null)
        {
            if (
                mainZombie.enabled &&
                mainZombie.gameObject.activeInHierarchy
            )
            {
                mainZombie.TakeDamage(
                    Mathf.RoundToInt(
                        damage
                    )
                );
            }
        }


        // =====================================================
        // SPLASH
        // =====================================================

        if (splashEnabled)
        {
            ApplySplashDamage(
                hitPosition
            );
        }


        // =====================================================
        // POISON
        // =====================================================

        if (poisonEnabled)
        {
            ApplyPoisonArea(
                hitPosition
            );
        }


        // =====================================================
        // SPLASH VISUAL
        // =====================================================

        if (
            splashEnabled &&
            showSplashPreview &&
            splashPrefab != null
        )
        {
            CreateSplashVisual(
                hitPosition,
                splashRadius,
                splashPrefab
            );
        }


        Destroy(gameObject);
    }


    // =========================================================
    // SPLASH DAMAGE
    // =========================================================

    private void ApplySplashDamage(
        Vector3 center
    )
    {
        if (splashRadius <= 0f)
        {
            return;
        }

        if (splashDamage <= 0f)
        {
            return;
        }

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                center,
                splashRadius
            );

        foreach (
            Collider2D hit
            in hits
        )
        {
            if (hit == null)
            {
                continue;
            }

            Zombie zombie =
                GetZombie(
                    hit.transform
                );

            if (zombie == null)
            {
                continue;
            }

            if (!zombie.enabled)
            {
                continue;
            }

            if (
                !zombie.gameObject
                    .activeInHierarchy
            )
            {
                continue;
            }

            zombie.TakeDamage(
                Mathf.RoundToInt(
                    splashDamage
                )
            );
        }
    }


    // =========================================================
    // POISON AREA
    // =========================================================

    private void ApplyPoisonArea(
        Vector3 center
    )
    {
        if (poisonDamage <= 0)
        {
            return;
        }

        if (poisonDuration <= 0f)
        {
            return;
        }


        // Если Radius = 0,
        // яд получает только основная цель.
        if (poisonRadius <= 0f)
        {
            if (target != null)
            {
                Zombie zombie =
                    GetZombie(
                        target
                    );

                if (zombie != null)
                {
                    ApplyPoison(
                        zombie.gameObject,
                        poisonDamage,
                        poisonDuration,
                        poisonTickInterval
                    );
                }
            }

            return;
        }


        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                center,
                poisonRadius
            );

        foreach (
            Collider2D hit
            in hits
        )
        {
            if (hit == null)
            {
                continue;
            }

            Zombie zombie =
                GetZombie(
                    hit.transform
                );

            if (zombie == null)
            {
                continue;
            }

            if (!zombie.enabled)
            {
                continue;
            }

            if (
                !zombie.gameObject
                    .activeInHierarchy
            )
            {
                continue;
            }

            ApplyPoison(
                zombie.gameObject,
                poisonDamage,
                poisonDuration,
                poisonTickInterval
            );
        }
    }


    // =========================================================
    // EFFECT PROJECTILE HIT
    // =========================================================

    private void HitEffectProjectile()
    {
        Vector3 center =
            fixedTargetPosition;


        // =====================================================
        // SPLASH EFFECT
        // =====================================================

        if (effectSplash)
        {
            Collider2D[] hits =
                Physics2D.OverlapCircleAll(
                    center,
                    effectRadius
                );

            foreach (
                Collider2D hit
                in hits
            )
            {
                if (hit == null)
                {
                    continue;
                }

                Zombie zombie =
                    GetZombie(
                        hit.transform
                    );

                if (zombie == null)
                {
                    continue;
                }

                if (!zombie.enabled)
                {
                    continue;
                }

                if (
                    !zombie.gameObject
                        .activeInHierarchy
                )
                {
                    continue;
                }

                if (effectDamage > 0f)
                {
                    zombie.TakeDamage(
                        Mathf.RoundToInt(
                            effectDamage
                        )
                    );
                }
            }
        }


        // =====================================================
        // POISON EFFECT
        // =====================================================

        if (effectPoison)
        {
            if (effectRadius <= 0f)
            {
                Zombie targetZombie =
                    GetZombie(
                        target
                    );

                if (targetZombie != null)
                {
                    ApplyPoison(
                        targetZombie.gameObject,
                        effectPoisonDamage,
                        effectPoisonDuration,
                        effectPoisonTickInterval
                    );
                }

                return;
            }


            Collider2D[] hits =
                Physics2D.OverlapCircleAll(
                    center,
                    effectRadius
                );

            foreach (
                Collider2D hit
                in hits
            )
            {
                if (hit == null)
                {
                    continue;
                }

                Zombie zombie =
                    GetZombie(
                        hit.transform
                    );

                if (zombie == null)
                {
                    continue;
                }

                if (!zombie.enabled)
                {
                    continue;
                }

                if (
                    !zombie.gameObject
                        .activeInHierarchy
                )
                {
                    continue;
                }

                ApplyPoison(
                    zombie.gameObject,
                    effectPoisonDamage,
                    effectPoisonDuration,
                    effectPoisonTickInterval
                );
            }
        }
    }


    // =========================================================
    // POISON
    // =========================================================

    private void ApplyPoison(
        GameObject zombieObject,
        int poisonDamageValue,
        float duration,
        float tickInterval
    )
    {
        if (
            zombieObject == null ||
            poisonDamageValue <= 0 ||
            duration <= 0f
        )
        {
            return;
        }

        PoisonEffect poison =
            zombieObject.GetComponent<
                PoisonEffect
            >();

        if (poison == null)
        {
            poison =
                zombieObject.AddComponent<
                    PoisonEffect
                >();
        }

        poison.StartPoison(
            poisonDamageValue,
            duration,
            tickInterval
        );
    }


    // =========================================================
    // GET ZOMBIE
    // =========================================================

    private Zombie GetZombie(
        Transform targetTransform
    )
    {
        if (targetTransform == null)
        {
            return null;
        }

        Zombie zombie =
            targetTransform.GetComponent<
                Zombie
            >();

        if (zombie == null)
        {
            zombie =
                targetTransform.GetComponentInParent<
                    Zombie
                >();
        }

        return zombie;
    }


    // =========================================================
    // SPLASH VISUAL
    // =========================================================

    private void CreateSplashVisual(
        Vector3 position,
        float radius,
        GameObject prefab
    )
    {
        if (
            prefab == null ||
            radius <= 0f
        )
        {
            return;
        }

        GameObject visual =
            Instantiate(
                prefab,
                position,
                Quaternion.identity
            );

        visual.name =
            "SplashVisual";


        SpriteRenderer renderer =
            visual.GetComponentInChildren<
                SpriteRenderer
            >(
                true
            );

        if (
            renderer != null &&
            renderer.sprite != null
        )
        {
            Bounds bounds =
                renderer.bounds;

            float width =
                bounds.size.x;

            float height =
                bounds.size.y;

            if (width <= 0.0001f)
            {
                width =
                    renderer.sprite.bounds.size.x;
            }

            if (height <= 0.0001f)
            {
                height =
                    renderer.sprite.bounds.size.y;
            }

            float diameter =
                radius * 2f;

            visual.transform.localScale =
                new Vector3(
                    diameter / width,
                    diameter / height,
                    1f
                );
        }

        Destroy(
            visual,
            0.25f
        );
    }


    // =========================================================
    // GIZMOS
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        if (effectProjectile)
        {
            Gizmos.color =
                Color.red;

            Gizmos.DrawWireSphere(
                transform.position,
                effectRadius
            );

            return;
        }

        if (splashEnabled)
        {
            Gizmos.color =
                Color.red;

            Gizmos.DrawWireSphere(
                transform.position,
                splashRadius
            );
        }

        if (poisonEnabled)
        {
            Gizmos.color =
                Color.green;

            Gizmos.DrawWireSphere(
                transform.position,
                poisonRadius
            );
        }
    }
}