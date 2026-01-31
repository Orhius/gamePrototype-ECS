using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartComponent
    {
        public ushort maxHealth;
        [NonSerialized] public ushort health;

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
