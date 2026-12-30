using Unity.Entities;

[UpdateInGroup(typeof(EventResponseGroup))]
[UpdateBefore(typeof(PauseGameSystem))]
partial struct TogglePauseSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<RequestTogglePauseEvent>();
        state.RequireForUpdate<GameState>();
    }

    public void OnUpdate(ref SystemState state)
    {
        foreach (var change in SystemAPI.Query<RefRO<GameStateChangedEvent>>())
            if (change.ValueRO.PreviousState == GameStateType.LevelUp) return;

        RefRW<GameState> gameState = SystemAPI.GetSingletonRW<GameState>();

        GameStateType previous = gameState.ValueRO.CurrentState;

        GameStateType next;

        switch (previous)
        {
            case GameStateType.Playing:
                next = GameStateType.Paused;
                break;

            case GameStateType.Paused:
                next = GameStateType.Playing;
                break;
            default:
                return;
        }

        gameState.ValueRW.CurrentState = next;

        using var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);
        Entity eventEntity = ecb.CreateEntity();

        ecb.AddComponent<EventTag>(eventEntity);

        ecb.AddComponent(eventEntity, new GameStateChangedEvent
        {
            PreviousState = previous,
            NewState = next
        });

        ecb.Playback(state.EntityManager);
    }
}
