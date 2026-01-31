using Core.Character.Statuses;
using Core.Debugg;
using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyStateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<HumanBodyComponent, HealthChangedEvent> filterHealth;
        private readonly EcsFilter<HumanBodyComponent, HumanBodyCreatedEvent> filterCreated;
        public void Run()
        {
            foreach (var i in filterHealth)
            {
                ref var body = ref filterHealth.Get1(i);
                ref var entity = ref filterHealth.GetEntity(i);

                CheckHealth(ref body, entity);
                CheckBleeding(body, entity);
            }
            foreach (var i in filterCreated)
            {
                ref var body = ref filterCreated.Get1(i);
                ref var entity = ref filterCreated.GetEntity(i);

                CheckHealth(ref body, entity);
                CheckBleeding(body, entity);
            }
        }
        private void CheckHealth(ref HumanBodyComponent body, EcsEntity entity)
        {
            foreach(var part in body.bodyParts)
            {
                if (part.health <= 0)
                {
                    part.isFunctional = false;
                    part.health = 0;
                }
                else
                {
                    part.isFunctional = true;
                }
            }

            //organs
            foreach (var organ in body.bodyOrgans)
            {
                if (organ.health <= 0)
                {
                    organ.isFunctional = false;
                    organ.health = 0;
                    CheckLiveState(body, entity);
                }
                else
                {
                    organ.isFunctional = true;
                }
            }
            body.currentHealth = RecalculateHealth(ref body);

            if (body.currentHealth <= 0)
            {
                entity.Get<EntityDeathEvent>();
            }
        }
        private void CheckBleeding(HumanBodyComponent body, EcsEntity entity)
        {
            foreach (var part in body.bodyParts)
            {
                if (part.isBleeding)
                {
                    entity.Get<BleedingStatusComponent>();
                }
            }
        }
        private int RecalculateHealth(ref HumanBodyComponent body)
        {
            int health = 0;
            foreach (var part in body.bodyParts)
            {
                health += part.health;
            }
            foreach (var organ in body.bodyOrgans)
            {
                health += organ.health;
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
                if (!hasHeart) if (organ.organType == OrganType.Heart && organ.isFunctional) hasHeart = true;
                if(!hasOneLung) if((organ.organType == OrganType.LeftLung || organ.organType == OrganType.RightLung) && organ.isFunctional) hasHeart = true;
                if (!hasOneKidney) if ((organ.organType == OrganType.LeftKidney || organ.organType == OrganType.RightKidney) && organ.isFunctional) hasHeart = true;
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
