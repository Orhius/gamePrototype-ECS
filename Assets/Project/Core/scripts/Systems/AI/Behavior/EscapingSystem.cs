using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI.Behavior
{
    internal class EscapingSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, AIVisionComponent, EscapingTag> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var vision = ref filter.Get2(i);
                ref var escaping = ref filter.Get3(i);
                ref var entity = ref filter.GetEntity(i);

                pathfinder.destination = (entity.Get<TransformComponent>().transformObject.position - escaping.fearPos) * 100;
            }
        }
    }
}
