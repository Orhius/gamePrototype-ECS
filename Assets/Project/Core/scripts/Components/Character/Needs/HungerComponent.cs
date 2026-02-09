using System;
using UnityEngine;

[Serializable]
public struct HungerComponent
{
    [Range(0, 100)] public byte value;
    public byte hungerRate;
}
