using Unity.Entities;

public struct Orbit : IComponentData
{
    public Entity Visual;
    public float Angle;
    public float Speed;
    public float Distance;
    public float Radius;
    public int Count;
}

public struct Satellite : IBufferElementData
{
    public Entity Visual;
}

public struct SatelliteContact : IBufferElementData
{
    public Entity Target;
}

public struct Barrier : IComponentData
{
    public int Charges;
    public int Capacity;
    public float Recharge;
    public float Remaining;
    public float GuardTime;
}

public struct PulseSpell : IComponentData
{
    public Entity Burst;
    public Entity Warning;
    public float Delay;
    public float ChillDuration;
    public float ChillSpeed;
}

public struct DelayedBurst : IComponentData
{
    public Entity Burst;
    public float Remaining;
    public float Radius;
    public float Damage;
}

public struct BurstAnimation : IComponentData
{
    public float Age;
    public float Diameter;
}
