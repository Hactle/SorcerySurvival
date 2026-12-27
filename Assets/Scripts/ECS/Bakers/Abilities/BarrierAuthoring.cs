using Unity.Entities;
using UnityEngine;

public class BarrierAuthoring : MonoBehaviour
{
    [Min(1)] public int Capacity = 1;
    [Min(0.1f)] public float RechargeSeconds = 8;

    private class Baker : Baker<BarrierAuthoring>
    {
        public override void Bake(BarrierAuthoring a)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Barrier
            {
                Charges = a.Capacity, Capacity = a.Capacity, Recharge = a.RechargeSeconds
            });
        }
    }
}
