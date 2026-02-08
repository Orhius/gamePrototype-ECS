using Core.Character;
using System;
using System.Collections.Generic;
using System.IO;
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

        //bodyParts
        public readonly static Dictionary<BodyPartFlags, string> bodyPartFlagsColors = new()
        {
            { BodyPartFlags.Bleeding, "<#8B0000>Bleeding"},
            { BodyPartFlags.Broken, "<#FFFFE0>Bro<#FFDAB9>ken"},
            { BodyPartFlags.Poisoned, "<#6B8E23>Poi<#2E8B57>son<#98FB98>ed"},
            { BodyPartFlags.Disease, "<#556B2F>Disease"},
            { BodyPartFlags.Burned, "<#FF4500>Bu<#FFA500>rn<#FFDB58>ed"},
            { BodyPartFlags.Frostbite, "<#00CED1>Frost<#E0FFFF>bite"},
            { BodyPartFlags.Infected, "<#8A2BE2>Infected"},
            { BodyPartFlags.Paralyzed, "<#87CEFA>Par<#EE82EE>aly<#B0C4DE>zed"},
            { BodyPartFlags.Inoperable, "<#3b4247>Ino<#808080>pera<#A9A9A9>ble"},
        };

        //bleeding
        public readonly static int bleedingDamage = 1;

        //regen
        public readonly static int regenerationSpeed = 15;

        //Saving Data
        public readonly static string saveFolderPath = Path.Combine(Application.persistentDataPath, "Saves");
        public readonly static TimeSpan savingTimeInterval = TimeSpan.FromMinutes(5);
    }
}           