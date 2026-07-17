using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private TextMeshProUGUI coinsText;

    private void OnEnable()
    {
        if (economyManager != null)
        {
            economyManager.OnCoinsChanged += UpdateCoinsText;
        }
    }

    private void OnDisable()
    {
        if (economyManager != null)
        {
            economyManager.OnCoinsChanged -= UpdateCoinsText;
        }
    }

    private void Start()
    {
        if (economyManager != null)
        {
            UpdateCoinsText(economyManager.Coins);
        }
    }

    private void UpdateCoinsText(int coins)
    {
        coinsText.text = coins.ToString();
    }
}