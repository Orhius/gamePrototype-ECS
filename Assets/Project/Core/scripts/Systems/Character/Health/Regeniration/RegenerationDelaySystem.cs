using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character.Health
{
    internal class RegenerationDelaySystem : IEcsRunSystem
    {
        private EcsFilter<RegenerationDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var regenTimer = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                regenTimer.timer -= Time.deltaTime;

                if (regenTimer.timer <= 0) entity.Del<RegenerationDelayComponent>();
            }
        }
    }
}
