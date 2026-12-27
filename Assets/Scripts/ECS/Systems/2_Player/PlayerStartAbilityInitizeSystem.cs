using Unity.Entities;

[UpdateInGroup(typeof(InitializationSystemGroup))]
public partial struct PlayerAbilityInitializationSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);

        foreach (var (abilityRef, entity) in
                 SystemAPI.Query<RefRO<PlayerStartingAbility>>()
                          .WithNone<PlayerInitializedTag>()
                          .WithEntityAccess())
        {
            if (abilityRef.ValueRO.Prefab != Entity.Null)
                GrantAbility(ecb, entity, abilityRef.ValueRO.Prefab);
            ecb.AddComponent<PlayerInitializedTag>(entity);
        }

        ecb.Playback(state.EntityManager);
    }

    public static void GrantAbility(EntityCommandBuffer ecb, Entity player, Entity prefab)
    {
        var instance = ecb.Instantiate(prefab);
        ecb.AddComponent(instance, new AbilityOwner { Owner = player });
        ecb.AddComponent(instance, new EntitySide { Value = Sides.Player });
        ecb.AddBuffer<ChosenProperty>(instance);
        ecb.AppendToBuffer(player, new OwnedAbility
        {
            Prefab = prefab, Instance = instance, Level = 1
        });
    }
}
