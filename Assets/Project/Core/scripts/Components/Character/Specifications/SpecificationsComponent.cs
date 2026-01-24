using Core.Global;
using R3;
using System;
using UnityEngine;

namespace Core.Character
{
    [Serializable]
    public struct SpecificationsComponent
    {
        public ReactiveProperty<int> strength;
        public ReactiveProperty<int> agility;
        public ReactiveProperty<int> health;
        public ReactiveProperty<int> stealth;
        public ReactiveProperty<int> charisma;

        public ReactiveProperty<float> strengthLevelPoints;
        public ReactiveProperty<float> agilityLevelPoints;
        public ReactiveProperty<float> healthLevelPoints;
        public ReactiveProperty<float> stealthLevelPoints;
        public ReactiveProperty<float> charismaLevelPoints;

        [NonSerialized] public int strengthLevelPointsNeeded;
        [NonSerialized] public int agilityLevelPointsNeeded;
        [NonSerialized] public int healthLevelPointsNeeded;
        [NonSerialized] public int stealthLevelPointsNeeded;
        [NonSerialized] public int charismaLevelPointsNeeded;

        [SerializeField][Min(1)] private int strengthValue;
        [SerializeField][Min(1)] private int agilityValue;
        [SerializeField][Min(1)] private int healthValue;
        [SerializeField][Min(1)] private int stealthValue;
        [SerializeField][Min(1)] private int charismaValue;

        public void Initialize()
        {
            strength = new ReactiveProperty<int>(strengthValue);
            agility = new ReactiveProperty<int>(agilityValue);
            health = new ReactiveProperty<int>(healthValue);
            stealth = new ReactiveProperty<int>(stealthValue);
            charisma = new ReactiveProperty<int>(charismaValue);

            strengthLevelPoints = new ReactiveProperty<float>();
            agilityLevelPoints = new ReactiveProperty<float>();
            healthLevelPoints= new ReactiveProperty<float>();
            stealthLevelPoints = new ReactiveProperty<float>();
            charismaLevelPoints = new ReactiveProperty<float>();

            strengthLevelPointsNeeded = SetLevelUpPoints(strengthValue);
            agilityLevelPointsNeeded = SetLevelUpPoints(agilityValue);
            healthLevelPointsNeeded = SetLevelUpPoints(healthValue);
            stealthLevelPointsNeeded = SetLevelUpPoints(stealthValue);
            charismaLevelPointsNeeded = SetLevelUpPoints(charismaValue);
        }
        private int SetLevelUpPoints(int specValue) => StaticData.startSpeclevelCost * specValue * StaticData.speclevelingDifficulty;
        public void Dispose()
        {
            strength?.Dispose();
            agility?.Dispose();
            health?.Dispose();
            stealth?.Dispose();
            charisma?.Dispose();
        }
    }
}
