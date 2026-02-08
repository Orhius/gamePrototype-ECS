using Core;
using Core.Character;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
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

    [Header("health overview")]
    [SerializeField] private GameObject content;
    [SerializeField] private HealthOverviewInfoPanel contentInfoPanelPrefab;

    private List<HealthOverviewInfoPanel> bodyPartsStates = new();

    #region bodyParts
    public void SetBodyPartHealth(float health, float maxHealth, BodyPartType type)
    {
        switch (type)
        {
            case BodyPartType.Head:
                SetHeadHealth(health, maxHealth);
                break;
            case BodyPartType.Body:
                SetBodyHealth(health, maxHealth);
                break;
            case BodyPartType.RightArm:
                SetRightArmHealth(health, maxHealth);
                break;
            case BodyPartType.LeftArm:
                SetLeftArmHealth(health, maxHealth);
                break;
            case BodyPartType.RightLeg:
                SetRightLegHealth(health, maxHealth);
                break;
            case BodyPartType.LeftLeg:
                SetLeftLegHealth(health, maxHealth);
                break;
        }
    }

    public void SetHeadHealth(float health, float maxHealth)
    {
        headText.text = $"Head: {health}/{maxHealth}";

        if (health == 0)
        {
            headImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        headImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetBodyHealth(float health, float maxHealth)
    {
        bodyText.text = $"Body: {health}/{maxHealth}";

        if (health == 0)
        {
            bodyImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        bodyImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetLeftArmHealth(float health, float maxHealth)
    {
        leftArmText.text = $"Left Arm: {health}/{maxHealth}";

        if (health == 0)
        {
            leftArmImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftArmImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetRightArmHealth(float health, float maxHealth)
    {
        rightArmText.text = $"Right Arm: {health}/{maxHealth}";

        if (health == 0)
        {
            rightArmImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightArmImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetLeftLegHealth(float health, float maxHealth)
    {
        leftLegText.text = $"Left Leg: {health}/{maxHealth}";

        if (health == 0)
        {
            leftLegImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftLegImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    public void SetRightLegHealth(float health, float maxHealth)
    {
        rightLegText.text = $"Right Leg: {health}/{maxHealth}";

        if (health == 0)
        {
            rightLegImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightLegImage.color = Color.Lerp(Color.red, Color.lightGray, healthCriticality);
    }
    #endregion

    #region organs

    public void SetOrganHealth(float health, float maxHealth, OrganType type)
    {
        switch (type)
        {
            case OrganType.Heart:
                SetHeartHealth(health, maxHealth);
                break;
            case OrganType.Stomach:
                SetStomachHealth(health, maxHealth);
                break;
            case OrganType.RightLung:
                SetRightLungHealth(health, maxHealth);
                break;
            case OrganType.LeftLung:
                SetLeftLungHealth(health, maxHealth);
                break;
            case OrganType.RightKidney:
                SetRightKidneyHealth(health, maxHealth);
                break;
            case OrganType.LeftKidney:
                SetLeftKidneyHealth(health, maxHealth);
                break;
        }
    }
    public void SetHeartHealth(float health, float maxHealth)
    {
        heartText.text = $"Heart: {health}/{maxHealth}";

        if (health == 0)
        {
            heartImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        heartImage.color = Color.Lerp(Color.red, Color.gray, healthCriticality);
    }
    public void SetStomachHealth(float health, float maxHealth)
    {
        stomachText.text = $"Stomach: {health}/{maxHealth}";

        if (health == 0)
        {
            stomachImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        stomachImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetLeftKidneyHealth(float health, float maxHealth)
    {
        leftKidneyText.text = $"Left Kidnay: {health}/{maxHealth}";

        if (health == 0)
        {
            leftKidneyImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftKidneyImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetRightKidneyHealth(float health, float maxHealth)
    {
        rightKidneyText.text = $"Right Kidnay: {health}/{maxHealth}";

        if (health == 0)
        {
            rightKidneyImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightKidneyImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetRightLungHealth(float health, float maxHealth)
    {
        rightLungText.text = $"Right Lung: {health}/{maxHealth}";

        if (health == 0)
        {
            rightLungImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        rightLungImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    public void SetLeftLungHealth(float health, float maxHealth)
    {
        leftLungText.text = $"Left Lung: {health}/{maxHealth}";

        if (health == 0)
        {
            leftLungImage.color = Color.black;
            return;
        }
        float healthCriticality = Mathf.Clamp01(health / maxHealth);
        leftLungImage.color = Color.Lerp(Color.red, Color.white, healthCriticality);
    }
    #endregion

    public void SetMaxHealth(int maxHealth)
    {
        maxhealthText.text = $"/{maxHealth}";
    }
    public void SetHealth(int Health)
    {
        healthText.text = $"{Health}";
    }

    #region overview
    public void TryCreateInfoPanel(string text, BodyPartType part, BodyPartFlags flag)
    {
        if (bodyPartsStates == null) return;

        if (bodyPartsStates.Where(x => x.partType == part && x.partFlags == flag).Count() != 0) return;

        var panel = Instantiate(contentInfoPanelPrefab, content.transform);
        bodyPartsStates.Add(panel);

        panel.SetText(text);
        panel.SetPart(part, flag);
    }
    public void TryDeleateInfoPanel(BodyPartType part, BodyPartFlags flag)
    {
        foreach (var item in bodyPartsStates)
        {
            if (item.partType == part && item.partFlags == flag) Destroy(item.gameObject);
        }
    }
    #endregion
}
