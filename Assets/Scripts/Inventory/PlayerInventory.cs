using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Log Inventory")]
    [SerializeField] private int currentLogs;
    [SerializeField] private int maxLogs = 10;

    public int CurrentLogs => currentLogs;
    public int MaxLogs => maxLogs;

    public event Action<int, int> OnLogsChanged;

    private void Start()
    {
        OnLogsChanged?.Invoke(currentLogs, maxLogs);
    }

    public bool TryAddLogs(int amount)
    {
        if (currentLogs >= maxLogs)
        {
            Debug.Log("Odun kapasitesi dolu!");
            return false;
        }

        currentLogs += amount;

        if (currentLogs > maxLogs)
            currentLogs = maxLogs;

        Debug.Log("Odun toplandý: " + currentLogs + "/" + maxLogs);

        OnLogsChanged?.Invoke(currentLogs, maxLogs);

        return true;
    }

    public int GetSellableLogCount()
    {
        return currentLogs;
    }

    public void ClearLogs()
    {
        currentLogs = 0;
        OnLogsChanged?.Invoke(currentLogs, maxLogs);
    }

    public void IncreaseCapacity(int amount)
    {
        maxLogs += amount;
        OnLogsChanged?.Invoke(currentLogs, maxLogs);

        Debug.Log("Kapasite arttý: " + maxLogs);
    }

    public void SetMaxLogs(int value)
    {
        maxLogs = value;

        if (currentLogs > maxLogs)
            currentLogs = maxLogs;

        OnLogsChanged?.Invoke(currentLogs, maxLogs);
    }


}