using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    public class SpecificationsSystem : IEcsInitSystem
    {
        private ControllerUI ui;

        private readonly EcsFilter<PlayerTag, SpecificationsComponent> filter;

        public void Init()
        {
            foreach (var i in filter)
            {
                ref var stats = ref filter.Get2(i);

                SetSubscriptions(stats);
            }
        }
        private void SetSubscriptions(SpecificationsComponent stats)
        {
            stats.strength.Subscribe(x => ui.specificationsMenu.SetStrength(x));
            stats.agility.Subscribe(x => ui.specificationsMenu.SetAgility(x));
            stats.health.Subscribe(x => ui.specificationsMenu.SetHealth(x));
            stats.stealth.Subscribe(x => ui.specificationsMenu.SetStealth(x));
            stats.charisma.Subscribe(x => ui.specificationsMenu.SetCharisma(x));

            UpdateUI(stats);
        }
        private void UpdateUI(SpecificationsComponent stats)
        {
            ui.specificationsMenu.SetStrength(stats.strength.Value);
            ui.specificationsMenu.SetAgility(stats.agility.Value);
            ui.specificationsMenu.SetHealth(stats.health.Value);
            ui.specificationsMenu.SetStealth(stats.stealth.Value);
            ui.specificationsMenu.SetCharisma(stats.charisma.Value);
        }
    }
}

