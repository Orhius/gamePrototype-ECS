using R3;
using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartComponent
    {
        public SerializableReactiveProperty<byte> maxHealth = new();
        public ReactiveProperty<byte> health = new();
        public bool canBeDetached;

        public ReactiveProperty<bool> isBleeding = new();
        public bool isPresent;
        public bool isFunctional;
        public BodyPartType partType;
    }

    public enum BodyPartType
    {
        None,
        Head,
        Body,
        Arm,
        Leg
    }
}
