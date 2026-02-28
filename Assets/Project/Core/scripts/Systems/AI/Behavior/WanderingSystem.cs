using Core.AI.Behavior;
using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class WanderingSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, WanderTag, TransformComponent>.Exclude<WanderDelayComponent> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var tr = ref filter.Get3(i);
                ref var entity = ref filter.GetEntity(i);

                pathfinder.destination = tr.transformObject.position + new Vector3(Random.Range(-2, 2), 0, Random.Range(-2, 2));
                entity.Get<WanderDelayComponent>().timer = 2f;
            }
        }
    }
}
