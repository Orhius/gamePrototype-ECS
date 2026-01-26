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

        public BodyPartComponent head;
        public BodyPartComponent body;
        public BodyPartComponent leftArm;
        public BodyPartComponent rightArm;
        public BodyPartComponent leftLeg;
        public BodyPartComponent rightLeg;

        public ReactiveProperty<OrganComponent> heart;
        public ReactiveProperty<OrganComponent> leftLung;
        public ReactiveProperty<OrganComponent> rightLung;
        public ReactiveProperty<OrganComponent> stomach;
        public ReactiveProperty<OrganComponent> leftKidney;
        public ReactiveProperty<OrganComponent> rightKidney;
    }
}
