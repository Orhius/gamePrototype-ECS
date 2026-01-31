using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartComponent
    {
        public byte maxHealth;
        [NonSerialized] public byte health;

        public bool isBleeding;
        [NonSerialized] public bool isFunctional = true;

        public bool canBeDetached;
        public BodyPartType partType;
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
}
