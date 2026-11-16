using UnityEngine;

public class RockBlock : MonoBehaviour
{
    [Header("Rock Settings")]
    [Tooltip(" оличество клеток, которые занимает этот камень.")]
    [Min(1)]
    public int cellsSize = 1;

    [Header("Visual")]
    [Range(0f, 1f)]
    public float transparency = 0.55f;

    private SpriteRenderer spriteRenderer;

    private BuildCell[] occupiedCells;

    private void Awake()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();

        UpdateTransparency();
    }

    public void Setup(BuildCell[] cells)
    {
        occupiedCells = cells;

        BlockCells();
    }

    private void BlockCells()
    {
        if (occupiedCells == null)
            return;

        foreach (BuildCell cell in occupiedCells)
        {
            if (cell == null)
                continue;

            cell.SetBlocked(true);
        }
    }

    private void UpdateTransparency()
    {
        if (spriteRenderer == null)
            return;

        Color color =
            spriteRenderer.color;

        color.a = transparency;

        spriteRenderer.color = color;
    }

    public BuildCell[] GetOccupiedCells()
    {
        return occupiedCells;
    }
}