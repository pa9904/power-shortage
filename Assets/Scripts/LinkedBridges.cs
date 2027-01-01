using UnityEngine;

public sealed class LinkedBridges : MonoBehaviour
{
    internal const string Hint = "연동 교량실입니다. A 정비선 끝에서 상층을 열고 B 출하선으로 셀을 운반하세요.";
    [SerializeField] private Transform socket;
    [SerializeField] private GameObject[] west;
    [SerializeField] private GameObject[] east;
    [SerializeField] private BridgeCircuit circuit;
    [SerializeField] private GameObject exitGate;
    [SerializeField] private GameObject lockLamp;

    // Each bit represents a row. A set bit places that bridge on the east side.
    private const int First = 1, Second = 2, Third = 4;
    private const int AllEast = First | Second | Third;
    private int layout;
    private bool powered;
    private bool authorized;
    internal bool Locked { get; private set; }

    internal void Restore(bool completed)
    {
        layout = completed ? AllEast : Second;
        powered = false;
        authorized = Locked = completed;
        circuit.Restore(completed);
        Apply();
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand, int tile)
    {
        if (action == WorkshopDevice.Action.LinkSocket)
        {
            if (powered)
            {
                cell.Attach(hand);
                powered = false;
                Apply();
                return (true, Locked ? "셀을 회수했습니다. B 출하선을 따라 출구로 가세요." : "전원이 끊겨 교량이 접혔습니다. 셀을 다시 꽂으면 이전 배치로 돌아옵니다.");
            }
            if (Locked || cell.transform.parent != hand)
                return (false, "교량을 고정한 뒤에는 셀을 들고 B3 출구로 가세요.");
            cell.Attach(socket);
            powered = true;
            Apply();
            return (true, "↔ 표시가 붙은 두 다리가 A선과 B선 사이를 전환합니다. A3 너머 정비 승인대를 찾으세요.");
        }
        if (Locked)
            return (false, powered ? "교량을 고정했습니다. 입구 소켓에서 셀을 회수하세요." : "B3 출구로 셀을 가져가세요.");
        if (!powered)
            return (false, "입구 소켓에 셀을 꽂으세요.");
        if (action >= WorkshopDevice.Action.CircuitUndo)
        {
            if (!authorized)
                return (false, "먼저 A3 승인대에서 상층을 개방하세요.");
            var result = circuit.Use(action, tile, ref layout);
            Apply();
            return result;
        }
        if (authorized && !circuit.Built && action != WorkshopDevice.Action.LinkAuthorize)
            return (false, "상층 배전판이 교량을 제어 중입니다.");
        switch (action)
        {
            case WorkshopDevice.Action.Link12:
            case WorkshopDevice.Action.Link23:
            case WorkshopDevice.Action.Link13:
                layout ^= SwitchMask(action);
                break;
            case WorkshopDevice.Action.LinkAuthorize:
                if (authorized)
                    return (false, "정비선 경사로가 열려 있습니다. 위층으로 올라가세요.");
                authorized = true;
                Apply();
                return (true, "왼쪽 경사로 위 배전판에서 모든 칸을 한 번씩 지나세요.");
            case WorkshopDevice.Action.LinkLock:
                if (!circuit.Built)
                    return (false, "A3 승인대에서 상층을 열고 배전판 두 개를 연결하세요.");
                if (layout != AllEast)
                    return (false, "B1, B2, B3가 모두 연결돼야 출하선을 고정할 수 있습니다.");
                Locked = true;
                Apply();
                return (true, "B 출하선을 고정했습니다. 입구 소켓에서 셀을 빼세요.");
            default: return (false, string.Empty);
        }
        Apply();
        return (true, $"교량 접속    {Contacts(layout)}");
    }

    private static int SwitchMask(WorkshopDevice.Action action) => action switch
    {
        WorkshopDevice.Action.Link12 => First | Second,
        WorkshopDevice.Action.Link23 => Second | Third,
        WorkshopDevice.Action.Link13 => First | Third,
        _ => 0
    };

    public static string SwitchLabel(WorkshopDevice.Action action) => Arrows(SwitchMask(action));

    internal static string Arrows(int mask) => mask switch
    {
        3 => "1↔ 2↔",
        5 => "1↔ 3↔",
        6 => "2↔ 3↔",
        _ => ""
    };

    internal string Preview(WorkshopDevice device)
    {
        if (!powered || Locked) return device.Label;
        int mask = SwitchMask(device.Command);
        bool undo = false;
        if (authorized && !circuit.Built)
        {
            if (mask != 0) return "상층 배전판 제어 중";
            mask = circuit.PreviewMask(device.Command, device.Tile, out undo);
        }
        if (mask == 0) return undo ? "한 칸 취소" : device.Label;
        string Change(int n) => (layout & (1 << (n - 1))) == 0 ? $"A{n} → B{n}" : $"B{n} → A{n}";
        string verb = undo ? "취소" : "전환";
        return $"{verb}   {Change(mask == 6 ? 2 : 1)}   ·   {Change(mask == 3 ? 2 : 3)}";
    }

    internal static string Contacts(int state)
    {
        string Line(int bit) => (state & bit) == 0 ? "A" : "B";
        return $"{Line(First)}1   {Line(Second)}2   {Line(Third)}3";
    }

    private void Apply()
    {
        for (int i = 0; i < west.Length; i++)
        {
            bool onEast = (layout & (1 << i)) != 0;
            west[i].SetActive(powered && !onEast);
            east[i].SetActive((powered || Locked) && onEast);
        }
        circuit.UpdateRoute(authorized, layout);
        lockLamp.SetActive(Locked);
        exitGate.SetActive(!Locked || powered);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(exitGate);
        room.Deck(west);
        room.Deck(east);
        circuit.BindMotion(room);
    }
}
