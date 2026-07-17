using UnityEngine;

public class PlayerAxeVisual : MonoBehaviour
{
    public GameObject axeLevel1;

    void Start()
    {
        HideAxe();
    }

    public void ShowAxe()
    {
        if (axeLevel1 != null)
        {
            axeLevel1.SetActive(true);
        }
    }

    public void HideAxe()
    {
        if (axeLevel1 != null)
        {
            axeLevel1.SetActive(false);
        }
    }
}