using Core.Character;
using Leopotam.Ecs;

namespace Core.AI.Behavior
{
    internal class HungerDesireSystem : IEcsRunSystem
    {
        private readonly EcsFilter<HungerComponent, AIVisionComponent, HungerWeightComponent, CarnivoreTag> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var hunger = ref filter.Get1(i);
                ref var vision = ref filter.Get2(i);
                ref var hungerWeight = ref filter.Get3(i);

                if (vision.viewsAlive.Count == 0)
                {
                    hungerWeight.weight = 0;
                    break;
                }
                foreach (var view in vision.viewsAlive)
                {
                    if (view.entity.Has<HerbivoreTag>())
                    {
                        hungerWeight.weight = ((100f - hunger.value) / 100f);
                    }
                }
                break;
            }
        }
    }
}
