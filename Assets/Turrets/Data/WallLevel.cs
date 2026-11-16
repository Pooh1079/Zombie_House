using UnityEngine;

[System.Serializable]
public class WallLevel
{
    [Header("Health")]
    [Min(1f)]
    public float maxHP = 100f;

    [Header("Upgrade")]
    [Min(0)]
    public int upgradePrice = 50;

    [Min(0)]
    public int sellPrice = 25;

    [Header("Visual")]
    public Sprite sprite;

    public Vector3 scale = Vector3.one;

    [Header("Spikes")]
    [Tooltip("Включить шипы на этом уровне.")]
    public bool spikesEnabled = false;

    [Tooltip("Урон шипов в секунду.")]
    [Min(0f)]
    public float spikeDamagePerSecond = 3f;

    [Tooltip("Радиус действия шипов.")]
    [Min(0f)]
    public float spikeRadius = 1.2f;

    [Tooltip("Показывать радиус шипов.")]
    public bool showSpikePreview = true;
}