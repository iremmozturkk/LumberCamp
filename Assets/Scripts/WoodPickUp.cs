using UnityEngine;

public class WoodPickup : MonoBehaviour
{
    public int woodAmount = 1;

    private bool isCollected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();

            if (playerInventory != null)
            {
                playerInventory.AddWood(woodAmount);
            }

            PlayerAudio playerAudio = other.GetComponent<PlayerAudio>();

            if (playerAudio != null)
            {
                playerAudio.PlayWoodPickupSound();
            }

            Debug.Log("Odun toplandý!");

            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}