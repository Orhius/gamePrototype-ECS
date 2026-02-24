using Core.Global;
using Leopotam.Ecs;
using UnityEngine;
using Voody.UniLeo;

namespace Core.AI.Behavior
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
