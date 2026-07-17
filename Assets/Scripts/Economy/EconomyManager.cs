using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    private const string CoinsKey = "Coins";

    [Header("Economy")]
    [SerializeField] private int coins;

    public int Coins => coins;

    public event Action<int> OnCoinsChanged;

    private void Awake()
    {
        LoadCoins();
    }

    private void Start()
    {
        OnCoinsChanged?.Invoke(coins);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        SaveCoins();

        if (OnCoinsChanged != null)
            OnCoinsChanged.Invoke(coins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (coins < amount)
        {
            Debug.Log("Yeterli coin yok!");
            return false;
        }

        coins -= amount;
        SaveCoins();

        OnCoinsChanged?.Invoke(coins);

        Debug.Log("Coin harcandý: " + amount);
        return true;
    }


    private void SaveCoins()
    {
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.Save();
    }

    private void LoadCoins()
    {
        coins = PlayerPrefs.GetInt(CoinsKey, 0);
    }

    public void ResetCoins()
    {
        coins = 0;
        SaveCoins();
        OnCoinsChanged?.Invoke(coins);
    }
}