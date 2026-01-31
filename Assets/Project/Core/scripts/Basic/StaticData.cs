using System;
using System.IO;
using System.Timers;
using UnityEngine;

namespace Core.Global
{
    public static class StaticData
    {
        //specs
        public readonly static int strengthMaxLevel = 20;
        public readonly static int agilityMaxLevel = 20;
        public readonly static int healthMaxLevel = 20;
        public readonly static int stealthMaxLevel = 20;
        public readonly static int charismaMaxLevel = 20;

        public readonly static int startSpeclevelCost = 100;
        public readonly static int speclevelingDifficulty = 1;

        //bleeding
        public readonly static int bleedingDamage = 1;

        //regen
        public readonly static int regenerationSpeed = 15;

        //Saving Data
        public readonly static string saveFolderPath = Path.Combine(Application.persistentDataPath, "Saves");
        public readonly static TimeSpan savingTimeInterval = TimeSpan.FromMinutes(5);
    }
}           