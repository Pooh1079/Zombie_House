using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum ZombieRarity
{
    Easy,
    Rare,
    Medium,
    Hard,
    Insane
}

public class Zombie : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 20f;
    private float currentHealth;

    [Header("Health Bar")]
    public bool showHealthBar = true;
    public Vector3 healthBarOffset = new Vector3(0f, 1f, 0f);
    public string healthBarSortingLayer = "Default";
    public int healthBarSortingOrder = 50;

    private Canvas healthCanvas;
    private Image healthBarBackground;
    private Image healthBarFill;
    private TextMeshProUGUI healthText;

    [Header("Rarity")]
    public ZombieRarity rarity = ZombieRarity.Easy;

    [Header("Movement")]
    public float speed = 2f;

    [Header("Path (опционально)")]
    public List<Vector3> waypoints = new List<Vector3>();
    public int currentWaypointIndex = 0;
    public float waypointReachDistance = 0.5f;
    public bool usePath = false;

    [Header("Attack")]
    public float damage = 5f;
    public float attackDistance = 1.2f;
    public float attackCooldown = 1f;

    [Header("Body Parts")]
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;

    [Header("Walk")]
    public float legAngle = 25f;
    public float walkSpeed = 8f;

    [Header("Attack Animation")]
    public float raisedAngle = 90f;
    public float raisedSpeed = 400f;
    public float hitSpeed = 600f;

    [Header("Target")]
    public bool attackWallsFirst = true;
    public float targetSearchInterval = 0.25f;

    private BaseHealth house;
    private DefenseWall currentWall;
    private Vector3 startScale;
    private bool attacking = false;
    private bool handsUp = false;
    private bool dead = false;
    private float cooldown = 0f;
    private float targetSearchTimer = 0f;

    private void Start()
    {
        currentHealth = maxHealth;
        house = FindObjectOfType<BaseHealth>();
        startScale = transform.localScale;
        FindWall();

        if (PathManager.Instance != null && PathManager.Instance.HasPath)
        {
            waypoints = new List<Vector3>(PathManager.Instance.Waypoints);
            usePath = waypoints.Count > 0;
            currentWaypointIndex = 0;
            Debug.Log($"[ZOMBIE] {name}: путь {waypoints.Count} waypoints");
        }

        if (showHealthBar)
        {
            CreateHealthBar();
            UpdateHealthBar();
        }
    }

    private void Update()
    {
        if (dead) return;

        targetSearchTimer += Time.deltaTime;

        if (targetSearchTimer >= targetSearchInterval)
        {
            targetSearchTimer = 0f;
            FindWall();
        }

        // =========================================================
        // 1) ПРИОРИТЕТ: ДОРОЖКА
        // Пока есть непройденные waypoints — идём по ним,
        // стены и дом игнорируются (кроме стен, которые прямо на пути).
        // =========================================================
        if (usePath && waypoints != null && currentWaypointIndex < waypoints.Count)
        {
            Vector3 target = waypoints[currentWaypointIndex];

            // Стена, которая реально блокирует путь к следующему waypoint
            DefenseWall blockingWall = FindBlockingWall(target);
            if (blockingWall != null)
            {
                float wallDist = Vector2.Distance(transform.position, blockingWall.transform.position);
                if (wallDist > attackDistance)
                {
                    MoveTo(blockingWall.transform.position);
                }
                else
                {
                    currentWall = blockingWall;
                    AttackWall();
                }
                return;
            }

            float dist = Vector2.Distance(transform.position, target);
            if (dist <= waypointReachDistance)
            {
                currentWaypointIndex++;
                if (currentWaypointIndex >= waypoints.Count)
                {
                    usePath = false;
                    Debug.Log($"[ZOMBIE] {name}: КОНЕЦ ПУТИ");
                }
                return;
            }

            MoveTo(target);
            return;
        }

        // =========================================================
        // 2) ДОРОЖКА ЗАКОНЧИЛАСЬ — дальше стены и дом
        // =========================================================
        if (attackWallsFirst && currentWall != null && !currentWall.IsDestroyed)
        {
            UpdateWallTarget();
            return;
        }

        if (house == null) return;

        currentWall = null;

        float distance = Vector2.Distance(transform.position, house.transform.position);
        if (distance > attackDistance)
            MoveTo(house.transform.position);
        else
            AttackHouse();
    }

    // =========================================================
    // Стена, которая реально стоит на отрезке [зомби -> target]
    // =========================================================
    private DefenseWall FindBlockingWall(Vector3 target)
    {
        DefenseWall[] walls = FindObjectsOfType<DefenseWall>();
        if (walls == null || walls.Length == 0) return null;

        Vector2 a = transform.position;
        Vector2 b = target;

        DefenseWall best = null;
        float bestDist = float.MaxValue;

        foreach (var wall in walls)
        {
            if (wall == null || wall.IsDestroyed) continue;

            Vector2 p = wall.transform.position;
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.0001f) continue;

            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            // Если стена в самом начале пути (t<0.05) — это не блок, а сосед
            if (t < 0.05f || t > 0.95f) continue;

            Vector2 closest = a + t * ab;
            float distToLine = Vector2.Distance(p, closest);

            if (distToLine <= 0.8f && distToLine < bestDist)
            {
                bestDist = distToLine;
                best = wall;
            }
        }
        return best;
    }

    private void LateUpdate()
    {
        if (healthCanvas == null) return;
        healthCanvas.transform.rotation = Quaternion.identity;
        float parentSign = transform.lossyScale.x < 0f ? -1f : 1f;
        healthCanvas.transform.localScale = new Vector3(0.01f * parentSign, 0.01f, 0.01f);
    }

    private void CreateHealthBar()
    {
        GameObject canvasObject = new GameObject("Zombie Health Bar");
        canvasObject.transform.SetParent(transform);
        canvasObject.transform.localPosition = healthBarOffset;
        canvasObject.transform.localRotation = Quaternion.identity;
        canvasObject.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        healthCanvas = canvasObject.AddComponent<Canvas>();
        healthCanvas.renderMode = RenderMode.WorldSpace;
        healthCanvas.overrideSorting = true;
        healthCanvas.sortingLayerName = healthBarSortingLayer;
        healthCanvas.sortingOrder = healthBarSortingOrder;

        RectTransform canvasRect = healthCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(120f, 20f);

        GameObject backgroundObject = new GameObject("Red Background");
        backgroundObject.transform.SetParent(canvasObject.transform, false);
        healthBarBackground = backgroundObject.AddComponent<Image>();
        healthBarBackground.color = new Color(0.8f, 0.05f, 0.05f, 1f);
        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 0f);
        backgroundRect.anchorMax = new Vector2(1f, 1f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;

        GameObject fillObject = new GameObject("Green HP");
        fillObject.transform.SetParent(backgroundObject.transform, false);
        healthBarFill = fillObject.AddComponent<Image>();
        healthBarFill.color = new Color(0.1f, 0.9f, 0.15f, 1f);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.anchoredPosition = Vector2.zero;
        fillRect.sizeDelta = new Vector2(120f, 0f);

        GameObject textObject = new GameObject("HP Text");
        textObject.transform.SetParent(canvasObject.transform, false);
        healthText = textObject.AddComponent<TextMeshProUGUI>();
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.fontSize = 14f;
        healthText.fontStyle = FontStyles.Bold;
        healthText.color = Color.white;
        healthText.text = Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null) return;
        float percent = 0f;
        if (maxHealth > 0f) percent = Mathf.Clamp01(currentHealth / maxHealth);
        RectTransform fillRect = healthBarFill.GetComponent<RectTransform>();
        fillRect.sizeDelta = new Vector2(120f * percent, 0f);
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth);
    }

    private void FindWall()
    {
        if (!attackWallsFirst) { currentWall = null; return; }
        DefenseWall[] walls = FindObjectsOfType<DefenseWall>();
        if (walls == null || walls.Length == 0) { currentWall = null; return; }

        float closestDistance = Mathf.Infinity;
        DefenseWall closestWall = null;
        foreach (DefenseWall wall in walls)
        {
            if (wall == null) continue;
            if (wall.IsDestroyed) continue;
            float distance = Vector2.Distance(transform.position, wall.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestWall = wall;
            }
        }
        currentWall = closestWall;
    }

    private void UpdateWallTarget()
    {
        if (currentWall == null) return;
        if (currentWall.IsDestroyed)
        {
            currentWall = null;
            ResetAttackAnimation();
            return;
        }
        float distance = Vector2.Distance(transform.position, currentWall.transform.position);
        if (distance > attackDistance) MoveTo(currentWall.transform.position);
        else AttackWall();
    }

    private void MoveTo(Vector3 targetPosition)
    {
        if (dead) return;
        ResetAttackAnimation();
        Vector3 direction = targetPosition - transform.position;
        Vector2 moveDir = new Vector2(direction.x, direction.y).normalized;
        transform.position = Vector3.MoveTowards(transform.position, transform.position + (Vector3)moveDir, speed * Time.deltaTime);
        if (moveDir.x > 0.01f) transform.localScale = new Vector3(Mathf.Abs(startScale.x), startScale.y, startScale.z);
        else if (moveDir.x < -0.01f) transform.localScale = new Vector3(-Mathf.Abs(startScale.x), startScale.y, startScale.z);
        float step = Mathf.Sin(Time.time * walkSpeed) * legAngle;
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(0f, 0f, step);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(0f, 0f, -step);
    }

    private void AttackWall()
    {
        if (dead) return;
        StopLegs();
        cooldown += Time.deltaTime;
        AnimateAttack();
        if (handsUp && !attacking && cooldown >= attackCooldown)
        {
            if (currentWall != null && !currentWall.IsDestroyed)
                currentWall.TakeDamage(damage);
            attacking = true;
            cooldown = 0f;
        }
        if (attacking && cooldown >= attackCooldown)
        {
            attacking = false;
            handsUp = false;
            cooldown = 0f;
        }
        if (currentWall == null || currentWall.IsDestroyed)
        {
            currentWall = null;
            ResetAttackAnimation();
        }
    }

    private void AttackHouse()
    {
        if (dead) return;
        StopLegs();
        cooldown += Time.deltaTime;
        AnimateAttack();
        if (handsUp && !attacking && cooldown >= attackCooldown)
        {
            if (house != null) house.TakeDamage(damage);
            attacking = true;
            cooldown = 0f;
        }
        if (attacking && cooldown >= attackCooldown)
        {
            attacking = false;
            handsUp = false;
            cooldown = 0f;
        }
    }

    private void AnimateAttack()
    {
        if (!handsUp)
        {
            float angle = 0f;
            if (leftArm != null)
            {
                angle = Mathf.MoveTowardsAngle(leftArm.localEulerAngles.z, raisedAngle, raisedSpeed * Time.deltaTime);
                leftArm.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
            if (rightArm != null)
                rightArm.localRotation = Quaternion.Euler(0f, 0f, angle);
            if (Mathf.Abs(Mathf.DeltaAngle(angle, raisedAngle)) < 1f)
                handsUp = true;
            return;
        }
        float down = 0f;
        if (leftArm != null)
        {
            down = Mathf.MoveTowardsAngle(leftArm.localEulerAngles.z, 0f, hitSpeed * Time.deltaTime);
            leftArm.localRotation = Quaternion.Euler(0f, 0f, down);
        }
        if (rightArm != null)
            rightArm.localRotation = Quaternion.Euler(0f, 0f, down);
    }

    private void StopLegs()
    {
        if (leftLeg != null) leftLeg.localRotation = Quaternion.identity;
        if (rightLeg != null) rightLeg.localRotation = Quaternion.identity;
    }

    private void ResetAttackAnimation()
    {
        attacking = false;
        handsUp = false;
        cooldown = 0f;
        if (leftArm != null) leftArm.localRotation = Quaternion.identity;
        if (rightArm != null) rightArm.localRotation = Quaternion.identity;
    }

    public void TakeDamage(float damageAmount)
    {
        if (dead) return;
        if (damageAmount <= 0f) return;
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthBar();
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        if (dead) return;
        dead = true;

        if (healthCanvas != null) Destroy(healthCanvas.gameObject);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        enabled = false;

        // ✅ НОВАЯ СИСТЕМА КВЕСТОВ (НОВОГОДНЯЯ)
        if (QuestManager.Instance != null)
        {
            bool isChristmasZombie = gameObject.name.Contains("Christmas") ||
                                     gameObject.name.Contains("NewYear") ||
                                     gameObject.name.Contains("Новогодний");

            if (isChristmasZombie)
            {
                QuestManager.Instance.AddProgress(QuestType.KillChristmasZombies, 1);
            }
        }

        if (GameManager.Instance != null) GameManager.Instance.ZombieKilled();

        if (PathManager.Instance != null)
            PathManager.Instance.OnZombieKilled();

        ZombieDeath death = GetComponent<ZombieDeath>();
        if (death != null) death.Die();
        else Destroy(gameObject);
    }
}