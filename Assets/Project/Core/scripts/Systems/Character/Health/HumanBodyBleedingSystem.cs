using Core.Character.Statuses;
using Core.Debugg;
using Core.Global;
using Leopotam.Ecs;
using System.Linq;

namespace Core.Character
{
    internal class HumanBodyBleedingSystem : IEcsRunSystem
    {
        private readonly EcsFilter<HumanBodyComponent, BleedingStatusComponent>.Exclude<BleedingDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                ContinueBleeding(body, entity);
            }
        }

        public void ContinueBleeding(HumanBodyComponent body, EcsEntity entity)
        {
            foreach(var part in body.bodyParts)
            {
                if (part.isBleeding.Value)
                {
                    if (part.health.Value <= 0)
                    {
                        part.isFunctional.Value = false;
                        var parts = body.bodyParts.Where(x => x.isFunctional.Value == true).ToList();
                        var organs = body.bodyOrgans.Where(x => x.isFunctional.Value == true).ToList();
                        foreach (var item in parts)
                        {
                            item.health.Value -= (byte)StaticData.bleedingDamage;
                        }
                        foreach (var item in organs)
                        {
                            item.health.Value -= (byte)StaticData.bleedingDamage;
                        }
                    }
                    else
                    {
                        part.health.Value -= (byte)StaticData.bleedingDamage;
                        ConsoleDebugger.Print($"{part.health.Value} {part.partType}");
                    }
                }
            }
            entity.Get<BleedingDelayComponent>().timer = 2;
        }
    }
}
