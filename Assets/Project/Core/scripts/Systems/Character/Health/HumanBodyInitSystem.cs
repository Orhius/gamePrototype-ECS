using Leopotam.Ecs;
using R3;
using System.Security.Cryptography;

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

                body.head = new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.head);
                body.body= new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.body);
                body.leftArm = new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.leftArm);
                body.rightArm = new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.rightArm);
                body.leftLeg = new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.leftLeg);
                body.rightLeg = new ReactiveProperty<BodyPartComponent>(bodyInit.humanBody.rightLeg);

                body.heart = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.heart);
                body.leftLung = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.leftLung);
                body.rightLung  = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.rightLung);
                body.stomach  = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.stomach);
                body.leftKidney  = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.leftKidney);
                body.rightKidney = new ReactiveProperty<OrganComponent>(bodyInit.humanBody.rightKidney);

                body.head.Value.health = body.head.Value.maxHealth;
                body.body.Value.health = body.body.Value.maxHealth;
                body.leftArm.Value.health = body.leftArm.Value.maxHealth;
                body.rightArm.Value.health = body.rightArm.Value.maxHealth;
                body.leftLeg.Value.health = body.leftLeg.Value.maxHealth;
                body.rightLeg.Value.health = body.rightLeg.Value.maxHealth;

                body.heart.Value.health = body.heart.Value.maxHealth;
                body.leftLung.Value.health = body.leftLung.Value.maxHealth;
                body.rightLung.Value.health = body.rightLung.Value.maxHealth;
                body.stomach.Value.health = body.stomach.Value.maxHealth;
                body.leftKidney.Value.health = body.leftKidney.Value.maxHealth;
                body.rightKidney.Value.health = body.rightKidney.Value.maxHealth;

                entity.Del<HumanBodyInitComponent>();
                entity.Get<HumanBodyCreatedEvent>();
            }
        }
    }
}
