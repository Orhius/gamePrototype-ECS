using R3;
using System;
using UnityEngine;

namespace Core.Character
{
    [Serializable]
    public struct MovableComponent
    {
        public ReadOnlyReactiveProperty<float> moveSpeed;

        public Rigidbody rigidbody;
    }
}
