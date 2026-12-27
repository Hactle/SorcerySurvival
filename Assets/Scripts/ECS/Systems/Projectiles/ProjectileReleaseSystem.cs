using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateInGroup(typeof(AbilityExecuteGroup))]
partial struct ProjectileReleaseSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<GameState>();
        state.RequireForUpdate<PlayerTag>();
        state.RequireForUpdate<ProjectileReleaseTag>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);

        bool hasEnemies = !SystemAPI.QueryBuilder()
            .WithAll<EnemyTag>()
            .Build()
            .IsEmpty;

        if (!hasEnemies) return;

        var amplification = SystemAPI.GetComponentLookup<DamageAmplification>(true);
        var modifiers = SystemAPI.GetComponentLookup<ProjectileBonuses>(true);
        var ranged = SystemAPI.GetComponentLookup<RangedAttack>(true);
        var player = SystemAPI.GetSingletonEntity<PlayerTag>();
        var playerPosition = SystemAPI.GetComponent<LocalTransform>(player).Position;
        foreach (var (
            projectilePrefab,
            damage,
            entityOwner,
            ability) in SystemAPI.Query<
                RefRO<AbilityProjectilePrefab>,
                RefRO<Damage>,
                RefRO<AbilityOwner>>().WithAll<ProjectileReleaseTag, AbilityReadyTag>().WithEntityAccess())
        {
            var owner = entityOwner.ValueRO.Owner;
            var prefab = projectilePrefab.ValueRO.Prefab;
            var transform = SystemAPI.GetComponent<LocalTransform>(owner);
            if (ranged.TryGetComponent(ability, out var attack) &&
                math.distancesq(transform.Position, playerPosition) > attack.Range * attack.Range)
                continue;
            transform.Scale = 0.4f;
            var side = SystemAPI.GetComponent<EntitySide>(owner);
            var hit = new Damage { Value = damage.ValueRO.Value * DamageAmplification.Multiplier(amplification, owner) };
            modifiers.TryGetComponent(ability, out var bonus);
            var pierce = SystemAPI.GetComponent<Pierce>(prefab);
            pierce.Value += bonus.ExtraPierce;

            for (int i = 0; i <= bonus.ExtraProjectiles; i++)
            {
                var projectile = ecb.Instantiate(prefab);
                ecb.AddComponent(projectile, side);
                ecb.SetComponent(projectile, transform);
                ecb.SetComponent(projectile, hit);
                ecb.SetComponent(projectile, pierce);
            }
        }
        ecb.Playback(state.EntityManager);
    }
}
