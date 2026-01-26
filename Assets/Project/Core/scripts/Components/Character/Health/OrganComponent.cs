using R3;
using System;

namespace Core.Character
{
    public struct OrganComponent
    {
        public ReactiveProperty<byte> maxHealth;
        public ReactiveProperty<byte> health;
        public ReactiveProperty<bool> isFunctional;
        public OrganType organType;
    }

    public enum OrganType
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
