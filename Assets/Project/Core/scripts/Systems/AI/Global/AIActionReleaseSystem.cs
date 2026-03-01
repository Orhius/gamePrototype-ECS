using Core.Debugging;
using Core.Services;
using Leopotam.Ecs;

namespace Core.AI
{
    internal class AIActionReleaseSystem : IEcsRunSystem
    {
        private readonly EcsFilter<BrainComponent> filter;
        private ActionAIRegistrationService actionServiceAI;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var brain = ref filter.Get1(i);
                ref var entity = ref filter.GetEntity(i);

                ActionScorePair action = new();

                if(brain.actions == null) brain.actions = new();

                foreach (var currentAction in brain.actions)
                {
                    if(currentAction.score > action.score)
                    {
                        action = currentAction;
                    }
                    ConsoleDebugger.Print(action.score);
                }
                ConsoleDebugger.Print("/////////////////");
                brain.currentAction = actionServiceAI.TryGetType(action.id);

                brain.actions.Clear();
            }
        }
    }
}
