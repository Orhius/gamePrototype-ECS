using Core.Character;
using Leopotam.Ecs;
using UnityEngine;
using Voody.UniLeo;

namespace Core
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

            systems.ConvertScene();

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
            systems.Destroy();
            systems = null;
        
            world.Destroy();
            world = null;
            
            input.Disable();
        }

        #endregion

        private void AddSystems()
        {
            systems
            .Add(new SpecificationsInitSystem())
            .Add(new SpecificationsSystem())
            .Add(new InventoryOpenerSystem())
            .Add(new PlayerInputSystem())
            .Add(new MovementSystem());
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
            .OneFrame<InventoryEvent>();
        }
    }
}

