using UnityEngine;

public sealed class MaintenanceExit : MonoBehaviour
{
    [SerializeField] private ManualLatch inspectionLatch;
    [SerializeField] private GameObject onwardGate;
    [SerializeField] private string completedMessage = "Puzzle complete. Cell recovered.";

    public bool IsComplete { get; private set; }
    public string Feedback => IsComplete ? completedMessage : "Open the return route and bring the cell here.";

    public bool TryComplete(PowerCell carriedCell)
    {
        if (!IsComplete && inspectionLatch.IsOpen && carriedCell != null)
        {
            RestoreCompletion(true);
        }

        return IsComplete;
    }

    public void RestoreCompletion(bool completed)
    {
        IsComplete = completed;
        if (completed)
        {
            inspectionLatch.Open();
        }
        else
        {
            inspectionLatch.Close();
        }

        if (onwardGate != null)
        {
            onwardGate.SetActive(!completed);
        }
    }
}
