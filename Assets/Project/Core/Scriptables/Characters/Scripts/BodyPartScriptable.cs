using System;

namespace Core.Character
{
    [Serializable]
    public class BodyPartScriptable
    {
        public byte maxHealth;
        [NonSerialized] public byte health;

        public bool isBleeding;
        public bool canBeDetached;
        [NonSerialized] public bool isFunctional = true;
        public BodyPartType partType;
    }
}
