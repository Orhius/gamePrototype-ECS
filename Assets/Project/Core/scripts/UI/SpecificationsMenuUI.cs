using TMPro;
using UnityEngine;

public class SpecificationsMenuUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI strengthValue;
    [SerializeField] private TextMeshProUGUI agilityValue;
    [SerializeField] private TextMeshProUGUI healthValue;
    [SerializeField] private TextMeshProUGUI stealthValue;
    [SerializeField] private TextMeshProUGUI charismaValue;
    
    public void SetStrength(int x) => strengthValue.text = $"{x}";
    public void SetAgility(int x) => agilityValue.text = $"{x}";
    public void SetHealth(int x) => healthValue.text = $"{x}";
    public void SetStealth(int x) => stealthValue.text = $"{x}";
    public void SetCharisma(int x) => charismaValue.text = $"{x}";
}
