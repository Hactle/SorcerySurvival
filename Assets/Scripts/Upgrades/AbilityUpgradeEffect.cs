using System;
using Unity.Entities;
using UnityEngine;

[Serializable]
public abstract class AbilityUpgradeEffect
{
    public abstract string Summary { get; }
    public abstract bool Supports(EntityManager manager, Entity ability);
    public abstract void Apply(EntityManager manager, Entity ability);
}

[Serializable]
public class IncreaseDamageEffect : AbilityUpgradeEffect
{
    [Min(0)] public float Amount = 15;
    public override string Summary => FormattableString.Invariant($"+{Amount:0.##} damage per hit");
    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<Damage>(ability) && Amount > 0;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var damage = manager.GetComponentData<Damage>(ability);
        damage.Value += Amount;
        manager.SetComponentData(ability, damage);
    }
}

[Serializable]
public class ReduceCooldownEffect : AbilityUpgradeEffect
{
    [Min(0)] public float Seconds = 0.1f;
    public override string Summary => FormattableString.Invariant($"-{Seconds:0.##}s cooldown");
    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<Cooldown>(ability) && Seconds > 0 &&
        manager.GetComponentData<Cooldown>(ability).BaseValue > Seconds;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var cooldown = manager.GetComponentData<Cooldown>(ability);
        cooldown.BaseValue = Mathf.Max(0.01f, cooldown.BaseValue - Seconds);
        cooldown.CurrentValue = Mathf.Min(cooldown.CurrentValue, cooldown.BaseValue);
        manager.SetComponentData(ability, cooldown);
    }
}

[Serializable]
public class IncreaseRadiusEffect : AbilityUpgradeEffect
{
    [Min(0)] public float Amount = 1;
    public override string Summary => FormattableString.Invariant($"+{Amount:0.##} aura radius");
    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<DamageRadius>(ability) && Amount > 0;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var radius = manager.GetComponentData<DamageRadius>(ability);
        radius.Value += Amount;
        manager.SetComponentData(ability, radius);
    }
}

[Serializable]
public class AddPierceEffect : AbilityUpgradeEffect
{
    [Min(1)] public int Count = 1;
    public override string Summary => $"+{Count} pierce";
    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<ProjectileBonuses>(ability) && Count > 0;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var bonuses = manager.GetComponentData<ProjectileBonuses>(ability);
        bonuses.ExtraPierce += Count;
        manager.SetComponentData(ability, bonuses);
    }
}

[Serializable]
public class AddProjectileEffect : AbilityUpgradeEffect
{
    [Min(1)] public int Count = 1;
    public override string Summary => Count == 1 ? "+1 projectile per shot" : $"+{Count} projectiles per shot";
    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<ProjectileBonuses>(ability) && Count > 0;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var bonuses = manager.GetComponentData<ProjectileBonuses>(ability);
        bonuses.ExtraProjectiles += Count;
        manager.SetComponentData(ability, bonuses);
    }
}
