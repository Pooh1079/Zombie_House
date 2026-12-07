using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager Instance;

    [Header("Path Tiles")]
    public PathTileData straightTile;
    public PathTileData turnTile;

    [Header("Path Settings")]
    public Transform spawnerTransform;
    public Transform houseTransform;
    public PathDifficulty pathDifficulty = PathDifficulty.Easy;

    [Header("Segment Settings")]
    public int minSegmentLength = 2;
    public int maxSegmentLength = 5;

    [Header("House Safe Zone")]
    public int houseSafeRadius = 1;

    [Header("House Connection")]
    public int houseOffset = 2;
    public bool pickNearestSide = true;

    [Header("Auto Skip")]
    [Range(0.1f, 1f)] public float skipThreshold = 0.7f;
    public GameObject skipPanel;
    public UnityEngine.UI.Button skipYesButton;
    public UnityEngine.UI.Button skipNoButton;

    [Header("Debug")]
    public bool logPath = true;

    private List<Vector2Int> pathCells = new List<Vector2Int>();
    private List<Vector3> waypoints = new List<Vector3>();
    private readonly List<GameObject> spawnedTiles = new List<GameObject>();
    private bool pathGenerated = false;

    private bool skipPanelShownThisWave = false;
    private bool skipConfirmed = false;
    private int killedThisWave = 0;
    private int plannedThisWave = 0;

    public List<Vector3> Waypoints => waypoints;
    public bool HasPath => pathGenerated && waypoints.Count > 0;

    private void Awake()
    {
        Instance = this;

        if (skipYesButton != null)
        {
            skipYesButton.onClick.RemoveAllListeners();
            skipYesButton.onClick.AddListener(OnSkipYes);
        }
        if (skipNoButton != null)
        {
            skipNoButton.onClick.RemoveAllListeners();
            skipNoButton.onClick.AddListener(OnSkipNo);
        }
    }

    private void Start()
    {
        if (spawnerTransform == null || houseTransform == null)
        {
            Debug.LogWarning("[PATH] Spawner или House не назначены.");
            return;
        }
        GeneratePath();
    }

    public void GeneratePath()
    {
        if (BuildGrid.Instance == null)
        {
            Debug.LogError("[PATH] BuildGrid.Instance = null!");
            return;
        }

        if (straightTile == null || turnTile == null ||
            straightTile.prefab == null || turnTile.prefab == null)
        {
            Debug.LogError("[PATH] Префабы дорожки не назначены!");
            return;
        }

        ClearPath();

        Vector2Int startCell = WorldToGrid(spawnerTransform.position);
        Vector2Int houseCenter = WorldToGrid(houseTransform.position);

        Vector2Int top = new Vector2Int(houseCenter.x, houseCenter.y + houseOffset);
        Vector2Int bottom = new Vector2Int(houseCenter.x, houseCenter.y - houseOffset);
        Vector2Int left = new Vector2Int(houseCenter.x - houseOffset, houseCenter.y);
        Vector2Int right = new Vector2Int(houseCenter.x + houseOffset, houseCenter.y);

        Vector2Int[] sides = { top, bottom, left, right };

        Vector2Int endCell;
        if (pickNearestSide)
        {
            endCell = top;
            int bestDist = int.MaxValue;
            foreach (Vector2Int side in sides)
            {
                if (side.x < 0 || side.x >= BuildGrid.Instance.width) continue;
                if (side.y < 0 || side.y >= BuildGrid.Instance.height) continue;

                int dist = Mathf.Abs(side.x - startCell.x) + Mathf.Abs(side.y - startCell.y);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    endCell = side;
                }
            }
        }
        else
        {
            List<Vector2Int> valid = new List<Vector2Int>();
            foreach (Vector2Int side in sides)
            {
                if (side.x < 0 || side.x >= BuildGrid.Instance.width) continue;
                if (side.y < 0 || side.y >= BuildGrid.Instance.height) continue;
                valid.Add(side);
            }
            endCell = valid.Count > 0 ? valid[Random.Range(0, valid.Count)] : top;
        }

        if (logPath)
            Debug.Log($"[PATH] Спавнер: {startCell} | Дом: {houseCenter} | Цель: {endCell}");

        int turnCount = GetTurnCount(pathDifficulty);

        BuildPathWithSegments(startCell, endCell, turnCount, houseCenter);

        SpawnTiles();

        pathGenerated = true;

        if (logPath)
            Debug.Log($"[PATH] Дорожка создана: {pathCells.Count} клеток, {turnCount} поворотов.");
    }

    private int GetTurnCount(PathDifficulty diff)
    {
        switch (diff)
        {
            case PathDifficulty.Easy: return Random.Range(1, 5);
            case PathDifficulty.Medium: return Random.Range(4, 8);
            case PathDifficulty.Hard: return Random.Range(7, 16);
            case PathDifficulty.UltraHard: return Random.Range(13, 21);
            default: return 1;
        }
    }

    private void BuildPathWithSegments(Vector2Int start, Vector2Int end, int turns, Vector2Int houseCenter)
    {
        pathCells.Clear();
        pathCells.Add(start);

        Vector2Int current = start;

        int dirX = 0, dirY = 0;

        if (Mathf.Abs(end.x - start.x) > Mathf.Abs(end.y - start.y))
            dirX = (end.x > start.x) ? 1 : -1;
        else
            dirY = (end.y > start.y) ? 1 : -1;

        int turnsMade = 0;
        int safety = 100;

        while (current != end && turnsMade < turns && safety > 0)
        {
            safety--;

            if (turnsMade >= turns - 1)
            {
                while (current != end && safety > 0)
                {
                    safety--;
                    Vector2Int next = current;

                    if (current.x != end.x) next.x += (end.x > current.x) ? 1 : -1;
                    else if (current.y != end.y) next.y += (end.y > current.y) ? 1 : -1;

                    int distToHouse = Mathf.Abs(next.x - houseCenter.x) + Mathf.Abs(next.y - houseCenter.y);
                    if (distToHouse <= houseSafeRadius) break;

                    current = next;
                    pathCells.Add(current);
                }
                break;
            }

            int segLen = Random.Range(minSegmentLength, maxSegmentLength + 1);
            int steps = 0;

            while (steps < segLen && current != end)
            {
                Vector2Int next = current + new Vector2Int(dirX, dirY);

                if (next.x < 0 || next.x >= BuildGrid.Instance.width) break;
                if (next.y < 0 || next.y >= BuildGrid.Instance.height) break;

                int distToHouse = Mathf.Abs(next.x - houseCenter.x) + Mathf.Abs(next.y - houseCenter.y);
                if (distToHouse <= houseSafeRadius) break;

                current = next;
                pathCells.Add(current);
                steps++;

                if (current == end) break;
            }

            if (current == end) break;

            if (dirX != 0)
            {
                dirX = 0;
                dirY = (end.y > current.y) ? 1 : ((end.y < current.y) ? -1 : (Random.Range(0, 2) == 0 ? 1 : -1));
            }
            else
            {
                dirY = 0;
                dirX = (end.x > current.x) ? 1 : ((end.x < current.x) ? -1 : (Random.Range(0, 2) == 0 ? 1 : -1));
            }

            turnsMade++;
        }

        while (current != end && safety > 0)
        {
            safety--;
            Vector2Int next = current;

            if (current.x != end.x) next.x += (end.x > current.x) ? 1 : -1;
            else if (current.y != end.y) next.y += (end.y > current.y) ? 1 : -1;

            int distToHouse = Mathf.Abs(next.x - houseCenter.x) + Mathf.Abs(next.y - houseCenter.y);
            if (distToHouse <= houseSafeRadius) break;

            current = next;
            pathCells.Add(current);
        }

        for (int i = pathCells.Count - 1; i > 0; i--)
            if (pathCells[i] == pathCells[i - 1])
                pathCells.RemoveAt(i);

        string pathStr = "";
        for (int i = 0; i < pathCells.Count; i++)
            pathStr += pathCells[i] + " ";
        Debug.Log($"[PATH] Путь: {pathStr} | Поворотов: {turnsMade}");
    }

    private void SpawnTiles()
    {
        if (pathCells.Count < 2) return;

        for (int i = 0; i < pathCells.Count; i++)
        {
            Vector2Int cell = pathCells[i];

            BuildGrid.Instance.RegisterOccupied(cell);

            Vector3 worldPos = GridToWorld(cell);
            waypoints.Add(worldPos);

            bool isStraight = IsStraight(i);
            PathTileData tile = isStraight ? straightTile : turnTile;

            if (tile == null || tile.prefab == null) continue;

            GameObject tileObj = Instantiate(tile.prefab, worldPos, Quaternion.identity);
            tileObj.name = $"PathTile_{i}";
            spawnedTiles.Add(tileObj);

            float angle = isStraight ? GetStraightAngle(i) : GetTurnAngle(i);
            tileObj.transform.rotation = Quaternion.Euler(0, 0, angle);

            if (logPath)
                Debug.Log($"[PATH] Tile {i}: cell={cell}, isStraight={isStraight}, angle={angle}");
        }
    }

    private bool IsStraight(int index)
    {
        if (index <= 0 || index >= pathCells.Count - 1)
            return true;

        Vector2Int prev = pathCells[index - 1];
        Vector2Int curr = pathCells[index];
        Vector2Int next = pathCells[index + 1];

        Vector2Int dirIn = curr - prev;
        Vector2Int dirOut = next - curr;

        return dirIn == dirOut;
    }

    private float GetStraightAngle(int index)
    {
        Vector2Int prev, next;

        if (index <= 0)
        {
            prev = pathCells[0];
            next = pathCells[Mathf.Min(1, pathCells.Count - 1)];
        }
        else if (index >= pathCells.Count - 1)
        {
            prev = pathCells[Mathf.Max(0, pathCells.Count - 2)];
            next = pathCells[pathCells.Count - 1];
        }
        else
        {
            prev = pathCells[index - 1];
            next = pathCells[index + 1];
        }

        Vector2Int dir = next - prev;
        if (Mathf.Abs(dir.y) > Mathf.Abs(dir.x)) return 0f;
        return 90f;
    }

    private float GetTurnAngle(int index)
    {
        if (index <= 0 || index >= pathCells.Count - 1) return 0f;

        Vector2Int prev = pathCells[index - 1];
        Vector2Int curr = pathCells[index];
        Vector2Int next = pathCells[index + 1];

        Vector2Int dirIn = curr - prev;
        Vector2Int dirOut = next - curr;

        if (dirIn == new Vector2Int(1, 0) && dirOut == new Vector2Int(0, 1)) return 0f;
        if (dirIn == new Vector2Int(1, 0) && dirOut == new Vector2Int(0, -1)) return 90f;
        if (dirIn == new Vector2Int(-1, 0) && dirOut == new Vector2Int(0, -1)) return 180f;
        if (dirIn == new Vector2Int(-1, 0) && dirOut == new Vector2Int(0, 1)) return 270f;

        if (dirIn == new Vector2Int(0, 1) && dirOut == new Vector2Int(1, 0)) return 270f;
        if (dirIn == new Vector2Int(0, 1) && dirOut == new Vector2Int(-1, 0)) return 180f;
        if (dirIn == new Vector2Int(0, -1) && dirOut == new Vector2Int(1, 0)) return 0f;
        if (dirIn == new Vector2Int(0, -1) && dirOut == new Vector2Int(-1, 0)) return 90f;

        return 0f;
    }

    private void ClearPath()
    {
        foreach (GameObject tile in spawnedTiles)
            if (tile != null) Destroy(tile);
        spawnedTiles.Clear();
        pathCells.Clear();
        waypoints.Clear();
        pathGenerated = false;
    }

    public void OnZombieKilled()
    {
        killedThisWave++;
        if (skipPanelShownThisWave || skipConfirmed) return;
        if (plannedThisWave <= 0) return;
        int threshold = Mathf.FloorToInt(plannedThisWave * skipThreshold);
        if (killedThisWave < threshold) return;
        skipPanelShownThisWave = true;
        ShowSkipPanel();
    }

    public void ResetWaveSkip(int planned)
    {
        plannedThisWave = planned;
        killedThisWave = 0;
        skipPanelShownThisWave = false;
        skipConfirmed = false;
    }

    private void ShowSkipPanel()
    {
        if (skipPanel == null) return;
        skipPanel.SetActive(true);
    }

    private void OnSkipYes()
    {
        skipConfirmed = true;
        if (skipPanel != null) skipPanel.SetActive(false);
        Debug.Log("[PATH] Авто-скип: ДА.");
    }

    private void OnSkipNo()
    {
        if (skipPanel != null) skipPanel.SetActive(false);
        Debug.Log("[PATH] Авто-скип: НЕТ.");
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt((worldPos.x - BuildGrid.Instance.startPosition.x) / BuildGrid.Instance.cellSize);
        int y = Mathf.FloorToInt((worldPos.y - BuildGrid.Instance.startPosition.y) / BuildGrid.Instance.cellSize);
        return new Vector2Int(x, y);
    }

    private Vector3 GridToWorld(Vector2Int cell)
    {
        float x = BuildGrid.Instance.startPosition.x + (cell.x + 0.5f) * BuildGrid.Instance.cellSize;
        float y = BuildGrid.Instance.startPosition.y + (cell.y + 0.5f) * BuildGrid.Instance.cellSize;
        return new Vector3(x, y, 0f);
    }
}

public enum PathDifficulty
{
    Easy,
    Medium,
    Hard,
    UltraHard
}

public enum WorldDifficulty
{
    None = -1,
    Easy = 0,
    Medium = 1,
    Hard = 2,
    UltraHard = 3
}