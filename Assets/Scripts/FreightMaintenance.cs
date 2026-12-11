using UnityEngine;

public sealed class FreightMaintenance : MonoBehaviour
{
    private enum Dock { Entry, Middle, Exit }

    [SerializeField] private Transform platform;
    [SerializeField] private BoxCollider deck;
    [SerializeField] private Transform entryStop;
    [SerializeField] private Transform middleStop;
    [SerializeField] private Transform exitStop;
    [SerializeField] private Transform cellSocket;
    [SerializeField] private GameObject personnelGate;
    [SerializeField] private GameObject walkwayLamp;
    [SerializeField] private GameObject trackLamp;

    private Dock dock;
    private Dock target;
    private bool moving;
    private bool trackReleased;
    private bool walkwayReleased;
    private bool delivered;

    internal bool Cleared => dock == Dock.Exit && !moving && delivered && walkwayReleased;

    private void Update()
    {
        if (!moving)
            return;
        Vector3 destination = PositionOf(target);
        platform.position = Vector3.MoveTowards(platform.position, destination, 6.4f * Time.deltaTime);
        if (platform.position != destination)
            return;
        dock = target;
        moving = false;
        delivered = dock == Dock.Exit;
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopPlayer player, WorkshopCell cell,
        Transform hand)
    {
        switch (action)
        {
            case WorkshopDevice.Action.AnnexSocket:
                if (moving)
                    return (false, "Wait for the freight deck to dock.");
                if (cell.transform.parent == cellSocket)
                {
                    cell.Attach(hand);
                    return (true, "Cell recovered from the freight deck.");
                }
                if (cell.transform.parent != hand)
                    return (false, "Bring the cell to the freight deck.");
                cell.Attach(cellSocket);
                return (true, "Cell secured in the freight dock.");
            case WorkshopDevice.Action.AnnexToMiddle:
                if (cell.transform.parent != cellSocket)
                    return (false, "Load the cell on the freight deck first.");
                return MoveTo(Dock.Middle, player, "Freight deck heading to the middle crossing.");
            case WorkshopDevice.Action.AnnexTrack:
                trackReleased = true;
                trackLamp.SetActive(true);
                return (true, "Final track released. Keep a personnel route open before dispatching the freight deck.");
            case WorkshopDevice.Action.AnnexWalkway:
                walkwayReleased = true;
                personnelGate.SetActive(false);
                walkwayLamp.SetActive(true);
                return (true, "West walkway open. Cross the middle deck to the dispatch station.");
            case WorkshopDevice.Action.AnnexToExit:
                if (!trackReleased)
                    return (false, "Release the final track at the west service desk first.");
                if (cell.transform.parent != cellSocket)
                    return (false, "Secure the cell in the freight dock before dispatch.");
                return MoveTo(Dock.Exit, player, walkwayReleased
                    ? "Cell heading to the exit. Follow the green arrows through the west walkway."
                    : "Cell heading to the exit. If the personnel route is closed, recall the deck here.");
            case WorkshopDevice.Action.AnnexRecall:
                return MoveTo(Dock.Middle, player, "Freight deck recalled. Use it to reach the east walkway release.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(bool completed)
    {
        moving = false;
        dock = completed ? Dock.Exit : Dock.Entry;
        target = dock;
        platform.position = PositionOf(dock);
        trackReleased = walkwayReleased = delivered = completed;
        trackLamp.SetActive(completed);
        personnelGate.SetActive(!completed);
        walkwayLamp.SetActive(completed);
    }

    private (bool accepted, string message) MoveTo(Dock next, WorkshopPlayer player, string message)
    {
        if (moving)
            return (false, "Wait for the freight deck to dock.");
        if (dock == next)
            return (false, "The freight deck is already docked here.");
        var feet = player.transform.position;
        var bounds = deck.bounds;
        if (feet.x >= bounds.min.x && feet.x <= bounds.max.x && feet.z >= bounds.min.z && feet.z <= bounds.max.z)
            return (false, "Step off the freight deck before dispatch.");

        target = next;
        moving = true;
        return (true, message);
    }

    private Vector3 PositionOf(Dock stop) => stop switch
    {
        Dock.Middle => middleStop.position,
        Dock.Exit => exitStop.position,
        _ => entryStop.position
    };
}
