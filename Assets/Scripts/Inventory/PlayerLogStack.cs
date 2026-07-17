using System.Collections.Generic;
using UnityEngine;

public class PlayerLogStack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Transform carryPoint;
    [SerializeField] private GameObject logVisualPrefab;

    [Header("Stack Settings")]
    [SerializeField] private float verticalSpacing = 0.18f;
    [SerializeField] private int logsPerLayer = 2;
    [SerializeField] private float horizontalSpacing = 0.28f;

    private readonly List<GameObject> spawnedLogs = new List<GameObject>();

    private void OnEnable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnLogsChanged += UpdateLogVisuals;
        }
    }

    private void OnDisable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnLogsChanged -= UpdateLogVisuals;
        }
    }

    private void Start()
    {
        if (playerInventory != null)
        {
            UpdateLogVisuals(playerInventory.CurrentLogs, playerInventory.MaxLogs);
        }
    }

    private void UpdateLogVisuals(int currentLogs, int maxLogs)
    {
        ClearVisuals();

        for (int i = 0; i < currentLogs; i++)
        {
            GameObject log = Instantiate(logVisualPrefab, carryPoint);
            log.transform.localPosition = GetLogLocalPosition(i);
            log.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            spawnedLogs.Add(log);
        }
    }

    private Vector3 GetLogLocalPosition(int index)
    {
        float yOffset = index * verticalSpacing;

        return new Vector3(0f, yOffset, 0f);
    }

    private void ClearVisuals()
    {
        for (int i = spawnedLogs.Count - 1; i >= 0; i--)
        {
            if (spawnedLogs[i] != null)
            {
                Destroy(spawnedLogs[i]);
            }
        }

        spawnedLogs.Clear();
    }
}