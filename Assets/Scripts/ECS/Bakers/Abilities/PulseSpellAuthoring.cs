using Unity.Entities;
using UnityEngine;

public class PulseSpellAuthoring : MonoBehaviour
{
    public GameObject Burst;
    [Min(0.1f)] public float Radius = 5;
    [Min(0f)] public float Damage = 25;
    [Min(0.1f)] public float Cooldown = 3;

    [Header("Optional delayed strike on the nearest target")]
    public GameObject Warning;
    [Min(0.01f)] public float Delay = 0.75f;

    [Header("Instant pulse around the caster")]
    [Min(0f)] public float ChillDuration = 1.8f;
    [Range(0,1)] public float ChillSpeed = 0.4f;

    private class Baker : Baker<PulseSpellAuthoring>
    {
        public override void Bake(PulseSpellAuthoring a)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PulseSpell
            {
                Burst = GetEntity(a.Burst, TransformUsageFlags.Dynamic),
                Warning = a.Warning == null ? Entity.Null : GetEntity(a.Warning, TransformUsageFlags.Dynamic),
                Delay = a.Delay, ChillDuration = a.ChillDuration, ChillSpeed = a.ChillSpeed
            });
            AddComponent(entity, new Damage { Value = a.Damage });
            AddComponent(entity, new DamageRadius { Value = a.Radius });
            AddComponent(entity, new Cooldown { BaseValue = a.Cooldown, CurrentValue = a.Cooldown });
        }
    }
}
