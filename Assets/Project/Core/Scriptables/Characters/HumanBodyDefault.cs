using Core.Character;
using UnityEngine;

[CreateAssetMenu(fileName = "humanBody", menuName = "bodies")]
public class HumanBodyDefault : ScriptableObject
{
    public BodyPartComponent head;
    public BodyPartComponent body;
    public BodyPartComponent leftArm;
    public BodyPartComponent rightArm;
    public BodyPartComponent leftLeg;
    public BodyPartComponent rightLeg;

    public OrganComponent heart;
    public OrganComponent leftLung;
    public OrganComponent rightLung;
    public OrganComponent stomach;
    public OrganComponent leftKidney;
    public OrganComponent rightKidney;
}
