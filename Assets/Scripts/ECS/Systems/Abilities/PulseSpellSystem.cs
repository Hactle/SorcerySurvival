using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateInGroup(typeof(AbilityExecuteGroup))]
public partial struct PulseSpellSystem : ISystem
{
    public void OnCreate(ref SystemState state) => state.RequireForUpdate<GameState>();

    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);
        var amplification = SystemAPI.GetComponentLookup<DamageAmplification>(true);
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (spell, damage, radius, owner) in
                 SystemAPI.Query<RefRO<PulseSpell>, RefRO<Damage>, RefRO<DamageRadius>, RefRO<AbilityOwner>>()
                     .WithAll<AbilityReadyTag>())
        {
            var player = owner.ValueRO.Owner;
            var center = SystemAPI.GetComponent<LocalTransform>(player).Position;
            var config = spell.ValueRO;
            float hit = damage.ValueRO.Value * DamageAmplification.Multiplier(amplification, player);
            float range = radius.ValueRO.Value;
            if (config.Warning == Entity.Null)
            {
                Detonate(ref state, ecb, config.Burst, center, range, hit, config.ChillDuration, config.ChillSpeed);
                continue;
            }

            float best = float.MaxValue;
            float3 target = default;
            foreach (var enemy in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>())
            {
                float d = math.distancesq(center, enemy.ValueRO.Position);
                if (d >= best) continue;
                best = d;
                target = enemy.ValueRO.Position;
            }
            if (best == float.MaxValue) continue;
            var mark = ecb.Instantiate(config.Warning);
            ecb.SetComponent(mark, LocalTransform.FromPositionRotationScale(target, quaternion.identity, 2 * range));
            ecb.AddComponent(mark, new DelayedBurst
            {
                Burst = config.Burst, Remaining = config.Delay, Radius = range, Damage = hit
            });
        }

        foreach (var (timer, transform, entity) in
                 SystemAPI.Query<RefRW<DelayedBurst>, RefRO<LocalTransform>>().WithEntityAccess())
        {
            timer.ValueRW.Remaining -= dt;
            if (timer.ValueRO.Remaining > 0) continue;
            var strike = timer.ValueRO;
            Detonate(ref state, ecb, strike.Burst, transform.ValueRO.Position, strike.Radius, strike.Damage, 0, 1);
            ecb.DestroyEntity(entity);
        }

        foreach (var (fx, transform, entity) in
                 SystemAPI.Query<RefRW<BurstAnimation>, RefRW<LocalTransform>>().WithEntityAccess())
        {
            fx.ValueRW.Age += dt;
            float t = math.saturate(fx.ValueRO.Age / 0.42f);
            transform.ValueRW.Scale = fx.ValueRO.Diameter * (1 - (1 - t) * (1 - t));
            if (t >= 1) ecb.DestroyEntity(entity);
        }
        ecb.Playback(state.EntityManager);
    }

    private void Detonate(ref SystemState state, EntityCommandBuffer ecb, Entity prefab, float3 center, float radius,
                          float damage, float chillDuration, float chillSpeed)
    {
        var burst = ecb.Instantiate(prefab);
        ecb.SetComponent(burst, LocalTransform.FromPositionRotationScale(center, quaternion.identity, 0.1f));
        ecb.AddComponent(burst, new BurstAnimation { Diameter = 2 * radius });

        foreach (var (enemy, motion, target) in
                 SystemAPI.Query<RefRO<LocalTransform>, RefRW<EnemyMotion>>().WithAll<EnemyTag>().WithEntityAccess())
        {
            if (math.distancesq(enemy.ValueRO.Position, center) > radius * radius) continue;
            ecb.AppendToBuffer(target, new DamageEvent { Value = damage });
            if (chillDuration <= 0) continue;
            motion.ValueRW.ChillLeft = chillDuration;
            motion.ValueRW.ChillSpeed = chillSpeed;
        }
    }
}
