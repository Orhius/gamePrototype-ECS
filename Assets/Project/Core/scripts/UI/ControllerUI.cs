using UnityEngine;

public class ControllerUI : MonoBehaviour
{
    public GameObject characterMenuObject;
    public CharacterMenuController characterMenu;
    public SpecificationsMenuUI specificationsMenu;
    public HealthMenuUI healthMenu;

    public void CharacterMenuChangeState() => characterMenuObject.SetActive(!characterMenuObject.activeSelf);
}
