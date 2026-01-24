using Core.Global;
using Leopotam.Ecs;
using R3;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Character
{
    internal class SpecificationsLevelUpSystem : IEcsInitSystem
    {
        private EcsFilter<PlayerTag, SpecificationsComponent> filter;

        private readonly List<IDisposable> _subscriptions = new();
        private readonly CompositeDisposable _disposables = new();

        public void Init()
        {
            foreach (var i in filter)
            {
                ref var entity = ref filter.GetEntity(i);
                ref var specs = ref filter.Get2(i);

                SetupSubscriptions(specs, entity);
            }
        }
        private void SetupSubscriptions(SpecificationsComponent specs, EcsEntity entity)
        {
            specs.strengthLevelPoints.Skip(1).Where(points => points >= specs.strengthLevelPointsNeeded).Subscribe(_ =>
            {
                if (specs.strength.Value < StaticData.strengthMaxLevel)
                {
                    specs.strength.Value += 1;
                    specs.strengthLevelPoints.Value = 0;
                    specs.strengthLevelPointsNeeded = SetLevelUpPoints(specs.strength.Value);

                    //// send level up event
                }
            });
            specs.agilityLevelPoints.Skip(1).Where(points => points >= specs.agilityLevelPointsNeeded).Subscribe(_ =>
            {
                if (specs.agility.Value < StaticData.agilityMaxLevel)
                {
                    specs.agility.Value += 1;
                    specs.agilityLevelPoints.Value = 0;
                    specs.agilityLevelPointsNeeded = SetLevelUpPoints(specs.agility.Value);

                    //// send level up event
                }
            });
            specs.healthLevelPoints.Skip(1).Where(points => points >= specs.healthLevelPointsNeeded).Subscribe(_ =>
            {
                if (specs.health.Value < StaticData.healthMaxLevel)
                {
                    specs.health.Value += 1;
                    specs.healthLevelPoints.Value = 0;
                    specs.healthLevelPointsNeeded = SetLevelUpPoints(specs.health.Value);

                    //// send level up event
                }
            });
            specs.stealth.Skip(1).Where(points => points >= specs.stealthLevelPointsNeeded).Subscribe(_ =>
            {
                if (specs.stealth.Value < StaticData.stealthMaxLevel)
                {
                    specs.stealth.Value += 1;
                    specs.stealthLevelPoints.Value = 0;
                    specs.stealthLevelPointsNeeded = SetLevelUpPoints(specs.stealth.Value);

                    //// send level up event
                }
            });
            specs.charisma.Skip(1).Where(points => points >= specs.charismaLevelPointsNeeded).Subscribe(_ =>
            {
                if (specs.charisma.Value < StaticData.charismaMaxLevel)
                {
                    specs.charisma.Value += 1;
                    specs.charismaLevelPoints.Value = 0;
                    specs.charismaLevelPointsNeeded = SetLevelUpPoints(specs.charisma.Value);

                    //// send level up event
                }
            });
        }
        private int SetLevelUpPoints(int specValue) => StaticData.startSpeclevelCost * specValue * StaticData.speclevelingDifficulty;
    }
}
