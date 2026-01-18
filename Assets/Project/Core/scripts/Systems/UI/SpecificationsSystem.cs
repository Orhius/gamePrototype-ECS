using Leopotam.Ecs;
using UnityEngine;

namespace Core.Character
{
    public class SpecificationsSystem : IEcsRunSystem
    {
        private ControllerUI _ui = null;
        
        private readonly EcsFilter<PlayerTag, StrengthSpecComponent, AgilitySpecComponent, HealthSpecComponent,StealthSpecComponent, CharismaSpecComponent> playerFilter = null;
        public void Run()
        {
            foreach (var i in playerFilter)
            {
                ref var strength = ref playerFilter.Get2(i);
                ref var agility = ref playerFilter.Get3(i);
                ref var health = ref playerFilter.Get4(i);
                ref var stealth = ref playerFilter.Get5(i);
                ref var charisma = ref playerFilter.Get6(i);

                _ui.specificationsMenu.UpdateUI(strength.strenght, agility.agility, health.health, stealth.stealth, charisma.charisma);
            }
        }
    }
}

