using Core.AI.Needs;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class HungerDesireSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, HungerComponent, AITag, HerbivoreTag> filterHerbivore;
        public void Run()
        {
            foreach (var i in filterHerbivore)
            {
                ref var pathfinder = ref filterHerbivore.Get1(i);
                ref var hunger = ref filterHerbivore.Get2(i);
                ref var entity = ref filterHerbivore.GetEntity(i);

                entity.Get<HungerWeightComponent>().weight = (100f - hunger.value) / 100f;

                float weight = entity.Get<HungerWeightComponent>().weight;

                if (pathfinder.destinationWeight < weight)
                {
                    pathfinder.destination = Vector3.zero;
                    pathfinder.destinationWeight = weight;
                }
            }
        }
    }
}
