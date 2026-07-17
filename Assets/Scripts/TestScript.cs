using UnityEngine;

public class TestScript : MonoBehaviour
// Bu scriptin adýdýr. MonoBehaviour, bu scriptin Unity objelerine eklenebilir bir component olmasýný saðlar.
{

    void Start()  // Oyun baþladýðýnda bir kez çalýþýr.
    {
        Debug.Log("Lumber Camp projesi baþladý!");
    }

    void Update() // Oyun çalýþýrken sürekli tekrar eder
    {
        // Debug.Log("Update çalýþýyor.");

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E tuþuna basýldý.");
        }
    }
}
