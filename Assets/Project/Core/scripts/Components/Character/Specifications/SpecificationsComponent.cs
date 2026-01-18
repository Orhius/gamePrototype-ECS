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

        [SerializeField] private int strengthValue;
        [SerializeField] private int agilityValue;
        [SerializeField] private int healthValue;
        [SerializeField] private int stealthValue;
        [SerializeField] private int charismaValue;
        

        public void Initialize()
        {
            strength = new ReactiveProperty<int>(strengthValue);
            agility = new ReactiveProperty<int>(agilityValue);
            health = new ReactiveProperty<int>(healthValue);
            stealth = new ReactiveProperty<int>(stealthValue);
            charisma = new ReactiveProperty<int>(charismaValue);
        }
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
