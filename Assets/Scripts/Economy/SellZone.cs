using UnityEngine;

public class SellZone : MonoBehaviour
{
    [Header("Sell Settings")]
    [SerializeField] private int coinPerLog = 1;

    [Header("References")]
    [SerializeField] private EconomyManager economyManager;

    public int CoinPerLog => coinPerLog;

    private void OnTriggerEnter(Collider other)
    {
        TrySell(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TrySell(other);
    }

    private void TrySell(Collider other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        if (economyManager == null)
        {
            Debug.LogWarning("SellZone: EconomyManager baðlý deðil!");
            return;
        }

        int logCount = inventory.GetSellableLogCount();

        if (logCount <= 0)
            return;

        int earnedCoins = logCount * coinPerLog;

        economyManager.AddCoins(earnedCoins);
        inventory.ClearLogs();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySell();

        Debug.Log("Odun satýldý. Kazanç: " + earnedCoins);
    }

    public void IncreaseLogValue(int amount)
    {
        coinPerLog += amount;
        Debug.Log("Odun deðeri arttý. 1 odun = " + coinPerLog + " coin");
    }

    public void SetCoinPerLog(int value)
    {
        coinPerLog = value;
        Debug.Log("Odun deðeri yüklendi. 1 odun = " + coinPerLog + " coin");
    }
}