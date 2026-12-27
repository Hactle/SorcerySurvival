using UnityEngine;
using Unity.Entities;

class EnemyAuthoring : MonoBehaviour
{
    [Header("Movement")]
    [Space(4)]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _collisionRadius;
    [SerializeField] private float _separationRadius;
    [SerializeField] private float _separationStrength;
    [SerializeField] private EnemyMovement _movement;
    [SerializeField, Min(0)] private float _keepDistance = 7;
    [Header("Optional ranged attack")]
    [SerializeField] private GameObject _projectile;
    [SerializeField, Min(0.1f)] private float _shotInterval = 2.5f;
    [SerializeField, Min(0)] private float _shotRange = 11;
    [Space(5)]
    [Header("Attack")]
    [Space(4)]
    [SerializeField] private float _health;
    [SerializeField] private float _damage;
    [Space(5)]

    [SerializeField] private int _experienceGain;

    class EnemyBaker : Baker<EnemyAuthoring>
    {
        public override void Bake(EnemyAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<EnemyTag>(entity);
            AddComponent(entity, new EnemyMotion
            {
                Movement = authoring._movement,
                KeepDistance = authoring._keepDistance
            });

            if (authoring._projectile != null)
            {
                AddComponent<ProjectileReleaseTag>(entity);
                AddComponent(entity, new AbilityOwner { Owner = entity });
                AddComponent(entity, new RangedAttack { Range = authoring._shotRange });
                AddComponent(entity, new AbilityProjectilePrefab
                {
                    Prefab = GetEntity(authoring._projectile, TransformUsageFlags.Dynamic)
                });
                AddComponent(entity, new Cooldown
                {
                    BaseValue = authoring._shotInterval,
                    CurrentValue = authoring._shotInterval
                });
            }

            AddComponent(entity, new EntitySide
            {
                Value = Sides.Enemy,
            });

            AddComponent(entity, new MoveSpeed
            {
                Value = authoring._moveSpeed,
            });

            AddComponent<WorldPosition>(entity);

            AddComponent(entity, new SeparationRadius
            {
                Value = authoring._separationRadius,
            });

            AddComponent(entity, new SeparationStrenght
            {
                Value = authoring._separationStrength,
            });
            
            AddComponent(entity, new SpatialHashCell());

            AddComponent(entity, new FacingDirectionOverride
            {
                Value = 1f
            });

            AddComponent<AnimationIndexOverride>(entity);

            AddComponent(entity, new Health
            {
                Value = authoring._health,
            });

            AddBuffer<DamageEvent>(entity);

            AddComponent(entity, new Damage
            {
                Value = authoring._damage,
            });

            AddComponent(entity, new CollisionRadius
            {
                Value = authoring._collisionRadius,
            });

            AddComponent(entity, new ExperienceGain
            {
                Value = authoring._experienceGain,
            });
        }
    }
}


