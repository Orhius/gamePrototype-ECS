using Core.Character.Statuses;
using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    internal class HumanBodyStateSystem : IEcsRunSystem
    {
        private EcsFilter<HumanBodyComponent, HumanBodyCreatedEvent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                SetupSubscriptionBase(body, entity);
                SetupSubscriptionBleeding(body, entity);
            }
        }
        private void SetupSubscriptionBase(HumanBodyComponent body, EcsEntity entity)
        {
            body.head.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.body.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.leftArm.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.rightArm.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.leftLeg.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.rightLeg.health.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });

            //organs
            body.heart.Subscribe(x =>
            {
                CheckLiveState(body, entity);
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.stomach.Subscribe(x =>
            {
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.leftKidney.Subscribe(x =>
            {
                CheckLiveState(body, entity);
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.rightKidney.Subscribe(x =>
            {
                CheckLiveState(body, entity);
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.leftLung.Subscribe(x =>
            {
                CheckLiveState(body, entity);
                body.currentHealth.Value = RecalculateHealth(body);
            });
            body.rightLung.Subscribe(x =>
            {
                CheckLiveState(body, entity);
                body.currentHealth.Value = RecalculateHealth(body);
            });

            body.currentHealth.Subscribe(health =>
            {
                if(health <= 0)
                {
                    entity.Get<EntityDeathEvent>();
                }
            });
        }
        private void SetupSubscriptionBleeding(HumanBodyComponent body, EcsEntity entity)
        {
            body.head.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
            body.body.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
            body.leftArm.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
            body.rightArm.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
            body.leftLeg.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
            body.rightLeg.isBleeding.Subscribe(x =>
            {
                entity.Get<BleedingStatusTag>();
            });
        }
        private int RecalculateHealth(HumanBodyComponent body)
        {
            return body.head.health.Value + body.body.health.Value + body.leftArm.health.Value + body.rightArm.health.Value + body.leftLeg.health.Value + body.rightLeg.health.Value
                    + body.heart.Value.health + body.leftLung.Value.health + body.rightLung.Value.health + body.stomach.Value.health + body.leftKidney.Value.health + body.rightKidney.Value.health;
        }

        private bool CheckVitalOrgans(HumanBodyComponent body)
        {
            bool hasHeart = body.heart.Value.isPresent && body.heart.Value.isFunctional;
            bool hasOneLung = (body.leftLung.Value.isPresent && body.leftLung.Value.isFunctional) || (body.rightLung.Value.isPresent && body.rightLung.Value.isFunctional);
            bool hasOneKidney = (body.leftKidney.Value.isPresent && body.leftKidney.Value.isFunctional) || (body.rightKidney.Value.isPresent && body.rightKidney.Value.isFunctional);
            bool hasHead = body.head.isPresent && body.head.health.Value > 0;

            return hasHeart && hasOneLung && hasHead;
        }
        private void CheckLiveState(HumanBodyComponent body, EcsEntity entity)
        {
            if (CheckVitalOrgans(body))
            {
                entity.Get<EntityDeathEvent>();
            }
        }
    }
}
