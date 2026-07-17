using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AxePowerUpgrade : MonoBehaviour
{
    private const string AxeLevelKey = "AxeLevel";

    [Header("Upgrade Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 10;

    [SerializeField] private int baseCost = 150;
    [SerializeField] private int costIncrease = 150;

    [SerializeField] private int baseDamage = 1;
    [SerializeField] private int damageIncrease = 1;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private PlayerChopper playerChopper;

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
            Debug.Log("Balta gücü zaten maksimum seviyede.");
            return;
        }

        if (economyManager == null || playerChopper == null)
        {
            Debug.LogWarning("Axe upgrade referanslarý eksik!");
            return;
        }

        bool canBuy = economyManager.TrySpendCoins(CurrentCost);

        if (!canBuy)
            return;

        currentLevel++;

        SaveUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();

        Debug.Log("Axe Power upgrade satýn alýndý. Level: " + currentLevel);
    }

    private void ApplyUpgradeValue()
    {
        int completedUpgrades = currentLevel - 1;
        int newDamage = baseDamage + (completedUpgrades * damageIncrease);

        playerChopper.SetAxeDamage(newDamage);
    }

    private void UpdateButtonText()
    {
        bool isMaxLevel = currentLevel >= maxLevel;

        if (titleText != null)
            titleText.text = "BALTA GÜCÜ";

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
        PlayerPrefs.SetInt(AxeLevelKey, currentLevel);
        PlayerPrefs.Save();
    }

    private void LoadUpgrade()
    {
        currentLevel = PlayerPrefs.GetInt(AxeLevelKey, 1);
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
    }
}