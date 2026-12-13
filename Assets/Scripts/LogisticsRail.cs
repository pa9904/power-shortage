using UnityEngine;

public sealed class LogisticsRail : MonoBehaviour
{
    private enum Dock { Loading, Inspection, Delivery }

    [SerializeField] private Transform shuttle;
    [SerializeField] private Transform socket;
    [SerializeField] private Transform loading;
    [SerializeField] private Transform inspection;
    [SerializeField] private Transform delivery;
    [SerializeField] private GameObject inspectionLamp;

    private Dock dock;
    private Dock destination;
    private bool inTransit;

    internal bool Inspected { get; private set; }

    private void Update()
    {
        if (!inTransit)
            return;
        var target = Stop(destination).position;
        shuttle.position = Vector3.MoveTowards(shuttle.position, target, 4.6f * Time.deltaTime);
        if (shuttle.position != target)
            return;
        dock = destination;
        inTransit = false;
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (inTransit)
            return (false, "Wait for the shuttle to dock.");
        if (action == WorkshopDevice.Action.LogisticsLoad)
        {
            if (dock != Dock.Loading || cell.transform.parent != hand)
                return (false, "Bring the cell to the shuttle at loading.");
            cell.Attach(socket);
            return (true, "Cell loaded. Walk to the inspection station or dispatch the shuttle.");
        }
        if (cell.transform.parent != socket)
            return (false, "The shuttle needs a cell.");

        switch (action)
        {
            case WorkshopDevice.Action.LogisticsSend:
                return Dispatch(Dock.Delivery, "Shuttle on its way to delivery.");
            case WorkshopDevice.Action.LogisticsRecall:
                return Dispatch(Dock.Inspection, "Routing shuttle to the inspection stop.");
            case WorkshopDevice.Action.LogisticsInspect:
                if (dock != Dock.Inspection)
                    return (false, "Call the shuttle to this stop before scanning.");
                Inspected = true;
                inspectionLamp.SetActive(true);
                return (true, "Inspection recorded. Dispatch the shuttle to delivery.");
            case WorkshopDevice.Action.LogisticsReceive:
                if (dock != Dock.Delivery)
                    return (false, "Dispatch the shuttle to delivery first.");
                if (!Inspected)
                    return (false, "Release blocked. Return to the inspection station and call the shuttle back.");
                cell.Attach(hand);
                return (true, "Inspected cell released. Bring it to the exit terminal.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(bool completed)
    {
        inTransit = false;
        dock = destination = completed ? Dock.Delivery : Dock.Loading;
        shuttle.position = Stop(dock).position;
        Inspected = completed;
        inspectionLamp.SetActive(completed);
    }

    private (bool accepted, string message) Dispatch(Dock next, string message)
    {
        if (dock == next)
            return (false, "The shuttle is already at that stop.");
        destination = next;
        inTransit = true;
        return (true, message);
    }

    private Transform Stop(Dock position) => position switch
    {
        Dock.Inspection => inspection,
        Dock.Delivery => delivery,
        _ => loading
    };
}
