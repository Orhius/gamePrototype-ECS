using System;
using System.Collections.Generic;

namespace Core.Character 
{
    [Serializable]
    public struct HumanBodyComponent
    {
        public uint id;
        public int maxHealth;
        public int currentHealth;

        public List<BodyPartComponent> bodyParts;
        public List<OrganComponent> bodyOrgans;
    }
}
