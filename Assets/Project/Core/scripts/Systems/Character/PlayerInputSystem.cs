using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character
{
    sealed class PlayerInputSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private readonly EcsFilter<PlayerTag, DirectionComponent> directionFilters = null;

        private InputActions input = new();
        private Vector3 moveDirection;
        
        public void Init()
        {
            input.Enable();
        }
        public void Run()
        {
            moveDirection = input.Player.Move.ReadValue<Vector2>();
            
            foreach (var i in directionFilters)
            {
                ref var directionComponent = ref directionFilters.Get2(i);
                ref var direction = ref directionComponent.direction;
                
                direction = moveDirection;
            }
        }
        public void Destroy()
        {
            input.Disable();
        }
    }
}