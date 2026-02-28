using Leopotam.Ecs;

namespace Core.AI
{
    internal class AIBrainInitSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BrainComponent, BrainInitEvent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var brain = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                brain.actions = new();
                brain.currentAction = new IdlenessTag();
            }
        }
    }
}
