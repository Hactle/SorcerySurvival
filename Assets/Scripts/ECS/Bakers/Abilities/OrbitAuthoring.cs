using Unity.Entities;
using UnityEngine;

public class OrbitAuthoring : MonoBehaviour
{
    public GameObject SatellitePrefab;
    [Min(1)] public int Count = 1;
    [Min(0.01f)] public float Radius = 0.38f;
    [Min(0.1f)] public float OrbitDistance = 2.6f;
    public float DegreesPerSecond = 170;
    [Min(0)] public float Damage = 35;

    private class Baker : Baker<OrbitAuthoring>
    {
        public override void Bake(OrbitAuthoring a)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Orbit
            {
                Visual = GetEntity(a.SatellitePrefab, TransformUsageFlags.Dynamic),
                Count = a.Count, Radius = a.Radius,
                Distance = a.OrbitDistance, Speed = a.DegreesPerSecond * Mathf.Deg2Rad
            });
            AddBuffer<Satellite>(entity);
            AddComponent(entity, new Damage { Value = a.Damage });
        }
    }
}
