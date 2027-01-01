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
    [SerializeField] private BypassDeck bypass;


    [SerializeField] private CircuitRelay relay;
    internal void SetReference(int mask) => relay.SetReference(mask);

    private bool eastSelected;
    private bool westTested;
    private bool eastTested;
    private bool exitSide;

    internal bool Tested => westTested && eastTested;
    internal bool BypassReleased => bypass.Locked;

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
                    ? "동쪽 전원 연결. 시험실 동쪽 회로 중계실에서 배선을 맞추세요." : FeedMessage();
                break;
            case WorkshopDevice.Action.TestWest:
                if (westDoor.activeSelf)
                    return (false, "기준값을 측정하려면 서쪽 시험실에 전력을 공급하세요.");
                westTested = true;
                message = Tested ? "두 시험을 마쳤습니다. 셀을 회수해 중앙 통로의 단말로 가세요."
                    : "서쪽 추 조합을 기록했습니다. 동쪽으로 전환한 뒤 시험실 동쪽 중계실로 가세요.";
                break;
            case WorkshopDevice.Action.TestEast:
                if (eastDoor.activeSelf)
                    return (false, "부하를 시험하려면 동쪽 시험실에 전력을 공급하세요.");
                if (!westTested)
                    return (false, "기준값이 없습니다. 먼저 서쪽 시험실에서 측정하세요.");
                if (!relay.Matched)
                    return (false, "시험실 동쪽 회로 중계실에서 서쪽과 같은 두 회선을 켜세요.");
                eastTested = true;
                message = "두 시험을 마쳤습니다. 셀을 회수해 중앙 통로의 단말로 가세요.";
                break;
            case WorkshopDevice.Action.IsolationSocket:
                if (bypass.Moving)
                    return (false, "발판이 멈춘 뒤 셀을 조작하세요.");
                if (!Exchange(cell, hand, isolationSocket))
                    return (false, "에어록 안으로 셀을 가져오세요.");
                if (cell.transform.parent == hand)
                {
                    exitSide = false;
                    message = BypassReleased ? "발판이 고정되어 있습니다. 셀을 들고 서쪽 우회로를 건너세요."
                        : bypass.Unlocked ? "전력이 끊겨 발판이 올라갑니다. 셀을 다시 꽂으면 내려옵니다."
                        : "입구가 열렸습니다. 동쪽 상층으로 가려면 셀을 꽂고 출구를 여세요.";
                }
                else
                    message = bypass.Unlocked ? "입구 쪽에 전력이 들어왔습니다. 서쪽 우회로를 확인하세요."
                        : "에어록에 전력이 들어왔습니다. 출구 쪽으로 전환하세요.";
                break;
            case WorkshopDevice.Action.IsolationCycle:
                if (cell.transform.parent != isolationSocket)
                    return (false, "에어록을 전환하려면 셀이 필요합니다.");
                if (bypass.Moving)
                    return (false, "발판 이동 중에는 전환할 수 없습니다.");
                exitSide = !exitSide;
                message = bypass.Locked ? "발판은 아래층에 고정되어 있습니다. 셀을 회수하세요."
                    : exitSide ? "출구가 열렸습니다. 동쪽 경사로로 올라가 서쪽 잠금 장치를 찾으세요."
                    : bypass.Unlocked ? "발판이 내려갑니다. 셀을 꽂아 두고 입구 쪽 우회로에서 발판을 고정하세요."
                    : "입구가 열렸습니다. 상층 잠금 장치는 아직 연결되어 있습니다.";
                break;
            case WorkshopDevice.Action.UnlockBypassDeck:
                return bypass.Unlock(exitSide && cell.transform.parent == isolationSocket);
            case WorkshopDevice.Action.IsolationRelease:
                return bypass.Lock();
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
        bypass.Restore(completed);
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
        bypass.SetFeed(cell.transform.parent == isolationSocket, exitSide);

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

    internal void BindTestMotion(RoomMachinery room)
    {
        room.Gate(westDoor, eastDoor, clearanceDoor);
        relay.BindMotion(room);
    }

    internal void BindIsolationMotion(RoomMachinery room)
    {
        room.Gate(innerDoor, outerDoor);
        bypass.BindMotion(room);
    }
}
