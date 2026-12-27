using Unity.Entities;

public enum EnemyMovement { Chase, Swoop, KeepDistance }

public struct EnemyMotion : IComponentData
{
    public EnemyMovement Movement;
    public float KeepDistance;
    public float ChillLeft;
    public float ChillSpeed;
}

public struct RangedAttack : IComponentData
{
    public float Range;
}
