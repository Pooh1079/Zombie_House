using System.Collections.Generic;
using UnityEngine;

public class ZombieDatabase : MonoBehaviour
{
    public static ZombieDatabase Instance;

    [Header("Ручной список")]
    public List<GameObject> manualZombies = new List<GameObject>();

    [Header("Автозагрузка из Resources")]
    public bool loadFromResources = true;
    public string resourcesFolder = "Zombies";

    private List<GameObject> allZombies = new List<GameObject>();
    public List<GameObject> AllZombies => allZombies;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // ❗ Живёт между сценами
        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        RefreshDatabase();
    }

    public void RefreshDatabase()
    {
        allZombies.Clear();

        if (loadFromResources)
        {
            GameObject[] fromResources = Resources.LoadAll<GameObject>(resourcesFolder);
            foreach (GameObject z in fromResources)
            {
                if (z == null) continue;
                if (z.GetComponent<Zombie>() == null) continue;
                if (!allZombies.Contains(z))
                    allZombies.Add(z);
            }
        }

        foreach (GameObject z in manualZombies)
        {
            if (z == null) continue;
            if (!allZombies.Contains(z))
                allZombies.Add(z);
        }

        Debug.Log($"[ZOMBIE DB] Загружено зомби: {allZombies.Count}");
    }

    public List<GameObject> GetByRarity(ZombieRarity rarity)
    {
        List<GameObject> result = new List<GameObject>();
        foreach (GameObject z in allZombies)
        {
            if (z == null) continue;
            Zombie zombie = z.GetComponent<Zombie>();
            if (zombie == null) continue;
            if (zombie.rarity == rarity) result.Add(z);
        }
        return result;
    }
}