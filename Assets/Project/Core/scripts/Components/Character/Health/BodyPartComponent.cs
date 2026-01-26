using R3;
using System;

namespace Core.Character
{
    public struct BodyPartComponent
    {
        public ReactiveProperty<byte> maxHealth;
        public ReactiveProperty<byte> health;

        public ReactiveProperty<bool> isBleeding;
        public bool canBeDetached;
        public ReactiveProperty<bool> isFunctional;
        public BodyPartType partType;
    }

    public enum BodyPartType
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
