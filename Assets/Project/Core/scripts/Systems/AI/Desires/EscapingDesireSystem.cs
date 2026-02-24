using Core.AI.Behavior;
using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI.Desires
{
    internal class EscapingDesireSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, AIVisionComponent, EscapingDesireComponent> filter;

        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var vision = ref filter.Get2(i);
                ref var escapingDesire = ref filter.Get3(i);
                ref var entity = ref filter.GetEntity(i);

                if (vision.views.Count != 0)
                {
                    foreach (var view in vision.views)
                    {
                        if (view.entity.Has<PlayerTag>())
                        {
                            escapingDesire.weight = 1;
                            pathfinder.destinationWeight = 1;
                            entity.Get<EscapingEvent>();
                            return;
                        }
                    }
                }
                else
                {
                    pathfinder.destinationWeight = 0;
                    entity.Del<EscapingEvent>();
                }
            }
        }
    }
}
