using Core.Character.Statuses;
using Core.Debugg;
using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyStateSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BodyComponent, HealthChangedEvent> filterHealth;
        public void Run()
        {
            foreach (var i in filterHealth)
            {
                ref var body = ref filterHealth.Get1(i);
                ref var entity = ref filterHealth.GetEntity(i);

                CheckHealth(ref body, entity);
                //CheckBleeding(body, entity);
            }
        }
        private void CheckHealth(ref BodyComponent body, EcsEntity entity)
        {
            foreach (var part in body.bodyParts)
            {
                if (part.health <= 0)
                {
                    part.IsFunctional = false;
                    part.health = 0;
                    part.bodyFlags |= BodyPartFlags.Inoperable;
                    entity.Get<BodyPartChangedEvent>();
                }
                else
                {
                    if (part.IsFunctional) { continue; }
                    ConsoleDebugger.Print("HABADA");
                    part.IsFunctional = true;
                    part.bodyFlags &= ~BodyPartFlags.Inoperable;
                    entity.Get<BodyPartChangedEvent>();
                }
            }
            //organs1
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
        private void CheckBleeding(BodyComponent body, EcsEntity entity)
        {
            foreach (var part in body.bodyParts)
            {

                if ((part.bodyFlags & BodyPartFlags.Bleeding) != 0)
                {
                    entity.Get<BleedingStatusComponent>();
                    
                }
            }
        }
        private int RecalculateHealth(ref BodyComponent body)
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

        private bool CheckVitalOrgans(BodyComponent body)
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
        private void CheckLiveState(BodyComponent body, EcsEntity entity)
        {
            if (CheckVitalOrgans(body))
            {
                entity.Get<EntityDeathEvent>();
            }
        }
    }
}
