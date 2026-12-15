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

    [SerializeField] private CircuitRelay relay;
    internal void SetReference(int mask) => relay.SetReference(mask);

    private bool eastSelected;
    private bool westTested;
    private bool eastTested;
    private bool exitSide;

    internal bool Tested => westTested && eastTested;
    internal bool BypassReleased { get; private set; }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (action >= WorkshopDevice.Action.Swap12 && action <= WorkshopDevice.Action.Swap34)
            return relay.Swap((int)action - (int)WorkshopDevice.Action.Swap12);
        string message;
        switch (action)
        {
            case WorkshopDevice.Action.TestFeed:
                if (!Exchange(cell, hand, testSocket))
                    return (false, "시험반에 셀을 가져오세요.");
                message = cell.transform.parent == hand ? "셀을 회수했습니다. 시험 기록은 유지됩니다." : FeedMessage();
                break;
            case WorkshopDevice.Action.TestSelect:
                if (cell.transform.parent != testSocket)
                    return (false, "전력을 전환하려면 먼저 시험반에 셀을 꽂으세요.");
                eastSelected = !eastSelected;
                message = eastSelected && westTested && !relay.Matched
                    ? "동쪽 전원 연결. 화물 정비장 출구 옆 회로 중계실에서 배선을 맞추세요." : FeedMessage();
                break;
            case WorkshopDevice.Action.TestWest:
                if (westDoor.activeSelf)
                    return (false, "기준값을 측정하려면 서쪽 시험실에 전력을 공급하세요.");
                westTested = true;
                message = Tested ? "두 시험을 마쳤습니다. 셀을 회수해 중앙 통로의 단말로 가세요."
                    : "서쪽 추 조합을 기록했습니다. 동쪽으로 전환한 뒤 화물 정비장 출구 옆 중계실로 가세요.";
                break;
            case WorkshopDevice.Action.TestEast:
                if (eastDoor.activeSelf)
                    return (false, "부하를 시험하려면 동쪽 시험실에 전력을 공급하세요.");
                if (!westTested)
                    return (false, "기준값이 없습니다. 먼저 서쪽 시험실에서 측정하세요.");
                if (!relay.Matched)
                    return (false, "화물 정비장 출구 옆 회로 중계실에서 서쪽과 같은 두 회선을 켜세요.");
                eastTested = true;
                message = "두 시험을 마쳤습니다. 셀을 회수해 중앙 통로의 단말로 가세요.";
                break;
            case WorkshopDevice.Action.IsolationSocket:
                if (!Exchange(cell, hand, isolationSocket))
                    return (false, "에어록 안으로 셀을 가져오세요.");
                if (cell.transform.parent == hand)
                {
                    exitSide = false;
                    message = BypassReleased ? "에어록 입구가 열렸습니다. 셀을 들고 옆 우회로로 가세요."
                        : "에어록 입구가 열렸습니다. 셀을 꽂아 둬야 출구를 열 수 있습니다.";
                }
                else
                    message = "에어록에 전력이 들어왔습니다. 안에서 출구 쪽으로 전환하세요.";
                break;
            case WorkshopDevice.Action.IsolationCycle:
                if (cell.transform.parent != isolationSocket)
                    return (false, "에어록을 전환하려면 셀이 필요합니다.");
                exitSide = !exitSide;
                message = exitSide ? "출구가 열리고 입구가 닫혔습니다." : "입구가 열리고 출구가 닫혔습니다.";
                break;
            case WorkshopDevice.Action.IsolationRelease:
                BypassReleased = true;
                message = "우회로가 열렸습니다. 에어록으로 돌아가 셀을 회수하세요.";
                break;
            default:
                return (false, string.Empty);
        }

        Apply(cell);
        return (true, message);
    }

    internal void Restore(WorkshopCell cell, bool testsCompleted, bool completed)
    {
        relay.Restore(testsCompleted);
        eastSelected = exitSide = false;
        westTested = eastTested = testsCompleted;
        BypassReleased = completed;
        Apply(cell);
    }

    private void Apply(WorkshopCell cell)
    {
        bool powered = cell.transform.parent == testSocket;
        relay.Power(westTested, powered && eastSelected);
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

    private string FeedMessage() => eastSelected ? "동쪽 부하 시험실에만 전력이 들어옵니다."
        : "서쪽 기준 시험실에만 전력이 들어옵니다.";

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
