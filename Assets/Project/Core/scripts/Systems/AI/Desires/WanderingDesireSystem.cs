using Core.AI.Behavior;
using Core.Services;
using Leopotam.Ecs;

namespace Core.AI.Behavior
{
    internal class WanderingDesireSystem : IEcsRunSystem, IEcsInitSystem
    {
        private readonly EcsFilter<WanderWeightComponent, BrainComponent> filter;
        private ActionAIRegistrationService actionServiceAI;

        public void Init()
        {
            actionServiceAI.RegisterType(new WanderTag());
        }
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var wander = ref filter.Get1(i);
                ref var brain = ref filter.Get2(i);
                ref var entity = ref filter.GetEntity(i);

                brain.actions.Add(actionServiceAI.GetPair(new WanderTag(),wander.weight));

                if (brain.currentAction.GetType() == typeof(WanderTag)) entity.Get<WanderTag>();
                else entity.Del<WanderTag>();
            }
        }
    }
}
