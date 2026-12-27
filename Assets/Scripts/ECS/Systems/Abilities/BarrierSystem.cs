using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateInGroup(typeof(DamageFilterGroup))]
[UpdateAfter(typeof(InvincibilityFilterSystem))]
public partial struct BarrierSystem : ISystem
{
    public void OnCreate(ref SystemState state) => state.RequireForUpdate<Barrier>();

    public void OnUpdate(ref SystemState state)
    {
        var incoming = SystemAPI.GetBufferLookup<DamageEvent>();
        var dt = SystemAPI.Time.DeltaTime;
        foreach (var (shield, owner, visual) in
                 SystemAPI.Query<RefRW<Barrier>, RefRO<AbilityOwner>, RefRW<LocalTransform>>())
        {
            var player = owner.ValueRO.Owner;
            if (!incoming.HasBuffer(player)) continue;
            ref var barrier = ref shield.ValueRW;
            if (barrier.Charges < barrier.Capacity)
            {
                barrier.Remaining -= dt;
                if (barrier.Remaining <= 0)
                {
                    barrier.Charges++;
                    barrier.Remaining = barrier.Recharge;
                }
            }

            var hits = incoming[player];
            barrier.GuardTime = math.max(0, barrier.GuardTime - dt);
            if (barrier.GuardTime > 0) hits.Clear();
            if (hits.Length > 0 && barrier.Charges > 0)
            {
                if (barrier.Charges == barrier.Capacity) barrier.Remaining = barrier.Recharge;
                barrier.Charges--;
                // Contact damage arrives every frame while an enemy overlaps the player.
                barrier.GuardTime = 0.65f;
                hits.Clear();
            }

            visual.ValueRW.Position = SystemAPI.GetComponent<LocalTransform>(player).Position;
            float ripple = math.saturate((barrier.GuardTime - 0.4f) * 4f);
            visual.ValueRW.Scale = barrier.Charges > 0 || barrier.GuardTime > 0
                ? 2f + 0.5f * math.sin(math.PI * ripple)
                : 0.0001f;
        }
    }
}
