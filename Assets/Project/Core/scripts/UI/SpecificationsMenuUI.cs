using TMPro;
using UnityEngine;

public class SpecificationsMenuUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI strengthValue;
    [SerializeField] private TextMeshProUGUI agilityValue;
    [SerializeField] private TextMeshProUGUI healthValue;
    [SerializeField] private TextMeshProUGUI stealthValue;
    [SerializeField] private TextMeshProUGUI charismaValue;

    void Start()
    {
        InitText();
    }
    private void InitText()
    {
        strengthValue.text = "0";
        agilityValue.text = "0";
        healthValue.text = "0";
        stealthValue.text = "0";
        charismaValue.text = "0";
    }
    public void UpdateUI(int strength, int agility, int health, int stealth, int charisma)
    {
        SetStrength(strength);
        SetAgility(agility);
        SetHealth(health);
        SetStealth(stealth);
        SetCharisma(charisma);
    }
    public void SetStrength(int x) => strengthValue.text = $"{x}";
    public void SetAgility(int x) => agilityValue.text = $"{x}";
    public void SetHealth(int x) => healthValue.text = $"{x}";
    public void SetStealth(int x) => stealthValue.text = $"{x}";
    public void SetCharisma(int x) => charismaValue.text = $"{x}";
}
