using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateInGroup(typeof(AbilityExecuteGroup))]
public partial struct OrbitSystem : ISystem
{
    public void OnCreate(ref SystemState state) => state.RequireForUpdate<Orbit>();

    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);
        var amplification = SystemAPI.GetComponentLookup<DamageAmplification>(true);
        var positions = SystemAPI.GetComponentLookup<LocalTransform>(true);
        var contacts = SystemAPI.GetBufferLookup<SatelliteContact>(true);

        foreach (var (orbitRW, satellites, damage, owner, ability) in
                 SystemAPI.Query<RefRW<Orbit>, DynamicBuffer<Satellite>, RefRO<Damage>, RefRO<AbilityOwner>>()
                     .WithEntityAccess())
        {
            var player = owner.ValueRO.Owner;
            if (!positions.TryGetComponent(player, out var caster)) continue;
            ref var orbit = ref orbitRW.ValueRW;
            orbit.Angle = (orbit.Angle + orbit.Speed * SystemAPI.Time.DeltaTime) % (2 * math.PI);
            float hit = damage.ValueRO.Value * DamageAmplification.Multiplier(amplification, player);

            for (int i = 0; i < orbit.Count; i++)
            {
                float angle = orbit.Angle + i * (2 * math.PI / orbit.Count);
                math.sincos(angle, out float sine, out float cosine);
                float3 center = caster.Position + new float3(cosine, sine, 0) * orbit.Distance;
                var visual = i < satellites.Length ? satellites[i].Visual : ecb.Instantiate(orbit.Visual);
                if (i >= satellites.Length)
                    ecb.AppendToBuffer(ability, new Satellite { Visual = visual });

                // Changing the distribution of satellites must not sweep across the arena.
                bool moved = satellites.Length == orbit.Count;
                var next = i < satellites.Length ? ecb.SetBuffer<SatelliteContact>(visual)
                                                  : ecb.AddBuffer<SatelliteContact>(visual);
                float2 start = moved ? positions[visual].Position.xy : center.xy;
                float2 travel = center.xy - start;
                float lengthSq = math.max(math.lengthsq(travel), 0.000001f);
                ecb.SetComponent(visual, LocalTransform.FromPositionRotationScale(
                    center, quaternion.identity, orbit.Radius * 2f));

                foreach (var (enemy, radius, target) in
                         SystemAPI.Query<RefRO<LocalTransform>, RefRO<CollisionRadius>>()
                             .WithAll<EnemyTag>().WithEntityAccess())
                {
                    float2 delta = enemy.ValueRO.Position.xy - start;
                    float reach = orbit.Radius + radius.ValueRO.Value;
                    float t = math.saturate(math.dot(delta, travel) / lengthSq);
                    if (math.lengthsq(delta - travel * t) > reach * reach) continue;
                    if (math.lengthsq(delta - travel) <= reach * reach)
                        next.Add(new SatelliteContact { Target = target });
                    if (moved && WasTouching(contacts[visual], target)) continue;
                    ecb.AppendToBuffer(target, new DamageEvent { Value = hit });
                }
            }
        }
        ecb.Playback(state.EntityManager);
    }

    private static bool WasTouching(DynamicBuffer<SatelliteContact> contacts, Entity target)
    {
        for (int i = 0; i < contacts.Length; i++)
            if (contacts[i].Target == target) return true;
        return false;
    }
}
