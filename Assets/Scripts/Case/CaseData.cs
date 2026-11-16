using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCase",
    menuName = "Game/Case Data"
)]
public class CaseData : ScriptableObject
{
    [Header("Case")]
    public string caseName;

    public Sprite caseIcon;

    [Header("Price")]
    [Min(0)]
    public int price = 100;

    [Header("Rewards")]
    public List<CaseReward> rewards =
        new List<CaseReward>();

    [Header("None Chance")]
    [Tooltip("Шанс ничего не получить.")]
    [Min(0f)]
    public float noneChance = 20f;
}