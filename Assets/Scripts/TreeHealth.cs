using UnityEngine;

public class TreeHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public GameObject woodPrefab;
    public int woodAmount = 1;

    private int currentHealth;
    private bool isCutDown = false;

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("Aðaç caný baþladý: " + currentHealth);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isCutDown)
        {
            return;
        }

        currentHealth -= damageAmount;
        Debug.Log("Aðaç hasar aldý. Kalan can: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isCutDown = true;
        Debug.Log("Aðaç kesildi!");

        DropWood();

        Destroy(gameObject);
    }

    private void DropWood()
    {
        if (woodPrefab == null)
        {
            Debug.LogWarning("WoodPrefab atanmadý!");
            return;
        }

        for (int i = 0; i < woodAmount; i++)
        {
            Vector3 spawnPosition = transform.position + new Vector3(1f, 1f, 0f);
            Instantiate(woodPrefab, spawnPosition, Quaternion.identity);
        }
    }
}