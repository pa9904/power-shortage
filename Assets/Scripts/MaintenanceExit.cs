using UnityEngine;
using UnityEngine.Serialization;

public sealed class MaintenanceExit : MonoBehaviour
{
    [SerializeField] private ManualLatch inspectionLatch;
    [SerializeField] private ManualLatch accessLatch;
    [FormerlySerializedAs("conveyor")]
    [SerializeField] private PuzzleMachine machine;
    [SerializeField] private PuzzleMachine requiredMachine;
    [SerializeField] private MaintenanceLift requiredParkedLift;
    [SerializeField] private GameObject onwardGate;
    [SerializeField] private string completedMessage = "Puzzle complete. Cell recovered.";
    [SerializeField] private string incompleteMessage = "Open the return route and bring the cell here.";

    public bool IsComplete { get; private set; }
    public string Feedback => IsComplete ? completedMessage : incompleteMessage;

    public bool TryComplete(PowerCell carriedCell)
    {
        bool routeReady = machine != null ? machine.RouteReady : inspectionLatch.IsOpen;
        if (!IsComplete && routeReady && carriedCell != null && (accessLatch == null || accessLatch.IsOpen)
            && (requiredMachine == null || requiredMachine.RouteReady)
            && (requiredParkedLift == null || requiredParkedLift.IsParkedBelow))
        {
            RestoreCompletion(true);
        }

        return IsComplete;
    }

    public void RestoreCompletion(bool completed)
    {
        IsComplete = completed;
        if (requiredMachine != null)
        {
            requiredMachine.Restore(completed);
        }
        if (machine != null)
        {
            machine.Restore(completed);
        }
        else if (completed)
        {
            inspectionLatch.Open();
        }
        else
        {
            inspectionLatch.Close();
        }

        if (accessLatch != null)
        {
            if (completed)
                accessLatch.Open();
            else
                accessLatch.Close();
        }

        if (onwardGate != null)
        {
            onwardGate.SetActive(!completed);
        }
    }
}
