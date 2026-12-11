using UnityEngine;

public sealed class MaintenanceTesting : MonoBehaviour
{
    [SerializeField] private Transform testSocket;
    [SerializeField] private GameObject westDoor;
    [SerializeField] private GameObject eastDoor;
    [SerializeField] private GameObject westLamp;
    [SerializeField] private GameObject eastLamp;
    [SerializeField] private GameObject clearanceDoor;
    [SerializeField] private Transform isolationSocket;
    [SerializeField] private GameObject innerDoor;
    [SerializeField] private GameObject outerDoor;
    [SerializeField] private GameObject southBypassDoor;
    [SerializeField] private GameObject northBypassDoor;

    private bool eastSelected;
    private bool westTested;
    private bool eastTested;
    private bool exitSide;

    internal bool Tested => westTested && eastTested;
    internal bool BypassReleased { get; private set; }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        string message;
        switch (action)
        {
            case WorkshopDevice.Action.TestFeed:
                if (!Exchange(cell, hand, testSocket))
                    return (false, "Bring the cell to the test board.");
                message = cell.transform.parent == hand ? "Cell recovered. Inspection records are retained." : FeedMessage();
                break;
            case WorkshopDevice.Action.TestSelect:
                if (cell.transform.parent != testSocket)
                    return (false, "Power the test board before switching the feed.");
                eastSelected = !eastSelected;
                message = FeedMessage();
                break;
            case WorkshopDevice.Action.TestWest:
                if (westDoor.activeSelf)
                    return (false, "Power the west bay to run the reference test.");
                westTested = true;
                message = Tested ? "Both tests logged. Recover the cell and pass the clearance desk."
                    : "Reference logged. Switch the feed to run the east load test.";
                break;
            case WorkshopDevice.Action.TestEast:
                if (eastDoor.activeSelf)
                    return (false, "Power the east bay to run the load test.");
                if (!westTested)
                    return (false, "No reference reading. Run the west bay test first.");
                eastTested = true;
                message = "Both tests logged. Recover the cell and pass the clearance desk.";
                break;
            case WorkshopDevice.Action.IsolationSocket:
                if (!Exchange(cell, hand, isolationSocket))
                    return (false, "Bring the cell into the airlock.");
                if (cell.transform.parent == hand)
                {
                    exitSide = false;
                    message = BypassReleased ? "Airlock returned to ENTRY. Take the side bypass with the cell."
                        : "Airlock returned to ENTRY. Leave the cell installed to cycle to EXIT.";
                }
                else
                    message = "Airlock powered. Cycle to EXIT from inside the chamber.";
                break;
            case WorkshopDevice.Action.IsolationCycle:
                if (cell.transform.parent != isolationSocket)
                    return (false, "The airlock needs the cell to cycle.");
                exitSide = !exitSide;
                message = exitSide ? "EXIT open. ENTRY is sealed." : "ENTRY open. EXIT is sealed.";
                break;
            case WorkshopDevice.Action.IsolationRelease:
                BypassReleased = true;
                message = "Side bypass released. Return into the airlock and recover the cell.";
                break;
            default:
                return (false, string.Empty);
        }

        Apply(cell);
        return (true, message);
    }

    internal void Restore(WorkshopCell cell, bool testsCompleted, bool completed)
    {
        eastSelected = exitSide = false;
        westTested = eastTested = testsCompleted;
        BypassReleased = completed;
        Apply(cell);
    }

    private void Apply(WorkshopCell cell)
    {
        bool powered = cell.transform.parent == testSocket;
        westDoor.SetActive(!powered || eastSelected);
        eastDoor.SetActive(!powered || !eastSelected);
        westLamp.SetActive(westTested);
        eastLamp.SetActive(eastTested);
        clearanceDoor.SetActive(!Tested);
        if (exitSide)
        {
            innerDoor.SetActive(true);
            outerDoor.SetActive(false);
        }
        else
        {
            outerDoor.SetActive(true);
            innerDoor.SetActive(false);
        }
        southBypassDoor.SetActive(!BypassReleased);
        northBypassDoor.SetActive(!BypassReleased);
    }

    private string FeedMessage() => eastSelected ? "Feed: EAST LOAD. West bay is isolated."
        : "Feed: WEST REFERENCE. East bay is isolated.";

    private static bool Exchange(WorkshopCell cell, Transform hand, Transform socket)
    {
        if (cell.transform.parent == socket)
            cell.Attach(hand);
        else if (cell.transform.parent == hand)
            cell.Attach(socket);
        else
            return false;
        return true;
    }
}
