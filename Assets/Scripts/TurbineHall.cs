using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class TurbineHall : MonoBehaviour
{
    public const string Hint = "냉각동 터빈실 · 터빈에 셀을 꽂으면 회전교가 다음 부두로 이동합니다.";
    public const float Center = 900;
    private const float TurnTime = 3f, FanTime = 2f, Hold = 24f;
    private enum Dock { Exit, Intake, Condenser }

    [SerializeField] private Transform bridge, shaft, engine, fan, blades, condenser;
    [SerializeField] private GameObject[] gates;
    [SerializeField] private GameObject brakeLight, intakeLight, returnLight, shutter;
    [SerializeField] private MeshRenderer feedPipe, returnPipe;
    [SerializeField] private Material idle, cold, running;
    [SerializeField] private TextMesh route, manifold;
    private Dock dock, destination;
    private float progress, charge, residual;
    private bool supplied, turning, brake, intake, discharge, blowing, stored;
    internal bool Ready { get; private set; }
    private int Free => (supplied ? 2 : 0) - (brake ? 1 : 0) - (intake ? 1 : 0) - (discharge ? 1 : 0);
    private static string Name(Dock d) => d == Dock.Intake ? "흡기 팬" : d == Dock.Condenser ? "응축기" : "출구";
    private static float Angle(Dock d) => d == Dock.Intake ? -90 : d == Dock.Condenser ? 90 : 0;
    private Dock Next => dock == Dock.Exit ? Dock.Intake : dock == Dock.Intake ? Dock.Condenser : Dock.Exit;
    internal string Allocation => !supplied ? "터빈 압력 없음" :
        $"여유 {Free}   제동 {(brake ? 1 : 0)}   흡기 {(intake ? 1 : 0)}   환수 {(discharge ? 1 : 0)}";
    internal string Status => turning ? $"{Name(destination)} 방향 회전 중" :
        Ready ? "응축기 운전 중" : stored ? "환수관 냉각 완료" :
        blowing ? charge >= FanTime ? "흡기 냉각 완료" : "흡기 팬 가동 중" :
        residual > 0 ? $"흡기 잔류 냉각  {Mathf.CeilToInt(residual)}초" : "응축기 과열";

    internal void Restore(bool complete)
    {
        dock = destination = Dock.Exit;
        turning = intake = blowing = false;
        supplied = brake = discharge = stored = Ready = complete;
        progress = charge = residual = 0;
        bridge.SetPositionAndRotation(new Vector3(0, 4, Center), Quaternion.identity);
        shaft.localRotation = blades.localRotation = Quaternion.identity;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < gates.Length; i++)
            gates[i].SetActive(turning || !brake || i != (int)dock);
        brakeLight.SetActive(brake);
        intakeLight.SetActive(intake);
        returnLight.SetActive(discharge);
        feedPipe.sharedMaterial = residual > 0 || blowing && charge >= FanTime ? cold : intake ? running : idle;
        returnPipe.sharedMaterial = stored ? cold : discharge ? running : idle;
        shutter.SetActive(!Ready);
        route.text = turning ? $"{Name(destination)} 방향 회전 중" :
            $"{Name(dock)} · {(brake ? "고정" : "제동 해제")}   다음  {Name(Next)}";
        manifold.text = stored ? "환수관 냉각 완료" : "냉기 이송  ·  흡기 + 환수";
    }

    internal void Tick(float dt)
    {
        if (turning)
        {
            progress = Mathf.Min(1, progress + dt / TurnTime);
            // Lower the ends below the quay before sweeping past its corners.
            float angle = Mathf.SmoothStep(Angle(dock), Angle(destination), Mathf.InverseLerp(.2f, .8f, progress));
            float drop = Mathf.SmoothStep(0, 2, Mathf.Min(progress, 1 - progress) * 5);
            bridge.SetPositionAndRotation(new Vector3(0, 4 - drop, Center), Quaternion.Euler(0, angle, 0));
            shaft.Rotate(Vector3.up, 240 * dt);
            if (progress >= 1)
            {
                dock = destination;
                turning = false;
                Refresh();
            }
        }
        if (blowing)
        {
            blades.Rotate(Vector3.forward, 340 * dt);
            if (charge < FanTime)
            {
                charge = Mathf.Min(FanTime, charge + dt);
                if (charge >= FanTime) Refresh();
            }
        }
        if (residual > 0)
        {
            residual = Mathf.Max(0, residual - dt);
            if (residual == 0) Refresh();
        }
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (turning) return (false, "회전교 이동 중 · 소켓 잠김");
        var holder = cell.transform.parent;
        if (action == Action.TurbineDrive)
        {
            if (holder == engine)
            {
                cell.Attach(hand);
                return (true, brake ? "셀 회수 · 회전교 고정 유지" : "셀 회수 · 제동 해제 상태");
            }
            if (brake) return (false, "제동 압력이 걸려 있습니다.");
            if (holder != hand) return (false, "전력 셀 없음");
            cell.Attach(engine);
            supplied = turning = true;
            progress = 0;
            destination = Next;
            Refresh();
            return (true, "터빈 가동 · 압력 2칸 유지");
        }
        if (!supplied) return (false, "터빈 압력 없음");
        if (action == Action.TurbineBrake || action == Action.TurbineFeed || action == Action.TurbineReturn)
        {
            bool active = action == Action.TurbineBrake ? brake : action == Action.TurbineFeed ? intake : discharge;
            if (!active && Free == 0) return (false, "여유 압력 없음 · 밸브를 다시 누르면 회수됩니다.");
            if (holder != hand && holder != engine) return (false, "부두에 전력 셀이 연결되어 있습니다.");
            if (action == Action.TurbineBrake) brake = !brake;
            else if (action == Action.TurbineFeed) intake = !intake;
            else discharge = !discharge;

            // Opening both lines consumes all pressure. The bridge must be stationary and unbraked.
            if (intake && discharge && residual > 0)
            {
                residual = 0;
                stored = true;
                Refresh();
                return (true, "냉기 이송 완료 · 환수관 냉각 유지");
            }
            Refresh();
            return (true, active ? "압력 1칸 회수" : "압력 1칸 공급");
        }
        if (action == Action.TurbineFan && dock == Dock.Intake && brake)
        {
            if (holder == fan)
            {
                residual = charge >= FanTime ? Hold : 0;
                cell.Attach(hand);
                blowing = false;
                Refresh();
                return (true, residual > 0 ? "팬 정지 · 흡기관 냉각 유지" : "냉각 미완료");
            }
            if (!intake) return (false, "흡기관 압력 없음");
            if (holder != hand || stored) return (false, stored ? "환수관 냉각 완료" : "전력 셀 없음");
            cell.Attach(fan);
            charge = residual = 0;
            blowing = true;
            Refresh();
            return (true, "흡기 팬 가동");
        }
        if (action == Action.TurbineCondenser && dock == Dock.Condenser && brake)
        {
            if (holder == condenser)
            {
                cell.Attach(hand);
                return (true, "셀 회수 · 응축기 운전 유지");
            }
            if (!stored || !discharge) return (false, "응축기 대기 · 환수관 냉기와 압력 필요");
            if (Ready || holder != hand) return (false, "응축기 상태를 확인하세요.");
            cell.Attach(condenser);
            Ready = true;
            Refresh();
            return (true, "응축기 정상 · 출구 방벽 개방");
        }
        return (false, "부두 연결 대기");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(shutter);
        room.Gate(gates);
        room.Follow(bridge, blades);
    }
}
