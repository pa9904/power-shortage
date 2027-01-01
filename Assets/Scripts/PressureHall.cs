using UnityEngine;
using Action = WorkshopDevice.Action;

public sealed class PressureHall : MonoBehaviour
{
    public const float Low = 4, Rise = 5;
    private const float Fill = 2, Chill = 2, Hold = 26, RideTime = 2.4f;
    internal const string Hint = "압력 조절실 · 저장 용량 2칸 · 리프트, 방벽, 배관 각 1칸";
    [SerializeField] private Transform compressor, cabin, fan, rotor, cooler, span;
    [SerializeField] private GameObject fanDoor, exitDoor, thermalLock, rampGate, lowerGates, upperGates, spanGates;
    [SerializeField] private GameObject liftLamp, wallLamp, pipeLamp, fullLamp, flowLamp;
    [SerializeField] private TextMesh gauge, upperGauge;
    private bool charging, charged, lift, wall, pipe, spinning, stable;
    private float fillTime, fanTime, residual, motion, extension;
    private WorkshopPlayer rider;
    private int Free => (charged ? 2 : 0) - (lift ? 1 : 0) - (wall ? 1 : 0) - (pipe ? 1 : 0);
    internal bool Moving { get; private set; }
    internal bool Riding => Moving && rider != null;
    internal bool Ready => stable && wall && pipe && !lift && !Moving;
    private string Distribution => !charged ? "저장 압력 없음" :
        $"여유 {Free}   리프트 {(lift ? 1 : 0)}   방벽 {(wall ? 1 : 0)}   배관 {(pipe ? 1 : 0)}";
    internal string Status => charging ? $"압축 중  {Mathf.FloorToInt(100 * fillTime / Fill)}%" :
        spinning ? fanTime >= Chill ? "냉각 완료" : "냉각 팬 가동 중" :
        residual > 0 ? $"잔류 냉각  {Mathf.CeilToInt(residual)}초" :
        stable ? "냉각수 순환 안정" : charged ? "저장 압력 2칸" : "압축기 정지";
    internal string Allocation => Distribution;

    internal void Restore(bool complete)
    {
        Moving = charging = spinning = lift = false;
        rider = null;
        charged = wall = pipe = stable = complete;
        motion = fillTime = fanTime = residual = 0;
        extension = complete ? 1 : 0;
        PositionSpan();
        PositionLift(0);
        Refresh();
    }

    private void PositionLift(float fraction)
    {
        cabin.position = new Vector3(0, Low + fraction * Rise, 850);
        if (rider) rider.RideTo(cabin.position.y);
    }

    private void Refresh()
    {
        fanDoor.SetActive(!wall);
        exitDoor.SetActive(!wall);
        thermalLock.SetActive(!stable);
        rampGate.SetActive(!stable || lift || Moving);
        lowerGates.SetActive(Moving || lift);
        upperGates.SetActive(Moving || !lift);
        spanGates.SetActive(!pipe || extension < 1);
        liftLamp.SetActive(lift);
        wallLamp.SetActive(wall);
        pipeLamp.SetActive(pipe);
        fullLamp.SetActive(charged);
        flowLamp.SetActive(stable);
        gauge.text = upperGauge.text = Distribution;
    }

    private void PositionSpan()
    {
        span.position = new Vector3(0, Low + Mathf.SmoothStep(-1, Rise, extension), 837);
        spanGates.SetActive(!pipe || extension < 1);
    }

    internal void Tick(float dt)
    {
        if (extension != (pipe ? 1 : 0))
        {
            extension = Mathf.MoveTowards(extension, pipe ? 1 : 0, dt / 1.5f);
            PositionSpan();
        }
        if (charging)
        {
            fillTime += dt;
            if (fillTime >= Fill)
            {
                charging = false;
                charged = true;
                Refresh();
            }
        }
        if (spinning)
        {
            fanTime += dt;
            rotor.Rotate(Vector3.forward, 320 * dt);
        }
        else residual = Mathf.Max(0, residual - dt);
        if (!Moving) return;
        motion = Mathf.Min(1, motion + dt / RideTime);
        PositionLift(Mathf.SmoothStep(0, 1, lift ? motion : 1 - motion));
        if (motion < 1) return;
        rider = null;
        Moving = false;
        Refresh();
    }

    private void MoveLift(WorkshopPlayer passenger)
    {
        lift = !lift;
        rider = passenger;
        motion = 0;
        Moving = true;
        Refresh();
    }

    internal (bool accepted, string message) Use(Action action, WorkshopPlayer player, WorkshopCell cell, Transform hand)
    {
        if (Moving) return (false, "리프트 이동 중");
        var holder = cell.transform.parent;
        if (action == Action.PressureCompressor)
        {
            if (charging) return (false, "압축 중 · 소켓 잠김");
            if (holder == compressor)
            {
                cell.Attach(hand);
                return (true, "전원 분리 · 압력 유지");
            }
            if (charged) return (false, "저장 탱크 충전 완료 · 총 2칸");
            if (holder != hand) return (false, "전력 셀 없음");
            cell.Attach(compressor);
            charging = true;
            return (true, "압축기 가동");
        }
        if (!charged) return (false, "저장 압력 없음");
        if (action == Action.PressureLift || action == Action.PressureWall || action == Action.PressurePipe)
        {
            bool active = action == Action.PressureLift ? lift : action == Action.PressureWall ? wall : pipe;
            if (!active && Free == 0) return (false, "여유 압력 없음 · 사용 중인 밸브에서 회수 가능");
            if (action == Action.PressureLift)
            {
                var offset = player.transform.position - cabin.position;
                if (Mathf.Abs(offset.x) > 2.55f || Mathf.Abs(offset.z) > 2.55f || Mathf.Abs(offset.y) > .35f)
                    return (false, "리프트 탑승 감지 안 됨");
                if (holder != hand) return (false, "탑승 전 셀 회수 필요");
                MoveLift(player);
                return (true, lift ? "리프트 상승" : "리프트 하강");
            }
            if (action == Action.PressureWall)
            {
                if (holder == fan) return (false, "팬 전원 연결 중 · 방벽 안전 잠금");
                wall = !wall;
            }
            else
            {
                if (stable) return (false, "순환 압력 고정");
                pipe = !pipe;
            }
            Refresh();
            return (true, active ? "압력 1칸 회수" : "압력 1칸 공급");
        }
        switch (action)
        {
            case Action.PressureFan:
                if (holder == fan)
                {
                    residual = fanTime >= Chill ? Hold : 0;
                    spinning = false;
                    cell.Attach(hand);
                    return (true, residual > 0 ? "팬 전원 분리" : "냉각 미완료");
                }
                if (!wall || stable || holder != hand) return (false, "팬 대기");
                cell.Attach(fan);
                spinning = true;
                residual = fanTime = 0;
                return (true, "냉각 팬 가동");
            case Action.PressureCooler:
                if (holder == cooler)
                {
                    cell.Attach(hand);
                    return (true, "셀 회수 · 냉각수 압력 유지");
                }
                if (stable) return (false, "순환 안정");
                if (!pipe || holder != hand || residual <= 0)
                    return (false, "순환기 정지 · 배관 압력과 잔류 냉각 필요");
                cell.Attach(cooler);
                residual = 0;
                stable = true;
                Refresh();
                return (true, "순환 안정 · 하층 과열 차단 해제");
            case Action.PressureReturn:
                if (!stable || holder != hand) return (false, "순환 안정 및 셀 회수 대기");
                if (!lift) return (false, "리프트 하층 정차");
                MoveLift(null);
                return (true, "빈 리프트 하강 · 복귀 경사로 개방");
            default:
                return (false, "장치 대기");
        }
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(fanDoor, exitDoor, thermalLock, rampGate, lowerGates, upperGates, spanGates);
        room.Follow(cabin, span, rotor);
    }
}
