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
            IsComplete = true;
            if (onwardGate != null)
            {
                onwardGate.SetActive(false);
            }
        }

        return IsComplete;
    }

    public void ResetPuzzle()
    {
        IsComplete = false;
        inspectionLatch.Close();
        if (onwardGate != null)
        {
            onwardGate.SetActive(true);
        }
    }
}
