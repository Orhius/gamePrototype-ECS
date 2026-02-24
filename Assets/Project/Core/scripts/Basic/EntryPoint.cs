using Core.AI;
using Core.AI.Behavior;
using Core.AI.Desires;
using Core.Character;
using Leopotam.Ecs;
using UnityEngine;
using Voody.UniLeo;

namespace Core.Global
{
    public class EntryPoint : MonoBehaviour
    {
        private EcsWorld world;
        private EcsSystems systems;

        // injections
        [SerializeField] private ControllerUI ui;

        private InputActions input;

        #region Basic

        void Awake()
        {
            input = new();
            input.Enable();
        }
        private void Start()
        {
            world = new EcsWorld();
            systems = new EcsSystems(world);

            systems.ConvertSceneExtention();

            AddInjections();
            AddSystems();
            AddOneFrames();

            systems.Init();
        }

        private void Update()
        {
            systems.Run();
        }

        private void OnDestroy()
        {
            input.Disable();

            systems.Destroy();
            systems = null;
        
            world.Destroy();
            world = null;
        }

        #endregion

        private void AddSystems()
        {
            systems.Add(new SaveLoadDataSystem());

            systems
            .Add(new SpecificationsInitSystem())
            .Add(new SpecificationsSystem())
            .Add(new SpecificationsLevelUpSystem());

            systems
            .Add(new InventoryOpenerSystem())
            .Add(new PlayerInputSystem())
            .Add(new MovementSystem());

            systems
            .Add(new HumanBodyInitSystem())

            .Add(new BodyBleedingSystem())
            .Add(new BleedingDelaySystem())
            .Add(new PassiveRegenerationSystem())
            .Add(new RegenerationDelaySystem())
            .Add(new HumanBodyStateSystem())
            .Add(new HumanBodyUISystem())
            .Add(new BodyOverviewUISystem());

            systems
                .Add(new AgilityMovingLevelingSystem());

            systems
                .Add(new PathfinderSystem())
                .Add(new AIVisionSystem())
                .Add(new AIVisionDelaySystem())
                .Add(new EscapingDesireSystem())
                .Add(new EscapingSystem())
                .Add(new HungerDesireSystem())
                .Add(new WanderDesireSystem())
                .Add(new WanderDelaySystem());
        }

        private void AddInjections()
        {
            systems
            .Inject(input)
            .Inject(ui);
        }

        private void AddOneFrames()
        {
            systems
            .OneFrame<InventoryEvent>()
            .OneFrame<HumanBodyCreatedEvent>()
            .OneFrame<SaveRequestEvent>()
            .OneFrame<LoadRequestEvent>()
            .OneFrame<EntityDeathEvent>()
            .OneFrame<HealthChangedEvent>()
            .OneFrame<BodyPartChangedEvent>();
        }
    }
}

