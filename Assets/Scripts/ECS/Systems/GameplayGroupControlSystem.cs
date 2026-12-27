using Unity.Entities;

[UpdateInGroup(typeof(EventResponseGroup))]
partial struct GameplayGroupControlSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<GameState>();
        state.RequireForUpdate<GameStateChangedEvent>();
    }

    public void OnUpdate(ref SystemState state)
    {
        var gameplay = state.World.GetExistingSystemManaged<GamePlaySystemGroup>();
        gameplay.Enabled = SystemAPI.GetSingleton<GameState>().CurrentState == GameStateType.Playing;
    }
}
