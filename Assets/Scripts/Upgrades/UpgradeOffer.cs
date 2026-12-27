using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public readonly struct UpgradeCard
{
    public readonly string Label, Title, Description;
    public readonly Sprite Icon;

    public UpgradeCard(string label, string title, string description, Sprite icon = null)
    {
        Label = label;
        Title = title;
        Description = description;
        Icon = icon;
    }
}

public class UpgradeOffer
{
    public UpgradeCard Card;
    public AbilityUpgrade Step;
    public bool HasProperties => Step?.Type == UpgradeType.PropertyChoice;

    private enum Kind { Learn, Upgrade, Speed, Health, Damage }
    private Kind _kind;
    private Entity _prefab;
    private int _ownedIndex;
    private float _bonus;

    public static List<UpgradeOffer> Draw(EntityManager manager, Entity player)
    {
        var offers = new List<UpgradeOffer>();
        var catalog = manager.GetComponentData<UpgradeSettings>(player).Catalog.Value;
        if (catalog == null) return offers;

        var ranks = manager.GetComponentData<PlayerStatRanks>(player);
        AddStat(Kind.Speed, ranks.MoveSpeed, catalog.MoveSpeed, "Move Speed", " movement speed", catalog.SpeedIcon);
        AddStat(Kind.Health, ranks.Health, catalog.Health, "Health", " current and max HP", catalog.HealthIcon);
        AddStat(Kind.Damage, ranks.Damage, catalog.DamagePercent, "Damage Amplification", "% damage to all abilities", catalog.DamageIcon);

        var owned = manager.GetBuffer<OwnedAbility>(player);
        foreach (var entry in manager.GetBuffer<AvailableAbility>(player))
        {
            var definition = entry.Definition.Value;
            if (definition == null || entry.Prefab == Entity.Null) continue;
            int index = 0;
            while (index < owned.Length && owned[index].Prefab != entry.Prefab) index++;
            if (index == owned.Length)
            {
                offers.Add(new UpgradeOffer
                {
                    _kind = Kind.Learn, _prefab = entry.Prefab,
                    Card = new UpgradeCard("NEW ABILITY  /  LV. 1", definition.DisplayName,
                        definition.Description, definition.Icon)
                });
                continue;
            }

            var ability = owned[index];
            var step = definition.Next(ability.Level);
            if (step == null) continue;
            bool choice = step.Type == UpgradeType.PropertyChoice;
            bool supported = choice
                ? step.Properties.TrueForAll(p => p.Effect.Effect.Supports(manager, ability.Instance))
                : step.Increases.TrueForAll(e => e.Effect.Supports(manager, ability.Instance));
            if (!supported) continue;

            var description = choice ? "Choose a property" :
                string.Join("\n", step.Increases.ConvertAll(e => e.Effect.Summary));
            offers.Add(new UpgradeOffer
            {
                _kind = Kind.Upgrade, _ownedIndex = index, Step = step,
                Card = new UpgradeCard($"ABILITY  /  LV. {ability.Level} > {ability.Level + 1}",
                    definition.DisplayName, description, definition.Icon)
            });
        }

        // Partial Fisher-Yates shuffle. Every eligible upgrade has equal weight.
        int count = Mathf.Min(3, offers.Count);
        for (int i = 0; i < count; i++)
        {
            int j = Random.Range(i, offers.Count);
            (offers[i], offers[j]) = (offers[j], offers[i]);
        }
        offers.RemoveRange(count, offers.Count - count);
        return offers;

        void AddStat(Kind kind, int rank, float bonus, string title, string suffix, Sprite icon)
        {
            if (rank >= PlayerStatRanks.MaxRank || bonus <= 0) return;
            offers.Add(new UpgradeOffer
            {
                _kind = kind, _bonus = bonus,
                Card = new UpgradeCard($"STAT  /  {rank + 1} OF {PlayerStatRanks.MaxRank}",
                    title, System.FormattableString.Invariant($"+{bonus:0.##}{suffix}"), icon)
            });
        }
    }

    public void Apply(EntityManager manager, Entity player, int propertyIndex = -1)
    {
        if (_kind == Kind.Learn)
        {
            using var ecb = new EntityCommandBuffer(Allocator.Temp);
            PlayerAbilityInitializationSystem.GrantAbility(ecb, player, _prefab);
            ecb.Playback(manager);
            return;
        }

        if (_kind == Kind.Upgrade)
        {
            var ability = manager.GetBuffer<OwnedAbility>(player)[_ownedIndex];
            ability.Level++;
            if (HasProperties)
            {
                Step.Properties[propertyIndex].Effect.Effect.Apply(manager, ability.Instance);
                manager.GetBuffer<ChosenProperty>(ability.Instance).Add(new ChosenProperty
                {
                    Level = ability.Level, Index = propertyIndex
                });
            }
            else
            {
                foreach (var increase in Step.Increases)
                    increase.Effect.Apply(manager, ability.Instance);
            }
            // An effect may add a component and invalidate earlier buffer handles.
            var owned = manager.GetBuffer<OwnedAbility>(player);
            owned[_ownedIndex] = ability;
            return;
        }

        var ranks = manager.GetComponentData<PlayerStatRanks>(player);
        switch (_kind)
        {
            case Kind.Speed:
                var speed = manager.GetComponentData<MoveSpeed>(player);
                speed.Value += _bonus;
                manager.SetComponentData(player, speed);
                ranks.MoveSpeed++;
                break;
            case Kind.Health:
                var max = manager.GetComponentData<MaxHealth>(player);
                var health = manager.GetComponentData<Health>(player);
                max.Value += _bonus;
                health.Value += _bonus;
                manager.SetComponentData(player, max);
                manager.SetComponentData(player, health);
                ranks.Health++;
                break;
            case Kind.Damage:
                var amp = manager.GetComponentData<DamageAmplification>(player);
                amp.Percent += _bonus;
                manager.SetComponentData(player, amp);
                ranks.Damage++;
                break;
        }
        manager.SetComponentData(player, ranks);
    }
}
