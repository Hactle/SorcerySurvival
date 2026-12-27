using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Ability", fileName = "Ability")]
public class AbilityDefinition : ScriptableObject
{
    public string DisplayName;
    [TextArea] public string Description;
    public Sprite Icon;
    public GameObject Prefab;
    [Min(1)] public int MaxLevel = 7;

    // The prefab defines level 1. Index 0 is the upgrade to level 2.
    public List<AbilityUpgrade> Levels = new();

    public AbilityUpgrade Next(int currentLevel)
    {
        if (currentLevel < 1 || currentLevel >= MaxLevel || currentLevel > Levels.Count)
            return null;

        var step = Levels[currentLevel - 1];
        return step != null && step.IsValid ? step : null;
    }
}

public enum UpgradeType { StatIncrease, PropertyChoice }

[Serializable]
public class AbilityUpgrade
{
    public UpgradeType Type;
    public List<EffectEntry> Increases = new();
    public List<AbilityProperty> Properties = new();

    public bool IsValid => Type == UpgradeType.StatIncrease
        ? Increases.Count > 0 && Increases.TrueForAll(e => e?.Effect != null)
        : Properties.Count is 2 or 3 && Properties.TrueForAll(p =>
            p != null && !string.IsNullOrWhiteSpace(p.Name) &&
            !string.IsNullOrWhiteSpace(p.Description) && p.Effect?.Effect != null);
}

[Serializable]
public class AbilityProperty
{
    public string Name;
    [TextArea] public string Description;
    public EffectEntry Effect = new();
}

[Serializable]
public class EffectEntry
{
    [SerializeReference] public AbilityUpgradeEffect Effect;
}
