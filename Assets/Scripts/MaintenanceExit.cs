using UnityEngine;

public sealed class MaintenanceExit : MonoBehaviour
{
    [SerializeField] private ManualLatch inspectionLatch;
    [SerializeField] private CellConveyor conveyor;
    [SerializeField] private GameObject onwardGate;
    [SerializeField] private string completedMessage = "Puzzle complete. Cell recovered.";
    [SerializeField] private string incompleteMessage = "Open the return route and bring the cell here.";

    public bool IsComplete { get; private set; }
    public string Feedback => IsComplete ? completedMessage : incompleteMessage;

    public bool TryComplete(PowerCell carriedCell)
    {
        bool routeReady = conveyor != null ? conveyor.HasDeliveredCell : inspectionLatch.IsOpen;
        if (!IsComplete && routeReady && carriedCell != null)
        {
            RestoreCompletion(true);
        }

        return IsComplete;
    }

    public void RestoreCompletion(bool completed)
    {
        IsComplete = completed;
        if (conveyor != null)
        {
            conveyor.Restore(completed);
        }
        else if (completed)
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
