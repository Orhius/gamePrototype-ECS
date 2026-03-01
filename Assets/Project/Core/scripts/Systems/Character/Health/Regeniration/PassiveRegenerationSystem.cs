using Core.Character.Statuses;
using Core.Global;
using Leopotam.Ecs;

namespace Core.Character.Health
{
    internal class PassiveRegenerationSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BodyComponent>.Exclude<BleedingStatusComponent, RegenerationDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                Regeneration(body, entity);
            }
        }
        private void Regeneration(BodyComponent body, EcsEntity entity)
        {
            foreach(var part in body.bodyParts)
            {
                if (part.IsFunctional && part.health < part.maxHealth) part.health++;
            }
            foreach (var organ in body.bodyOrgans)
            {
                if (organ.isFunctional && organ.health < organ.maxHealth) organ.health++;
            }
            entity.Get<HealthChangedEvent>();
            entity.Get<RegenerationDelayComponent>().timer = StaticData.regenerationSpeed;
        }
    }
}
