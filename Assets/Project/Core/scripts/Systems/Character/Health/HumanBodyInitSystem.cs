using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    internal class HumanBodyInitSystem : IEcsRunSystem
    {
        private EcsFilter<HumanBodyInitComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var entity = ref filter.GetEntity(i);
                ref var bodyInit = ref filter.Get1(i);

                ref var body = ref entity.Get<HumanBodyComponent>();

                body.head = bodyInit.humanBody.head;
                body.body = bodyInit.humanBody.body;
                body.leftArm = bodyInit.humanBody.leftArm;
                body.rightArm = bodyInit.humanBody.rightArm;
                body.leftLeg = bodyInit.humanBody.leftLeg;
                body.rightLeg = bodyInit.humanBody.rightLeg;

                body.heart = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.heart);
                body.leftLung = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.leftLung);
                body.rightLung  = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.rightLung);
                body.stomach = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.stomach);
                body.leftKidney  = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.leftKidney);
                body.rightKidney = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.rightKidney);

                body.head.health.Value = body.head.maxHealth.Value;
                body.body.health.Value = body.body.maxHealth.Value;
                body.leftArm.health.Value = body.leftArm.maxHealth.Value;
                body.rightArm.health.Value = body.rightArm.maxHealth.Value;
                body.leftLeg.health.Value = body.leftLeg.maxHealth.Value;
                body.rightLeg.health.Value = body.rightLeg.maxHealth.Value;

                body.heart.Value.health = body.heart.Value.maxHealth;
                body.leftLung.Value.health = body.leftLung.Value.maxHealth;
                body.rightLung.Value.health = body.rightLung.Value.maxHealth;
                body.stomach.Value.health = body.stomach.Value.maxHealth;
                body.leftKidney.Value.health = body.leftKidney.Value.maxHealth;
                body.rightKidney.Value.health = body.rightKidney.Value.maxHealth;

                body.maxHealth = new ReactiveProperty<int>(
                    body.head.maxHealth.Value + body.body.maxHealth.Value + body.leftArm.maxHealth.Value + body.rightArm.maxHealth.Value + body.leftLeg.maxHealth.Value + body.rightLeg.maxHealth.Value
                    + body.heart.Value.maxHealth + body.leftLung.Value.maxHealth + body.rightLung.Value.maxHealth + body.stomach.Value.maxHealth + body.leftKidney.Value.maxHealth + body.rightKidney.Value.maxHealth);

                body.currentHealth = new ReactiveProperty<int>(
                    body.head.health.Value + body.body.health.Value + body.leftArm.health.Value + body.rightArm.health.Value + body.leftLeg.health.Value + body.rightLeg.health.Value
                    + body.heart.Value.health + body.leftLung.Value.health + body.rightLung.Value.health + body.stomach.Value.health + body.leftKidney.Value.health + body.rightKidney.Value.health);

                entity.Del<HumanBodyInitComponent>();
                entity.Get<HumanBodyCreatedEvent>();
            }
        }
    }
}
