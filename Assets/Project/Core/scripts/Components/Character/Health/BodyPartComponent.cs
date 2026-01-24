using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartComponent
    {
        public byte maxHealth;
        [NonSerialized] public byte health;
        public BodyPartFlags partFlags;
    }
}
