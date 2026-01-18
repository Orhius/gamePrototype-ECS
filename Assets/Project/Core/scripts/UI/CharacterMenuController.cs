using UnityEngine;
using UnityEngine.UI;

public class CharacterMenuController : WindowUI
{
    [Header("Buttons")]
    [SerializeField] private Button specButton;
    [SerializeField] private Button healthButton;

    [Header("Panels")]
    [SerializeField] private GameObject specPanel;
    [SerializeField] private GameObject healthPanel;

    void Awake()
    {
        specButton.onClick.AddListener(activateSpecPanel);
        healthButton.onClick.AddListener(activateHealthPanel);
    }

    private void activateSpecPanel()
    {
        deactivateAllPanels();
        specPanel.SetActive(!specPanel.activeSelf);
    }
    private void activateHealthPanel()
    {
        deactivateAllPanels();
        healthPanel.SetActive(!healthPanel.activeSelf);
    }
    private void deactivateAllPanels()
    {
        specPanel.SetActive(false);
        healthPanel.SetActive(false);
    }
}
