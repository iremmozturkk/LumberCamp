using System.Collections;
using UnityEngine;

public class TreeHealth : MonoBehaviour
{
    [Header("Tree Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float regrowTime = 6f;

    [Header("Log Drop Settings")]
    [SerializeField] private int logDropCount = 3;
    [SerializeField] private float dropRadius = 0.6f;

    [Header("References")]
    [SerializeField] private GameObject fullTree;
    [SerializeField] private GameObject stump;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private GameObject logPrefab;

    private int currentHealth;

    public bool IsChopped { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
        IsChopped = false;

        if (fullTree != null)
            fullTree.SetActive(true);

        if (stump != null)
            stump.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (IsChopped)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            ChopTree();
        }
    }

    private void ChopTree()
    {
        IsChopped = true;

        if (fullTree != null)
            fullTree.SetActive(false);

        if (stump != null)
            stump.SetActive(true);

        SpawnLogs();

        StartCoroutine(RegrowTreeRoutine());
    }

    private void SpawnLogs()
    {
        if (logPrefab == null || dropPoint == null)
            return;

        for (int i = 0; i < logDropCount; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * dropRadius;

            Vector3 spawnPosition = dropPoint.position + new Vector3(
                randomCircle.x,
                0f,
                randomCircle.y
            );

            Quaternion randomRotation = Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                0f
            );

            Instantiate(logPrefab, spawnPosition, randomRotation);
        }
    }

    private IEnumerator RegrowTreeRoutine()
    {
        yield return new WaitForSeconds(regrowTime);

        currentHealth = maxHealth;
        IsChopped = false;

        if (fullTree != null)
            fullTree.SetActive(true);

        if (stump != null)
            stump.SetActive(false);
    }
}