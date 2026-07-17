using UnityEngine;

public class LogPickup : MonoBehaviour
{
    [SerializeField] private int logAmount = 1;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        bool pickedUp = inventory.TryAddLogs(logAmount);

        if (!pickedUp)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPickup();

        Destroy(gameObject);
    }
}