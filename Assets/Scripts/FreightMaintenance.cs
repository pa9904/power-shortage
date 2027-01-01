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

    [SerializeField] private BalanceBay bay;

    private Dock dock;
    private Dock target;
    private bool moving;
    private bool trackReleased;
    private bool walkwayReleased;
    private bool delivered;

    internal int WestMask => bay.WestMask;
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
        bay.Power(dock == Dock.Middle && cellSocket.childCount > 0);
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopPlayer player, WorkshopCell cell,
        Transform hand)
    {
        if (action >= WorkshopDevice.Action.WeightOne && action <= WorkshopDevice.Action.WeightFour)
            return bay.Shift((int)action - (int)WorkshopDevice.Action.WeightOne);
        switch (action)
        {
            case WorkshopDevice.Action.AnnexSocket:
                if (moving)
                    return (false, "화물대가 멈출 때까지 기다리세요.");
                if (cell.transform.parent == cellSocket)
                {
                    cell.Attach(hand);
                    bay.Power(false);
                    return (true, "화물대에서 셀을 회수했습니다.");
                }
                if (cell.transform.parent != hand)
                    return (false, "화물대에 셀을 가져오세요.");
                cell.Attach(cellSocket);
                bay.Power(dock == Dock.Middle);
                return (true, "화물대에 셀을 장착했습니다.");
            case WorkshopDevice.Action.AnnexToMiddle:
                if (cell.transform.parent != cellSocket)
                    return (false, "먼저 화물대에 셀을 장착하세요.");
                return MoveTo(Dock.Middle, player, "중앙에 정차하면 균형 조정실이 켜집니다. 입고장 동쪽 문을 찾으세요.");
            case WorkshopDevice.Action.AnnexTrack:
                trackReleased = true;
                trackLamp.SetActive(true);
                return (true, "마지막 선로가 열렸습니다. 발송 전에 사람이 지나갈 길을 확보하세요.");
            case WorkshopDevice.Action.AnnexWalkway:
                if (!bay.Balanced)
                    return (false, "중앙 화물대에 셀을 두고 입고장 동쪽의 균형 조정실에서 하중을 맞추세요.");
                walkwayReleased = true;
                personnelGate.SetActive(false);
                walkwayLamp.SetActive(true);
                return (true, "서쪽 통로가 열렸습니다. 중앙 화물대를 건너 발송대로 가세요.");
            case WorkshopDevice.Action.AnnexToExit:
                if (!trackReleased)
                    return (false, "서쪽 점검대에서 마지막 선로부터 여세요.");
                if (cell.transform.parent != cellSocket)
                    return (false, "발송하려면 화물대에 셀을 장착하세요.");
                return MoveTo(Dock.Exit, player, walkwayReleased
                    ? "셀이 출구로 이동합니다. 녹색 화살표를 따라 서쪽 통로로 가세요."
                    : "셀이 출구로 이동합니다. 통로가 닫혀 있다면 여기서 화물대를 다시 부르세요.");
            case WorkshopDevice.Action.AnnexRecall:
                return MoveTo(Dock.Middle, player, "화물대를 다시 불렀습니다. 중앙에서 건너 동쪽 인원 통로 장치를 확인하세요.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(bool completed, int recorded)
    {
        moving = false;
        bay.Restore(completed, recorded);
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
            return (false, "화물대가 멈출 때까지 기다리세요.");
        if (dock == next)
            return (false, "화물대가 이미 이곳에 있습니다.");
        var feet = player.transform.position;
        var bounds = deck.bounds;
        if (feet.x >= bounds.min.x && feet.x <= bounds.max.x && feet.z >= bounds.min.z && feet.z <= bounds.max.z)
            return (false, "화물대에서 내려온 뒤 발송하세요.");

        bay.Power(false);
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

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(personnelGate);
        room.Follow(platform);
        bay.BindMotion(room);
    }
}
