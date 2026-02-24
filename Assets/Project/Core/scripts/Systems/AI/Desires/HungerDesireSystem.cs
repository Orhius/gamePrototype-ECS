using Core.AI.Needs;
using Core.Global;
using Leopotam.Ecs;
using System.Collections.Generic;
using UnityEngine;
using Voody.UniLeo;

namespace Core.AI
{
    internal class HungerDesireSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, HungerComponent, TransformComponent, AIVisionComponent, AITag> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var hunger = ref filter.Get2(i);
                ref var tr = ref filter.Get3(i);
                ref var vision = ref filter.Get4(i);
                ref var entity = ref filter.GetEntity(i);

                //entity.Get<HungerWeightComponent>().weight = (100f - hunger.value) / 100f;
                //float weight = entity.Get<HungerWeightComponent>().weight;
                float weight = (100f - hunger.value) / 100f;

                if (pathfinder.destinationWeight <= weight)
                {
                    if (vision.views.Count == 0)
                    {
                        pathfinder.destination = Vector3.zero;
                        pathfinder.destinationWeight = 0;
                        return;
                    }

                    foreach (var view in vision.views)
                    {
                        if (view.entity.Has<PlayerTag>())
                        {
                            pathfinder.destination = view.entity.Get<TransformComponent>().transformObject.position;
                            pathfinder.destinationWeight = weight;
                            return;
                        }
                    }
                }
            }
        }
    }
}
