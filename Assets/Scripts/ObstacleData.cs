using UnityEngine;

[System.Serializable]
public class ObstacleData
{
    [Header("Префаб")]
    public GameObject prefab;

    [Header("Шанс появления (0–100)")]
    [Range(0f, 100f)]
    public float spawnChance = 20f;

    [Header("Размер в клетках")]
    [Min(1)]
    public int widthCells = 1;

    [Min(1)]
    public int heightCells = 1;

    [Header("Отступ от края (в клетках)")]
    [Min(0)]
    public int edgePadding = 0;
}