using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinShopItem : MonoBehaviour
{
    [Header("Coin Package Settings")]
    [SerializeField] private int coinAmount = 400;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI priceText;

    private void Start()
    {
        UpdateUI();

        if (buyButton != null)
            buyButton.onClick.AddListener(BuyCoinPackage);
    }

    private void BuyCoinPackage()
    {
        if (economyManager == null)
        {
            Debug.LogWarning("EconomyManager baðlý deðil!");
            return;
        }

        economyManager.AddCoins(coinAmount);

        Debug.Log(coinAmount + " coin shop üzerinden alýndý.");
    }

    private void UpdateUI()
    {
        if (priceText != null)
            priceText.text = coinAmount.ToString();
    }
}