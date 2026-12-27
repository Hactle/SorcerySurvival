using Unity.Entities;

public enum GameStateType : byte
{
    Playing,
    GameOver,
    Win,
    Paused,
    LevelUp
}

public struct GameState : IComponentData
{
    public GameStateType CurrentState;
}
