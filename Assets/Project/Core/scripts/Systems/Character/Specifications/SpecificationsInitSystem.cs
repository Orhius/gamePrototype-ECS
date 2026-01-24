using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    internal class SpecificationsInitSystem : IEcsInitSystem
    {
        private readonly EcsFilter<PlayerTag, SpecificationsComponent> filter;
        public void Init()
        {
            foreach (var i in filter)
            {
                ref var entity = ref filter.GetEntity(i);
                ref var stats = ref filter.Get2(i);

                stats.Initialize();

                SetupSubscriptions(entity, stats);
            }
        }

        private void SetupSubscriptions(EcsEntity entity, SpecificationsComponent stats)
        {
            stats.agility.Subscribe(speed =>
            {
                if (entity.Has<MovableComponent>())
                {
                    ref var movable = ref entity.Get<MovableComponent>();
                    movable.moveSpeed = stats.agility.Select(agility => 5f + (agility * 0.2f)).ToReadOnlyReactiveProperty();
                }
            });
        }
    }
}
