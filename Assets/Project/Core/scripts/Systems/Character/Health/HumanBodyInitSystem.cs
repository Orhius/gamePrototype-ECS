using Core.Character.Health;
using Core.Character.Statuses;
using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyInitSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BodyInitComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var entity = ref filter.GetEntity(i);
                var bodyInit = filter.Get1(i).humanBody;

                InitBody(entity, bodyInit);
            }
        }
        private void InitBody(EcsEntity entity, BodyDefault bodyInit)
        {
            ref var body = ref entity.Get<BodyComponent>();

            body.bodyParts = new();
            foreach (var part in bodyInit.bodyPart)
            {
                body.bodyParts.Add(new BodyPartComponent
                {
                    maxHealth = part.maxHealth,
                    health = part.health,
                    bodyFlags = part.bodyFlags,
                    partType = part.partType
                });
            }

            body.bodyOrgans = new();
            foreach (var organ in bodyInit.organ)
            {
                body.bodyOrgans.Add(new OrganComponent
                {
                    maxHealth = organ.maxHealth,
                    health = organ.health,
                    isFunctional = organ.isFunctional,
                    organType = organ.organType
                });
            }

            foreach (var part in body.bodyParts)
            {
                part.health = part.maxHealth;

                body.maxHealth += part.maxHealth;
                body.currentHealth += part.health;
            }
            foreach (var organ in body.bodyOrgans)
            {
                organ.health = organ.maxHealth;

                body.maxHealth += organ.maxHealth;
                body.currentHealth += organ.health;
            }

            foreach (var part in body.bodyParts)
            {
                if ((part.bodyFlags & BodyPartFlags.Bleeding) != 0)
                {
                    entity.Get<BleedingStatusComponent>();
                    entity.Get<BodyPartChangedEvent>();
                }
            }

            entity.Del<BodyInitComponent>();
            entity.Get<BodyCreatedEvent>();
        }
    }
}
