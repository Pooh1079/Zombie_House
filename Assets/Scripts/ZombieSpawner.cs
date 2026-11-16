using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public static List<ZombieSpawner> AllSpawners =
        new List<ZombieSpawner>();

    public static int finishedSpawners = 0;

    // =========================================================
    // SPAWN POINT
    // =========================================================

    [Header("Spawn Point")]
    public Transform spawnPoint;

    // =========================================================
    // START WAVE
    // =========================================================

    [Header("Spawner Wave Settings")]
    [Tooltip("С какой волны этот спавнер начинает работать.")]
    [Min(1)]
    public int startWave = 1;

    // =========================================================
    // WAVES
    // =========================================================

    [Header("Waves")]
    public List<WaveData> waves =
        new List<WaveData>();

    // =========================================================
    // SPREAD
    // =========================================================

    [Header("Spawn Spread")]
    [Tooltip("0 = точка, 1 = маленький, 2 = средний, 3 = большой")]
    [Range(0, 3)]
    public int spreadLevel = 0;

    [Tooltip("Радиус разброса для уровней 0..3 (в юнитах)")]
    public float[] spreadRadius = new float[] { 0f, 1f, 2.5f, 4f };

    // =========================================================
    // STATE
    // =========================================================

    private bool finishedThisWave = false;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (!AllSpawners.Contains(this))
        {
            AllSpawners.Add(this);
        }
    }

    private void OnDestroy()
    {
        AllSpawners.Remove(this);
    }

    // =========================================================
    // SET SPREAD (из WaveManager / EndlessManager)
    // =========================================================

    public void SetSpread(int level)
    {
        spreadLevel = Mathf.Clamp(level, 0, 3);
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
            Debug.Log(
                "SPAWNER [" + gameObject.name +
                "]: волна " + currentWave +
                " пропущена. Начинаю с волны " + startWave
            );

            FinishSpawner();
            return;
        }

        if (waveIndex < 0 || waveIndex >= waves.Count)
        {
            Debug.Log(
                "SPAWNER [" + gameObject.name +
                "]: для волны " + currentWave + " ничего нет."
            );

            FinishSpawner();
            return;
        }

        WaveData wave = waves[waveIndex];

        if (wave == null || wave.zombies == null || wave.zombies.Count == 0)
        {
            Debug.Log(
                "SPAWNER [" + gameObject.name +
                "]: волна " + currentWave + " пустая."
            );

            FinishSpawner();
            return;
        }

        Debug.Log(
            "SPAWNER [" + gameObject.name +
            "]: начинаю волну " + currentWave +
            ", spread = " + spreadLevel
        );

        StartCoroutine(SpawnRoutine(wave));
    }

    // =========================================================
    // SPAWN ROUTINE
    // =========================================================

    private IEnumerator SpawnRoutine(WaveData wave)
    {
        foreach (ZombieSpawn zombie in wave.zombies)
        {
            if (zombie == null)
                continue;

            if (zombie.zombiePrefab == null)
            {
                Debug.LogWarning(
                    "SPAWNER [" + gameObject.name +
                    "]: Zombie Prefab не назначен."
                );

                continue;
            }

            int count = Mathf.Max(0, zombie.count);

            for (int i = 0; i < count; i++)
            {
                SpawnZombie(zombie.zombiePrefab);

                if (i < count - 1 && zombie.spawnCooldown > 0f)
                {
                    yield return new WaitForSeconds(zombie.spawnCooldown);
                }
            }
        }

        FinishSpawner();
    }

    // =========================================================
    // SPAWN ONE ZOMBIE
    // =========================================================

    private void SpawnZombie(GameObject zombiePrefab)
    {
        if (spawnPoint == null)
        {
            Debug.LogError(
                "SPAWNER [" + gameObject.name +
                "]: Spawn Point не назначен!"
            );

            return;
        }

        Vector3 spawnPos = spawnPoint.position;

        // =====================================================
        // РАЗБРОС
        // =====================================================
        float radius = 0f;

        if (spreadRadius != null &&
            spreadLevel >= 0 &&
            spreadLevel < spreadRadius.Length)
        {
            radius = spreadRadius[spreadLevel];
        }

        if (radius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            spawnPos += new Vector3(offset.x, offset.y, 0f);
        }

        // =====================================================
        // INSTANTIATE
        // =====================================================
        GameObject zombie = Instantiate(
            zombiePrefab,
            spawnPos,
            Quaternion.identity
        );

        if (zombie == null)
        {
            Debug.LogError(
                "SPAWNER [" + gameObject.name +
                "]: не удалось создать зомби."
            );

            return;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ZombieSpawned();
        }
        else
        {
            Debug.LogError("SPAWNER: GameManager.Instance не найден!");
        }

        Debug.Log(
            "SPAWNER [" + gameObject.name +
            "]: заспавнил " + zombie.name +
            " в " + spawnPos + ", spread = " + spreadLevel
        );
    }

    // =========================================================
    // FINISH SPAWNER
    // =========================================================

    private void FinishSpawner()
    {
        if (finishedThisWave)
            return;

        finishedThisWave = true;

        finishedSpawners++;

        Debug.Log(
            "SPAWNER [" + gameObject.name +
            "]: закончил волну. Finished = " +
            finishedSpawners + "/" + AllSpawners.Count
        );

        if (finishedSpawners >= AllSpawners.Count)
        {
            finishedSpawners = 0;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SpawningFinished();
            }
        }
    }

    // =========================================================
    // RESET
    // =========================================================

    public static void ResetSpawnerState()
    {
        finishedSpawners = 0;
    }
}