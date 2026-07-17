using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CarryCapacityUpgrade : MonoBehaviour
{
    private const string CapacityLevelKey = "CapacityLevel";

    [Header("Upgrade Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 10;

    [SerializeField] private int baseCost = 100;
    [SerializeField] private int costIncrease = 100;

    [SerializeField] private int baseCapacity = 10;
    [SerializeField] private int capacityIncrease = 5;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private PlayerInventory playerInventory;

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI priceText;

    [SerializeField] private Image progressFill;
    [SerializeField] private Button upgradeButton;

    private int CurrentCost => baseCost + ((currentLevel - 1) * costIncrease);

    private void Start()
    {
        LoadUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();
    }

    public void BuyUpgrade()
    {
        if (currentLevel >= maxLevel)
        {
            Debug.Log("Kapasite upgrade zaten maksimum seviyede.");
            return;
        }

        if (economyManager == null || playerInventory == null)
        {
            Debug.LogWarning("Capacity upgrade referanslarý eksik!");
            return;
        }

        bool canBuy = economyManager.TrySpendCoins(CurrentCost);

        if (!canBuy)
            return;

        currentLevel++;

        SaveUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();

        Debug.Log("Carry Capacity upgrade satýn alýndý. Level: " + currentLevel);
    }

    private void ApplyUpgradeValue()
    {
        int completedUpgrades = currentLevel - 1;
        int newCapacity = baseCapacity + (completedUpgrades * capacityIncrease);

        playerInventory.SetMaxLogs(newCapacity);
    }

    private void UpdateButtonText()
    {
        bool isMaxLevel = currentLevel >= maxLevel;

        if (titleText != null)
            titleText.text = "KAPASÝTE";

        if (levelText != null)
            levelText.text = "LV." + currentLevel;

        if (priceText != null)
            priceText.text = isMaxLevel ? "MAX" : CurrentCost.ToString();

        if (progressFill != null)
            progressFill.fillAmount = Mathf.Clamp01((float)currentLevel / maxLevel);

        if (upgradeButton != null)
            upgradeButton.interactable = !isMaxLevel;
    }

    private void SaveUpgrade()
    {
        PlayerPrefs.SetInt(CapacityLevelKey, currentLevel);
        PlayerPrefs.Save();
    }

    private void LoadUpgrade()
    {
        currentLevel = PlayerPrefs.GetInt(CapacityLevelKey, 1);
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
    }
}