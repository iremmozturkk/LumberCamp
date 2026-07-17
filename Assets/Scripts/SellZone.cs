using UnityEngine;

public class SellZone : MonoBehaviour
{
    public int pricePerWood = 5;

    private bool playerInSellZone = false;

    private PlayerInventory playerInventory;
    private PlayerAxe playerAxe;

    private AxeShopUI axeShopUI;

    void Start()
    {
        axeShopUI = FindFirstObjectByType<AxeShopUI>();
    }

    void Update()
    {
        if (playerInSellZone && playerInventory != null && Input.GetKeyDown(KeyCode.E))
        {
            playerInventory.SellAllWood(pricePerWood);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSellZone = true;

            playerInventory = other.GetComponent<PlayerInventory>();
            playerAxe = other.GetComponent<PlayerAxe>();

            if (axeShopUI != null)
            {
                axeShopUI.OpenShop(playerInventory, playerAxe);
            }

            Debug.Log("Markete girdin. E: odun sat. Panelden balta geliþtirebilirsin.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSellZone = false;

            if (axeShopUI != null)
            {
                axeShopUI.CloseShop();
            }

            playerInventory = null;
            playerAxe = null;

            Debug.Log("Marketten çýktýn.");
        }
    }
}