using Core.Character.Statuses;
using Core.Debugg;
using Core.Global;
using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyBleedingSystem : IEcsRunSystem
    {
        private EcsFilter<HumanBodyComponent, BleedingStatusTag>.Exclude<BleedingDelayComponent> filter;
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
            entity.Get<BleedingDelayComponent>().timer = 1;
            if(body.head.health.Value <= 0)
            {
                body.head.health.Value = 0;
                return;
            }
            body.head.health.Value -= (byte)StaticData.bleedingDamage;
            ConsoleDebugger.Print(body.head.health.Value);
        }
    }
}
