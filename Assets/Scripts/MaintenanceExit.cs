using UnityEngine;

public sealed class MaintenanceExit : MonoBehaviour
{
    [SerializeField] private ManualLatch inspectionLatch;

    public bool IsComplete { get; private set; }

    public bool TryComplete(PowerCell carriedCell)
    {
        IsComplete = IsComplete || (inspectionLatch.IsOpen && carriedCell != null);
        return IsComplete;
    }
}
