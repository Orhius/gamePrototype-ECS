using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character.Health
{
    internal class BleedingDelaySystem : IEcsRunSystem
    {
        private EcsFilter<BleedingDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var bleedingTimer = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                bleedingTimer.timer -= Time.deltaTime;

                if (bleedingTimer.timer <= 0) entity.Del<BleedingDelayComponent>();
            }
        }
    }
}
