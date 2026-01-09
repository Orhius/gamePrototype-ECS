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

        #region Basic

        private void Start()
        {
            world = new EcsWorld();
            systems = new EcsSystems(world);

            systems.ConvertScene();

            AddSystems();
            AddInjections();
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
        }

        #endregion

        private void AddSystems()
        {
            systems.Add(new PlayerInputSystem())
            .Add(new MovementSystem());
        }

        private void AddInjections()
        {
        
        }

        private void AddOneFrames()
        {
        
        }
    }
}

