using TMPro;
using UnityEngine;

public class LogCounterUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private TextMeshProUGUI logsText;

    private void OnEnable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnLogsChanged += UpdateLogsText;
        }
    }

    private void OnDisable()
    {
        if (playerInventory != null)
        {
            playerInventory.OnLogsChanged -= UpdateLogsText;
        }
    }

    private void Start()
    {
        if (playerInventory != null)
        {
            UpdateLogsText(playerInventory.CurrentLogs, playerInventory.MaxLogs);
        }
    }

    private void UpdateLogsText(int currentLogs, int maxLogs)
    {
        logsText.text = currentLogs + "/" + maxLogs;
    }
}