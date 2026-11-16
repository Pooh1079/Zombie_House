using UnityEngine;

[System.Serializable]
public class TurretLevel
{
    // =========================================================
    // BASIC STATS
    // =========================================================

    [Header("Stats")]
    public float damage = 5f;

    public float range = 5f;

    public float fireRate = 1f;


    // =========================================================
    // HEALTH
    // =========================================================

    [Header("Health")]
    public float maxHP = 100f;

    public float stunDuration = 2f;


    // =========================================================
    // UPGRADE
    // =========================================================

    [Header("Upgrade")]
    public int upgradePrice = 50;

    public int sellPrice = 25;


    // =========================================================
    // NORMAL VISUAL
    // =========================================================

    [Header("Normal Visual")]
    [Tooltip("Используется, если Use Separate Visual выключен.")]
    public Sprite sprite;

    public Vector3 scale = Vector3.one;


    // =========================================================
    // SEPARATE VISUAL
    // =========================================================

    [Header("Separate Visual")]

    [Tooltip(
        "Если включено: нижняя часть стоит на месте, " +
        "верхняя часть вращается."
    )]
    public bool useSeparateVisual = false;

    [Tooltip("Нижняя неподвижная часть.")]
    public Sprite baseSprite;

    public Vector3 baseScale = Vector3.one;

    [Tooltip("Верхняя вращающаяся часть.")]
    public Sprite bodySprite;

    public Vector3 bodyScale = Vector3.one;


    // =========================================================
    // PROJECTILE
    // =========================================================

    [Header("Projectile")]
    public GameObject projectilePrefab;


    // =========================================================
    // PROJECTILE ARC
    // =========================================================

    [Header("Projectile Arc")]

    public bool useProjectileArc = false;

    public float projectileArcHeight = 1.5f;


    // =========================================================
    // SPLASH / AOE
    // =========================================================

    [Header("AOE / Splash")]

    [Tooltip("Включает AOE-взрыв при попадании.")]
    public bool splashEnabled = false;

    [Tooltip("Радиус обычного AOE.")]
    public float splashRadius = 1.5f;

    [Tooltip("Дополнительный урон от AOE.")]
    public float splashDamage = 0f;

    [Tooltip("Показывать красный круг AOE после попадания.")]
    public bool showSplashPreview = true;

    [Tooltip("Prefab красного круга AOE.")]
    public GameObject splashPrefab;


    // =========================================================
    // SEPARATE SPLASH PROJECTILE
    // =========================================================

    [Header("Separate Splash Projectile")]

    [Tooltip(
        "Если включено, вместе с обычным снарядом " +
        "будет создан отдельный AOE-снаряд."
    )]
    public bool useSeparateSplashProjectile = false;

    [Tooltip("Отдельный AOE-снаряд.")]
    public GameObject splashProjectilePrefab;

    [Tooltip("Урон отдельного AOE-снаряда.")]
    public float splashProjectileDamage = 0f;

    [Tooltip("Радиус отдельного AOE-снаряда.")]
    public float splashProjectileRadius = 1.5f;


    // =========================================================
    // POISON
    // =========================================================

    [Header("Poison")]

    [Tooltip("Включает отравление.")]
    public bool poisonEnabled = false;

    [Tooltip("Радиус распространения яда.")]
    public float poisonRadius = 0f;

    [Tooltip("Урон яда за один тик.")]
    public int poisonDamage = 3;

    [Tooltip("Продолжительность яда.")]
    public float poisonDuration = 5f;

    [Tooltip("Интервал между тиками яда.")]
    public float poisonTickInterval = 1f;


    // =========================================================
    // SEPARATE POISON PROJECTILE
    // =========================================================

    [Header("Separate Poison Projectile")]

    [Tooltip(
        "Если включено, вместе с обычным снарядом " +
        "будет создан отдельный ядовитый снаряд."
    )]
    public bool useSeparatePoisonProjectile = false;

    [Tooltip("Отдельный ядовитый снаряд.")]
    public GameObject poisonProjectilePrefab;

    [Tooltip("Дополнительный прямой урон ядовитого снаряда.")]
    public float poisonProjectileDamage = 0f;

    [Tooltip("Радиус ядовитого снаряда.")]
    public float poisonProjectileRadius = 1.5f;


    // =========================================================
    // HAMMER
    // =========================================================
    // Эти поля НЕ убираем.
    // Они нужны существующему HammerAOETurret.cs.

    [Header("AOE")]

    public bool hammerAOEEnabled = false;

    [Range(0f, 360f)]
    public float hammerAOEAngle = 360f;

    public Sprite hammerBaseSprite;

    public Sprite hammerSprite;

    public Vector3 hammerScale = Vector3.one;


    // =========================================================
    // SOUND
    // =========================================================

    [Header("Sound")]

    public AudioClip shootSound;
}