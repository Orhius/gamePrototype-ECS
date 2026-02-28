using Core.AI.Behavior;
using Core.Character;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class WanderDelaySystem : IEcsRunSystem
    {
        private readonly EcsFilter<WanderDelayComponent> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var wanderTimer = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                wanderTimer.timer -= Time.deltaTime;

                if (wanderTimer.timer <= 0) entity.Del<WanderDelayComponent>();
            }
        }
    }
}
