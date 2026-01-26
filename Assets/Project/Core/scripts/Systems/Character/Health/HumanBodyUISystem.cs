using Leopotam.Ecs;
using R3;

namespace Core.Character
{
    internal class HumanBodyUISystem : IEcsRunSystem
    {
        private EcsFilter<HumanBodyComponent, HumanBodyCreatedEvent, PlayerTag> filter;
        private ControllerUI ui;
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
            body.head.health.Subscribe(x =>
            {
                ui.healthMenu.SetHeadHealth(x, body.head.maxHealth.Value);
            });
            //body.body.Subscribe(x =>
            //{
            //    ui.healthMenu.SetBodyHealth(x.health, x.maxHealth);
            //});
            //body.leftArm.Subscribe(x =>
            //{
            //    ui.healthMenu.SetLeftArmHealth(x.health, x.maxHealth);
            //});
            //body.rightArm.Subscribe(x =>
            //{
            //    ui.healthMenu.SetRightArmHealth(x.health, x.maxHealth);
            //});
            //body.leftLeg.Subscribe(x =>
            //{
            //    ui.healthMenu.SetLeftLegHealth(x.health, x.maxHealth);
            //});
            //body.rightLeg.Subscribe(x =>
            //{
            //    ui.healthMenu.SetRightLegHealth(x.health, x.maxHealth);
            //});

            //organs
            body.heart.Subscribe(x =>
            {
                ui.healthMenu.SetHeartHealth(x.health, x.maxHealth);
            });
            body.stomach.Subscribe(x =>
            {
                ui.healthMenu.SetStomachHealth(x.health, x.maxHealth);
            });
            body.leftKidney.Subscribe(x =>
            {
                ui.healthMenu.SetLeftKidneyHealth(x.health, x.maxHealth);
            });
            body.rightKidney.Subscribe(x =>
            {
                ui.healthMenu.SetRightKidneyHealth(x.health, x.maxHealth);
            });
            body.leftLung.Subscribe(x =>
            {
                ui.healthMenu.SetLeftLungHealth(x.health, x.maxHealth);
            });
            body.rightLung.Subscribe(x =>
            {
                ui.healthMenu.SetRightLungHealth(x.health, x.maxHealth);
            });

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
