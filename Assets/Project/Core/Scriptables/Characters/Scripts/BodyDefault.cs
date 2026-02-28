using Core.Character;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Body", menuName = "bodies")]
public class BodyDefault : ScriptableObject
{
    public List<BodyPartComponent> bodyPart;
    public List<OrganComponent> organ;
}
