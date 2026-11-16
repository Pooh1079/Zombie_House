using UnityEngine;

[System.Serializable]
public class CaseReward
{
    [Header("Reward")]
    public TurretData turret;

    [Header("Chance")]
    [Min(0f)]
    public float chance = 10f;
}