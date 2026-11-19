using UnityEngine;

public class BuildSystem : MonoBehaviour
{
    public static BuildSystem Instance;

    [Header("Selected Turret")]
    public GameObject selectedTurret;
    public int selectedPrice;

    [Header("Build")]
    public bool building;

    void Awake()
    {
        Instance = this;
    }

    public void StartBuilding(GameObject turret, int price)
    {
        if (GameManager.gameEnded)
            return;

        selectedTurret = turret;
        selectedPrice = price;

        building = true;

        Time.timeScale = 0f;

        if (BuildGrid.Instance != null)
            BuildGrid.Instance.ShowGrid();
    }

    public void PlaceTurret(Vector3 position)
    {
        if (!building)
            return;

        if (selectedTurret == null)
            return;

        MoneyManager money = FindFirstObjectByType<MoneyManager>();

        if (money != null)
        {
            bool bought = money.SpendMoney(selectedPrice);

            if (!bought)
            {
                Debug.Log("Недостаточно денег");

                CancelBuilding();

                return;
            }
        }

        // ❗ Никакого Collider2D на турели — зомби должны проходить.
        // BuildBlocker без коллайдера блокирует ровно одну клетку по центру.
        GameObject turretInstance = Instantiate(
            selectedTurret,
            position,
            Quaternion.identity
        );

        if (turretInstance.GetComponent<BuildBlocker>() == null)
        {
            turretInstance.AddComponent<BuildBlocker>();
        }

        building = false;
        selectedTurret = null;

        if (BuildGrid.Instance != null)
            BuildGrid.Instance.HideGrid();

        Time.timeScale = 1f;
    }

    public void CancelBuilding()
    {
        building = false;

        selectedTurret = null;

        if (BuildGrid.Instance != null)
            BuildGrid.Instance.HideGrid();

        Time.timeScale = 1f;
    }
}