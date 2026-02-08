using R3;
using System;
using UnityEngine;

namespace Core.Character
{
    [Serializable]
    public struct MovableComponent
    {
        public float moveSpeed;

        public Rigidbody rigidbody;
    }
}
