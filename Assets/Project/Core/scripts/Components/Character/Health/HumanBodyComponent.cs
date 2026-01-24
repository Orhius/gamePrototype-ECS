using R3;
using System;

namespace Core.Character 
{
    [Serializable]
    public struct HumanBodyComponent
    {
        public string id;

        public ReactiveProperty<BodyPartComponent> head;
        public ReactiveProperty<BodyPartComponent> body;
        public ReactiveProperty<BodyPartComponent> leftArm;
        public ReactiveProperty<BodyPartComponent> rightArm;
        public ReactiveProperty<BodyPartComponent> leftLeg;
        public ReactiveProperty<BodyPartComponent> rightLeg;

        public ReactiveProperty<OrganComponent> heart;
        public ReactiveProperty<OrganComponent> leftLung;
        public ReactiveProperty<OrganComponent> rightLung;
        public ReactiveProperty<OrganComponent> stomach;
        public ReactiveProperty<OrganComponent> leftKidney;
        public ReactiveProperty<OrganComponent> rightKidney;
    }
}
