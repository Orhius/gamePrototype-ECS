using Core.Character.Statuses;
using Core.Global;
using Leopotam.Ecs;
using System.Linq;

namespace Core.Character.Health
{
    internal class BodyBleedingSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BodyComponent, BleedingStatusComponent>.Exclude<BleedingDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                ContinueBleeding(body, entity);
            }
        }

        public void ContinueBleeding(BodyComponent body, EcsEntity entity)
        {
            foreach(var part in body.bodyParts)
            {
                if ((part.bodyFlags & BodyPartFlags.Bleeding) != 0)
                {
                    if (part.health <= 0)
                    {
                        if(part.IsFunctional)
                        {
                            part.IsFunctional = false;
                            part.bodyFlags |= BodyPartFlags.Inoperable;
                            entity.Get<BodyPartChangedEvent>();
                        }

                        var parts = body.bodyParts.Where(x => x.IsFunctional && (x.bodyFlags & BodyPartFlags.Bleeding) == 0).ToList();
                        var organs = body.bodyOrgans.Where(x => x.isFunctional == true).ToList();
                        foreach (var item in parts)
                        {
                            item.health -= (ushort)StaticData.bleedingDamage;
                        }
                        foreach (var item in organs)
                        {
                            item.health -= (ushort)StaticData.bleedingDamage;
                        }
                    }
                    else
                    {
                        part.health -= (ushort)StaticData.bleedingDamage;

                        if (part.health <= 0)
                        {
                            part.IsFunctional = false;
                            part.bodyFlags |= BodyPartFlags.Inoperable;
                            entity.Get<BodyPartChangedEvent>();
                        }
                    }
                }
            }
            entity.Get<HealthChangedEvent>();
            entity.Get<BleedingDelayComponent>().timer = 2;
        }
    }
}
