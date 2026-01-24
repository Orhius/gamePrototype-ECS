using Core.Character;
using Leopotam.Ecs;
using System;
using System.IO;
using UnityEngine;
using Core.Debugg;

namespace Core.Global
{
    internal class SaveLoadDataSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private EcsWorld world;

        private EcsFilter<HumanBodyComponent, SaveRequiresComponent> filter;

        private TimeSpan saveCountdown; 
        public void Init()
        {
            string path = StaticData.saveFolderPath;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(StaticData.saveFolderPath);
                ConsoleDebugger.Print($"Created save folder: {path}");
            }
            saveCountdown = StaticData.savingTimeInterval;
        }
        public void Run()
        {
            if(saveCountdown.TotalSeconds > 0)
            {
                saveCountdown.Subtract(TimeSpan.FromSeconds(Time.deltaTime));
            }
            else
            {
                saveCountdown = StaticData.savingTimeInterval;
            }
        }
        public void Destroy()
        {

        }
    }
}
