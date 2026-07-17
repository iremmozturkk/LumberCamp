using UnityEngine;
using TMPro;

public class PlayerAxe : MonoBehaviour
{
    public int axeLevel = 1;
    public int axeDamage = 1;

    public TMP_Text axeText;

    void Start()
    {
        LoadAxe();
        UpdateAxeUI();
    }

    public void UpgradeAxe()
    {
        axeLevel++;
        axeDamage++;

        Debug.Log("Balta geliþtirildi. Seviye: " + axeLevel + " Hasar: " + axeDamage);

        SaveAxe();
        UpdateAxeUI();
    }

    void UpdateAxeUI()
    {
        if (axeText != null)
        {
            axeText.text = "Balta: Seviye " + axeLevel;
        }
    }

    void SaveAxe()
    {
        PlayerPrefs.SetInt("AxeLevel", axeLevel);
        PlayerPrefs.SetInt("AxeDamage", axeDamage);
        PlayerPrefs.Save();
    }

    void LoadAxe()
    {
        axeLevel = PlayerPrefs.GetInt("AxeLevel", 1);
        axeDamage = PlayerPrefs.GetInt("AxeDamage", 1);
    }
}