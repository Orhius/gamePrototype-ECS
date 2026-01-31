using Leopotam.Ecs;

namespace Core.Character
{
    internal class HumanBodyUISystem : IEcsRunSystem
    {
        private readonly EcsFilter<HumanBodyComponent, HealthChangedEvent, PlayerTag> filterHealth;
        private readonly EcsFilter<HumanBodyComponent, HumanBodyCreatedEvent, PlayerTag> filterCreated;
        private readonly ControllerUI ui;
        public void Run()
        {
            foreach (var i in filterHealth)
            {
                ref var body = ref filterHealth.Get1(i);

                UpdateUI(body);
            }
            foreach (var i in filterCreated)
            {
                ref var body = ref filterCreated.Get1(i);

                ui.healthMenu.SetMaxHealth(body.maxHealth);
                UpdateUI(body);
            }
        }

        private void UpdateUI(HumanBodyComponent body)
        {
            foreach(var part in body.bodyParts)
            {
                ui.healthMenu.SetBodyPartHealth(part.health, part.maxHealth, part.partType);
            }
            foreach (var organ in body.bodyOrgans)
            {
                ui.healthMenu.SetOrganHealth(organ.health, organ.maxHealth, organ.organType);
            }
            // health
            ui.healthMenu.SetHealth(body.currentHealth);
        }
        private void MaxHealthChanged(HumanBodyComponent body)
        {
            ui.healthMenu.SetMaxHealth(body.maxHealth);
        }
    }
}
