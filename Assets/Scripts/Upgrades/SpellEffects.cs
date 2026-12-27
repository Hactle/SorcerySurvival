using System;
using Unity.Entities;
using UnityEngine;

[Serializable]
public class AddSatelliteEffect : AbilityUpgradeEffect
{
    [Min(1)] public int Count = 1;
    public override string Summary => Count == 1 ? "+1 satellite" : $"+{Count} satellites";
    public override bool Supports(EntityManager manager, Entity ability) =>
        Count > 0 && manager.HasComponent<Orbit>(ability);
    public override void Apply(EntityManager manager, Entity ability)
    {
        var orbit = manager.GetComponentData<Orbit>(ability);
        orbit.Count += Count;
        manager.SetComponentData(ability, orbit);
    }
}

[Serializable]
public class GrowSatelliteEffect : AbilityUpgradeEffect
{
    [Min(0.01f)] public float Radius = 0.1f;
    public override string Summary => FormattableString.Invariant($"+{Radius:0.##} satellite radius");
    public override bool Supports(EntityManager manager, Entity ability) =>
        Radius > 0 && manager.HasComponent<Orbit>(ability);
    public override void Apply(EntityManager manager, Entity ability)
    {
        var orbit = manager.GetComponentData<Orbit>(ability);
        orbit.Radius += Radius;
        manager.SetComponentData(ability, orbit);
    }
}

[Serializable]
public class BarrierUpgradeEffect : AbilityUpgradeEffect
{
    [Min(0)] public int ExtraCharges;
    [Min(0)] public float FasterBySeconds;
    public override string Summary
    {
        get
        {
            string recharge = FormattableString.Invariant($"-{FasterBySeconds:0.##}s recharge");
            if (ExtraCharges == 0) return recharge;
            string charges = ExtraCharges == 1 ? "+1 barrier charge" : $"+{ExtraCharges} barrier charges";
            return FasterBySeconds > 0 ? $"{charges}\n{recharge}" : charges;
        }
    }

    public override bool Supports(EntityManager manager, Entity ability) =>
        manager.HasComponent<Barrier>(ability) && (ExtraCharges > 0 || FasterBySeconds > 0) &&
        manager.GetComponentData<Barrier>(ability).Recharge > FasterBySeconds;

    public override void Apply(EntityManager manager, Entity ability)
    {
        var barrier = manager.GetComponentData<Barrier>(ability);
        barrier.Capacity += ExtraCharges;
        barrier.Charges += ExtraCharges;
        barrier.Recharge -= FasterBySeconds;
        barrier.Remaining = Mathf.Min(barrier.Remaining, barrier.Recharge);
        manager.SetComponentData(ability, barrier);
    }
}
