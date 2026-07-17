using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoveSpeedUpgrade : MonoBehaviour
{
    private const string SpeedLevelKey = "SpeedLevel";

    [Header("Upgrade Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 10;

    [SerializeField] private int baseCost = 120;
    [SerializeField] private int costIncrease = 120;

    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float speedIncrease = 0.75f;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private PlayerMovement playerMovement;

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
            Debug.Log("Hýz upgrade zaten maksimum seviyede.");
            return;
        }

        if (economyManager == null || playerMovement == null)
        {
            Debug.LogWarning("Move Speed upgrade referanslarý eksik!");
            return;
        }

        bool canBuy = economyManager.TrySpendCoins(CurrentCost);

        if (!canBuy)
            return;

        currentLevel++;

        SaveUpgrade();
        ApplyUpgradeValue();
        UpdateButtonText();

        Debug.Log("Move Speed upgrade satýn alýndý. Level: " + currentLevel);
    }

    private void ApplyUpgradeValue()
    {
        int completedUpgrades = currentLevel - 1;
        float newSpeed = baseSpeed + (completedUpgrades * speedIncrease);

        playerMovement.SetMoveSpeed(newSpeed);
    }

    private void UpdateButtonText()
    {
        bool isMaxLevel = currentLevel >= maxLevel;

        if (titleText != null)
            titleText.text = "HIZ";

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
        PlayerPrefs.SetInt(SpeedLevelKey, currentLevel);
        PlayerPrefs.Save();
    }

    private void LoadUpgrade()
    {
        currentLevel = PlayerPrefs.GetInt(SpeedLevelKey, 1);
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
    }
}