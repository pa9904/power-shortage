using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class SteamHall : MonoBehaviour
{
    internal const string Hint = "증기 차단실 · 입구 배기 팬에 셀을 넣고 위층 분배 밸브로 가세요.";
    private enum Power { Hand, Intake, Bridge, Exhaust, Outbound, Recalling, Receiver, Cleared }
    private enum Vent { Off, Intake, Transfer, Exit }
    [SerializeField] private Transform inlet, drive, trolley, origin, receiver, span, fanA, fanB;
    [SerializeField] private GameObject intakeSteam, returnSteam, first, second, third, gates, door, shutter;
    [SerializeField] private TextMesh selected, next, receiverSign;
    private const float Travel = 4, Residual = 12;
    private Power power;
    private Vent vent;
    private float lift, travel, grace, pulse;
    private Transform[] jets;
    private void Awake()
    {
        var list = new System.Collections.Generic.List<Transform>();
        foreach (var part in GetComponentsInChildren<Transform>(true))
            if (part.name == "Jet") list.Add(part);
        jets = list.ToArray();
    }
    private bool Bridging => lift != (power == Power.Bridge ? 1 : 0);
    private bool InTransit => power == Power.Outbound || power == Power.Recalling;
    private bool Dispatched => InTransit || power == Power.Receiver || Ready;
    internal bool Ready => power == Power.Cleared;
    private Vent Next => vent == Vent.Exit ? Vent.Intake : (Vent)((int)vent + 1);
    private static string Name(Vent v) => v switch
    {
        Vent.Intake => "1번 진입로", Vent.Transfer => "2번 이송로", Vent.Exit => "3번 반출로", _ => "없음"
    };
    internal string Status => power == Power.Recalling ? "시간 초과 · 셀 복귀 중" :
        grace > 0 ? $"복귀로 잔류 배기  {Mathf.CeilToInt(grace)}초" :
        Ready ? "셀 회수 완료" : power == Power.Receiver ? "반출로 끝에서 셀 회수" :
        Bridging ? "점검교 이동 중" : "증기 차단  " + Name(vent);

    public void Restore(bool complete)
    {
        power = complete ? Power.Cleared : Power.Hand;
        vent = complete ? Vent.Exit : Vent.Off;
        lift = grace = 0;
        travel = complete ? 1 : 0;
        Position();
        Refresh();
    }

    private void Position()
    {
        var p = span.position;
        p.y = Mathf.SmoothStep(2,8,lift);
        span.position = p;
        trolley.position = Vector3.Lerp(origin.position,receiver.position,travel);
    }

    private void Refresh()
    {
        intakeSteam.SetActive(power != Power.Intake);
        returnSteam.SetActive(power != Power.Exhaust && power != Power.Recalling && grace <= 0);
        first.SetActive(vent != Vent.Intake);
        second.SetActive(vent != Vent.Transfer);
        third.SetActive(vent != Vent.Exit);
        gates.SetActive(lift < 1 || power != Power.Bridge);
        door.SetActive(power != Power.Receiver && !Ready);
        shutter.SetActive(!Ready);
        selected.text = "차단 중  " + Name(vent);
        next.text = Dispatched ? "분배 밸브 잠김" : "다음  " + Name(Next);
        receiverSign.text = power == Power.Receiver ? "셀 회수 가능" : Ready ? "운전 완료" : "수신 대기";
    }

    internal void Tick(float dt, float playerZ)
    {
        pulse += dt * 5;
        for (int i=0;i<jets.Length;i++)
        {
            var jet = jets[i];
            if (!jet.gameObject.activeInHierarchy) continue;
            float height = 2.45f + .48f*Mathf.Sin(pulse + i*1.8f);
            jet.localScale = new Vector3(.24f,height,.18f);
            var p = jet.localPosition;
            p.y = .2f + height*.5f;
            jet.localPosition = p;
        }
        if (power == Power.Intake) fanA.Rotate(0,0,260*dt);
        if (power == Power.Exhaust || grace > 0) fanB.Rotate(0,0,260*dt);
        if (Bridging)
        {
            lift = Mathf.MoveTowards(lift,power == Power.Bridge ? 1 : 0,dt/2);
            Position();
            if (!Bridging) Refresh();
        }
        if (InTransit)
        {
            bool returning = power == Power.Recalling;
            travel = Mathf.MoveTowards(travel,returning ? 0 : 1,dt/Travel);
            Position();
            if (travel == (returning ? 0 : 1))
            {
                power = returning ? Power.Exhaust : Power.Receiver;
                Refresh();
            }
        }
        if (grace <= 0) return;
        // The steam curtain is at z=1113. Never close it on the player.
        if (playerZ >= 1115) grace = 0;
        else if ((grace -= dt) > 0) return;
        else
        {
            grace = 0;
            power = Power.Recalling;
        }
        Refresh();
    }

    internal (bool accepted,string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (Bridging || InTransit) return (false,Status);
        if (action == Action.SteamPickup)
        {
            if (power != Power.Receiver || grace > 0) return (false,"셀 수신 대기");
            cell.Attach(hand);
            power = Power.Cleared;
            Refresh();
            return (true,"셀 회수 완료 · 출구 개방");
        }
        if (Dispatched) return (false,Status);
        if (action == Action.SteamSelect)
        {
            vent = Next;
            Refresh();
            return (true,Name(vent)+" 증기 차단 · 이전 통로에는 증기가 다시 흐릅니다.");
        }
        if (action == Action.SteamSend)
        {
            if (power != Power.Exhaust) return (false,"반출 부두의 복귀 팬에 셀을 연결하세요.");
            if (vent != Vent.Exit) return (false,"3번 반출로의 증기를 먼저 차단하세요.");
            power = Power.Outbound;
            grace = Residual;
            Refresh();
            return (true,"셀 출발 · 잔류 배기가 끝나기 전에 복귀 팬 쪽으로 내려가세요.");
        }
        Power socket = action == Action.SteamInlet ? Power.Intake :
            action == Action.SteamBridge ? Power.Bridge : Power.Exhaust;
        if (power == socket)
        {
            cell.Attach(hand);
            power = Power.Hand;
            Refresh();
            return (true,"셀 회수 · 분배 밸브 설정은 유지됩니다.");
        }
        if (power != Power.Hand || cell.transform.parent != hand) return (false,"다른 장치에서 셀을 회수하세요.");
        power = socket;
        cell.Attach(socket == Power.Intake ? inlet : socket == Power.Bridge ? drive : trolley);
        Refresh();
        return (true,socket == Power.Intake ? "입구 배기 가동 · 점검 경사로 개방" :
            socket == Power.Bridge ? "점검교 상승 · 다리를 건너 분배 밸브를 조작하세요." :
            "복귀 팬 가동 · 위층에서 반출로를 열고 셀을 보내세요.");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(gates, door, shutter);
        room.Follow(trolley, span, fanA, fanB);
    }
}
