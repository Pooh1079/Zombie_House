using UnityEngine;

[CreateAssetMenu(fileName = "NewPathTile", menuName = "World/Path Tile")]
public class PathTileData : ScriptableObject
{
    [Header("Prefab")]
    [Tooltip("Префаб части дорожки (прямая или поворот)")]
    public GameObject prefab;

    [Header("Type")]
    public PathTileType tileType = PathTileType.Straight;

    [Header("Size")]
    [Tooltip("Размер в клетках (обычно 1×1)")]
    public Vector2Int sizeInCells = new Vector2Int(1, 1);
}

public enum PathTileType
{
    Straight,   // Прямая: | или —
    Turn        // Поворот: └ ┌ ┐ ┘
}