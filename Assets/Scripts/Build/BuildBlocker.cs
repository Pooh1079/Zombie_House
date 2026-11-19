using UnityEngine;

/// <summary>
/// Вешается на ЛЮБОЙ объект (турель, спавнер, дом, камень...).
/// Блокирует клетки BuildGrid.
///
/// • Если на объекте есть Collider2D и useColliderBounds = true — блокирует все клетки под bounds.
/// • Если коллайдера нет (например, турель, сквозь которую ходят зомби) — блокирует РОВНО ОДНУ клетку по transform.position.
/// </summary>
public class BuildBlocker : MonoBehaviour
{
    [Tooltip("Если выключено — объект не блокирует клетки.")]
    public bool blockCells = true;

    [Tooltip("Использовать границы коллайдера. Если коллайдера нет — используется одна клетка по центру.")]
    public bool useColliderBounds = true;

    [Tooltip("Сколько клеток блокировать вокруг центра, если коллайдера нет. 0 = ровно одна клетка.")]
    public int centerCellRadius = 0;

    private Collider2D col;
    private bool registered;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        TryRegister();
    }

    private void Start()
    {
        if (!registered) TryRegister();
    }

    private void OnDisable()
    {
        Unregister();
    }

    private void OnDestroy()
    {
        Unregister();
    }

    /// <summary>Вызови после перемещения объекта.</summary>
    public void Refresh()
    {
        Unregister();
        TryRegister();
    }

    private void TryRegister()
    {
        if (!blockCells) return;
        if (registered) return;
        if (BuildGrid.Instance == null) return;

        registered = true;

        if (useColliderBounds && col != null)
        {
            BuildGrid.Instance.RegisterOccupiedByBounds(col.bounds, this);
        }
        else
        {
            BuildGrid.Instance.RegisterOccupiedByPoint(
                transform.position,
                centerCellRadius,
                this);
        }
    }

    private void Unregister()
    {
        if (!registered) return;
        if (BuildGrid.Instance == null) { registered = false; return; }

        if (useColliderBounds && col != null)
        {
            BuildGrid.Instance.UnregisterOccupiedByBounds(col.bounds, this);
        }
        else
        {
            BuildGrid.Instance.UnregisterOccupiedByPoint(
                transform.position,
                centerCellRadius,
                this);
        }

        registered = false;
    }
}