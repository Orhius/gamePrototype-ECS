using Core.Global;
using Core.Services;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI.Behavior
{
    internal class EscapingDesireSystem : IEcsRunSystem, IEcsInitSystem
    {
        private readonly EcsFilter<AIVisionComponent, EscapingDesireComponent, BrainComponent, HerbivoreTag> filterHerbivore;
        //private readonly EcsFilter<PathfinderAIComponent, AIVisionComponent, EscapingDesireComponent, CarnivoreTag> filterCarnivore;
        private ActionAIRegistrationService actionServiceAI;

        public void Init()
        {
            actionServiceAI.RegisterType(new EscapingTag());
        }
        public void Run()
        {
            foreach (var i in filterHerbivore)
            {
                ref var vision = ref filterHerbivore.Get1(i);
                ref var escapingDesire = ref filterHerbivore.Get2(i);
                ref var brain = ref filterHerbivore.Get3(i);
                ref var entity = ref filterHerbivore.GetEntity(i);

                Vector3 fear = Vector3.zero;
                escapingDesire.weight = 0;
                if (vision.viewsAlive.Count != 0)
                {
                    foreach (var view in vision.viewsAlive)
                    {
                        if (view.entity.Has<OmnivoreTag>() || view.entity.Has<CarnivoreTag>())
                        {
                            escapingDesire.weight = 1;
                            if (brain.currentAction.GetType() == typeof(EscapingTag)) 
                                entity.Get<EscapingTag>().fearPos = view.entity.Get<TransformComponent>().transformObject.position;
                            break;
                        }
                    }
                }
                else
                {
                    escapingDesire.weight = 0;
                    
                }

                if(escapingDesire.weight == 0) entity.Del<EscapingTag>();

                brain.actions.Add(actionServiceAI.GetPair(new EscapingTag(), escapingDesire.weight));
            }

            //foreach (var i in filterCarnivore)
            //{
            //    ref var pathfinder = ref filterCarnivore.Get1(i);
            //    ref var vision = ref filterCarnivore.Get2(i);
            //    ref var escapingDesire = ref filterCarnivore.Get3(i);
            //    ref var entity = ref filterCarnivore.GetEntity(i);
                
            //    // only if health < half 
            //}
        }
    }
}
