using Core.AI.Behavior;
using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class WanderDesireSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, WanderComponent, TransformComponent, AITag>.Exclude<WanderDelayComponent> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var wander = ref filter.Get2(i);
                ref var tr = ref filter.Get3(i);
                ref var entity = ref filter.GetEntity(i);

                if (pathfinder.destinationWeight <= wander.weight)
                {
                    pathfinder.destination = tr.transformObject.position + new Vector3(Random.Range(-2, 2), 0, Random.Range(-2, 2));
                    entity.Get<WanderDelayComponent>().timer = 2f;
                    pathfinder.destinationWeight = wander.weight;
                }
            }
        }
    }
}
