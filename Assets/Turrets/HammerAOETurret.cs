using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerAOETurret : MonoBehaviour
{
    [Header("Turret")]
    public Turret turret;

    [Header("Hammer Pivot")]
    [Tooltip("Точка крепления молота. Молот вращается вокруг этой точки.")]
    public Transform hammerPivot;

    [Tooltip("Сам объект молота.")]
    public Transform hammerVisual;

    [Header("Hammer Base")]
    [Tooltip("SpriteRenderer нижней неподвижной части.")]
    public SpriteRenderer baseSpriteRenderer;


    private SpriteRenderer hammerSpriteRenderer;

    private bool attacking = false;

    private int lastLevel = -1;

    private HashSet<Zombie> damagedThisAttack =
        new HashSet<Zombie>();


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (turret == null)
        {
            turret = GetComponent<Turret>();
        }

        if (hammerVisual != null)
        {
            hammerSpriteRenderer =
                hammerVisual.GetComponent<SpriteRenderer>();

            if (hammerSpriteRenderer == null)
            {
                hammerSpriteRenderer =
                    hammerVisual.GetComponentInChildren<SpriteRenderer>();
            }
        }
    }


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        RefreshFromLevel();
    }


    // =========================================================
    // REFRESH FROM LEVEL
    // =========================================================

    public void RefreshFromLevel()
    {
        if (turret == null)
        {
            turret = GetComponent<Turret>();
        }

        if (turret == null)
        {
            return;
        }

        if (
            turret.levels == null ||
            turret.levels.Count == 0
        )
        {
            return;
        }

        int levelIndex =
            Mathf.Clamp(
                turret.currentLevel,
                0,
                turret.levels.Count - 1
            );

        TurretLevel level =
            turret.levels[levelIndex];

        lastLevel =
            levelIndex;


        // =====================================================
        // BASE SPRITE
        // =====================================================

        if (
            baseSpriteRenderer != null &&
            level.hammerBaseSprite != null
        )
        {
            baseSpriteRenderer.sprite =
                level.hammerBaseSprite;
        }


        // =====================================================
        // HAMMER SPRITE
        // =====================================================

        if (
            hammerSpriteRenderer == null &&
            hammerVisual != null
        )
        {
            hammerSpriteRenderer =
                hammerVisual.GetComponent<SpriteRenderer>();

            if (hammerSpriteRenderer == null)
            {
                hammerSpriteRenderer =
                    hammerVisual.GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (
            hammerSpriteRenderer != null &&
            level.hammerSprite != null
        )
        {
            hammerSpriteRenderer.sprite =
                level.hammerSprite;
        }


        // =====================================================
        // RESET HAMMER
        // =====================================================

        if (hammerPivot != null)
        {
            hammerPivot.localRotation =
                Quaternion.identity;
        }
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        if (turret == null)
        {
            return;
        }

        if (GameManager.gameEnded)
        {
            return;
        }

        if (
            turret.levels == null ||
            turret.levels.Count == 0
        )
        {
            return;
        }


        // Если уровень изменился —
        // обновляем картинки.
        if (
            turret.currentLevel !=
            lastLevel
        )
        {
            RefreshFromLevel();
        }


        TurretLevel level =
            turret.levels[
                Mathf.Clamp(
                    turret.currentLevel,
                    0,
                    turret.levels.Count - 1
                )
            ];


        // =====================================================
        // HAMMER OFF
        // =====================================================

        if (!level.hammerAOEEnabled)
        {
            return;
        }


        // =====================================================
        // ATTACK
        // =====================================================

        if (attacking)
        {
            return;
        }


        Zombie target =
            FindTarget(level.range);

        if (target == null)
        {
            return;
        }


        StartCoroutine(
            HammerAttack(target)
        );
    }


    // =========================================================
    // FIND TARGET
    // =========================================================

    private Zombie FindTarget(
        float range
    )
    {
        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                transform.position,
                range
            );

        Zombie closest =
            null;

        float closestDistance =
            Mathf.Infinity;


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
                hit.GetComponent<Zombie>();


            if (zombie == null)
            {
                zombie =
                    hit.GetComponentInParent<Zombie>();
            }


            if (zombie == null)
            {
                continue;
            }


            if (!zombie.enabled)
            {
                continue;
            }


            if (!zombie.gameObject.activeInHierarchy)
            {
                continue;
            }


            float distance =
                Vector2.Distance(
                    transform.position,
                    zombie.transform.position
                );


            if (
                distance <
                closestDistance
            )
            {
                closestDistance =
                    distance;

                closest =
                    zombie;
            }
        }


        return closest;
    }


    // =========================================================
    // HAMMER ATTACK
    // =========================================================

    private IEnumerator HammerAttack(
        Zombie target
    )
    {
        if (target == null)
        {
            yield break;
        }


        attacking = true;

        damagedThisAttack.Clear();


        TurretLevel level =
            turret.levels[
                Mathf.Clamp(
                    turret.currentLevel,
                    0,
                    turret.levels.Count - 1
                )
            ];


        // =====================================================
        // ПОВОРОТ К ЗОМБИ
        // =====================================================

        if (turret.turretVisual != null)
        {
            Vector3 direction =
                target.transform.position -
                turret.turretVisual.position;


            if (direction.sqrMagnitude > 0.001f)
            {
                float angle =
                    Mathf.Atan2(
                        direction.y,
                        direction.x
                    ) *
                    Mathf.Rad2Deg;


                turret.turretVisual.rotation =
                    Quaternion.Euler(
                        0f,
                        0f,
                        angle
                    );
            }
        }


        // =====================================================
        // FIRE RATE
        // =====================================================

        float attackSpeed =
            Mathf.Max(
                0.01f,
                level.fireRate
            );


        float attackDuration =
            1f / attackSpeed;


        // Чтобы молот не крутился слишком медленно
        attackDuration =
            Mathf.Clamp(
                attackDuration,
                0.15f,
                1f
            );


        // =====================================================
        // ANGLE
        // =====================================================

        float aoeAngle =
            Mathf.Clamp(
                level.hammerAOEAngle,
                0f,
                360f
            );


        float startAngle =
            hammerPivot != null
                ? hammerPivot.localEulerAngles.z
                : 0f;


        float elapsed =
            0f;


        // =====================================================
        // SWING
        // =====================================================

        while (
            elapsed <
            attackDuration
        )
        {
            elapsed +=
                Time.deltaTime;


            float t =
                Mathf.Clamp01(
                    elapsed /
                    attackDuration
                );


            float currentAngle =
                Mathf.Lerp(
                    0f,
                    aoeAngle,
                    t
                );


            if (hammerPivot != null)
            {
                hammerPivot.localRotation =
                    Quaternion.Euler(
                        0f,
                        0f,
                        startAngle +
                        currentAngle
                    );
            }


            // Наносим урон во время движения молота.
            DamageInAOE(
                level,
                currentAngle
            );


            yield return null;
        }


        // =====================================================
        // ВОЗВРАТ
        // =====================================================

        if (hammerPivot != null)
        {
            hammerPivot.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    startAngle
                );
        }


        attacking = false;
    }


    // =========================================================
    // AOE DAMAGE
    // =========================================================

    private void DamageInAOE(
        TurretLevel level,
        float currentSwingAngle
    )
    {
        if (hammerPivot == null)
        {
            return;
        }


        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                transform.position,
                level.range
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
                hit.GetComponent<Zombie>();


            if (zombie == null)
            {
                zombie =
                    hit.GetComponentInParent<Zombie>();
            }


            if (zombie == null)
            {
                continue;
            }


            if (!zombie.enabled)
            {
                continue;
            }


            if (!zombie.gameObject.activeInHierarchy)
            {
                continue;
            }


            if (
                damagedThisAttack.Contains(
                    zombie
                )
            )
            {
                continue;
            }


            Vector2 direction =
                zombie.transform.position -
                transform.position;


            if (direction.sqrMagnitude <
                0.0001f)
            {
                continue;
            }


            // =================================================
            // УГОЛ ДО ЗОМБИ
            // =================================================

            float zombieAngle =
                Mathf.Atan2(
                    direction.y,
                    direction.x
                ) *
                Mathf.Rad2Deg;


            float turretAngle =
                turret.turretVisual != null
                    ? turret.turretVisual.eulerAngles.z
                    : transform.eulerAngles.z;


            float relativeAngle =
                Mathf.DeltaAngle(
                    turretAngle,
                    zombieAngle
                );


            // =================================================
            // 360°
            // =================================================

            if (level.hammerAOEAngle >= 359.9f)
            {
                HitZombie(
                    zombie,
                    level
                );

                continue;
            }


            // =================================================
            // AOE SECTOR
            // =================================================

            float halfAngle =
                level.hammerAOEAngle /
                2f;


            // Проверяем текущий сектор вращения.
            float swingDirection =
                currentSwingAngle;


            float sectorCenter =
                swingDirection -
                halfAngle;


            float difference =
                Mathf.Abs(
                    Mathf.DeltaAngle(
                        sectorCenter,
                        relativeAngle
                    )
                );


            if (
                difference <=
                halfAngle
            )
            {
                HitZombie(
                    zombie,
                    level
                );
            }
        }
    }


    // =========================================================
    // DAMAGE ZOMBIE
    // =========================================================

    private void HitZombie(
        Zombie zombie,
        TurretLevel level
    )
    {
        if (zombie == null)
        {
            return;
        }


        if (
            damagedThisAttack.Contains(
                zombie
            )
        )
        {
            return;
        }


        damagedThisAttack.Add(
            zombie
        );


        // Используем ОБЩИЙ Damage турели.
        zombie.TakeDamage(
            Mathf.RoundToInt(
                level.damage
            )
        );
    }


    // =========================================================
    // GIZMOS
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        if (turret == null)
        {
            return;
        }

        if (
            turret.levels == null ||
            turret.levels.Count == 0
        )
        {
            return;
        }


        TurretLevel level =
            turret.levels[
                Mathf.Clamp(
                    turret.currentLevel,
                    0,
                    turret.levels.Count - 1
                )
            ];


        Gizmos.color =
            Color.red;


        // Обычный Range турели.
        Gizmos.DrawWireSphere(
            transform.position,
            level.range
        );
    }
}