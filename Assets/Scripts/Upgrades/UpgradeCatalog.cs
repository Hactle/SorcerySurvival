using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Catalog", fileName = "UpgradeCatalog")]
public class UpgradeCatalog : ScriptableObject
{
    public List<AbilityDefinition> Abilities = new();

    [Header("Player bonuses per rank (5 ranks each)")]
    [Min(0)] public float MoveSpeed = 0.5f;
    [Min(0)] public float Health = 20;
    [Min(0)] public float DamagePercent = 10;

    [Header("Stat icons")]
    public Sprite SpeedIcon;
    public Sprite HealthIcon;
    public Sprite DamageIcon;
}
