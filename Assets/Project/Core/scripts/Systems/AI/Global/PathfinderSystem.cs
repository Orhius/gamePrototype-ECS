using Core.Character;
using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.AI
{
    internal class PathfinderSystem : IEcsRunSystem
    {
        private readonly EcsFilter<PathfinderAIComponent, MovableComponent, TransformComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var pathfinder = ref filter.Get1(i);
                ref var movable = ref filter.Get2(i);
                ref var tr = ref filter.Get3(i);

                if (pathfinder.destination != Vector3.zero)
                {
                    if (Vector3.Distance(tr.transformObject.position, pathfinder.destination) > 0.2f)
                    {
                        Vector3 direction = (pathfinder.destination - tr.transformObject.position).normalized;
                        movable.rigidbody.linearVelocity = direction * movable.moveSpeed * 2;
                        pathfinder.performAction = true;
                    }
                    else
                    {
                        movable.rigidbody.linearVelocity = Vector3.zero;
                        pathfinder.destination = Vector3.zero;
                        pathfinder.performAction = false;
                        //pathfinder.destinationWeight = 0;
                    }
                }
            }
        }
    }
}
