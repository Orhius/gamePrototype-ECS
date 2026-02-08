using Core.Debugg;
using Core.Global;
using Leopotam.Ecs;
using System;
using UnityEditor.Experimental.GraphView;

namespace Core.Character
{
    internal class BodyOverviewUISystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly EcsFilter<BodyComponent, BodyPartChangedEvent, PlayerTag> filter;
        private ControllerUI ui;

        private HealthMenuUI healthMenu;

        public void Init() => healthMenu = ui.healthMenu;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var body = ref filter.Get1(i);
                ReloadOverview(body);
            }
        }
        private void ReloadOverview(BodyComponent body)
        {
            foreach (var part in body.bodyParts)
            {
                if((part.bodyFlags & BodyPartFlags.AnyNegativeCondition) != 0)
                {
                    foreach (BodyPartFlags flag in Enum.GetValues(typeof(BodyPartFlags)))
                    {
                        if (flag == BodyPartFlags.AnyNegativeCondition) continue;

                        if (part.bodyFlags.HasFlag(flag))
                        {
                            healthMenu.TryCreateInfoPanel($"{part.partType}: {StaticData.bodyPartFlagsColors[flag]}", part.partType, flag);
                        }
                        else
                        {
                            healthMenu.TryDeleateInfoPanel(part.partType, flag);
                        }
                    }
                }
            }
            //foreach (var organ in body.bodyOrgans)
            //{

            //}
        }
    }
}
