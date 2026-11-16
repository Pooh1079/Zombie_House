using System.Collections.Generic;
using UnityEngine;

public class RockManager : MonoBehaviour
{
    public static RockManager Instance;

    [Header("Rock Prefab")]
    [Tooltip("ѕрефаб камн€, который будет создаватьс€ на карте.")]
    public GameObject rockPrefab;

    [Header("Build Cells")]
    [Tooltip("¬се клетки, на которых можно размещать камни.")]
    public List<BuildCell> buildCells =
        new List<BuildCell>();

    [Header("Spawn Settings")]
    [Tooltip(" оличество обычных камней на 1 клетку.")]
    [Min(0)]
    public int oneCellRocks = 5;

    [Tooltip(" оличество больших камней на 4 клетки.")]
    [Min(0)]
    public int fourCellRocks = 1;

    [Header("Four Cell Rock")]
    [Tooltip("ѕрефаб большого камн€ на 4 клетки. ћожно оставить пустым, если пока нужен только обычный.")]
    public GameObject fourCellRockPrefab;

    [Header("Start")]
    [Tooltip("—оздавать камни автоматически при запуске сцены.")]
    public bool spawnOnStart = true;

    private List<GameObject> spawnedRocks =
        new List<GameObject>();

    private void Awake()
    {
        if (
            Instance != null &&
            Instance != this
        )
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (!spawnOnStart)
            return;

        SpawnRocks();
    }

    public void SpawnRocks()
    {
        ClearRocks();

        if (rockPrefab == null)
        {
            Debug.LogError(
                "RockManager: Rock Prefab не назначен!"
            );

            return;
        }

        if (
            buildCells == null ||
            buildCells.Count == 0
        )
        {
            Debug.LogError(
                "RockManager: Build Cells не назначены!"
            );

            return;
        }

        SpawnOneCellRocks();

        if (
            fourCellRockPrefab != null &&
            fourCellRocks > 0
        )
        {
            SpawnFourCellRocks();
        }
    }

    private void SpawnOneCellRocks()
    {
        List<BuildCell> freeCells =
            GetFreeCells();

        int count =
            Mathf.Min(
                oneCellRocks,
                freeCells.Count
            );

        for (int i = 0; i < count; i++)
        {
            int randomIndex =
                Random.Range(
                    0,
                    freeCells.Count
                );

            BuildCell cell =
                freeCells[randomIndex];

            freeCells.RemoveAt(
                randomIndex
            );

            SpawnSingleRock(
                cell
            );
        }
    }

    private void SpawnFourCellRocks()
    {
        for (
            int i = 0;
            i < fourCellRocks;
            i++
        )
        {
            BuildCell[] cells =
                FindFourFreeCells();

            if (
                cells == null ||
                cells.Length != 4
            )
            {
                Debug.LogWarning(
                    "RockManager: не найдено 4 свободные клетки дл€ большого камн€."
                );

                return;
            }

            SpawnFourRock(
                cells
            );
        }
    }

    private void SpawnSingleRock(
        BuildCell cell
    )
    {
        if (cell == null)
            return;

        GameObject rockObject =
            Instantiate(
                rockPrefab,
                cell.transform.position,
                Quaternion.identity
            );

        spawnedRocks.Add(
            rockObject
        );

        RockBlock rockBlock =
            rockObject.GetComponent<RockBlock>();

        if (rockBlock == null)
        {
            Debug.LogError(
                "RockManager: на Rock Prefab нет RockBlock!"
            );

            return;
        }

        rockBlock.Setup(
            new BuildCell[]
            {
                cell
            }
        );

        Debug.Log(
            "RockManager: создан камень на клетке."
        );
    }

    private void SpawnFourRock(
        BuildCell[] cells
    )
    {
        if (
            fourCellRockPrefab == null
        )
        {
            Debug.LogError(
                "RockManager: Four Cell Rock Prefab не назначен!"
            );

            return;
        }

        Vector3 center =
            Vector3.zero;

        foreach (BuildCell cell in cells)
        {
            center +=
                cell.transform.position;
        }

        center /= cells.Length;

        GameObject rockObject =
            Instantiate(
                fourCellRockPrefab,
                center,
                Quaternion.identity
            );

        spawnedRocks.Add(
            rockObject
        );

        RockBlock rockBlock =
            rockObject.GetComponent<RockBlock>();

        if (rockBlock == null)
        {
            Debug.LogError(
                "RockManager: на Four Cell Rock Prefab нет RockBlock!"
            );

            return;
        }

        rockBlock.Setup(
            cells
        );

        Debug.Log(
            "RockManager: создан большой камень на 4 клетки."
        );
    }

    private List<BuildCell> GetFreeCells()
    {
        List<BuildCell> freeCells =
            new List<BuildCell>();

        foreach (BuildCell cell in buildCells)
        {
            if (cell == null)
                continue;

            if (cell.blocked)
                continue;

            freeCells.Add(
                cell
            );
        }

        return freeCells;
    }

    private BuildCell[] FindFourFreeCells()
    {
        foreach (BuildCell first in buildCells)
        {
            if (first == null)
                continue;

            if (first.blocked)
                continue;

            BuildCell second = null;
            BuildCell third = null;
            BuildCell fourth = null;

            float cellSize = 1f;

            // »щем клетки справа/слева/сверху/снизу.
            second =
                FindCellAtPosition(
                    first.transform.position +
                    Vector3.right * cellSize
                );

            third =
                FindCellAtPosition(
                    first.transform.position +
                    Vector3.up * cellSize
                );

            if (
                second != null &&
                third != null &&
                !second.blocked &&
                !third.blocked
            )
            {
                fourth =
                    FindCellAtPosition(
                        first.transform.position +
                        Vector3.right * cellSize +
                        Vector3.up * cellSize
                    );

                if (
                    fourth != null &&
                    !fourth.blocked
                )
                {
                    return new BuildCell[]
                    {
                        first,
                        second,
                        third,
                        fourth
                    };
                }
            }

            // ѕробуем вариант слева.
            second =
                FindCellAtPosition(
                    first.transform.position +
                    Vector3.left * cellSize
                );

            if (
                second != null &&
                third != null &&
                !second.blocked &&
                !third.blocked
            )
            {
                fourth =
                    FindCellAtPosition(
                        first.transform.position +
                        Vector3.left * cellSize +
                        Vector3.up * cellSize
                    );

                if (
                    fourth != null &&
                    !fourth.blocked
                )
                {
                    return new BuildCell[]
                    {
                        first,
                        second,
                        third,
                        fourth
                    };
                }
            }
        }

        return null;
    }

    private BuildCell FindCellAtPosition(
        Vector3 position
    )
    {
        float searchDistance = 0.2f;

        foreach (BuildCell cell in buildCells)
        {
            if (cell == null)
                continue;

            if (
                Vector3.Distance(
                    cell.transform.position,
                    position
                ) <= searchDistance
            )
            {
                return cell;
            }
        }

        return null;
    }

    public void ClearRocks()
    {
        foreach (
            GameObject rock
            in spawnedRocks
        )
        {
            if (rock != null)
            {
                Destroy(
                    rock
                );
            }
        }

        spawnedRocks.Clear();
    }
}