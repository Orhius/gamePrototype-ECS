using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    internal class HumanBodyUISystem : IEcsRunSystem
    {
        private readonly EcsFilter<HumanBodyComponent, HumanBodyCreatedEvent, PlayerTag> filter;
        private readonly ControllerUI ui;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);

                SetupSubscription(body);
            }
        }

        private void SetupSubscription(HumanBodyComponent body)
        {
            foreach(var part in body.bodyParts)
            {
                part.health.Subscribe(x =>
                {
                    ui.healthMenu.SetBodyPartHealth(x, part.maxHealth.Value, part.partType);
                });
            }
            foreach (var organ in body.bodyOrgans)
            {
                organ.health.Subscribe(x =>
                {
                    ui.healthMenu.SetOrganHealth(x, organ.maxHealth.Value, organ.organType);
                });
            }
            // health
            body.maxHealth.Subscribe(x =>
            {
                ui.healthMenu.SetMaxHealth(x);
            });
            body.currentHealth.Subscribe(x =>
            {
                ui.healthMenu.SetHealth(x);
            });
        }
    }
}
