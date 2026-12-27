using Unity.Entities;

[UpdateInGroup(typeof(EventRequestGroup))]
partial struct ExperienceSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<GameState>();
        state.RequireForUpdate<ExperienceGainRequest>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var playerEntity = SystemAPI.GetSingletonEntity<PlayerTag>();

        ref var playerExperience = ref SystemAPI.GetComponentRW<ExperiencePool>(playerEntity).ValueRW;

        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (experienceGain, entity) in SystemAPI.Query<RefRO<ExperienceGainRequest>>().WithEntityAccess())
        {
            long total = (long)playerExperience.CurrentValue + experienceGain.ValueRO.Value;
            while (total >= playerExperience.MaxValue)
            {
                total -= playerExperience.MaxValue;
                playerExperience.MaxValue += 100;

                Entity eventEntity = ecb.CreateEntity();

                ecb.AddComponent<EventTag>(eventEntity);
                ecb.AddComponent<LevelUpRequest>(eventEntity);
            }
            playerExperience.CurrentValue = (int)total;
        }
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }

    public void OnDestroy(ref SystemState state)
    {
        
    }
}
