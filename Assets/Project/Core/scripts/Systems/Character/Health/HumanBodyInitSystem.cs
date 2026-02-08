using Core.Character.Statuses;
using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyInitSystem : IEcsRunSystem
    {
        private readonly EcsFilter<HumanBodyInitComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var entity = ref filter.GetEntity(i);
                var bodyInit = filter.Get1(i).humanBody;

                InitBody(entity, bodyInit);
            }
        }
        private void InitBody(EcsEntity entity, HumanBodyDefault bodyInit)
        {
            ref var body = ref entity.Get<BodyComponent>();

            body.bodyParts = new()
            {
                new BodyPartComponent
                {
                    maxHealth = bodyInit.head.maxHealth,
                    health = bodyInit.head.health,
                    bodyFlags = bodyInit.head.bodyFlags,
                    partType = bodyInit.head.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.body.maxHealth,
                    health = bodyInit.body.health,
                    bodyFlags = bodyInit.body.bodyFlags,
                    partType = bodyInit.body.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.leftArm.maxHealth,
                    health = bodyInit.leftArm.health,
                    bodyFlags = bodyInit.leftArm.bodyFlags,
                    partType = bodyInit.leftArm.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.rightArm.maxHealth,
                    health = bodyInit.rightArm.health,
                    bodyFlags = bodyInit.rightArm.bodyFlags,
                    partType = bodyInit.rightArm.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.leftLeg.maxHealth,
                    health = bodyInit.leftLeg.health,
                    bodyFlags = bodyInit.leftLeg.bodyFlags,
                    partType = bodyInit.leftLeg.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.rightLeg.maxHealth,
                    health = bodyInit.rightLeg.health,
                    bodyFlags = bodyInit.rightLeg.bodyFlags,
                    partType = bodyInit.rightLeg.partType
                }
            };

            body.bodyOrgans = new()
            {
                new OrganComponent
                {
                    maxHealth = bodyInit.heart.maxHealth,
                    health = bodyInit.heart.health,
                    isFunctional = bodyInit.heart.isFunctional,
                    organType = bodyInit.heart.organType
                },
                new OrganComponent
                {
                    maxHealth = bodyInit.leftLung.maxHealth,
                    health = bodyInit.leftLung.health,
                    isFunctional = bodyInit.leftLung.isFunctional,
                    organType = bodyInit.leftLung.organType
                },
                new OrganComponent
                {
                    maxHealth = bodyInit.rightLung.maxHealth,
                    health = bodyInit.rightLung.health,
                    isFunctional = bodyInit.rightLung.isFunctional,
                    organType = bodyInit.rightLung.organType
                },
                new OrganComponent
                {
                    maxHealth = bodyInit.stomach.maxHealth,
                    health = bodyInit.stomach.health,
                    isFunctional = bodyInit.stomach.isFunctional,
                    organType = bodyInit.stomach.organType
                },
                new OrganComponent
                {
                    maxHealth = bodyInit.leftKidney.maxHealth,
                    health = bodyInit.leftKidney.health,
                    isFunctional = bodyInit.leftKidney.isFunctional,
                    organType = bodyInit.leftKidney.organType
                },
                new OrganComponent
                {
                    maxHealth = bodyInit.rightKidney.maxHealth,
                    health = bodyInit.rightKidney.health,
                    isFunctional = bodyInit.rightKidney.isFunctional,
                    organType = bodyInit.rightKidney.organType
                }
            };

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

            entity.Del<HumanBodyInitComponent>();
            entity.Get<HumanBodyCreatedEvent>();
        }
    }
}
