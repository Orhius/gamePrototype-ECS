using Leopotam.Ecs;
using R3;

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
            ref var body = ref entity.Get<HumanBodyComponent>();

            body.bodyParts = new()
            {
                new BodyPartComponent
                {
                    maxHealth = bodyInit.head.maxHealth,
                    health = bodyInit.head.health,
                    isBleeding = bodyInit.head.isBleeding,
                    canBeDetached = bodyInit.head.canBeDetached,
                    isFunctional = bodyInit.head.isFunctional,
                    partType = bodyInit.head.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.body.maxHealth,
                    health = bodyInit.body.health,
                    isBleeding = bodyInit.body.isBleeding,
                    canBeDetached = bodyInit.body.canBeDetached,
                    isFunctional = bodyInit.body.isFunctional,
                    partType = bodyInit.body.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.leftArm.maxHealth,
                    health = bodyInit.leftArm.health,
                    isBleeding = bodyInit.leftArm.isBleeding,
                    canBeDetached = bodyInit.leftArm.canBeDetached,
                    isFunctional = bodyInit.leftArm.isFunctional,
                    partType = bodyInit.leftArm.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.rightArm.maxHealth,
                    health = bodyInit.rightArm.health,
                    isBleeding = bodyInit.rightArm.isBleeding,
                    canBeDetached = bodyInit.rightArm.canBeDetached,
                    isFunctional = bodyInit.rightArm.isFunctional,
                    partType = bodyInit.rightArm.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.leftLeg.maxHealth,
                    health = bodyInit.leftLeg.health,
                    isBleeding = bodyInit.leftLeg.isBleeding,
                    canBeDetached = bodyInit.leftLeg.canBeDetached,
                    isFunctional = bodyInit.leftLeg.isFunctional,
                    partType = bodyInit.leftLeg.partType
                },
                new BodyPartComponent
                {
                    maxHealth = bodyInit.rightLeg.maxHealth,
                    health = bodyInit.rightLeg.health,
                    isBleeding = bodyInit.rightLeg.isBleeding,
                    canBeDetached = bodyInit.rightLeg.canBeDetached,
                    isFunctional = bodyInit.rightLeg.isFunctional,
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

            entity.Del<HumanBodyInitComponent>();
            entity.Get<HumanBodyCreatedEvent>();
        }
    }
}
