using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class BlowerHall : MonoBehaviour
{
    internal const string Hint = "냉각탑 송풍실 · 하층 송풍기에 셀을 꽂고 1호기에 탑승하세요.";
    [SerializeField] private Transform lower, upper, bridge, inlet, booster, outlet, carrier, rotorA, rotorB;
    [SerializeField] private GameObject bottomA, topA, bottomB, topB, spanGates, shutter, liftLamp, bridgeLamp;
    [SerializeField] private TextMesh route, indicator;
    private enum Port { Hand, Inlet, Booster, Return, Receiver, Taken }
    private Port port, destination;
    private bool bypass, aUp, bUp;
    private float elapsed, duration;
    private Vector3 oldA, oldB, oldBridge, oldCell;
    private WorkshopPlayer rider;
    private Transform cabin;
    private bool Moving => elapsed < duration;
    private bool Span => destination == Port.Return && bypass;
    internal bool Riding => Moving && rider != null;
    internal bool Ready => port == Port.Taken;
    private string Duct => bypass ? "상층 교량" : "1호기";
    internal string Status => Moving ? (Riding ? "승강 중" : "전력 셀 이송 중") : port switch
    {
        Port.Inlet => "전력 셀 · 하층 송풍기",
        Port.Booster => "전력 셀 · 2호기",
        Port.Return => "회송 전력 → " + Duct,
        Port.Receiver => "전력 셀 · 출구 수신기",
        _ => "전력 셀 · 소지 중"
    };

    public void Restore(bool complete)
    {
        port = destination = complete ? Port.Taken : Port.Hand;
        aUp = bUp = false;
        bypass = complete;
        elapsed = duration = 0;
        rider = null;
        cabin = null;
        carrier.position = inlet.position;
        Position(1);
        Refresh();
    }

    private static void SetHeight(Transform obj, Vector3 start, float y, float t)
    {
        Vector3 p = obj.position;
        p.y = Mathf.Lerp(start.y,y,t);
        obj.position = p;
    }

    private void Position(float t)
    {
        SetHeight(lower,oldA,aUp ? 10 : 4,t);
        SetHeight(upper,oldB,bUp ? 16 : 10,t);
        SetHeight(bridge,oldBridge,Span ? 16 : 10,t);
        if (rider) rider.RideTo(cabin.position.y);
        if (destination == port) return;
        Transform end = destination == Port.Booster ? booster : destination == Port.Receiver ? outlet : inlet;
        // Both ducts share the vertical inlet rail.
        Vector3 highStart = new Vector3(oldCell.x,20,oldCell.z);
        Vector3 highEnd = new Vector3(end.position.x,20,end.position.z);
        if (t < .25f) carrier.position = Vector3.Lerp(oldCell,highStart,t*4);
        else if (t < .75f) carrier.position = Vector3.Lerp(highStart,highEnd,(t-.25f)*2);
        else carrier.position = Vector3.Lerp(highEnd,end.position,(t-.75f)*4);
    }

    private void Refresh()
    {
        bottomA.SetActive(Moving || aUp);
        topA.SetActive(Moving || !aUp);
        bottomB.SetActive(Moving || bUp);
        topB.SetActive(Moving || !bUp);
        spanGates.SetActive(Moving || !Span);
        shutter.SetActive(!Ready);
        liftLamp.SetActive(!bypass);
        bridgeLamp.SetActive(bypass);
        route.text = "회송 전력 → " + Duct;
        indicator.text = Status;
    }

    private void StartMotion(Port next, bool first, bool second, WorkshopPlayer passenger=null, Transform lift=null)
    {
        oldA = lower.position;
        oldB = upper.position;
        oldBridge = bridge.position;
        oldCell = carrier.position;
        destination = next;
        aUp = first;
        bUp = second;
        rider = passenger;
        cabin = lift;
        elapsed = 0;
        duration = passenger ? 2.5f : 3.5f;
        Refresh();
    }

    internal void Tick(float dt)
    {
        if (port == Port.Inlet || port == Port.Return) rotorA.Rotate(0,0,280*dt);
        if (port == Port.Booster) rotorB.Rotate(0,0,280*dt);
        if (!Moving) return;
        elapsed = Mathf.Min(duration,elapsed+dt);
        Position(Mathf.SmoothStep(0,1,elapsed/duration));
        if (Moving) return;
        port = destination;
        rider = null;
        cabin = null;
        Refresh();
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false,"작동 중 · 정지할 때까지 기다리세요.");
        switch (action)
        {
            case Action.BlowerFeed:
                if (port == Port.Hand && cell.transform.parent == hand)
                {
                    carrier.position = inlet.position;
                    cell.Attach(carrier);
                    port = destination = Port.Inlet;
                    Refresh();
                    return (true,"1호기 전원 연결 · 발판 위에서 승강 스위치를 누르세요.");
                }
                if (port != Port.Inlet || aUp) return (false,"송전관 사용 중");
                cell.Attach(hand);
                port = destination = Port.Hand;
                Refresh();
                return (true,"셀 회수 완료");
            case Action.BlowerFirst:
            case Action.BlowerSecond:
                bool first = action == Action.BlowerFirst;
                var lift = first ? lower : upper;
                var d = player.transform.position - lift.position;
                if (Mathf.Abs(d.x)>2.55f || Mathf.Abs(d.z)>2.55f || Mathf.Abs(d.y)>.4f)
                    return (false,"리프트에 완전히 올라타세요.");
                if (port != (first ? Port.Inlet : Port.Booster))
                    return (false,first ? "하층 송풍기에 전력 셀이 필요합니다." : "중간층 송전관으로 셀을 보내세요.");
                StartMotion(port,first ? !aUp : aUp,first ? bUp : !bUp,player,lift);
                return (true,"승강 시작");
            case Action.BlowerDuct:
                bypass = !bypass;
                Refresh();
                return (true,"상층에서 셀을 회송하면 "+Duct+"에 전력이 공급됩니다.");
            case Action.BlowerLink:
                if (port == Port.Inlet && aUp)
                {
                    StartMotion(Port.Booster,false,false);
                    return (true,"2호기로 송전 중 · 1호기가 내려갑니다.");
                }
                if (port != Port.Booster || bUp) return (false,"중간층에서만 전환 가능합니다.");
                StartMotion(Port.Inlet,true,false);
                return (true,"1호기를 중간층으로 불러옵니다.");
            case Action.BlowerSend:
                if (port == Port.Return)
                {
                    StartMotion(Port.Booster,false,true);
                    return (true,"2호기를 상층으로 불러옵니다. 하강한 뒤 중간층 송전관을 전환하세요.");
                }
                if (port != Port.Booster || !bUp) return (false,"2호기 전원이 필요합니다.");
                StartMotion(Port.Return,!bypass,false);
                return (true,bypass ? "교량 상승 중" : "회송 대상은 1호기입니다. 다시 누르면 2호기가 복귀합니다.");
            case Action.BlowerReceive:
                if (port == Port.Return && bypass)
                {
                    StartMotion(Port.Receiver,false,false);
                    return (true,"교량 하강 중 · 수신기에서 셀을 꺼내세요.");
                }
                if (port != Port.Receiver) return (false,"수신 대기");
                cell.Attach(hand);
                port = destination = Port.Taken;
                Refresh();
                return (true,"전력 셀 회수 완료 · 출구 개방");
            default: return (false,"");
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(bottomA, topA, bottomB, topB, spanGates, shutter);
        room.Follow(lower, upper, bridge, carrier, rotorA, rotorB);
    }
}
