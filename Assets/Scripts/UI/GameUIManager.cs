using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private GameObject rightMenuButtons;
    [SerializeField] private GameObject joystickRoot;

    [Header("Popup Panels")]
    [SerializeField] private GameObject dimBackground;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject mapPanel;

    private void Start()
    {
        CloseAllPanels();
    }

    public void OpenUpgradePanel()
    {
        CloseAllPanels();
        SetGameplayUIVisible(false);

        if (dimBackground != null)
            dimBackground.SetActive(true);

        if (upgradePanel != null)
            upgradePanel.SetActive(true);
    }

    public void OpenShopPanel()
    {
        CloseAllPanels();
        SetGameplayUIVisible(false);

        if (dimBackground != null)
            dimBackground.SetActive(true);

        if (shopPanel != null)
            shopPanel.SetActive(true);
    }

    public void OpenMapPanel()
    {
        CloseAllPanels();
        SetGameplayUIVisible(false);

        if (dimBackground != null)
            dimBackground.SetActive(true);

        if (mapPanel != null)
            mapPanel.SetActive(true);
    }

    public void CloseAllPanels()
    {
        if (dimBackground != null)
            dimBackground.SetActive(false);

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (mapPanel != null)
            mapPanel.SetActive(false);

        SetGameplayUIVisible(true);
    }

    private void SetGameplayUIVisible(bool isVisible)
    {
        if (rightMenuButtons != null)
            rightMenuButtons.SetActive(isVisible);

        if (joystickRoot != null)
            joystickRoot.SetActive(isVisible);
    }
}