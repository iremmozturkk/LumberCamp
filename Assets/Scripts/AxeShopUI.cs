using UnityEngine;
using TMPro;

public class AxeShopUI : MonoBehaviour
{
    public GameObject shopPanel;

    public TMP_Text infoText;

    private PlayerInventory playerInventory;
    private PlayerAxe playerAxe;

    private int baseUpgradeCost = 20;

    public void OpenShop(PlayerInventory inventory, PlayerAxe axe)
    {
        playerInventory = inventory;
        playerAxe = axe;

        shopPanel.SetActive(true);
        UpdateShopUI();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);

        playerInventory = null;
        playerAxe = null;
    }

    public void BuyAxeUpgrade()
    {
        if (playerInventory == null || playerAxe == null)
        {
            return;
        }

        int upgradeCost = GetUpgradeCost();

        bool paymentSuccess = playerInventory.SpendMoney(upgradeCost);

        if (paymentSuccess)
        {
            playerAxe.UpgradeAxe();
            UpdateShopUI();

            Debug.Log("Market panelinden balta geliştirildi.");
        }
    }

    private int GetUpgradeCost()
    {
        return baseUpgradeCost * playerAxe.axeLevel;
    }

    private void UpdateShopUI()
    {
        if (infoText != null && playerAxe != null)
        {
            int upgradeCost = GetUpgradeCost();

            infoText.text =
                "Mevcut Balta: Seviye " + playerAxe.axeLevel +
                "\nHasar: " + playerAxe.axeDamage +
                "\nGeliştirme Ücreti: " + upgradeCost + " Para";
        }
    }
}