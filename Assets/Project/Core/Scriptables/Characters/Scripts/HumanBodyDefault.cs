using Core.Character;
using UnityEngine;

[CreateAssetMenu(fileName = "humanBody", menuName = "bodies")]
public class HumanBodyDefault : ScriptableObject
{
    public BodyPartScriptable head;
    public BodyPartScriptable body;
    public BodyPartScriptable leftArm;
    public BodyPartScriptable rightArm;
    public BodyPartScriptable leftLeg;
    public BodyPartScriptable rightLeg;

    public OrganScriptable heart;
    public OrganScriptable leftLung;
    public OrganScriptable rightLung;
    public OrganScriptable stomach;
    public OrganScriptable leftKidney;
    public OrganScriptable rightKidney;
}
