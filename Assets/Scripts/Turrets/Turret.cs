using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Turret : MonoBehaviour
{
    public static List<Turret> AllTurrets = new List<Turret>();

    [Header("Turret Data")]
    public TurretData turretData;

    [Header("Levels")]
    public List<TurretLevel> levels = new List<TurretLevel>();

    [HideInInspector]
    public int currentLevel = 0;

    [Header("Target")]
    public bool trackTarget = true;
    public LayerMask zombieLayer;
    public float targetSearchInterval = 0.1f;

    [Header("Path Bonus Range")]
    [Tooltip("Если дорожка рядом — +1 к радиусу (только если радиус < 2.5)")]
    public bool pathRangeBonus = true;
    public float pathBonusRange = 1f;

    [Tooltip("Максимальный радиус, к которому применяется бонус")]
    public float maxRangeForBonus = 2.5f;

    [Tooltip("Ссылка на PathManager (если null — найдётся автоматически)")]
    public PathManager pathManager;

    [Header("Visual")]
    public Transform turretVisual;
    public Vector3 visualAimOffset = Vector3.zero;

    [Header("Separate Visual Parts")]
    public Transform baseVisual;
    public Transform bodyVisual;

    [Header("Hammer Visual Parts")]
    public Transform hammerVisual;

    [Header("Fire Point")]
    public Transform firePoint;

    [Header("Range Prefab")]
    public GameObject rangeCirclePrefab;
    public bool alwaysShowRange = true;
    public bool rangeIsRadius = true;

    [Header("Range Prefab Sorting")]
    public string rangeSortingLayer = "Default";
    public int rangeOrderInLayer = 3;

    [Header("Rotation Button")]
    public bool createRotationButton = true;
    public float rotationButtonSize = 1.2f;
    public Vector3 rotationButtonOffset = new Vector3(0f, 1.2f, 0f);

    [Header("Manual Rotation")]
    public float manualRotationStep = 15f;

    [Header("Invisible Selection Button")]
    public bool createInvisibleSelectionButton = true;
    public Vector2 selectionButtonSize = new Vector2(1.5f, 1.5f);

    [Header("Sound")]
    public AudioSource audioSource;

    private Zombie currentTarget;
    private float targetSearchTimer;
    private float shootTimer;
    private float currentHP;
    private TurretRotationButton rotationButton;
    private SpriteRenderer turretSpriteRenderer;
    private GameObject spawnedRangeCircle;
    private bool initialized;
    private GameObject selectionButtonObject;
    private Canvas selectionCanvas;
    private Button selectionButton;
    private TurretSelectionCircle selectionCircle;
    private HammerAOETurret hammerAOETurret;

    private float currentEffectiveRange;

    private void Awake()
    {
        if (!AllTurrets.Contains(this))
            AllTurrets.Add(this);

        turretSpriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        selectionCircle = GetComponent<TurretSelectionCircle>();
        if (selectionCircle == null)
            selectionCircle = gameObject.AddComponent<TurretSelectionCircle>();
        selectionCircle.HideCircle();

        hammerAOETurret = GetComponent<HammerAOETurret>();
    }

    private void Start()
    {
        if (levels == null || levels.Count == 0)
        {
            Debug.LogError("Turret: У турели нет TurretLevel!");
            return;
        }

        if (pathManager == null)
            pathManager = FindFirstObjectByType<PathManager>();

        currentLevel = 0;
        ApplyLevel();
        currentHP = levels[currentLevel].maxHP;

        CreateRangeCircle();
        UpdateRangeCircle();

        if (createInvisibleSelectionButton)
            CreateInvisibleSelectionButton();

        HideRotationButton();
        initialized = true;

        if (hammerAOETurret != null)
            hammerAOETurret.RefreshFromLevel();
    }

    private void Update()
    {
        if (!initialized) return;
        if (GameManager.gameEnded) return;
        if (levels == null || levels.Count == 0) return;

        int levelIndex = Mathf.Clamp(currentLevel, 0, levels.Count - 1);
        TurretLevel level = levels[levelIndex];

        if (level.hammerAOEEnabled) return;

        // =========================================================
        // ЭФФЕКТИВНЫЙ РАДИУС (с бонусом от дорожки)
        // =========================================================
        currentEffectiveRange = level.range;

        // Бонус ТОЛЬКО если радиус < 2.5
        if (pathRangeBonus && level.range < maxRangeForBonus && pathManager != null && pathManager.HasPath)
        {
            bool pathNearby = false;
            foreach (Vector3 wp in pathManager.Waypoints)
            {
                if (Vector2.Distance(transform.position, wp) <= level.range)
                {
                    pathNearby = true;
                    break;
                }
            }

            if (pathNearby)
                currentEffectiveRange = level.range + pathBonusRange;
        }

        // ТЕКУЩАЯ ЦЕЛЬ
        if (currentTarget != null)
        {
            if (!IsTargetValid(currentTarget))
            {
                currentTarget = null;
                shootTimer = 0f;
            }
            else
            {
                float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
                if (distance > currentEffectiveRange)
                {
                    currentTarget = null;
                    shootTimer = 0f;
                }
            }
        }

        // ПОИСК ЦЕЛИ
        targetSearchTimer += Time.deltaTime;
        if (currentTarget == null && targetSearchTimer >= targetSearchInterval)
        {
            targetSearchTimer = 0f;
            FindTarget(currentEffectiveRange);
        }

        if (currentTarget == null) return;

        // ПОВОРОТ
        if (trackTarget)
            RotateToTarget(currentTarget);

        // СТРЕЛЬБА
        float targetDistance = Vector2.Distance(transform.position, currentTarget.transform.position);
        if (targetDistance > currentEffectiveRange)
        {
            shootTimer = 0f;
            return;
        }

        if (level.fireRate <= 0f) return;

        shootTimer += Time.deltaTime;
        float shootDelay = 1f / level.fireRate;

        if (shootTimer >= shootDelay)
        {
            shootTimer = 0f;
            Shoot(currentTarget, currentEffectiveRange);
        }
    }

    private void LateUpdate()
    {
        if (!initialized) return;

        if (spawnedRangeCircle != null)
        {
            spawnedRangeCircle.transform.position = transform.position;
            spawnedRangeCircle.transform.rotation = Quaternion.identity;

            if (alwaysShowRange && !spawnedRangeCircle.activeSelf)
                spawnedRangeCircle.SetActive(true);
        }

        if (selectionCanvas != null && Camera.main != null)
            selectionCanvas.transform.rotation = Camera.main.transform.rotation;
    }

    private void FindTarget(float range)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, zombieLayer);
        Zombie closestZombie = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            Zombie zombie = hit.GetComponent<Zombie>();
            if (zombie == null) zombie = hit.GetComponentInParent<Zombie>();
            if (zombie == null) continue;
            if (!IsTargetValid(zombie)) continue;

            float distance = Vector2.Distance(transform.position, zombie.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestZombie = zombie;
            }
        }

        currentTarget = closestZombie;
    }

    private bool IsTargetValid(Zombie zombie)
    {
        if (zombie == null) return false;
        if (!zombie.enabled) return false;
        if (!zombie.gameObject.activeInHierarchy) return false;
        return true;
    }

    private Transform GetRotationObject()
    {
        TurretLevel level = levels[Mathf.Clamp(currentLevel, 0, levels.Count - 1)];

        if (level.useSeparateVisual && bodyVisual != null)
            return bodyVisual;

        if (turretVisual != null)
            return turretVisual;

        return transform;
    }

    private void RotateToTarget(Zombie zombie)
    {
        if (zombie == null) return;

        Vector3 direction = zombie.transform.position + visualAimOffset - transform.position;
        if (direction.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Transform rotationObject = GetRotationObject();
        rotationObject.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void RotateManual()
    {
        Transform rotationObject = GetRotationObject();
        rotationObject.Rotate(0f, 0f, manualRotationStep);

        currentTarget = null;
        targetSearchTimer = 0f;
        shootTimer = 0f;
    }

    private void Shoot(Zombie target, float range)
    {
        if (!IsTargetValid(target))
        {
            currentTarget = null;
            return;
        }

        TurretLevel level = levels[Mathf.Clamp(currentLevel, 0, levels.Count - 1)];

        if (level.hammerAOEEnabled) return;
        if (level.projectilePrefab == null) return;
        if (firePoint == null) return;

        float distance = Vector2.Distance(transform.position, target.transform.position);
        if (distance > range) return;

        Vector3 direction = target.transform.position - firePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject projectileObject = Instantiate(level.projectilePrefab, firePoint.position, rotation);
        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile == null)
        {
            Destroy(projectileObject);
            return;
        }

        projectile.SetTarget(
            target.transform, level.damage,
            level.useProjectileArc, level.projectileArcHeight,
            level.splashEnabled, level.splashRadius, level.splashDamage,
            level.poisonEnabled, level.poisonRadius, level.poisonDamage,
            level.poisonDuration, level.poisonTickInterval,
            level.splashPrefab, level.showSplashPreview
        );

        if (level.splashEnabled && level.useSeparateSplashProjectile && level.splashProjectilePrefab != null)
        {
            SpawnEffectProjectile(level.splashProjectilePrefab, target.transform,
                level.useProjectileArc, level.projectileArcHeight,
                true, level.splashProjectileRadius, level.splashProjectileDamage,
                false, 0f, 0, 0f, 1f);
        }

        if (level.poisonEnabled && level.useSeparatePoisonProjectile && level.poisonProjectilePrefab != null)
        {
            SpawnEffectProjectile(level.poisonProjectilePrefab, target.transform,
                level.useProjectileArc, level.projectileArcHeight,
                false, 0f, level.poisonProjectileDamage,
                true, level.poisonProjectileRadius, level.poisonDamage,
                level.poisonDuration, level.poisonTickInterval);
        }

        if (level.shootSound != null)
        {
            if (audioSource != null) audioSource.PlayOneShot(level.shootSound);
            else AudioSource.PlayClipAtPoint(level.shootSound, transform.position);
        }
    }

    private void SpawnEffectProjectile(
        GameObject prefab, Transform target, bool useArc, float arcHeight,
        bool splash, float splashRadius, float splashDamage,
        bool poison, float poisonRadius, int poisonDamage,
        float poisonDuration, float poisonTickInterval
    )
    {
        if (prefab == null || target == null || firePoint == null) return;

        Vector3 direction = target.position - firePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject objectCreated = Instantiate(prefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));
        Projectile projectile = objectCreated.GetComponent<Projectile>();

        if (projectile == null)
        {
            Destroy(objectCreated);
            return;
        }

        projectile.SetEffectTarget(
            target, useArc, arcHeight,
            splash, splashRadius, splashDamage,
            poison, poisonRadius, poisonDamage, poisonDuration, poisonTickInterval
        );
    }

    private void ApplyLevel()
    {
        if (levels == null || levels.Count == 0) return;

        currentLevel = Mathf.Clamp(currentLevel, 0, levels.Count - 1);
        TurretLevel level = levels[currentLevel];

        if (turretVisual == null)
            turretVisual = transform;

        if (!level.useSeparateVisual)
        {
            if (turretSpriteRenderer != null && level.sprite != null)
                turretSpriteRenderer.sprite = level.sprite;

            turretVisual.localScale = level.scale;
        }

        if (level.useSeparateVisual)
        {
            if (baseVisual != null)
            {
                SpriteRenderer renderer = GetSpriteRenderer(baseVisual);
                if (renderer != null && level.baseSprite != null)
                    renderer.sprite = level.baseSprite;

                baseVisual.localScale = level.baseScale;
                baseVisual.rotation = Quaternion.identity;
            }

            if (bodyVisual != null)
            {
                SpriteRenderer renderer = GetSpriteRenderer(bodyVisual);
                if (renderer != null && level.bodySprite != null)
                    renderer.sprite = level.bodySprite;

                bodyVisual.localScale = level.bodyScale;
            }
        }

        UpdateRangeCircle();
    }

    private SpriteRenderer GetSpriteRenderer(Transform target)
    {
        if (target == null) return null;

        SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
        if (renderer == null)
            renderer = target.GetComponentInChildren<SpriteRenderer>();

        return renderer;
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f) return;
        currentHP -= damage;
        if (currentHP <= 0f)
        {
            currentHP = 0f;
            Destroy(gameObject);
        }
    }

    public void Upgrade()
    {
        if (levels == null || levels.Count == 0) return;
        if (currentLevel >= levels.Count - 1) return;

        currentLevel++;
        currentTarget = null;
        targetSearchTimer = 0f;
        shootTimer = 0f;

        ApplyLevel();
        currentHP = levels[currentLevel].maxHP;
        UpdateRangeCircle();

        if (hammerAOETurret != null)
            hammerAOETurret.RefreshFromLevel();
    }

    private void CreateRangeCircle()
    {
        if (rangeCirclePrefab == null) return;
        if (spawnedRangeCircle != null) return;

        spawnedRangeCircle = Instantiate(rangeCirclePrefab, transform.position, Quaternion.identity);
        spawnedRangeCircle.name = gameObject.name + "_RangeCircle";

        SpriteRenderer[] renderers = spawnedRangeCircle.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.sortingLayerName = rangeSortingLayer;
            renderer.sortingOrder = rangeOrderInLayer;
        }

        spawnedRangeCircle.SetActive(alwaysShowRange);
    }

    private void UpdateRangeCircle()
    {
        if (spawnedRangeCircle == null || levels == null || levels.Count == 0) return;

        TurretLevel level = levels[Mathf.Clamp(currentLevel, 0, levels.Count - 1)];
        float wantedDiameter = rangeIsRadius ? level.range * 2f : level.range;
        wantedDiameter = Mathf.Max(0.01f, wantedDiameter);

        SpriteRenderer renderer = spawnedRangeCircle.GetComponentInChildren<SpriteRenderer>(true);
        if (renderer == null || renderer.sprite == null) return;

        spawnedRangeCircle.transform.localScale = Vector3.one;

        Bounds bounds = renderer.bounds;
        float width = bounds.size.x;
        float height = bounds.size.y;

        if (width <= 0.0001f) width = renderer.sprite.bounds.size.x;
        if (height <= 0.0001f) height = renderer.sprite.bounds.size.y;

        spawnedRangeCircle.transform.localScale = new Vector3(wantedDiameter / width, wantedDiameter / height, 1f);
        spawnedRangeCircle.transform.position = transform.position;
        spawnedRangeCircle.transform.rotation = Quaternion.identity;
    }

    public void ShowRange()
    {
        if (spawnedRangeCircle == null) CreateRangeCircle();
        UpdateRangeCircle();
        if (spawnedRangeCircle != null) spawnedRangeCircle.SetActive(true);
    }

    public void HideRange()
    {
        if (alwaysShowRange) return;
        if (spawnedRangeCircle != null) spawnedRangeCircle.SetActive(false);
    }

    public void ShowRotationButton()
    {
        if (!createRotationButton) return;
        if (rotationButton != null) return;

        GameObject buttonObject = new GameObject("TurretRotationButton");
        buttonObject.transform.SetParent(transform, true);
        buttonObject.transform.position = transform.position + rotationButtonOffset;

        rotationButton = buttonObject.AddComponent<TurretRotationButton>();
        rotationButton.Initialize(this, rotationButtonSize);
    }

    public void HideRotationButton()
    {
        if (rotationButton == null) return;
        Destroy(rotationButton.gameObject);
        rotationButton = null;
    }

    private void CreateInvisibleSelectionButton()
    {
        if (selectionButtonObject != null) return;

        selectionButtonObject = new GameObject("InvisibleTurretSelection");
        selectionButtonObject.transform.SetParent(transform, false);

        selectionCanvas = selectionButtonObject.AddComponent<Canvas>();
        selectionCanvas.renderMode = RenderMode.WorldSpace;
        selectionButtonObject.AddComponent<CanvasScaler>();
        selectionButtonObject.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = selectionCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = selectionButtonSize;
        canvasRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        GameObject buttonObject = new GameObject("InvisibleTurretButton");
        buttonObject.transform.SetParent(selectionButtonObject.transform, false);

        selectionButton = buttonObject.AddComponent<Button>();
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0f);
        image.raycastTarget = true;

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = Vector2.zero;
        buttonRect.anchorMax = Vector2.one;
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        selectionButton.onClick.AddListener(SelectTurret);
    }

    private void SelectTurret()
    {
        if (GameManager.gameEnded) return;

        foreach (Turret turret in AllTurrets)
        {
            if (turret == null) continue;
            if (turret == this) continue;
            turret.HideRotationButton();
            turret.HideSelectionCircle();
        }

        ShowSelectionCircle();

        if (TurretUI.Instance != null)
            TurretUI.Instance.Open(this);

        if (TurretUpgradePanel.Instance != null)
            TurretUpgradePanel.Instance.Open(this);

        ShowRotationButton();
    }

    public void ShowSelectionCircle()
    {
        if (selectionCircle == null)
        {
            selectionCircle = GetComponent<TurretSelectionCircle>();
            if (selectionCircle == null)
                selectionCircle = gameObject.AddComponent<TurretSelectionCircle>();
        }
        selectionCircle.ShowCircle();
    }

    public void HideSelectionCircle()
    {
        if (selectionCircle != null)
            selectionCircle.HideCircle();
    }

    private void OnDestroy()
    {
        AllTurrets.Remove(this);
        HideRotationButton();
        HideSelectionCircle();

        if (spawnedRangeCircle != null)
            Destroy(spawnedRangeCircle);

        if (selectionButtonObject != null)
        {
            Destroy(selectionButtonObject);
            selectionButtonObject = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (levels == null || levels.Count == 0) return;

        TurretLevel level = levels[Mathf.Clamp(currentLevel, 0, levels.Count - 1)];

        Gizmos.color = new Color(0f, 1f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, level.range);

        if (pathRangeBonus && level.range < maxRangeForBonus)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, level.range + pathBonusRange);
        }

        if (level.splashEnabled && level.splashRadius > 0f)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, level.splashRadius);
        }

        if (level.poisonEnabled && level.poisonRadius > 0f)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, level.poisonRadius);
        }
    }
}