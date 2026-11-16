using System.Collections.Generic;
using UnityEngine;

public class BuildGrid : MonoBehaviour
{
    public static BuildGrid Instance;

    [Header("Grid")]
    public int width = 40;
    public int height = 25;
    public float cellSize = 1f;
    public Vector2 startPosition = new Vector2(-20f, -12f);

    [Header("Visual")]
    public Color freeColor = new Color(0f, 1f, 0f, 0.35f);
    public Color blockedColor = new Color(1f, 0f, 0f, 0.45f);

    [Range(0.1f, 1f)]
    public float visualScale = 0.9f;

    [Header("Blocked Layers (дом, спавнеры)")]
    public LayerMask blockedLayers;

    [Header("Blocked by BaseHealth")]
    [Tooltip("Блокировать клетки по коллайдеру дома")]
    public bool blockByHouse = true;

    [Header("Sorting")]
    public int sortingOrder = -1;

    private HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
    private List<GameObject> spawnedCells = new List<GameObject>();
    private Sprite cellSprite;

    private void Awake()
    {
        Instance = this;
        cellSprite = CreateWhiteSprite();
    }

    public void RegisterOccupied(Vector2Int cell) => occupiedCells.Add(cell);
    public void ClearOccupied() => occupiedCells.Clear();

    public void ShowGrid()
    {
        HideGrid();

        HashSet<Vector2Int> blockedSet = new HashSet<Vector2Int>();

        // =====================================================
        // 1. ДОМ (по BaseHealth)
        // =====================================================
        if (blockByHouse)
        {
            BaseHealth house = FindObjectOfType<BaseHealth>();

            if (house != null)
            {
                Collider2D houseCol = house.GetComponent<Collider2D>();

                if (houseCol != null)
                {
                    Bounds b = houseCol.bounds;
                    Debug.Log($"[BUILD GRID] Дом: bounds = {b.min} .. {b.max}");

                    int minCX = Mathf.FloorToInt((b.min.x - startPosition.x) / cellSize);
                    int maxCX = Mathf.FloorToInt((b.max.x - startPosition.x - 0.0001f) / cellSize);
                    int minCY = Mathf.FloorToInt((b.min.y - startPosition.y) / cellSize);
                    int maxCY = Mathf.FloorToInt((b.max.y - startPosition.y - 0.0001f) / cellSize);

                    for (int cx = minCX; cx <= maxCX; cx++)
                    {
                        for (int cy = minCY; cy <= maxCY; cy++)
                        {
                            if (CellIntersectsBounds(cx, cy, b))
                                blockedSet.Add(new Vector2Int(cx, cy));
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("[BUILD GRID] У BaseHealth нет Collider2D!");
                }
            }
            else
            {
                Debug.LogWarning("[BUILD GRID] BaseHealth не найден в сцене!");
            }
        }

        // =====================================================
        // 2. Объекты на `blockedLayers` (спавнеры и т.д.)
        // =====================================================
        if (blockedLayers.value != 0)
        {
            Collider2D[] hits = Physics2D.OverlapAreaAll(
                new Vector2(startPosition.x, startPosition.y),
                new Vector2(startPosition.x + width * cellSize, startPosition.y + height * cellSize),
                blockedLayers
            );

            foreach (Collider2D hit in hits)
            {
                if (hit == null) continue;
                Bounds b = hit.bounds;

                int minCX = Mathf.FloorToInt((b.min.x - startPosition.x) / cellSize);
                int maxCX = Mathf.FloorToInt((b.max.x - startPosition.x - 0.0001f) / cellSize);
                int minCY = Mathf.FloorToInt((b.min.y - startPosition.y) / cellSize);
                int maxCY = Mathf.FloorToInt((b.max.y - startPosition.y - 0.0001f) / cellSize);

                for (int cx = minCX; cx <= maxCX; cx++)
                {
                    for (int cy = minCY; cy <= maxCY; cy++)
                    {
                        if (CellIntersectsBounds(cx, cy, b))
                            blockedSet.Add(new Vector2Int(cx, cy));
                    }
                }
            }
        }

        // =====================================================
        // 3. Камни
        // =====================================================
        foreach (Vector2Int cell in occupiedCells)
            blockedSet.Add(cell);

        // =====================================================
        // 4. Все клетки
        // =====================================================
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(
                    startPosition.x + (x + 0.5f) * cellSize,
                    startPosition.y + (y + 0.5f) * cellSize,
                    0f);

                GameObject cellGO = new GameObject($"Cell_{x}_{y}");
                cellGO.transform.SetParent(transform, false);
                cellGO.transform.position = pos;
                cellGO.transform.localScale = Vector3.one * (cellSize * visualScale);

                SpriteRenderer sr = cellGO.AddComponent<SpriteRenderer>();
                sr.sprite = cellSprite;
                sr.sortingOrder = sortingOrder;

                BuildCell cell = cellGO.AddComponent<BuildCell>();
                cell.gridX = x;
                cell.gridY = y;

                BoxCollider2D box = cellGO.AddComponent<BoxCollider2D>();
                box.size = Vector2.one;

                bool blocked = blockedSet.Contains(new Vector2Int(x, y));
                sr.color = blocked ? blockedColor : freeColor;
                cell.blocked = blocked;

                spawnedCells.Add(cellGO);
            }
        }

        Debug.Log($"[BUILD GRID] Клеток: {spawnedCells.Count}, заблокировано: {blockedSet.Count}");
    }

    private bool CellIntersectsBounds(int cellX, int cellY, Bounds b)
    {
        float cellMinX = startPosition.x + cellX * cellSize;
        float cellMaxX = cellMinX + cellSize;
        float cellMinY = startPosition.y + cellY * cellSize;
        float cellMaxY = cellMinY + cellSize;

        bool overlapX = cellMaxX > b.min.x && cellMinX < b.max.x;
        bool overlapY = cellMaxY > b.min.y && cellMinY < b.max.y;

        return overlapX && overlapY;
    }

    public void HideGrid()
    {
        foreach (GameObject cell in spawnedCells)
            if (cell != null) Destroy(cell);

        spawnedCells.Clear();
    }

    private Sprite CreateWhiteSprite()
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] colors = new Color[16];
        for (int i = 0; i < 16; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }
}