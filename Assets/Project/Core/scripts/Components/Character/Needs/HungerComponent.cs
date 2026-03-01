using System;
using UnityEngine;

namespace Core.Character
{
    [Serializable]
    public struct HungerComponent
    {
        [Range(0, 100)] public byte value;
        public byte hungerRate;
    }
}
