using Core.Character;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthMenuUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI maxhealthText;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Images")]

    [SerializeField] private Image headImage;
    [SerializeField] private Image bodyImage;
    [SerializeField] private Image leftArmImage;
    [SerializeField] private Image rightArmImage;
    [SerializeField] private Image leftLegImage;
    [SerializeField] private Image rightLegImage;

    [SerializeField] private Image heartImage;
    [SerializeField] private Image leftLungImage;
    [SerializeField] private Image rightLungImage;
    [SerializeField] private Image stomachImage;
    [SerializeField] private Image leftKidneyImage;
    [SerializeField] private Image rightKidneyImage;

    [Header("text")]

    [SerializeField] private TextMeshProUGUI headText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private TextMeshProUGUI leftArmText;
    [SerializeField] private TextMeshProUGUI rightArmText;
    [SerializeField] private TextMeshProUGUI leftLegText;
    [SerializeField] private TextMeshProUGUI rightLegText;

    [SerializeField] private TextMeshProUGUI heartText;
    [SerializeField] private TextMeshProUGUI leftLungText;
    [SerializeField] private TextMeshProUGUI rightLungText;
    [SerializeField] private TextMeshProUGUI stomachText;
    [SerializeField] private TextMeshProUGUI leftKidneyText;
    [SerializeField] private TextMeshProUGUI rightKidneyText;

    #region bodyParts
    public void SetHeadHealth(float health, float maxHealth)
    {
        headText.text = $"Head: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        headImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetBodyHealth(float health, float maxHealth)
    {
        bodyText.text = $"Body: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        bodyImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetLeftArmHealth(float health, float maxHealth)
    {
        leftArmText.text = $"Left Arm: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftArmImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetRightArmHealth(float health, float maxHealth)
    {
        rightArmText.text = $"Right Arm: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightArmImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetLeftLegHealth(float health, float maxHealth)
    {
        leftLegText.text = $"Left Leg: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftLegImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetRightLegHealth(float health, float maxHealth)
    {
        rightLegText.text = $"Right Leg: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightLegImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    #endregion

    #region organs
    public void SetHeartHealth(float health, float maxHealth)
    {
        heartText.text = $"Heart: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        heartImage.color = Color.Lerp(Color.red, Color.gray, healthCriticality);
    }
    public void SetStomachHealth(float health, float maxHealth)
    {
        stomachText.text = $"Stomach: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        stomachImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetLeftKidneyHealth(float health, float maxHealth)
    {
        leftKidneyText.text = $"Left Kidnay: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftKidneyImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetRightKidneyHealth(float health, float maxHealth)
    {
        rightKidneyText.text = $"Right Kidnay: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightKidneyImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetRightLungHealth(float health, float maxHealth)
    {
        rightLungText.text = $"Right Lung: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightLungImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetLeftLungHealth(float health, float maxHealth)
    {
        leftLungText.text = $"Left Lung: {health}/{maxHealth}";

        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftLungImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    #endregion

    public void SetMaxHealth(float maxHealth)
    {
        maxhealthText.text = $"/{maxHealth}";
    }
    public void SetHealth(float Health)
    {
        healthText.text = $"{Health}";
    }
}
