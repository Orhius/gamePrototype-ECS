using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character
{
    public class MovementSystem : IEcsRunSystem
    {
        private readonly EcsWorld _world =  null;
        
        private readonly EcsFilter<MovableComponent, DirectionComponent, TransformComponent> movmentFilters = null;
        public void Run()
        {
            foreach (var i in movmentFilters)
            {
                ref var movableComponent = ref movmentFilters.Get1(i);
                ref var directionComponent = ref movmentFilters.Get2(i);
                ref var transformComponent = ref movmentFilters.Get3(i);

                Vector3 direction = directionComponent.direction;
                float speed = movableComponent.moveSpeed.CurrentValue;
                
                if(movableComponent.rigidbody != null)
                {
                    var velocity = movableComponent.rigidbody.linearVelocity;
                    movableComponent.rigidbody.linearVelocity = new Vector3(direction.x * speed, velocity.y, direction.y * speed);
                }
            }
        }
    }
}
