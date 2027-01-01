using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed partial class TransformerHall : MonoBehaviour
{
    internal const string Hint = "승강기 위 파란 소켓에 셀을 끼우세요. 위층에서 셀을 보내고 반출대에서 회수하세요.";
    public const float Service = 6, Upper = 11, Lookout = 14;
    public const float Track = 15, Pitch = 5;
    private enum Dock { Home, Primary, Secondary, Receiver }
    private enum Motion { Idle, Lift, Send, Recall, Slide, Export }

    [SerializeField] private Transform lift, cage, carriage, mount, primaryBridge, secondaryBridge;
    [SerializeField] private GameObject liftRear, liftFront, cageRear, cageFront, primaryGuard, secondaryGuard;
    [SerializeField] private GameObject primaryLamp, secondaryLamp, pin, exitGate, pathLamp;
    [SerializeField] private Transform[] spans;
    [SerializeField] private GameObject[] magnets;

    private Dock dock;
    private Motion motion;
    private bool loaded, pinned, raised;
    private int grip, step;
    private readonly int[] lanes = new int[3];
    private float elapsed, duration;
    private Vector3 rider;
    private bool AtCrane { get; set; }
    internal bool Moving => motion != Motion.Idle;
    internal bool Ready => dock == Dock.Receiver && !loaded && !Moving;
    private bool Aligned => lanes[0] == 0 && lanes[1] == 0 && lanes[2] == 0;

    // One rail carries the cell throughout. It is never spawned at the destination.
    private static Vector3 Home(float height) => new Vector3(-1.38f, height + 1.18f, -9.66f);
    private static Vector3 Station(Dock end) => new Vector3(end == Dock.Primary ? -15 : 15, 7.3f, -2.65f);
    private static readonly Vector3 Receiver = new Vector3(12.3f, Upper + 1.18f, 32.44f);

    internal void Restore(bool complete)
    {
        motion = Motion.Idle;
        loaded = AtCrane = false;
        raised = pinned = complete;
        dock = complete ? Dock.Receiver : Dock.Home;
        grip = 0;
        for (int i = 0; i < 3; i++) lanes[i] = complete ? 0 : i == 1 ? -1 : 1;
        SetY(lift, complete ? Service : 0);
        SetY(cage, complete ? Upper : Service);
        carriage.localPosition = complete ? Receiver : Home(0);
        DrawBridges(0);
        DrawSpans(0);
        Refresh();
    }

    private static void SetY(Transform t, float y)
    {
        var p = t.localPosition;
        t.localPosition = new Vector3(p.x, y, p.z);
    }

    // Energising a winding raises the opposite walkway. The ratchet only holds the secondary side.
    private void DrawBridges(float power)
    {
        SetY(primaryBridge, dock == Dock.Secondary ? Service * power : 0);
        SetY(secondaryBridge, pinned ? Service : dock == Dock.Primary ? Service * power : 0);
    }

    private void Refresh()
    {
        liftRear.SetActive(raised);
        liftFront.SetActive(!raised);
        cageRear.SetActive(dock == Dock.Receiver);
        cageFront.SetActive(dock != Dock.Receiver);
        primaryGuard.SetActive(dock != Dock.Secondary);
        secondaryGuard.SetActive(!pinned && dock != Dock.Primary);
        primaryLamp.SetActive(dock == Dock.Primary);
        secondaryLamp.SetActive(dock == Dock.Secondary);
        pin.SetActive(pinned);
        pathLamp.SetActive(Aligned);
        exitGate.SetActive(!Ready);
        for (int i = 0; i < magnets.Length; i++) magnets[i].SetActive(!Aligned && Selected(i));
    }

    // The travelling magnet covers two adjacent spans. At the end stop only one is within reach.
    private bool Selected(int i) => i == grip || i == grip + 1;
    private bool CanSlide(int dir)
    {
        for (int i = 0; i < lanes.Length; i++)
            if (Selected(i) && Mathf.Abs(lanes[i] + dir) > 1) return false;
        return true;
    }

    private void DrawSpans(float offset)
    {
        for (int i = 0; i < spans.Length; i++)
        {
            var p = spans[i].localPosition;
            p.x = Track + Pitch * (lanes[i] + (Selected(i) ? offset : 0));
            spans[i].localPosition = p;
        }
    }

    private void Begin(Motion next, float seconds)
    {
        motion = next;
        duration = seconds;
        elapsed = 0;
    }

    private bool Board(Transform platform, WorkshopPlayer player)
    {
        rider = player.transform.position - platform.position;
        return Mathf.Abs(rider.x) <= 2 && Mathf.Abs(rider.z) <= 2 && Mathf.Abs(rider.y) < .25f;
    }

    private void Ride(Transform platform, float y, WorkshopPlayer player)
    {
        SetY(platform, y);
        player.RideTo(platform.position + rider);
    }

    // The transfer runs across the operator's sightline before turning into the receiving dock.
    public const float CrossRailZ = 5.6f, RailHeight = 9.8f;
    private static Vector3 Rail(Vector3 from, Vector3 to, float t, float height, float crossZ)
    {
        var a = new Vector3(from.x, height, from.z);
        var b = new Vector3(from.x, height, crossZ);
        var c = new Vector3(to.x, height, crossZ);
        var d = new Vector3(to.x, height, to.z);
        float distance = t * (height-from.y + Mathf.Abs(crossZ-from.z) + Mathf.Abs(to.x-from.x)
                            + Mathf.Abs(to.z-crossZ) + height-to.y);
        Vector3 Travel(Vector3 start, Vector3 end)
        {
            float length = Vector3.Distance(start,end);
            var point = Vector3.MoveTowards(start,end,Mathf.Max(0,distance));
            distance -= length;
            return point;
        }
        Vector3 position = Travel(from,a);
        if (distance > 0) position = Travel(a,b);
        if (distance > 0) position = Travel(b,c);
        if (distance > 0) position = Travel(c,d);
        if (distance > 0) position = Travel(d,to);
        return position;
    }

    internal void Tick(float dt, WorkshopPlayer player)
    {
        Vector3 p = player.transform.position - transform.position;
        AtCrane = p.y > Lookout - .4f && p.x > -10 && p.x < 2;
        if (!Moving) return;
        elapsed += dt;
        float t = Mathf.SmoothStep(0,1,elapsed/duration);
        switch (motion)
        {
            case Motion.Lift:
                float y = Service * (raised ? 1-t : t);
                Ride(lift,y,player);
                carriage.localPosition = Home(y);
                break;
            case Motion.Send:
            case Motion.Recall:
                float power = motion == Motion.Send ? t : 1-t;
                carriage.localPosition = Rail(Home(Service),Station(dock),power,RailHeight,CrossRailZ);
                DrawBridges(power);
                break;
            case Motion.Slide:
                DrawSpans(step*t);
                break;
            case Motion.Export:
                Ride(cage,Mathf.Lerp(Service,Upper,t),player);
                carriage.localPosition = Rail(Station(Dock.Secondary),Receiver,t,15.9f,Receiver.z);
                DrawBridges(1-t);
                break;
        }
        if (elapsed < duration) return;
        if (motion == Motion.Lift) raised = !raised;
        if (motion == Motion.Recall) dock = Dock.Home;
        if (motion == Motion.Export) dock = Dock.Receiver;
        if (motion == Motion.Slide)
            for (int i = 0; i < lanes.Length; i++)
                if (Selected(i)) lanes[i] += step;
        motion = Motion.Idle;
        Refresh();
        Physics.SyncTransforms();
    }

    internal (bool accepted, string message) Use(Action action, int tile, WorkshopCell cell, Transform hand, WorkshopPlayer player)
    {
        if (Moving) return (false, "이동 중에는 장치가 잠깁니다.");
        switch (action)
        {
            case Action.TransformerFeed:
                if (tile == 1)
                {
                    if (dock != Dock.Receiver || !loaded) return (false, "반출대에 셀이 없습니다.");
                    cell.Attach(hand);
                    loaded = false;
                    Refresh();
                    return (true, "셀 회수 완료 · 출구 단말을 사용하세요.");
                }
                if (raised) return (false, "위층에서는 셀이 이송기에 고정됩니다. 분리하려면 하층으로 내려가세요.");
                if (!loaded && cell.transform.parent != hand) return (false, "전력 셀이 필요합니다.");
                loaded = !loaded;
                cell.Attach(loaded ? mount : hand);
                return (true, loaded ? "셀 연결 · 승강기 안쪽의 초록 조작기를 사용하세요." : Hint);
            case Action.TransformerLift:
                if (tile == 1) return Export(player);
                if (!loaded || dock != Dock.Home) return (false, "승강기에 셀이 있어야 움직입니다.");
                if (!Board(lift,player)) return (false, "승강기 안쪽 노란 선에 서세요.");
                Begin(Motion.Lift,1.7f);
                return (true, raised ? "하층으로 내려갑니다." : "한쪽 변압기에 셀을 보내면 반대편 점검교가 올라옵니다.");
            case Action.TransformerSend:
                if (!raised || !loaded) return (false, "승강기로 셀을 올리세요.");
                if (dock != Dock.Home) return (false, "셀을 먼저 복귀시키세요.");
                dock = tile == 0 ? Dock.Primary : Dock.Secondary;
                Begin(Motion.Send,2.5f);
                return (true, dock == Dock.Primary ? "1차 통전 · 반대편 2차 점검교 상승" : "2차 통전 · 1차 점검교 너머에 크레인 조작실이 있습니다.");
            case Action.TransformerRecall:
                if (dock != Dock.Primary && dock != Dock.Secondary) return (false, "복귀할 셀이 없습니다.");
                Begin(Motion.Recall,2.5f);
                return (true, "셀 복귀 · 고정하지 않은 점검교가 내려갑니다.");
            case Action.TransformerClamp:
                if (pinned) return (false, "2차 점검교가 이미 고정됐습니다.");
                if (dock != Dock.Primary) return (false, "1차에 셀을 보내 점검교를 올리세요.");
                pinned = true;
                Refresh();
                return (true, "2차 점검교 고정 · 전원을 옮겨도 이 길은 유지됩니다.");
            case Action.TransformerRoute:
                if (Aligned) return (false, "철판 세 장이 고정됐습니다. 2차 쪽 반출 승강기로 가세요.");
                if (dock != Dock.Secondary) return (false, "2차 변압기에 전력이 필요합니다.");
                if (tile == 0)
                {
                    grip = (grip+2)%3;
                    Refresh();
                    return (true, "집게 이동 · 주황색으로 표시된 철판만 같이 움직입니다.");
                }
                if (tile is not (-1 or 1) || !CanSlide(tile)) return (false, "철판이 레일 끝에 닿았습니다. 다른 조합으로 옮기세요.");
                step = tile;
                Begin(Motion.Slide,.72f);
                bool final = true;
                for (int i=0;i<lanes.Length;i++)
                    if (lanes[i] + (Selected(i) ? step : 0) != 0) final = false;
                return (true, final ? "상층 통로 연결 · 2차 점검교 쪽 반출 승강기를 이용하세요." :
                    "가운데 노란 접점 사이로 철판 세 장을 이으세요.");
            default: return (false, Hint);
        }
    }

    private (bool, string) Export(WorkshopPlayer player)
    {
        if (!pinned || dock != Dock.Secondary) return (false, "2차 점검교를 고정하고 2차 변압기에 셀을 보내세요.");
        if (!Aligned) return (false, "반출대까지 길이 끊겼습니다. 1차 쪽 크레인에서 철판을 옮기세요.");
        if (!Board(cage,player)) return (false, "반출 승강기 안쪽 노란 선에 서세요.");
        Begin(Motion.Export,3.3f);
        return (true, "상층 반출대로 셀 이송 중 · 연결한 길을 건너 셀을 회수하세요.");
    }

    internal string Prompt(WorkshopDevice device)
    {
        if (Moving) return "이동 중";
        int tile = device.Tile;
        return device.Command switch
        {
            Action.TransformerFeed when tile == 1 => Ready ? "셀 회수 완료" : "반출대에서 셀 회수",
            Action.TransformerFeed => raised ? "이송기 잠금" : loaded ? "셀 분리" : "셀 장착",
            Action.TransformerSend => tile == 0 ? "1차 통전 → 2차 다리 상승" : "2차 통전 → 1차 다리 상승",
            Action.TransformerRecall => pinned ? "셀 복귀 · 2차 다리 유지" : "셀 복귀 · 다리 하강",
            Action.TransformerClamp => pinned ? "점검교 고정됨" : "2차 점검교 고정",
            Action.TransformerLift when tile == 1 && !pinned => "점검교 고정 필요",
            Action.TransformerLift when tile == 1 && dock != Dock.Secondary => "2차 전력 필요",
            Action.TransformerLift when tile == 1 => Aligned ? "셀 반출과 함께 상승" : "상층 통로 끊김",
            Action.TransformerLift => raised ? "하층으로" : "위층으로",
            Action.TransformerRoute when Aligned => "통로 연결 완료",
            Action.TransformerRoute when tile == 0 => grip switch
            {
                0 => "다음 집게 · 반출대 한 장",
                2 => "다음 집게 · 반출대와 중앙",
                _ => "다음 집게 · 중앙과 승강기"
            },
            Action.TransformerRoute => CanSlide(tile) ? device.Label : "레일 끝 · 이동 불가",
            _ => device.Label
        };
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(exitGate, liftFront, liftRear, cageFront, cageRear, primaryGuard, secondaryGuard);
        room.Follow(lift, cage, carriage, primaryBridge, secondaryBridge);
    }
}
