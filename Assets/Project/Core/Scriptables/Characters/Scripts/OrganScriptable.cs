using System;
namespace Core.Character
{
    [Serializable]
    public class OrganScriptable
    {
        public byte maxHealth;
        [NonSerialized] public byte health;
        [NonSerialized] public bool isFunctional = true;
        public OrganType organType;
    }
}
