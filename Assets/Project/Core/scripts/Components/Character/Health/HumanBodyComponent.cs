using R3;
using System;
using System.Collections.Generic;

namespace Core.Character 
{
    [Serializable]
    public struct HumanBodyComponent
    {
        public string id;
        public ReactiveProperty<int> maxHealth;
        public ReactiveProperty<int> currentHealth;

        public List<BodyPartComponent> bodyParts;
        public List<OrganComponent> bodyOrgans;
    }
}
