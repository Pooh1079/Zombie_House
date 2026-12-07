using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawnManager : MonoBehaviour
{
    public static List<ZombieSpawnManager> AllSpawners = new List<ZombieSpawnManager>();
    public static int finishedSpawners = 0;

    [Header("Spawn Point")]
    public Transform spawnPoint;

    [Header("Spawner Wave Settings")]
    [Min(1)] public int startWave = 1;
    [Tooltip("Сложность: MegaEasy (+1/волна, Medium с 8-10), Easy (+1/волна), Medium (+1/+2), Hard (+2/волна)")]
    public SpawnDifficulty spawnDifficulty = SpawnDifficulty.Easy;
    public int baseCount = 5;

    [Header("Spawn Timing")]
    [Tooltip("Задержка между зомби внутри группы")]
    public float spawnDelay = 1f;
    [Tooltip("Задержка между группами (мин)")]
    public float groupDelayMin = 3f;
    [Tooltip("Задержка между группами (макс)")]
    public float groupDelayMax = 5f;
    [Tooltip("Сколько зомби в группе")]
    public int groupSize = 5;

    [Header("Zombie Source")]
    public bool useDatabase = true;
    public List<GameObject> zombiePrefabs = new List<GameObject>();

    [Header("Spawn Spread")]
    [Range(0, 3)] public int spreadLevel = 0;
    public float[] spreadRadius = new float[] { 0f, 1f, 2.5f, 4f };

    private bool finishedThisWave = false;

    private void Awake()
    {
        if (!AllSpawners.Contains(this)) AllSpawners.Add(this);
    }

    private void OnDestroy()
    {
        AllSpawners.Remove(this);
    }

    public void SetSpread(int level)
    {
        spreadLevel = Mathf.Clamp(level, 0, 3);
    }

    // =========================================================
    // ФОРМУЛА КОЛИЧЕСТВА (MegaEasy, Easy, Medium, Hard)
    // =========================================================
    private int GetZombieCountForWave(int wave)
    {
        switch (spawnDifficulty)
        {
            case SpawnDifficulty.MegaEasy:
                return baseCount + (wave - 1) * 1; // +1 за волну
            case SpawnDifficulty.Easy:
                return baseCount + (wave - 1) * 1;
            case SpawnDifficulty.Medium:
                int add = 0;
                for (int i = 1; i < wave; i++) add += (i % 2 == 1) ? 1 : 2;
                return baseCount + add;
            case SpawnDifficulty.Hard:
                return baseCount + (wave - 1) * 2;
            default:
                return baseCount + (wave - 1) * 1;
        }
    }

    // =========================================================
    // START WAVE
    // =========================================================
    public void StartWave(int waveIndex)
    {
        StopAllCoroutines();
        finishedThisWave = false;

        int currentWave = waveIndex + 1;
        if (currentWave < startWave)
        {
            Debug.Log($"[SPAWN-MGR] {name}: волна {currentWave} пропущена (старт с {startWave})");
            FinishSpawner();
            return;
        }

        int count = GetZombieCountForWave(currentWave);
        Debug.Log($"[SPAWN-MGR] {name}: волна {currentWave}, сложность {spawnDifficulty}, зомби: {count}");

        StartCoroutine(SpawnRoutine(currentWave, count));
    }

    // =========================================================
    // SPAWN ROUTINE (с групповым спавном)
    // =========================================================
    private IEnumerator SpawnRoutine(int currentWave, int count)
    {
        int spawned = 0;

        while (spawned < count)
        {
            int group = Mathf.Min(groupSize, count - spawned);

            for (int i = 0; i < group; i++)
            {
                SpawnOneZombie(currentWave);
                spawned++;
                yield return new WaitForSeconds(spawnDelay);
            }

            if (spawned < count)
            {
                float delay = Random.Range(groupDelayMin, groupDelayMax);
                yield return new WaitForSeconds(delay);
            }
        }

        if (currentWave == 10) SpawnInsaneZombie();

        FinishSpawner();
    }

    // =========================================================
    // СПАВН ОДНОГО ЗОМБИ
    // =========================================================
    private void SpawnOneZombie(int currentWave)
    {
        if (spawnPoint == null)
        {
            Debug.LogError($"[SPAWN-MGR] {name}: spawnPoint НЕ НАЗНАЧЕН!");
            return;
        }

        List<GameObject> all = GetAllAvailablePrefabs();
        if (all.Count == 0)
        {
            Debug.LogError($"[SPAWN-MGR] {name}: НЕТ ПРЕФАБОВ!");
            return;
        }

        List<ZombieRarity> allowed = GetAllowedRarities();
        Dictionary<ZombieRarity, float> weights = GetWeightsForWave(currentWave);

        List<GameObject> valid = new List<GameObject>();
        List<float> validWeights = new List<float>();

        foreach (var p in all)
        {
            var z = p.GetComponent<Zombie>();
            if (z == null) continue;
            if (z.rarity == ZombieRarity.Insane) continue;
            if (!allowed.Contains(z.rarity)) continue;
            if (!weights.ContainsKey(z.rarity) || weights[z.rarity] <= 0f) continue;
            valid.Add(p);
            validWeights.Add(weights[z.rarity]);
        }

        if (valid.Count == 0)
        {
            Debug.LogWarning($"[SPAWN-MGR] {name}: волна {currentWave}, fallback — случайный из allowed.");
            foreach (var p in all)
            {
                var z = p.GetComponent<Zombie>();
                if (z == null) continue;
                if (z.rarity == ZombieRarity.Insane) continue;
                if (!allowed.Contains(z.rarity)) continue;
                valid.Add(p);
                validWeights.Add(1f);
            }
        }

        if (valid.Count == 0) { Debug.LogError($"[SPAWN-MGR] {name}: вообще нет зомби!"); return; }

        float total = 0f;
        foreach (var w in validWeights) total += w;
        float roll = Random.Range(0f, total);
        float cur = 0f;
        int idx = 0;
        for (int i = 0; i < valid.Count; i++)
        {
            cur += validWeights[i];
            if (roll <= cur) { idx = i; break; }
        }

        GameObject prefab = valid[idx];

        Vector3 pos = spawnPoint.position;
        float radius = 0f;
        if (spreadRadius != null && spreadLevel >= 0 && spreadLevel < spreadRadius.Length)
            radius = spreadRadius[spreadLevel];
        if (radius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            pos += new Vector3(offset.x, offset.y, 0f);
        }

        Instantiate(prefab, pos, Quaternion.identity);
        if (GameManager.Instance != null) GameManager.Instance.ZombieSpawned();

        var zc = prefab.GetComponent<Zombie>();
        Debug.Log($"[SPAWN-MGR] {name}: {prefab.name} ({zc.rarity}) в {pos}");
    }

    private void SpawnInsaneZombie()
    {
        List<GameObject> all = GetAllAvailablePrefabs();
        List<GameObject> insane = new List<GameObject>();
        foreach (var p in all)
        {
            var z = p.GetComponent<Zombie>();
            if (z != null && z.rarity == ZombieRarity.Insane) insane.Add(p);
        }
        if (insane.Count == 0) { Debug.LogWarning($"[SPAWN-MGR] {name}: Нет Insane!"); return; }

        var prefab = insane[Random.Range(0, insane.Count)];
        Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        if (GameManager.Instance != null) GameManager.Instance.ZombieSpawned();
        Debug.Log($"[SPAWN-MGR] {name}: INSANE {prefab.name}");
    }

    // =========================================================
    // РАЗРЕШЁННЫЕ РЕДКОСТИ
    // =========================================================
    private List<ZombieRarity> GetAllowedRarities()
    {
        var list = new List<ZombieRarity>();
        switch (spawnDifficulty)
        {
            case SpawnDifficulty.MegaEasy:
                list.Add(ZombieRarity.Easy);
                // Medium только с 8-10 волны (будет фильтроваться весами)
                break;
            case SpawnDifficulty.Easy:
                list.Add(ZombieRarity.Easy);
                list.Add(ZombieRarity.Rare);
                list.Add(ZombieRarity.Medium);
                break;
            case SpawnDifficulty.Medium:
                list.Add(ZombieRarity.Easy);
                list.Add(ZombieRarity.Rare);
                list.Add(ZombieRarity.Medium);
                list.Add(ZombieRarity.Hard);
                break;
            case SpawnDifficulty.Hard:
                list.Add(ZombieRarity.Easy);
                list.Add(ZombieRarity.Rare);
                list.Add(ZombieRarity.Medium);
                list.Add(ZombieRarity.Hard);
                break;
        }
        return list;
    }

    // =========================================================
    // ВЕСА (MegaEasy: Medium с 8-10)
    // =========================================================
    private Dictionary<ZombieRarity, float> GetWeightsForWave(int wave)
    {
        var w = new Dictionary<ZombieRarity, float>();

        // MegaEasy: Easy всегда, Medium с 8 волны
        if (spawnDifficulty == SpawnDifficulty.MegaEasy)
        {
            w[ZombieRarity.Easy] = 100f; // Easy всегда 100%
            if (wave >= 8) w[ZombieRarity.Medium] = 20f; // Medium с 8 волны (20% шанс)
            if (wave >= 10) w[ZombieRarity.Medium] = 40f; // Medium чаще на 10
            return w;
        }

        // Обычные веса для Easy/Medium/Hard
        if (wave == 1) { w[ZombieRarity.Easy] = 100f; return w; }
        if (wave == 2) { w[ZombieRarity.Easy] = 80f; w[ZombieRarity.Rare] = 20f; return w; }
        if (wave == 3) { w[ZombieRarity.Easy] = 50f; w[ZombieRarity.Rare] = 50f; return w; }
        if (wave == 4) { w[ZombieRarity.Rare] = 60f; w[ZombieRarity.Medium] = 40f; return w; }
        if (wave == 5) { w[ZombieRarity.Rare] = 40f; w[ZombieRarity.Medium] = 60f; return w; }
        if (wave == 6) { w[ZombieRarity.Rare] = 30f; w[ZombieRarity.Medium] = 60f; w[ZombieRarity.Hard] = 10f; return w; }
        if (wave == 7) { w[ZombieRarity.Easy] = 20f; w[ZombieRarity.Rare] = 30f; w[ZombieRarity.Medium] = 40f; w[ZombieRarity.Hard] = 10f; return w; }
        if (wave == 8) { w[ZombieRarity.Easy] = 25f; w[ZombieRarity.Rare] = 30f; w[ZombieRarity.Medium] = 30f; w[ZombieRarity.Hard] = 15f; return w; }
        if (wave == 9) { w[ZombieRarity.Easy] = 20f; w[ZombieRarity.Rare] = 30f; w[ZombieRarity.Medium] = 30f; w[ZombieRarity.Hard] = 20f; return w; }
        w[ZombieRarity.Easy] = 20f; w[ZombieRarity.Rare] = 25f; w[ZombieRarity.Medium] = 25f; w[ZombieRarity.Hard] = 30f; return w;
    }

    private List<GameObject> GetAllAvailablePrefabs()
    {
        var result = new List<GameObject>();
        if (useDatabase && ZombieDatabase.Instance != null)
        {
            foreach (var p in ZombieDatabase.Instance.AllZombies)
                if (p != null && !result.Contains(p)) result.Add(p);
        }
        foreach (var p in zombiePrefabs)
            if (p != null && !result.Contains(p)) result.Add(p);
        return result;
    }

    // =========================================================
    // FINISH
    // =========================================================
    private void FinishSpawner()
    {
        if (finishedThisWave) return;
        finishedThisWave = true;
        finishedSpawners++;

        Debug.Log($"[SPAWN-MGR] {name}: закончил. Finished = {finishedSpawners}/{AllSpawners.Count}");

        if (finishedSpawners >= AllSpawners.Count)
        {
            finishedSpawners = 0;
            if (GameManager.Instance != null) GameManager.Instance.SpawningFinished();
        }
    }

    // =========================================================
    // STATIC
    // =========================================================
    public static void ResetSpawnerState()
    {
        finishedSpawners = 0;
    }

    public static int CalculatePlannedForWave(int waveIndex)
    {
        int total = 0;
        int currentWave = waveIndex + 1;

        foreach (var sp in AllSpawners)
        {
            if (sp == null) continue;
            if (currentWave < sp.startWave) continue;
            total += sp.GetZombieCountForWave(currentWave);
            if (currentWave == 10) total += 1;
        }

        return total;
    }

    public void OnZombieKilled() { /* заглушка */ }
}

public enum SpawnDifficulty
{
    MegaEasy,
    Easy,
    Medium,
    Hard
}