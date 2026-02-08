using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartComponent
    {
        public ushort maxHealth;
        [NonSerialized] public ushort health;
        public BodyPartType partType;
        public BodyPartFlags bodyFlags;
        public bool CanBeDetached;
        [NonSerialized] public bool IsFunctional = true;
    }

    public enum BodyPartType : byte
    {
        None,
        Head,
        Body,
        RightArm,
        LeftArm,
        RightLeg,
        LeftLeg
    }
    [Flags]
    public enum BodyPartFlags : ushort
    {
        Bleeding = 1 << 1,
        Broken = 1 << 2,
        Poisoned = 1 << 3,
        Disease = 1 << 4,
        Burned = 1 << 5,
        Frostbite = 1 << 6,
        Infected = 1 << 7,
        Paralyzed = 1 << 8,
        Inoperable = 1 << 9,
        AnyNegativeCondition = Bleeding | Broken | Poisoned | Disease | Burned | Frostbite | Infected | Paralyzed | Inoperable
    }
}
