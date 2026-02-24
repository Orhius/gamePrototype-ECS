using Core.Debugg;
using Core.Global;
using Leopotam.Ecs;
using System;
using UnityEngine;

namespace Core.AI.Behavior
{
    internal class EscapingSystem : IEcsRunSystem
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
                            pathfinder.destination = (entity.Get<TransformComponent>().transformObject.position - view.entity.Get<TransformComponent>().transformObject.position) * 100;
                            pathfinder.destinationWeight = 1;
                            return;
                        }
                    }
                }
                else
                {
                    if(!pathfinder.performAction) pathfinder.destination = Vector3.zero;
                }
            }
        }
    }
}
