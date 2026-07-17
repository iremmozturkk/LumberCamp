using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public int woodCount = 0;
    public int money = 0;

    public TMP_Text woodText;
    public TMP_Text moneyText;

    void Start()
    {
        LoadInventory();
        UpdateUI();
    }

    public void AddWood(int amount)
    {
        woodCount += amount;
        Debug.Log("Odun eklendi. Güncel odun sayýsý: " + woodCount);

        SaveInventory();
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("Para eklendi. Güncel para: " + money);

        SaveInventory();
        UpdateUI();
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            Debug.Log("Yeterli paran yok. Gerekli para: " + amount);
            return false;
        }

        money -= amount;
        Debug.Log("Para harcandý: " + amount + " Kalan para: " + money);

        SaveInventory();
        UpdateUI();

        return true;
    }

    public void SellAllWood(int pricePerWood)
    {
        if (woodCount <= 0)
        {
            Debug.Log("Satacak odunun yok.");
            return;
        }

        int earnedMoney = woodCount * pricePerWood;

        AddMoney(earnedMoney);
        woodCount = 0;

        Debug.Log("Odun satýldý. Kazanýlan para: " + earnedMoney);

        SaveInventory();
        UpdateUI();
    }

    void UpdateUI()
    {
        if (woodText != null)
        {
            woodText.text = "Odun: " + woodCount;
        }

        if (moneyText != null)
        {
            moneyText.text = "Para: " + money;
        }
    }

    void SaveInventory()
    {
        PlayerPrefs.SetInt("WoodCount", woodCount);
        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.Save();
    }

    void LoadInventory()
    {
        woodCount = PlayerPrefs.GetInt("WoodCount", 0);
        money = PlayerPrefs.GetInt("Money", 0);
    }
}