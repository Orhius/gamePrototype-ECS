using Core.Character.Statuses;
using Leopotam.Ecs;
using R3;
using UnityEditor.Experimental.GraphView;
using static UnityEngine.Rendering.DebugUI;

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
            foreach(var part in body.bodyParts)
            {
                part.health.Subscribe(x =>
                {
                    if(part.health.Value <= 0)
                    {
                        part.isFunctional.Value = false;
                        part.health.Value = 0;
                    }
                    else
                    {
                        part.isFunctional.Value = true;
                    }
                    body.currentHealth.Value = RecalculateHealth(body);
                });
            }

            //organs
            foreach (var organ in body.bodyOrgans)
            {
                organ.health.Subscribe(x =>
                {
                    if (organ.health.Value <= 0)
                    {
                        organ.isFunctional.Value = false;
                        organ.health.Value = 0;
                        CheckLiveState(body, entity);
                    }
                    else
                    {
                        organ.isFunctional.Value = true;
                    }
                    body.currentHealth.Value = RecalculateHealth(body);
                });
            }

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
            foreach (var part in body.bodyParts)
            {
                part.isBleeding.Subscribe(x =>
                {
                    entity.Get<BleedingStatusComponent>();
                });
            }
        }
        private int RecalculateHealth(HumanBodyComponent body)
        {
            int health = 0;
            foreach (var part in body.bodyParts)
            {
                health += part.health.Value;
            }
            foreach (var organ in body.bodyOrgans)
            {
                health += organ.health.Value;
            }
            return health;
        }

        private bool CheckVitalOrgans(HumanBodyComponent body)
        {
            bool hasHeart = false;
            bool hasOneLung = false;
            bool hasOneKidney = false;
            foreach (var organ in body.bodyOrgans)
            {
                if (!hasHeart) if (organ.organType == OrganType.Heart && organ.isFunctional.Value) hasHeart = true;
                if(!hasOneLung) if((organ.organType == OrganType.LeftLung || organ.organType == OrganType.RightLung) && organ.isFunctional.Value) hasHeart = true;
                if (!hasOneKidney) if ((organ.organType == OrganType.LeftKidney || organ.organType == OrganType.RightKidney) && organ.isFunctional.Value) hasHeart = true;
            }
            //bool hasHead = body.head.isPresent && body.head.health.Value > 0;

            return hasHeart && hasOneLung && hasOneKidney;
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
