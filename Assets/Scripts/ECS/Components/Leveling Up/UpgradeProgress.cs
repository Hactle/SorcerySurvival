using Unity.Entities;

public struct UpgradeSettings : IComponentData
{
    public UnityObjectRef<UpgradeCatalog> Catalog;
}

public struct AvailableAbility : IBufferElementData
{
    public UnityObjectRef<AbilityDefinition> Definition;
    public Entity Prefab;
}

public struct OwnedAbility : IBufferElementData
{
    public Entity Prefab;
    public Entity Instance;
    public int Level;
}

public struct ChosenProperty : IBufferElementData
{
    public int Level;
    public int Index;
}

public struct PendingUpgrade : IBufferElementData
{
    public int PlayerLevel;
}

public struct PlayerStatRanks : IComponentData
{
    public const int MaxRank = 5;
    public int MoveSpeed;
    public int Health;
    public int Damage;
}

public struct DamageAmplification : IComponentData
{
    public float Percent;

    public static float Multiplier(ComponentLookup<DamageAmplification> lookup, Entity owner) =>
        lookup.TryGetComponent(owner, out var bonus) ? 1f + bonus.Percent / 100f : 1f;
}

public struct ProjectileBonuses : IComponentData
{
    public int ExtraPierce;
    public int ExtraProjectiles;
}
