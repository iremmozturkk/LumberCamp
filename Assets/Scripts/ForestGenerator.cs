using System.Collections.Generic;
using UnityEngine;

public class ForestGenerator : MonoBehaviour
{
    [Header("Tree Visuals")]
    public GameObject[] treeVisualPrefabs;

    [Header("Cutting System")]
    public GameObject woodPrefab;
    public int treeMaxHealth = 3;
    public int woodAmount = 1;
    public float interactionRadius = 2.5f;

    [Header("Forest Settings")]
    public int treeCount = 40;
    public float areaSizeX = 40f;
    public float areaSizeZ = 40f;
    public float minDistanceBetweenTrees = 4f;

    [Header("Random Look")]
    public float minScale = 0.8f;
    public float maxScale = 1.3f;

    [ContextMenu("Generate Cuttable Forest")]
    public void GenerateCuttableForest()
    {
        if (treeVisualPrefabs == null || treeVisualPrefabs.Length == 0)
        {
            Debug.LogWarning("Tree Visual Prefabs listesi boþ!");
            return;
        }

        if (woodPrefab == null)
        {
            Debug.LogWarning("Wood Prefab atanmadý!");
            return;
        }

        ClearForest();

        List<Vector3> placedPositions = new List<Vector3>();

        int createdTreeCount = 0;
        int maxAttempts = treeCount * 50;

        for (int attempt = 0; attempt < maxAttempts && createdTreeCount < treeCount; attempt++)
        {
            float randomX = Random.Range(-areaSizeX / 2f, areaSizeX / 2f);
            float randomZ = Random.Range(-areaSizeZ / 2f, areaSizeZ / 2f);

            Vector3 spawnPosition = new Vector3(randomX, 0f, randomZ);

            if (!IsPositionFarEnough(spawnPosition, placedPositions))
            {
                continue;
            }

            CreateCuttableTree(spawnPosition, createdTreeCount);

            placedPositions.Add(spawnPosition);
            createdTreeCount++;
        }

        Debug.Log(createdTreeCount + " adet kesilebilir aðaç oluþturuldu.");
    }

    private bool IsPositionFarEnough(Vector3 position, List<Vector3> placedPositions)
    {
        foreach (Vector3 placedPosition in placedPositions)
        {
            float distance = Vector3.Distance(position, placedPosition);

            if (distance < minDistanceBetweenTrees)
            {
                return false;
            }
        }

        return true;
    }

    private void CreateCuttableTree(Vector3 position, int index)
    {
        GameObject treeRoot = new GameObject("Tree_" + index);
        treeRoot.transform.SetParent(transform);
        treeRoot.transform.position = position;
        treeRoot.transform.rotation = Quaternion.identity;
        treeRoot.transform.localScale = Vector3.one;

        GameObject selectedVisualPrefab = treeVisualPrefabs[Random.Range(0, treeVisualPrefabs.Length)];

        GameObject treeVisual = Instantiate(selectedVisualPrefab, treeRoot.transform);
        treeVisual.name = "TreeVisual";
        treeVisual.transform.localPosition = Vector3.zero;

        float randomYRotation = Random.Range(0f, 360f);
        treeVisual.transform.localRotation = Quaternion.Euler(0f, randomYRotation, 0f);

        float randomScale = Random.Range(minScale, maxScale);
        treeVisual.transform.localScale = new Vector3(randomScale, randomScale, randomScale);

        TreeHealth treeHealth = treeRoot.AddComponent<TreeHealth>();
        treeHealth.maxHealth = treeMaxHealth;
        treeHealth.woodPrefab = woodPrefab;
        treeHealth.woodAmount = woodAmount;

        SphereCollider sphereCollider = treeRoot.AddComponent<SphereCollider>();
        sphereCollider.isTrigger = true;
        sphereCollider.radius = interactionRadius;

        treeRoot.AddComponent<TreeInteractionZone>();
    }

    [ContextMenu("Clear Forest")]
    public void ClearForest()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        Debug.Log("Forest temizlendi.");
    }
}