using System;

namespace Core.Character
{
    [Serializable]
    public class OrganComponent
    {
        public byte maxHealth;
        [NonSerialized] public byte health;
        public bool isPresent;
        public bool isFunctional;
    }
}
