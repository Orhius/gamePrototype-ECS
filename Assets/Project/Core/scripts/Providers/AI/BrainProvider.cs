using UnityEngine;
using Voody.UniLeo;

namespace Core.AI
{
    [RequireComponent(typeof(BrainInitProvider))]
    public class BrainProvider : MonoProvider<BrainComponent> { }
}
