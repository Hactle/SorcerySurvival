using System.Collections.Generic;
using Unity.Entities;

[UpdateInGroup(typeof(EventResponseGroup))]
[UpdateBefore(typeof(TogglePauseSystem))]
[UpdateBefore(typeof(GameplayGroupControlSystem))]
public partial class UpgradeSelectionSystem : SystemBase
{
    private List<UpgradeOffer> _offers;
    private UpgradeOffer _propertyChoice;
    private Entity _player;
    private LevelUpView _view;

    protected override void OnCreate()
    {
        RequireForUpdate<GameState>();
        RequireForUpdate<PlayerInitializedTag>();
    }

    protected override void OnUpdate()
    {
        var player = SystemAPI.GetSingletonEntity<PlayerTag>();
        var view = PanelsUIController.Instance != null ? PanelsUIController.Instance.LevelUp : null;
        if (player != _player || view != _view)
        {
            ResetSelection();
            _player = player;
            _view = view;
        }

        var queue = EntityManager.GetBuffer<PendingUpgrade>(player);
        foreach (var evt in SystemAPI.Query<RefRO<LevelUpEvent>>())
            queue.Add(new PendingUpgrade { PlayerLevel = evt.ValueRO.NewLevel });

        var current = SystemAPI.GetSingleton<GameState>().CurrentState;
        if (current == GameStateType.Win || current == GameStateType.GameOver || view == null)
        {
            queue.Clear();
            if (_offers != null) ResetSelection();
            if (current == GameStateType.LevelUp) SetState(GameStateType.Playing);
            return;
        }
        if (current == GameStateType.Paused || queue.IsEmpty) return;

        if (_offers != null)
        {
            if (!view.TryTakeChoice(out int index)) return;
            if (_propertyChoice == null && _offers[index].HasProperties)
            {
                _propertyChoice = _offers[index];
                view.Show("Choose a property", _propertyChoice.Card.Title,
                    _propertyChoice.Step.Properties.ConvertAll(p =>
                        new UpgradeCard("PROPERTY", p.Name, p.Description, _propertyChoice.Card.Icon)));
                return;
            }

            if (_propertyChoice != null)
                _propertyChoice.Apply(EntityManager, player, index);
            else
                _offers[index].Apply(EntityManager, player);

            _propertyChoice = null;
            queue = EntityManager.GetBuffer<PendingUpgrade>(player);
            queue.RemoveAt(0);
        }

        _offers = queue.IsEmpty ? null : UpgradeOffer.Draw(EntityManager, player);
        if (_offers == null || _offers.Count == 0)
        {
            queue.Clear();
            ResetSelection();
            if (current == GameStateType.LevelUp) SetState(GameStateType.Playing);
            return;
        }

        view.Show("Level up!", $"LEVEL {queue[0].PlayerLevel}   /   CHOOSE ONE UPGRADE",
            _offers.ConvertAll(o => o.Card));
        if (current == GameStateType.Playing) SetState(GameStateType.LevelUp);
    }

    private void ResetSelection()
    {
        _offers = null;
        _propertyChoice = null;
        if (_view != null) _view.gameObject.SetActive(false);
    }

    private void SetState(GameStateType next)
    {
        var state = SystemAPI.GetSingletonRW<GameState>();
        var previous = state.ValueRO.CurrentState;
        state.ValueRW.CurrentState = next;
        var evt = EntityManager.CreateEntity(typeof(EventTag), typeof(GameStateChangedEvent));
        EntityManager.SetComponentData(evt, new GameStateChangedEvent { PreviousState = previous, NewState = next });
    }
}
