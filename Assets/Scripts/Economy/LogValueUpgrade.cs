using TMPro;
using UnityEngine;

public class LogValueUpgrade : MonoBehaviour
{
    private const string LogValueLevelKey = "LogValueLevel";

    [Header("Upgrade Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int baseCost = 20;
    [SerializeField] private int costIncrease = 20;
    [SerializeField] private int baseValue = 1;
    [SerializeField] private int valueIncrease = 1;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private SellZone sellZone;
    [SerializeField] private TextMeshProUGUI buttonText;

    private int CurrentCost => baseCost + ((currentLevel - 1) * costIncrease);

    private void Start()
    {
        LoadUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();
    }

    public void BuyUpgrade()
    {
        if (economyManager == null || sellZone == null)
        {
            Debug.LogWarning("Log Value upgrade referanslarý eksik!");
            return;
        }

        bool canBuy = economyManager.TrySpendCoins(CurrentCost);

        if (!canBuy)
            return;

        currentLevel++;

        SaveUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();

        Debug.Log("Log Value upgrade satýn alýndý. Level: " + currentLevel);
    }

    private void ApplyUpgradeValue()
    {
        int completedUpgrades = currentLevel - 1;
        int newValue = baseValue + (completedUpgrades * valueIncrease);

        sellZone.SetCoinPerLog(newValue);
    }

    private void UpdateButtonText()
    {
        if (buttonText == null)
            return;

        buttonText.text = "Value Lv." + currentLevel + " - " + CurrentCost + " Coins";
    }

    private void SaveUpgrade()
    {
        PlayerPrefs.SetInt(LogValueLevelKey, currentLevel);
        PlayerPrefs.Save();
    }

    private void LoadUpgrade()
    {
        currentLevel = PlayerPrefs.GetInt(LogValueLevelKey, 1);
    }
}