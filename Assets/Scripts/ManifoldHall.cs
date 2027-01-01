using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class ManifoldHall : MonoBehaviour
{
    internal const string Hint = "A교의 파란 소켓에 셀을 꽂고 화살표를 조준하세요. 두 다리가 함께 움직입니다.";
    public const int Supply = 1, Return = 3, Center = 2;
    public static int[] StartLanes() => new[] { Center, Center, 0 };
    public static float LaneX(int lane) => (lane - Center) * 6f;
    public static Vector3 Dock(int deck, int lane) => new Vector3(LaneX(lane), 4 + deck, 1288 + deck * 12);
    public static bool Aligned(int[] lanes) => lanes[0] == Center && lanes[1] == Center && lanes[2] == Center;
    public static bool CanOpen(int[] lanes, int phase) => phase switch
    {
        0 => lanes[0] == Supply && lanes[1] == Supply,
        1 => lanes[1] == Return && lanes[2] == Return,
        _ => false
    };

    // The return valve reverses the drive on B and couples it to C.
    public static int[] Shift(int[] lanes, int deck, int direction, int phase)
    {
        if (deck < 0 || deck > 2 || Mathf.Abs(direction) != 1 || phase >= 3 || (phase == 2 && Aligned(lanes)))
            return null;
        bool reverse = deck == 1 && phase == 2;
        int pair = deck == 2 || reverse ? 1 : 0;
        int first = lanes[pair] + direction;
        int last = lanes[pair + 1] + (reverse ? -direction : direction);
        if (first < 0 || first > 4 || last < 0 || last > 4) return null;
        var result = (int[])lanes.Clone();
        result[pair] = first;
        result[pair + 1] = last;
        return result;
    }

    [SerializeField] private Transform[] decks, sockets;
    [SerializeField] private GameObject[] gates, lamps, flow;
    [SerializeField] private GameObject entryGate, exitGate;
    private int[] lanes, destination;
    private int phase, powered;
    private float elapsed;
    private Vector3 offset;
    private const float Duration = 1.35f;
    internal bool Moving => destination != null;
    internal bool Ready => phase == 3 && powered < 0;

    public void Restore(bool complete)
    {
        lanes = complete ? new[] { Center, Center, Center } : StartLanes();
        destination = null;
        phase = complete ? 3 : 0;
        powered = -1;
        elapsed = 0;
        for (int i = 0; i < decks.Length; i++) decks[i].position = Dock(i, lanes[i]);
        Refresh();
    }

    private void Refresh()
    {
        bool locked = powered >= 0;
        entryGate.SetActive(locked || lanes[0] != Center);
        exitGate.SetActive(!Ready);
        gates[0].SetActive(entryGate.activeSelf);
        gates[5].SetActive(!Ready);
        for (int i = 0; i < 2; i++)
        {
            bool closed = locked || lanes[i] != lanes[i + 1];
            gates[2*i+1].SetActive(closed);
            gates[2*i+2].SetActive(closed);
            lamps[i].SetActive(phase > i);
        }
        foreach (var pipe in flow) pipe.SetActive(phase == 3);
    }

    internal void Tick(float dt, WorkshopPlayer player)
    {
        if (!Moving) return;
        elapsed = Mathf.Min(Duration, elapsed + dt);
        float t = Mathf.SmoothStep(0, 1, elapsed / Duration);
        for (int i = 0; i < decks.Length; i++)
            decks[i].position = Vector3.Lerp(Dock(i, lanes[i]), Dock(i, destination[i]), t);
        player.RideTo(decks[powered].position + offset);
        if (elapsed < Duration) return;
        lanes = destination;
        destination = null;
        if (phase == 2 && Aligned(lanes)) phase = 3;
        Refresh();
    }

    private static int Direction(Action action) => action == Action.ManifoldLeft ? -1 : 1;
    private static string Drive(int deck, int phase) => deck switch
    {
        1 when phase == 2 => "B·C 반대 방향",
        2 => "B·C 같은 방향",
        _ => "A·B 같은 방향"
    };

    internal (bool accepted, string message) Use(Action action, int index, WorkshopPlayer player,
        WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "이동 중에는 셀이 잠깁니다.");
        if (action == Action.ManifoldValve)
        {
            if (index != phase) return (false, index < phase ? "이미 열린 밸브입니다." : "공급 밸브를 먼저 여세요.");
            if (powered >= 0 || cell.transform.parent != hand) return (false, "셀을 회수하세요.");
            if (!CanOpen(lanes, phase)) return (false, phase == 0 ? "A·B를 2번에 맞추세요." : "B·C를 4번에 맞추세요.");
            phase++;
            Refresh();
            return (true, phase == 1 ? "공급 개방 · B교와 C교를 연결하면 C교로 건너갈 수 있습니다." :
                "환수 개방 · B교 조작 시 B와 C가 서로 반대로 움직입니다.");
        }
        if (action == Action.ManifoldSocket && index == powered)
        {
            cell.Attach(hand);
            powered = -1;
            Refresh();
            return (true, Ready ? "순환 완료 · 셀을 들고 출구로 가세요." :
                CanOpen(lanes, phase) ? "두 다리 사이의 초록 밸브를 여세요." : "셀 회수 · 맞닿은 다리로 건너갈 수 있습니다.");
        }
        if (phase == 3) return (false, "순환 완료 · 셀을 회수하고 출구로 가세요.");
        if (action == Action.ManifoldSocket)
        {
            if (powered >= 0 || cell.transform.parent != hand) return (false, "사용 중인 소켓에서 셀을 회수하세요.");
            Vector3 local = player.transform.position - decks[index].position;
            if (Mathf.Abs(local.x) > 2.5f || Mathf.Abs(local.z) > 2.6f)
                return (false, "다리 위 노란 선에 서서 연결하세요.");
            powered = index;
            cell.Attach(sockets[index]);
            Refresh();
            return (true, Drive(index, phase) + " · 화살표로 이동하고 파란 소켓에서 셀을 회수하세요.");
        }
        if (powered != index) return (false, "이 다리의 파란 소켓에 셀을 꽂으세요.");
        destination = Shift(lanes, index, Direction(action), phase);
        if (destination == null) return (false, "연동된 다리가 레일 끝에 닿습니다.");
        elapsed = 0;
        offset = player.transform.position - decks[index].position;
        return (true, Drive(index, phase) + " · 이동 후 소켓에서 셀을 회수할 수 있습니다.");
    }

    internal string Prompt(WorkshopDevice device)
    {
        int i = device.Tile;
        switch (device.Command)
        {
            case Action.ManifoldSocket:
                if (powered == i) return Moving ? "이동 중" : "전력 셀 회수";
                return phase == 3 ? "순환 완료" : $"{(char)('A'+i)}교 전원 · {Drive(i,phase)}";
            case Action.ManifoldLeft:
            case Action.ManifoldRight:
                if (Moving) return "이동 중";
                if (phase == 3) return "순환 완료";
                int d = Direction(device.Command);
                if (Shift(lanes,i,d,phase) == null) return "레일 끝 · 이동 불가";
                return (d < 0 ? "1번 쪽 · " : "5번 쪽 · ") + Drive(i,phase) + (powered == i ? "" : " · 전원 필요");
            case Action.ManifoldValve:
                return phase > i ? "개방 완료" : device.Label;
            default: return device.Label;
        }
    }

    internal void DrawHud(WorkshopPlayer player)
    {
        var pos = player.transform.position;
        int here = Mathf.FloorToInt((pos.z - 1282) / 12);
        var target = player.TargetDevice();
        int[] preview = destination;
        if (!Moving && target && target.Command is Action.ManifoldLeft or Action.ManifoldRight)
            preview = Shift(lanes, target.Tile, Direction(target.Command), phase);
        string status = Moving ? "이동 중 · 셀 잠김" :
            Ready ? "순환 완료 · 출구 개방" :
            powered >= 0 ? (phase == 3 || CanOpen(lanes,phase) ? "파란 소켓에서 셀 회수" : Drive(powered, phase) + " · 화살표 조준") :
            CanOpen(lanes, phase) ? (phase == 0 ? "A·B 사이 공급 밸브 열기" : "B·C 사이 환수 밸브 열기") :
            here < 0 || here > 2 ? "다리 위 파란 소켓에 셀 연결" : $"{(char)('A'+here)}교 · {Drive(here,phase)}";
        ManifoldMap.Draw(lanes, preview, here, phase, powered >= 0, status);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(entryGate, exitGate);
        room.Gate(gates);
        room.Follow(decks);
    }
}
