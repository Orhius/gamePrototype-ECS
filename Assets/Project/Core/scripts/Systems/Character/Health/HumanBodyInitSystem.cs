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

                ref var body = ref entity.Get<HumanBodyComponent>();

                body.maxHealth = new ReactiveProperty<int>();
                body.currentHealth = new ReactiveProperty<int>();

                body.bodyParts = new()
                {
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.head.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.head.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.head.isBleeding),
                        canBeDetached = bodyInit.head.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.head.isFunctional),
                        partType = bodyInit.head.partType
                    },
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.body.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.body.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.body.isBleeding),
                        canBeDetached = bodyInit.body.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.body.isFunctional),
                        partType = bodyInit.body.partType
                    },
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.leftArm.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.leftArm.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.leftArm.isBleeding),
                        canBeDetached = bodyInit.leftArm.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.leftArm.isFunctional),
                        partType = bodyInit.leftArm.partType
                    },
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.rightArm.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.rightArm.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.rightArm.isBleeding),
                        canBeDetached = bodyInit.rightArm.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.rightArm.isFunctional),
                        partType = bodyInit.rightArm.partType
                    },
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.leftLeg.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.leftLeg.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.leftLeg.isBleeding),
                        canBeDetached = bodyInit.leftLeg.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.leftLeg.isFunctional),
                        partType = bodyInit.leftLeg.partType
                    },
                    new BodyPartComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.rightLeg.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.rightLeg.health),
                        isBleeding = new ReactiveProperty<bool>(bodyInit.rightLeg.isBleeding),
                        canBeDetached = bodyInit.rightLeg.canBeDetached,
                        isFunctional = new ReactiveProperty<bool>(bodyInit.rightLeg.isFunctional),
                        partType = bodyInit.rightLeg.partType
                    }
                };

                body.bodyOrgans = new()
                {
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.heart.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.heart.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.heart.isFunctional),
                        organType = bodyInit.heart.organType
                    },
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.leftLung.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.leftLung.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.leftLung.isFunctional),
                        organType = bodyInit.leftLung.organType
                    },
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.rightLung.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.rightLung.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.rightLung.isFunctional),
                        organType = bodyInit.rightLung.organType
                    },
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.stomach.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.stomach.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.stomach.isFunctional),
                        organType = bodyInit.stomach.organType
                    },
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.leftKidney.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.leftKidney.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.leftKidney.isFunctional),
                        organType = bodyInit.leftKidney.organType
                    },
                    new OrganComponent
                    {
                        maxHealth = new ReactiveProperty<byte>(bodyInit.rightKidney.maxHealth),
                        health = new ReactiveProperty<byte>(bodyInit.rightKidney.health),
                        isFunctional = new ReactiveProperty<bool>(bodyInit.rightKidney.isFunctional),
                        organType = bodyInit.rightKidney.organType
                    }
                };

                foreach (var organ in body.bodyOrgans)
                {
                    organ.health.Value = organ.maxHealth.Value;

                    body.maxHealth.Value += organ.maxHealth.Value;
                    body.currentHealth.Value += organ.health.Value;
                }
                foreach (var part in body.bodyParts)
                {
                    part.health.Value = part.maxHealth.Value;

                    body.maxHealth.Value += part.maxHealth.Value;
                    body.currentHealth.Value += part.health.Value;
                }

                entity.Del<HumanBodyInitComponent>();
                entity.Get<HumanBodyCreatedEvent>();
            }
        }
    }
}
