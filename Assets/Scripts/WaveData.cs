using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ZombieSpawn
{
    [Header("Zombie")]
    public GameObject zombiePrefab;

    [Header("Количество")]
    [Min(1)]
    public int count = 5;

    [Header("Spawn Cooldown")]
    [Tooltip("Задержка между каждым зомби этого типа.")]
    [Min(0f)]
    public float spawnCooldown = 1f;
}

[System.Serializable]
public class WaveData
{
    [Header("Zombies In Wave")]
    public List<ZombieSpawn> zombies =
        new List<ZombieSpawn>();
}