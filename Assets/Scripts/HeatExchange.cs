using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class HeatExchange : MonoBehaviour
{
    internal const string Hint = "열교환실 · 냉각 팬은 입구에 정박한 이송대를 냉각합니다.";
    public const float Intake = 790, Outlet = 808;
    private const float Charge = 2, Hold = 24, Travel = 4;
    [SerializeField] private Transform fan, rotor, carriage, drive, inlet, outlet;
    [SerializeField] private GameObject nearGate, farGate, boardingGate, cover, endRail, serviceGate, rampGate, shortcut, shutter;
    [SerializeField] private MeshRenderer plate, inletPipe, outletPipe;
    [SerializeField] private Material hot, cold, stable;
    [SerializeField] private TextMesh display;
    private float charge, remaining, progress;
    private bool powered, moving, far, primed, bypass;
    internal bool Ready { get; private set; }

    internal string Status => Ready ? "두 열교환기 순환 안정" :
        powered ? charge >= Charge ? "이송대 냉각 완료" : $"냉각 중  {Mathf.FloorToInt(100 * charge / Charge)}%" :
        moving ? far ? "입구로 복귀 중" : "단열 덮개 닫힘 · 이송 중" :
        remaining > 0 ? $"이송대 잔류 냉각  {Mathf.CeilToInt(remaining)}초" :
        far ? "이송대 과열 · 출구 정박" : "이송대 과열 · 입구 정박";

    internal void Restore(bool complete)
    {
        powered = moving = false;
        far = primed = bypass = Ready = complete;
        charge = remaining = progress = 0;
        Position(far ? Outlet : Intake);
        Refresh();
    }

    private void Position(float z) => carriage.position = new Vector3(0, 4, z);

    private void Refresh()
    {
        cover.SetActive(moving);
        endRail.SetActive(moving || far);
        nearGate.SetActive(moving || far);
        boardingGate.SetActive(moving || far);
        farGate.SetActive(moving || !far);
        serviceGate.SetActive(!primed);
        rampGate.SetActive(!primed);
        shortcut.SetActive(!bypass);
        shutter.SetActive(!Ready);
        inletPipe.sharedMaterial = primed ? stable : hot;
        outletPipe.sharedMaterial = Ready ? stable : hot;
        plate.sharedMaterial = remaining > 0 || charge >= Charge ? cold : hot;
        display.text = Status;
    }

    internal void Tick(float dt)
    {
        if (Ready) return;
        if (moving)
        {
            progress = Mathf.Min(1, progress + dt / Travel);
            Position(Mathf.SmoothStep(Intake, Outlet, far ? 1 - progress : progress));
            if (progress >= 1)
            {
                far = !far;
                moving = false;
                Refresh();
            }
            return;
        }
        if (powered)
        {
            rotor.Rotate(Vector3.forward, 320 * dt);
            if (charge >= Charge) return;
            charge = Mathf.Min(Charge, charge + dt);
        }
        else if (remaining > 0) remaining = Mathf.Max(0, remaining - dt);
        else return;
        if (display.text != Status) Refresh();
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (moving) return (false, "이송대 이동 중");
        if (Ready && action != Action.ExchangeOutlet) return (false, "순환 안정 · 출구 개방");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.ExchangeFan:
                if (powered)
                {
                    cell.Attach(hand);
                    remaining = charge >= Charge ? Hold : 0;
                    powered = false;
                    charge = 0;
                    Refresh();
                    return (true, remaining > 0 ? "팬 정지 · 이송대 냉각 유지" : "냉각 미완료");
                }
                if (far) return (false, "냉각 위치에 이송대 없음");
                if (holder != hand) return (false, "팬 전원 없음");
                cell.Attach(fan);
                powered = true;
                remaining = 0;
                Refresh();
                return (true, "이송대 냉각 중");

            case Action.ExchangeDrive:
                if (holder == drive)
                {
                    cell.Attach(hand);
                    return (true, "이송대 전원 분리");
                }
                if (holder != hand) return (false, "셀 없음");
                cell.Attach(drive);
                return (true, "이송대 전원 연결");

            case Action.ExchangeSend:
            case Action.ExchangeRecall:
                if (far != (action == Action.ExchangeRecall)) return (false, "이쪽에 정박한 이송대가 없습니다.");
                if (!primed) return (false, "입구 열교환기 정지 · 이송 잠김");
                if (holder != drive) return (false, "이송대 동력 소켓에 전력 셀이 없습니다.");
                if (!far && remaining <= 0) return (false, "이송대 과열");
                moving = true;
                progress = 0;
                if (far) remaining = 0;
                Refresh();
                return (true, far ? "이송대 복귀" : "이송 중에는 단열 덮개가 냉기를 보존합니다.");

            case Action.ExchangeBypass:
                if (bypass) return (false, "점검문 개방 상태");
                bypass = true;
                Refresh();
                return (true, "점검문 고정 · 하층 직통로 개방");

            case Action.ExchangeInlet:
            case Action.ExchangeOutlet:
                bool last = action == Action.ExchangeOutlet;
                var socket = last ? outlet : inlet;
                if (holder == socket)
                {
                    cell.Attach(hand);
                    return (true, "셀 회수 · 냉각수 순환 유지");
                }
                if (last ? Ready : primed) return (false, "순환 안정");
                if (far != last) return (false, "열교환기 옆에 이송대가 없습니다.");
                if (holder != hand || remaining <= 0) return (false, "차가운 이송대와 전력 셀이 필요합니다.");
                cell.Attach(socket);
                remaining = 0;
                if (last) Ready = true;
                else primed = true;
                Refresh();
                return (true, last ? "출구 압력 안정" : "입구 순환 안정 · 정비교와 상층 개방");
            default:
                return (false, "장치 대기");
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(nearGate, farGate, boardingGate, serviceGate, rampGate, shortcut, shutter);
        room.Follow(carriage, rotor);
    }
}
