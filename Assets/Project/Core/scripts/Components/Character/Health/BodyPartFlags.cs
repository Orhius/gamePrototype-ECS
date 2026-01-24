using System;

namespace Core.Character
{
    [Flags]
    public enum BodyPartFlags
    {
        IsCritical = 1,
        IsDamaged = 1 << 1,
        IsBleeding = 1 << 2,
        CanBeDetached = 1 << 3,
        isPresent = 1 << 4,
        isFunctional = 1 << 5
    }
}
