using System;
using UnityEngine;

namespace Core.Character
{
    [Serializable]
    public struct MovableComponent
    {
        public float speed;
        public Rigidbody rigidbody;
    }
}
