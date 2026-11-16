using System.Collections.Generic;
using UnityEngine;

public enum ObstacleDifficulty
{
    Easy,
    Medium,
    Hard,
    UltraHard
}

public class ObstacleManager : MonoBehaviour
{
    public static ObstacleManager Instance;

    [Header("Difficulty")]
    public ObstacleDifficulty difficulty = ObstacleDifficulty.Easy;

    [Header("Easy")]
    public int easyMinDistanceFromHouse = 4;
    public int easyCountMin = 12;
    public int easyCountMax = 15;

    [Header("Medium")]
    public int mediumMinDistanceFromHouse = 3;
    public int mediumCountMin = 18;
    public int mediumCountMax = 22;

    [Header("Hard")]
    public int hardMinDistanceFromHouse = 2;
    public int hardCountMin = 26;
    public int hardCountMax = 30;

    [Header("Ultra Hard")]
    public int ultraMinDistanceFromHouse = 0;
    public int ultraCountMin = 32;
    public int ultraCountMax = 38;

    [Header("Obstacle Prefabs")]
    public ObstacleData[] obstacles;

    [Header("References")]
    public BuildGrid buildGrid;
    public Transform house;

    [Tooltip("Размер дома в клетках (ширина × высота)")]
    public Vector2Int houseSizeCells = new Vector2Int(3, 3);

    [Header("Parent")]
    public Transform obstaclesParent;

    [Header("Spawn Area")]
    public int maxDistanceFromHouse = 10;

    [Header("Debug")]
    public bool logSpawn = true;

    private List<Vector2Int> occupiedCells = new List<Vector2Int>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (obstaclesParent == null)
            obstaclesParent = transform;

        SpawnAll();
    }

    public void SpawnAll()
    {
        if (buildGrid == null) { Debug.LogError("NO buildGrid"); return; }
        if (obstacles == null || obstacles.Length == 0) { Debug.LogError("NO obstacles"); return; }

        for (int i = obstaclesParent.childCount - 1; i >= 0; i--)
            Destroy(obstaclesParent.GetChild(i).gameObject);

        occupiedCells.Clear();
        buildGrid.ClearOccupied();

        int countMin, countMax, minDist;
        GetDifficultySettings(out countMin, out countMax, out minDist);

        int count = Random.Range(countMin, countMax + 1);

        int placed = 0;
        int attempts = 0;
        int maxAttempts = count * 50;

        while (placed < count && attempts < maxAttempts)
        {
            attempts++;
            ObstacleData data = GetRandomObstacleByChance();
            if (data == null) continue;

            Vector2Int gridPos;
            if (!FindRandomCell(out gridPos, minDist)) continue;
            if (!CanPlace(gridPos, data.widthCells, data.heightCells)) continue;

            Vector3 worldPos = GetWorldPosition(gridPos, data.widthCells, data.heightCells);
            GameObject obj = Instantiate(data.prefab, worldPos, Quaternion.identity, obstaclesParent);
            obj.name = $"Obstacle_{placed}";

            for (int dx = 0; dx < data.widthCells; dx++)
            {
                for (int dy = 0; dy < data.heightCells; dy++)
                {
                    Vector2Int cell = new Vector2Int(gridPos.x + dx, gridPos.y + dy);
                    occupiedCells.Add(cell);
                    buildGrid.RegisterOccupied(cell);
                }
            }
            placed++;
        }

        if (logSpawn)
            Debug.Log($"OBSTACLE [{difficulty}]: заспавнено {placed}/{count}");
    }

    private void GetDifficultySettings(out int countMin, out int countMax, out int minDist)
    {
        switch (difficulty)
        {
            case ObstacleDifficulty.Easy:
                countMin = easyCountMin; countMax = easyCountMax; minDist = easyMinDistanceFromHouse; break;
            case ObstacleDifficulty.Medium:
                countMin = mediumCountMin; countMax = mediumCountMax; minDist = mediumMinDistanceFromHouse; break;
            case ObstacleDifficulty.Hard:
                countMin = hardCountMin; countMax = hardCountMax; minDist = hardMinDistanceFromHouse; break;
            case ObstacleDifficulty.UltraHard:
                countMin = ultraCountMin; countMax = ultraCountMax; minDist = ultraMinDistanceFromHouse; break;
            default:
                countMin = easyCountMin; countMax = easyCountMax; minDist = easyMinDistanceFromHouse; break;
        }
    }

    private bool FindRandomCell(out Vector2Int result, int minDistFromHouse)
    {
        result = Vector2Int.zero;

        if (house == null)
        {
            result = new Vector2Int(Random.Range(0, buildGrid.width), Random.Range(0, buildGrid.height));
            return true;
        }

        Vector2Int houseGrid = WorldToGrid(house.position);

        for (int tries = 0; tries < 100; tries++)
        {
            int offsetX = Random.Range(-maxDistanceFromHouse, maxDistanceFromHouse + 1);
            int offsetY = Random.Range(-maxDistanceFromHouse, maxDistanceFromHouse + 1);

            int x = houseGrid.x + offsetX;
            int y = houseGrid.y + offsetY;

            if (x < 0 || x >= buildGrid.width) continue;
            if (y < 0 || y >= buildGrid.height) continue;

            Vector2Int candidate = new Vector2Int(x, y);

            // ⚠️ НЕ НА ДОМЕ
            if (IsOnHouse(candidate)) continue;

            if (minDistFromHouse > 0)
            {
                int dist = Mathf.Abs(offsetX) + Mathf.Abs(offsetY);
                if (dist < minDistFromHouse) continue;
            }

            if (IsNearSpawner(candidate)) continue;

            result = candidate;
            return true;
        }

        return false;
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt((worldPos.x - buildGrid.startPosition.x) / buildGrid.cellSize);
        int y = Mathf.FloorToInt((worldPos.y - buildGrid.startPosition.y) / buildGrid.cellSize);
        return new Vector2Int(x, y);
    }

    private bool IsOnHouse(Vector2Int cell)
    {
        if (house == null) return false;

        Vector2Int houseGrid = WorldToGrid(house.position);

        int houseMinX = houseGrid.x - houseSizeCells.x / 2;
        int houseMaxX = houseMinX + houseSizeCells.x - 1;
        int houseMinY = houseGrid.y - houseSizeCells.y / 2;
        int houseMaxY = houseMinY + houseSizeCells.y - 1;

        return cell.x >= houseMinX && cell.x <= houseMaxX &&
               cell.y >= houseMinY && cell.y <= houseMaxY;
    }

    private bool CanPlace(Vector2Int origin, int widthCells, int heightCells)
    {
        if (origin.x + widthCells > buildGrid.width) return false;
        if (origin.y + heightCells > buildGrid.height) return false;
        if (origin.x < 0 || origin.y < 0) return false;

        for (int dx = 0; dx < widthCells; dx++)
        {
            for (int dy = 0; dy < heightCells; dy++)
            {
                Vector2Int cell = new Vector2Int(origin.x + dx, origin.y + dy);
                if (occupiedCells.Contains(cell)) return false;
            }
        }
        return true;
    }

    private bool IsNearSpawner(Vector2Int cell)
    {
        ZombieSpawner[] spawners = FindObjectsOfType<ZombieSpawner>();
        Vector3 cellWorld = GetCellCenter(cell, 1, 1);

        foreach (ZombieSpawner spawner in spawners)
        {
            if (spawner == null || spawner.spawnPoint == null) continue;
            if (Vector3.Distance(cellWorld, spawner.spawnPoint.position) < buildGrid.cellSize * 1.5f)
                return true;
        }
        return false;
    }

    private Vector3 GetCellCenter(Vector2Int origin, int w, int h)
    {
        float x = buildGrid.startPosition.x + (origin.x + w / 2f) * buildGrid.cellSize;
        float y = buildGrid.startPosition.y + (origin.y + h / 2f) * buildGrid.cellSize;
        return new Vector3(x, y, 0f);
    }

    // ⚠️ ИСПРАВЛЕННЫЙ МЕТОД (был баг — `w/2f` без скобок)
    private Vector3 GetWorldPosition(Vector2Int origin, int w, int h)
    {
        return GetCellCenter(origin, w, h);
    }

    private ObstacleData GetRandomObstacleByChance()
    {
        float total = 0f;
        foreach (ObstacleData d in obstacles)
        {
            if (d == null || d.prefab == null) continue;
            if (d.spawnChance <= 0f) continue;
            total += d.spawnChance;
        }
        if (total <= 0f) return null;

        float roll = Random.Range(0f, total);
        float cur = 0f;
        foreach (ObstacleData d in obstacles)
        {
            if (d == null || d.prefab == null) continue;
            if (d.spawnChance <= 0f) continue;
            cur += d.spawnChance;
            if (roll < cur) return d;
        }
        return obstacles[obstacles.Length - 1];
    }

    private void OnDrawGizmosSelected()
    {
        if (buildGrid == null || house == null) return;

        Gizmos.color = Color.red;

        Vector2Int houseGrid = WorldToGrid(house.position);

        Vector3 houseCenter = new Vector3(
            buildGrid.startPosition.x + (houseGrid.x + 0.5f) * buildGrid.cellSize,
            buildGrid.startPosition.y + (houseGrid.y + 0.5f) * buildGrid.cellSize,
            0f);

        Gizmos.DrawWireCube(houseCenter, new Vector3(
            houseSizeCells.x * buildGrid.cellSize,
            houseSizeCells.y * buildGrid.cellSize,
            0f
        ));
    }
}