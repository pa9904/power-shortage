using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class EmergencyHall : MonoBehaviour
{
    internal const string Hint = "파란 배전반에 셀을 넣으세요. 기동기와 펌프를 동시에 돌리면 출구가 열립니다.";
    public const float Height = 6f;
    [SerializeField] private Transform socket, lift, bridge, rotor, water;
    [SerializeField] private GameObject exitGate, upperGate, lowerGate, liftBack, liftFront;
    [SerializeField] private GameObject starterLight, bypassLight, pumpLight, relayLight;

    private enum Motion { Idle, Lift, Turn, Drain }
    private Motion motion;
    private float elapsed;
    private Vector3 riderOffset;
    private bool connected, starter, bypass, latched, raised, pump, primed, drained;
    private bool two, three, relief;
    internal bool Moving => motion != Motion.Idle;
    internal bool Ready => drained && starter && pump;
    private int PumpCost => primed ? 1 : 2;
    private int Load => (starter ? 2 : 0) + (bypass ? 1 : 0) + (pump ? PumpCost : 0);
    private int Pressure => (two ? 2 : 0) + (three ? 3 : 0) - (relief ? 1 : 0);

    internal void Restore(bool complete)
    {
        motion = Motion.Idle;
        connected = bypass = latched = two = relief = false;
        raised = starter = pump = primed = drained = three = complete;
        rotor.localRotation = Quaternion.identity;
        lift.localPosition = new Vector3(0, raised ? Height : 0, -14);
        bridge.localRotation = Quaternion.Euler(0, pump ? 90 : 0, 0);
        water.localPosition = Vector3.up * (drained ? -.5f : 2.4f);
        Refresh();
    }

    private void Refresh()
    {
        exitGate.SetActive(!Ready);
        upperGate.SetActive(!drained);
        lowerGate.SetActive(!drained);
        liftBack.SetActive(raised);
        liftFront.SetActive(!raised);
        starterLight.SetActive(starter);
        bypassLight.SetActive(bypass);
        pumpLight.SetActive(pump);
        relayLight.SetActive(latched);
    }

    private void StartMotion(Motion next, Vector3 offset)
    {
        motion = next;
        elapsed = 0;
        riderOffset = offset;
    }

    internal void Tick(float dt, WorkshopPlayer player)
    {
        if (starter || latched) rotor.Rotate(0, (starter ? 90 : 32) * dt, 0);
        if (!Moving) return;
        elapsed += dt;
        float duration = motion == Motion.Drain ? 2.6f : 1.8f;
        float t = Mathf.SmoothStep(0, 1, elapsed / duration);
        switch (motion)
        {
            case Motion.Lift:
                lift.localPosition = new Vector3(0, Height * (raised ? t : 1-t), -14);
                player.RideTo(lift.position + riderOffset);
                break;
            case Motion.Turn:
                // Both the feet and the facing direction follow the turning deck.
                var old = bridge.rotation;
                bridge.localRotation = Quaternion.Euler(0, 90 * (pump ? t : 1-t), 0);
                player.RideTo(bridge.TransformPoint(riderOffset));
                player.transform.rotation = bridge.rotation * Quaternion.Inverse(old) * player.transform.rotation;
                break;
            case Motion.Drain:
                water.localPosition = Vector3.up * Mathf.Lerp(2.4f, -.5f, t);
                if (elapsed >= duration) drained = true;
                break;
        }
        if (elapsed < duration) return;
        motion = Motion.Idle;
        Refresh();
        Physics.SyncTransforms();
    }

    private int Delta(Action a) => a switch
    {
        Action.Starter => starter ? -2 : 2,
        Action.PumpFeed => pump ? -PumpCost : PumpCost,
        Action.Bypass => bypass ? -1 : 1,
        Action.IntakeTwo => two ? -2 : 2,
        Action.IntakeThree => three ? -3 : 3,
        Action.ReliefValve => relief ? 1 : -1,
        _ => 0
    };

    internal (bool accepted, string message) Use(Action a, WorkshopCell cell, Transform hand, WorkshopPlayer player)
    {
        if (Moving) return (false, "장치 작동 중입니다.");
        if (a == Action.EmergencySocket)
        {
            if (connected)
            {
                cell.Attach(hand);
                Restore(Ready);
                return (true, Ready ? "셀 회수 완료 · 오른쪽 출구로 가세요." : "셀 회수 · 배전 상태를 초기화했습니다.");
            }
            if (Ready || cell.transform.parent != hand) return (false, "배전반 상태를 확인하세요.");
            cell.Attach(socket);
            connected = true;
            return (true, "승강기는 기동기 전력으로 움직입니다. 위층에 유지 릴레이가 있습니다.");
        }
        if (Ready || !connected) return (false, Ready ? "자체 발전 중입니다." : Hint);
        if (a is Action.IntakeTwo or Action.IntakeThree or Action.ReliefValve && Pressure + Delta(a) < 0)
            return (false, "먼저 취수 밸브를 열거나 감압 밸브를 닫으세요.");
        if (a is Action.Starter or Action.PumpFeed or Action.Bypass && Load + Delta(a) > 3)
            return (false, $"전력 초과 · {Load+Delta(a)} / 3칸. 다른 회로에서 전력을 확보하세요.");

        string message;
        switch (a)
        {
            case Action.EmergencyLift:
                if (!starter || drained) return (false, "승강기에는 기동기 직결 전력이 필요합니다.");
                var seat = player.transform.position - lift.position;
                if (Mathf.Abs(seat.x) > 1.78f || Mathf.Abs(seat.z) > 1.78f || Mathf.Abs(seat.y) > .25f)
                    return (false, "승강기 노란 선 안에 올라서세요.");
                raised = !raised;
                StartMotion(Motion.Lift, seat);
                message = raised ? "회전교 건너편 기동실에서 유지 릴레이를 고정하세요." : "하층 발전기실 도착";
                break;
            case Action.Starter:
                if (raised && !drained && !latched) return (false, "기동실에서 유지 릴레이를 먼저 고정하세요.");
                starter = !starter;
                message = Ready ? "자체 발전 시작 · 배전반에서 셀을 회수하세요." :
                    starter ? "기동기 직결 · 승강기 사용 가능" : latched ? "보조 운전 중 · 회전교 전환 가능" : "기동기 정지";
                break;
            case Action.Bypass:
                if (latched && !drained) return (false, "배수가 끝날 때까지 보조 운전을 유지하세요.");
                bypass = !bypass;
                if (!bypass) latched = false;
                message = bypass ? "보조 회로 연결 · 릴레이 고정 가능" : "보조 회로 차단 · 전력 1칸 회수";
                break;
            case Action.LatchStarter:
                if (!raised || !starter || !bypass || latched) return (false, latched ? "이미 고정되었습니다." : "기동기와 보조 회로에 전력이 필요합니다.");
                latched = true;
                message = "릴레이 고정 · 회전교 위에서 기동기 직결을 꺼도 발전기가 멈추지 않습니다.";
                break;
            case Action.PumpFeed:
                if (!raised || !latched || drained) return (false, "기동실의 유지 릴레이를 확인하세요.");
                var local = bridge.InverseTransformPoint(player.transform.position);
                if (Mathf.Abs(local.x) > 2.4f || Mathf.Abs(local.z) > 4 || Mathf.Abs(local.y) > .25f)
                    return (false, "회전교 중앙에 서세요.");
                pump = !pump;
                StartMotion(Motion.Turn, local);
                message = pump ? "교량 전환 · 취수실과 펌프실이 연결됩니다." : "기동실 방향으로 복귀합니다.";
                break;
            case Action.IntakeTwo:
            case Action.IntakeThree:
            case Action.ReliefValve:
                if (!pump || drained) return (false, "수압 조절이 잠겨 있습니다.");
                if (a == Action.IntakeTwo) two = !two;
                if (a == Action.IntakeThree) three = !three;
                if (a == Action.ReliefValve) relief = !relief;
                message = $"현재 수압 {Pressure} · " + (primed ? "배수 수문은 수압 3에서 열립니다." : "펌프실 예압 목표는 4입니다.");
                break;
            case Action.PrimePump:
                if (!pump || primed || Pressure != 4) return (false, primed ? "예압 완료 · 배수 목표는 3입니다." : "수압을 4에 맞추세요.");
                primed = true;
                message = "예압 완료 · 펌프 전력 1칸. 취수실 수문은 수압 3에서 열립니다.";
                break;
            case Action.DrainSluice:
                if (!primed || !pump || drained || Pressure != 3)
                    return (false, !primed ? "펌프실에서 예압을 먼저 완료하세요." : "배수 수문은 수압 3에서 열립니다.");
                StartMotion(Motion.Drain, Vector3.zero);
                message = "수문 개방 · 물이 빠지면 경사로를 따라 하층 배전반으로 돌아가세요.";
                break;
            default: return (false, Hint);
        }
        Refresh();
        return (true, message);
    }

    internal string Prompt(WorkshopDevice device)
    {
        var a = device.Command;
        if (a == Action.EmergencySocket && connected) return Ready ? "셀 회수" : "셀 회수 · 배전 초기화";
        if (a == Action.EmergencyLift) return raised ? "하층으로" : "상층으로";
        if (a == Action.EmergencyExit || !connected || Ready) return device.Label;
        if (a is Action.IntakeTwo or Action.IntakeThree or Action.ReliefValve)
            return Pressure+Delta(a)<0 ? "수압 부족" : $"{device.Label} · 수압 {Pressure} → {Pressure+Delta(a)}";
        if (a is Action.Starter or Action.PumpFeed or Action.Bypass)
            return $"{device.Label} {(Delta(a)>0 ? "켜기" : "끄기")} · {Load+Delta(a)}/3칸";
        return device.Label;
    }

    internal void DrawHud()
    {
        float x = Screen.width - 286;
        void Row(int i, string text) => GUI.Box(new Rect(x,46+32*i,270,30),text);
        Row(0, Ready ? "자체 발전 · 전원 복구" : $"비상 전력   {Load} / 3칸");
        if (Ready || !connected) return;
        Row(1, $"기동기 {(starter ? 2 : 0)}    보조 {(bypass ? 1 : 0)}    펌프 {(pump ? PumpCost : 0)}");
        Row(2, drained ? "하층 배전반 · 기동기 직결 필요" : latched ? "유지 릴레이 고정" : "유지 릴레이 해제");
        if (!pump || drained) return;
        Row(3, $"취수 {(two ? 2 : 0)} + {(three ? 3 : 0)}   감압 {(relief ? "−1" : "0")}   수압 {Pressure}");
        Row(4, primed ? "취수실 · 배수 목표 3" : "펌프실 · 예압 목표 4");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(exitGate, upperGate, lowerGate, liftBack, liftFront);
        room.Follow(lift, bridge, rotor);
    }
}
