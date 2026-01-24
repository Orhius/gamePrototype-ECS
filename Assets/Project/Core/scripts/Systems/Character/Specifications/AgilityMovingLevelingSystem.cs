using Core.Global;
using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character
{
    internal class AgilityMovingLevelingSystem : IEcsRunSystem
    {
        private EcsFilter<MovableComponent, DirectionComponent, TransformComponent, SpecificationsComponent> filters;

        private InputActions input = null;

        private float countdownStartValue = 1f;
        private float countdownCurrentValue = 1f;
        public void Run()
        {
            if(input.Player.Move.ReadValue<Vector2>() == Vector2.zero) { return; }

            if(countdownCurrentValue >= 0)
            {
                countdownCurrentValue -= Time.deltaTime;
            }
            else
            {
                countdownCurrentValue = countdownStartValue;

                foreach (var i in filters)
                {
                    ref var specs = ref filters.Get4(i);
                    specs.agilityLevelPoints.Value += 0.5f;
                }
            }
        }
    }
}
