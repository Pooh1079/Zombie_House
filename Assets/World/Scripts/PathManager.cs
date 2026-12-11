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

    [Header("House Safe Zone")]
    [Tooltip("Минимальное расстояние (в клетках) от КРАЯ дома до дороги. 1 = 1 клетка зазора.")]
    public int houseSafeRadius = 1;

    [Header("House Connection (только СЛЕВА или СПРАВА)")]
    public int houseOffset = 1;
    public bool allowLeft = true;
    public bool allowRight = true;

    [Header("Tile Visual")]
    [Range(0.1f, 1f)]
    public float tileVisualScale = 0.8f;

    [Header("Turn Tile Orientation")]
    public float turnTileBaseOffset = 0f;

    [Header("Path Gap (зазор между дорогами)")]
    [Tooltip("1 = дороги не касаются боками (диагональ разрешена). 0 = выключено.")]
    public int pathGap = 1;

    [Header("Path Length Limits")]
    [Tooltip("Множитель длины пути. Чем больше, тем больше поворотов он успеет сделать.")]
    [Range(1f, 10f)]
    public float maxPathLengthMultiplier = 4f; // Увеличено, чтобы не было длинных прямых

    [Tooltip("Абсолютный максимум клеток (защита от переполнения).")]
    public int absoluteMaxCells = 200; // Увеличено

    [Header("Auto Skip")]
    [Range(0.1f, 1f)] public float skipThreshold = 0.7f;
    public GameObject skipPanel;
    public UnityEngine.UI.Button skipYesButton;
    public UnityEngine.UI.Button skipNoButton;

    [Header("Debug")]
    public bool logPath = true;

    private const int MaxStraightLength = 5;
    private const int HouseSize = 3;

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

    private static readonly Vector2Int[] Dirs =
    {
        new Vector2Int( 1, 0), new Vector2Int(-1, 0),
        new Vector2Int( 0, 1), new Vector2Int( 0,-1)
    };

    private static readonly Vector2Int[] SideNeighbors = Dirs;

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
        if (spawnerTransform == null || houseTransform == null) return;
        GeneratePath();
    }

    public void GeneratePath()
    {
        if (BuildGrid.Instance == null) return;

        Vector2Int startCell = WorldToGrid(spawnerTransform.position);
        Vector2Int houseCenter = WorldToGrid(houseTransform.position);

        Vector2Int leftCenter = new Vector2Int(houseCenter.x - houseOffset, houseCenter.y);
        Vector2Int rightCenter = new Vector2Int(houseCenter.x + houseOffset, houseCenter.y);

        List<Vector2Int> validEnds = new List<Vector2Int>();
        if (allowLeft && IsInBounds(leftCenter)) validEnds.Add(leftCenter);
        if (allowRight && IsInBounds(rightCenter)) validEnds.Add(rightCenter);

        if (validEnds.Count == 0) return;

        Vector2Int endCell = validEnds[0];
        int bestDist = int.MaxValue;
        foreach (Vector2Int side in validEnds)
        {
            int dist = Mathf.Abs(side.x - startCell.x) + Mathf.Abs(side.y - startCell.y);
            if (dist < bestDist) { bestDist = dist; endCell = side; }
        }

        int targetTurns = GetTargetTurns(pathDifficulty);
        BuildSnakePath(startCell, endCell, houseCenter, targetTurns);

        int minCells = Mathf.Max(2, targetTurns * 2);
        if (pathCells.Count > minCells)
            PrunePathToGoal(startCell, endCell, minCells);

        SpawnTiles();
        pathGenerated = true;
    }

    private bool IsInBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < BuildGrid.Instance.width &&
               cell.y >= 0 && cell.y < BuildGrid.Instance.height;
    }

    private int GetTargetTurns(PathDifficulty diff)
    {
        switch (diff)
        {
            case PathDifficulty.Easy: return 3;
            case PathDifficulty.Medium: return 9;
            case PathDifficulty.Hard: return 15;
            case PathDifficulty.UltraHard: return 30;
            default: return 3;
        }
    }

    private int GetRandomnessWeight(PathDifficulty diff)
    {
        switch (diff)
        {
            case PathDifficulty.Easy: return 1;
            case PathDifficulty.Medium: return 2;
            case PathDifficulty.Hard: return 3;
            case PathDifficulty.UltraHard: return 4;
            default: return 2;
        }
    }

    private void GetSegRange(PathDifficulty diff, out int minSeg, out int maxSeg)
    {
        switch (diff)
        {
            case PathDifficulty.Easy: minSeg = 3; maxSeg = 5; break;
            case PathDifficulty.Medium: minSeg = 2; maxSeg = 4; break;
            case PathDifficulty.Hard: minSeg = 1; maxSeg = 3; break;
            case PathDifficulty.UltraHard: minSeg = 1; maxSeg = 2; break;
            default: minSeg = 2; maxSeg = 4; break;
        }
        if (maxSeg > MaxStraightLength) maxSeg = MaxStraightLength;
        if (minSeg > maxSeg) minSeg = maxSeg;
    }

    private int DistToHouseEdge(Vector2Int cell, Vector2Int houseCenter)
    {
        int hx = HouseSize / 2;
        int hy = HouseSize / 2;
        int x0 = houseCenter.x - hx, x1 = houseCenter.x + hx;
        int y0 = houseCenter.y - hy, y1 = houseCenter.y + hy;

        int dx = 0;
        if (cell.x < x0) dx = x0 - cell.x;
        else if (cell.x > x1) dx = cell.x - x1;

        int dy = 0;
        if (cell.y < y0) dy = y0 - cell.y;
        else if (cell.y > y1) dy = cell.y - y1;

        return dx + dy;
    }

    private bool IsCellHouseSafe(Vector2Int cell, Vector2Int houseCenter, Vector2Int endCell, List<Vector2Int> recentCells)
    {
        if (cell == endCell) return true;
        for (int i = Mathf.Max(0, recentCells.Count - 2); i < recentCells.Count; i++)
            if (recentCells[i] == cell) return true;
        if (Mathf.Abs(cell.x - endCell.x) + Mathf.Abs(cell.y - endCell.y) <= 1) return true;

        return DistToHouseEdge(cell, houseCenter) > houseSafeRadius;
    }

    private bool HasPathGapConflict(Vector2Int cell, HashSet<Vector2Int> visited, List<Vector2Int> recentCells)
    {
        if (pathGap <= 0) return false;

        foreach (var offset in SideNeighbors)
        {
            Vector2Int neighbor = cell + offset;
            if (!visited.Contains(neighbor)) continue;

            bool allowed = false;
            for (int i = Mathf.Max(0, recentCells.Count - 2); i < recentCells.Count; i++)
            {
                if (recentCells[i] == neighbor) { allowed = true; break; }
            }
            if (!allowed) return true;
        }
        return false;
    }

    private bool IsInEndCorridor(Vector2Int cell, Vector2Int endCell, Vector2Int houseCenter)
    {
        int approachDirX = (endCell.x > houseCenter.x) ? -1 : 1;

        for (int i = 1; i <= 3; i++)
        {
            Vector2Int c = new Vector2Int(endCell.x + approachDirX * i, endCell.y);
            if (c == cell) return true;
        }
        return false;
    }

    private void BuildSnakePath(Vector2Int start, Vector2Int end, Vector2Int houseCenter, int targetTurns)
    {
        ClearPath();
        pathCells.Add(start);

        var visited = new HashSet<Vector2Int> { start };
        Vector2Int current = start;
        Vector2Int lastDir = Vector2Int.zero;
        int turnsMade = 0;
        int safety = 50000;

        int minSeg, maxSeg;
        GetSegRange(pathDifficulty, out minSeg, out maxSeg);
        int rndWeight = GetRandomnessWeight(pathDifficulty);

        int spread = 8;
        if (pathDifficulty == PathDifficulty.Medium) spread = 12;
        if (pathDifficulty == PathDifficulty.Hard) spread = 16;
        if (pathDifficulty == PathDifficulty.UltraHard) spread = 22;

        int minX = Mathf.Min(start.x, end.x) - spread;
        int maxX = Mathf.Max(start.x, end.x) + spread;
        int minY = Mathf.Min(start.y, end.y) - spread;
        int maxY = Mathf.Max(start.y, end.y) + spread;

        minX = Mathf.Max(0, minX);
        minY = Mathf.Max(0, minY);
        maxX = Mathf.Min(BuildGrid.Instance.width - 1, maxX);
        maxY = Mathf.Min(BuildGrid.Instance.height - 1, maxY);

        int directDist = Mathf.Abs(end.x - start.x) + Mathf.Abs(end.y - start.y);
        int maxPathCells = Mathf.CeilToInt(directDist + targetTurns * maxPathLengthMultiplier) + 15;
        maxPathCells = Mathf.Min(maxPathCells, absoluteMaxCells);

        var recentCells = new List<Vector2Int> { start };
        bool limitHit = false;

        while (turnsMade < targetTurns && safety > 0 && current != end)
        {
            safety--;
            if (current == end) break;

            if (pathCells.Count >= maxPathCells)
            {
                limitHit = true;
                break;
            }

            var options = new List<Vector2Int>(4);
            foreach (var d in Dirs)
            {
                if (lastDir != Vector2Int.zero && d == -lastDir) continue;
                Vector2Int next = current + d;

                if (!IsInBounds(next)) continue;
                if (next.x < minX || next.x > maxX || next.y < minY || next.y > maxY) continue;
                if (!IsCellHouseSafe(next, houseCenter, end, recentCells)) continue;
                if (IsInEndCorridor(next, end, houseCenter) && next != end) continue;
                if (visited.Contains(next)) continue;
                if (HasPathGapConflict(next, visited, recentCells)) continue;

                options.Add(d);
            }

            if (options.Count == 0) break;

            Vector2Int target = end - current;
            Vector2Int chosen = options[0];
            int bestScore = int.MinValue;
            foreach (var d in options)
            {
                int distAfter = Mathf.Abs(target.x - d.x) + Mathf.Abs(target.y - d.y);
                int score = -distAfter + Random.Range(0, rndWeight);
                if (score > bestScore) { bestScore = score; chosen = d; }
            }

            int segLen = Random.Range(minSeg, maxSeg + 1);
            if (segLen > MaxStraightLength) segLen = MaxStraightLength;

            bool directionChanged = (lastDir != Vector2Int.zero && chosen != lastDir);

            int stepsMade = 0;
            for (int s = 0; s < segLen && safety > 0; s++)
            {
                safety--;
                if (pathCells.Count >= maxPathCells) { limitHit = true; break; }

                Vector2Int next = current + chosen;
                if (!IsInBounds(next)) break;
                if (next.x < minX || next.x > maxX || next.y < minY || next.y > maxY) break;
                if (!IsCellHouseSafe(next, houseCenter, end, recentCells)) break;
                if (IsInEndCorridor(next, end, houseCenter) && next != end) break;
                if (visited.Contains(next)) break;
                if (HasPathGapConflict(next, visited, recentCells)) break;

                current = next;
                visited.Add(current);
                pathCells.Add(current);
                recentCells.Add(current);
                if (recentCells.Count > 4) recentCells.RemoveAt(0);
                lastDir = chosen;
                stepsMade++;

                if (current == end) break;
            }

            if (directionChanged && stepsMade > 0) turnsMade++;
            if (limitHit) break;
        }

        // ФАЗА 2: Аккуратный добор до цели (чтобы не было прямых кишок)
        int phase2Safety = 5000;

        while (current != end && phase2Safety-- > 0)
        {
            int dx = end.x - current.x;
            int dy = end.y - current.y;

            var tryOrder = new List<Vector2Int>();
            Vector2Int towardPrimary = (Mathf.Abs(dx) >= Mathf.Abs(dy))
                ? new Vector2Int(dx > 0 ? 1 : -1, 0)
                : new Vector2Int(0, dy > 0 ? 1 : -1);
            Vector2Int towardSecondary = (towardPrimary.x != 0)
                ? new Vector2Int(0, dy != 0 ? (dy > 0 ? 1 : -1) : 1)
                : new Vector2Int(dx != 0 ? (dx > 0 ? 1 : -1) : 1, 0);

            tryOrder.Add(towardPrimary);
            tryOrder.Add(towardSecondary);
            foreach (var d in Dirs)
                if (!tryOrder.Contains(d)) tryOrder.Add(d);

            Vector2Int chosen = Vector2Int.zero;
            bool found = false;

            foreach (var d in tryOrder)
            {
                if (lastDir != Vector2Int.zero && d == -lastDir) continue;
                Vector2Int next = current + d;
                if (!IsInBounds(next)) continue;
                if (!IsCellHouseSafe(next, houseCenter, end, recentCells)) continue;
                if (visited.Contains(next)) continue;
                if (HasPathGapConflict(next, visited, recentCells)) continue;
                chosen = d; found = true; break;
            }

            if (!found)
            {
                foreach (var d in tryOrder)
                {
                    if (lastDir != Vector2Int.zero && d == -lastDir) continue;
                    Vector2Int next = current + d;
                    if (!IsInBounds(next)) continue;
                    if (!IsCellHouseSafe(next, houseCenter, end, recentCells)) continue;
                    if (visited.Contains(next)) continue;
                    chosen = d; found = true; break;
                }
            }

            if (!found) break;

            current += chosen;
            visited.Add(current);
            pathCells.Add(current);
            recentCells.Add(current);
            if (recentCells.Count > 4) recentCells.RemoveAt(0);
            lastDir = chosen;
        }

        for (int i = pathCells.Count - 1; i > 0; i--)
            if (pathCells[i] == pathCells[i - 1]) pathCells.RemoveAt(i);
    }

    private void PrunePathToGoal(Vector2Int start, Vector2Int end, int minCells)
    {
        if (pathCells.Count < 2) return;

        HashSet<Vector2Int> cellsSet = new HashSet<Vector2Int>(pathCells);
        Dictionary<Vector2Int, List<Vector2Int>> graph = new Dictionary<Vector2Int, List<Vector2Int>>();

        foreach (var cell in pathCells)
        {
            if (!graph.ContainsKey(cell)) graph[cell] = new List<Vector2Int>();
            foreach (var d in Dirs)
            {
                Vector2Int n = cell + d;
                if (cellsSet.Contains(n) && !graph[cell].Contains(n))
                    graph[cell].Add(n);
            }
        }

        if (!graph.ContainsKey(start) || !graph.ContainsKey(end)) return;

        Dictionary<Vector2Int, Vector2Int> parent = new Dictionary<Vector2Int, Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        parent[start] = start;

        bool reached = false;
        while (queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();
            if (cur == end) { reached = true; break; }
            if (!graph.ContainsKey(cur)) continue;
            foreach (var n in graph[cur])
            {
                if (parent.ContainsKey(n)) continue;
                parent[n] = cur;
                queue.Enqueue(n);
            }
        }

        if (!reached) return;

        List<Vector2Int> pruned = new List<Vector2Int>();
        Vector2Int c = end;
        int guard = 0;
        while (c != start && guard++ < 10000)
        {
            pruned.Add(c);
            if (!parent.ContainsKey(c)) break;
            c = parent[c];
        }
        pruned.Add(start);
        pruned.Reverse();

        if (pruned.Count < minCells) return;
        pathCells = pruned;
    }

    private int CountTurns()
    {
        int count = 0;
        for (int i = 1; i < pathCells.Count - 1; i++)
        {
            Vector2Int prev = pathCells[i - 1];
            Vector2Int curr = pathCells[i];
            Vector2Int next = pathCells[i + 1];
            if ((curr - prev) != (next - curr)) count++;
        }
        return count;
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
            tileObj.transform.position = worldPos;
            tileObj.transform.localScale = new Vector3(
                BuildGrid.Instance.cellSize * tileVisualScale,
                BuildGrid.Instance.cellSize * tileVisualScale,
                1f
            );
            spawnedTiles.Add(tileObj);

            float angle = isStraight ? GetStraightAngle(i) : GetTurnAngle(i);
            tileObj.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    private bool IsStraight(int index)
    {
        if (index <= 0 || index >= pathCells.Count - 1) return true;
        Vector2Int prev = pathCells[index - 1];
        Vector2Int curr = pathCells[index];
        Vector2Int next = pathCells[index + 1];
        return (curr - prev) == (next - curr);
    }

    private float GetStraightAngle(int index)
    {
        Vector2Int prev, next;
        if (index <= 0) { prev = pathCells[0]; next = pathCells[Mathf.Min(1, pathCells.Count - 1)]; }
        else if (index >= pathCells.Count - 1) { prev = pathCells[Mathf.Max(0, pathCells.Count - 2)]; next = pathCells[pathCells.Count - 1]; }
        else { prev = pathCells[index - 1]; next = pathCells[index + 1]; }

        Vector2Int dir = next - prev;
        if (Mathf.Abs(dir.y) > Mathf.Abs(dir.x)) return 0f;
        return 90f;
    }

    private float GetTurnAngle(int index)
    {
        if (index <= 0 || index >= pathCells.Count - 1) return turnTileBaseOffset;

        Vector2Int prev = pathCells[index - 1];
        Vector2Int curr = pathCells[index];
        Vector2Int next = pathCells[index + 1];

        Vector2Int dirIn = curr - prev;
        Vector2Int dirOut = next - curr;

        float baseAngle = 0f;

        if (dirIn == new Vector2Int(0, -1) && dirOut == new Vector2Int(-1, 0)) baseAngle = 0f;
        else if (dirIn == new Vector2Int(0, -1) && dirOut == new Vector2Int(1, 0)) baseAngle = 270f;
        else if (dirIn == new Vector2Int(1, 0) && dirOut == new Vector2Int(0, 1)) baseAngle = 90f;
        else if (dirIn == new Vector2Int(1, 0) && dirOut == new Vector2Int(0, -1)) baseAngle = 180f;
        else if (dirIn == new Vector2Int(0, 1) && dirOut == new Vector2Int(-1, 0)) baseAngle = 180f;
        else if (dirIn == new Vector2Int(0, 1) && dirOut == new Vector2Int(1, 0)) baseAngle = 90f;
        else if (dirIn == new Vector2Int(-1, 0) && dirOut == new Vector2Int(0, 1)) baseAngle = 270f;
        else if (dirIn == new Vector2Int(-1, 0) && dirOut == new Vector2Int(0, -1)) baseAngle = 0f;

        return baseAngle + turnTileBaseOffset;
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
        if (IsLastWave()) return;

        int threshold = Mathf.FloorToInt(plannedThisWave * skipThreshold);
        if (killedThisWave < threshold) return;
        skipPanelShownThisWave = true;
        ShowSkipPanel();
    }

    private bool IsLastWave()
    {
        if (WaveManager.Instance == null) return false;
        return WaveManager.Instance.currentWave >= WaveManager.Instance.maxWaves;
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
        if (IsLastWave()) return;
        if (skipPanel == null) return;
        skipPanel.SetActive(true);
    }

    private void OnSkipYes()
    {
        if (IsLastWave())
        {
            skipConfirmed = false;
            if (skipPanel != null) skipPanel.SetActive(false);
            return;
        }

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