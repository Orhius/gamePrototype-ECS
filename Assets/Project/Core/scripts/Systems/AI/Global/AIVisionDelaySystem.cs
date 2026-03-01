using Core.AI.Behavior;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class AIVisionDelaySystem : IEcsRunSystem
    {
        private readonly EcsFilter<AIVisionDelayComponent> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var visionTimer = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                visionTimer.timer -= Time.deltaTime;

                if (visionTimer.timer <= 0) entity.Del<AIVisionDelayComponent>();
            }
        }
    }
}
