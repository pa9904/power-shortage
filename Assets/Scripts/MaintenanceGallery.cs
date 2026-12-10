using UnityEngine;

public sealed class MaintenanceGallery : PuzzleMachine
{
    [SerializeField] private ManualLatch upperLatch;
    [SerializeField] private ManualLatch workshopHatch;
    [SerializeField] private GameObject logisticsGate;

    internal override bool RouteReady => upperLatch.IsOpen && workshopHatch.IsOpen;

    internal (bool accepted, string feedback) ReleaseLogistics()
    {
        if (!upperLatch.IsOpen)
            return (false, "Open the inspection gallery from the lift landing first.");

        workshopHatch.Open();
        logisticsGate.SetActive(false);
        return (true, "Logistics passage released. Return through the first workshop and take the cell to the upper checkpoint.");
    }

    internal override void Restore(bool completed)
    {
        if (completed)
        {
            upperLatch.Open();
            workshopHatch.Open();
        }
        else
        {
            upperLatch.Close();
            workshopHatch.Close();
        }
        logisticsGate.SetActive(!completed);
    }
}
