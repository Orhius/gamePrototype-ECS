using System;

namespace Core.Character
{
    [Serializable]
    public class OrganComponent
    {
        public byte maxHealth;
        [NonSerialized] public byte health;
        [NonSerialized] public bool isFunctional;
        public OrganType organType;
    }

    public enum OrganType : byte
    {
        None,
        Heart,
        Stomach,
        RightLung,
        LeftLung,
        RightKidney,
        LeftKidney,
    }
}
