using UnityEngine;
using Action = WorkshopDevice.Action;

// Both rooms use the same thermal cycle. Only the active room ticks.
public sealed class CoolingStation : MonoBehaviour
{
    [SerializeField] private Transform fanMount, pumpMount, rotor;
    [SerializeField] private GameObject pressureDoor;
    [SerializeField] private TextMesh gauge;
    [SerializeField] private MeshRenderer pipe;
    [SerializeField] private Material hot, cold, stable;

    // Intake only
    [SerializeField] private GameObject heatGate;
    // Reservoir only
    [SerializeField] private Transform water, valveMount;
    [SerializeField] private GameObject drainGate, returnGate;
    [SerializeField] private TextMesh route;

    private const float ChargeTime = 2f, DrainTime = 3f;
    private float charge, residual, drain;
    private bool spinning, draining, routed;
    private bool Reservoir => water != null;
    private float HoldTime => Reservoir ? 14 : 18;
    private bool Cold => spinning ? charge >= ChargeTime : residual > 0;
    internal bool Ready { get; private set; }
    internal string Status => Ready ? "순환 안정 · 압력 방벽 개방" :
        draining ? "배수 중" : spinning ? Cold ? "냉각 완료 · 팬 가동" : $"팬 가동  {Mathf.FloorToInt(100 * charge / ChargeTime)}%" :
        residual > 0 ? $"잔류 냉각  {Mathf.CeilToInt(residual)}초" : "과열";

    internal void Restore(bool complete)
    {
        spinning = draining = false;
        charge = residual = 0;
        Ready = routed = complete;
        drain = complete ? DrainTime : 0;
        if (heatGate) heatGate.SetActive(!complete);
        Refresh();
    }

    internal void Tick(float dt, float playerZ)
    {
        if (Ready) return;
        bool changing = spinning || draining || residual > 0;
        if (spinning)
        {
            charge = Mathf.Min(ChargeTime, charge + dt);
            rotor.Rotate(Vector3.forward, 320 * dt);
        }
        else residual = Mathf.Max(0, residual - dt);
        if (draining)
        {
            drain = Mathf.Min(DrainTime, drain + dt);
            draining = drain < DrainTime;
        }
        // When cooling expires inside the corridor, leave a safe return path.
        if (heatGate) heatGate.SetActive(!Cold && playerZ < heatGate.transform.position.z - 1);
        if (changing) Refresh();
    }

    private void Refresh()
    {
        pressureDoor.SetActive(!Ready);
        string label = Status;
        if (gauge.text != label) gauge.text = label;
        pipe.sharedMaterial = Ready ? stable : Cold ? cold : hot;
        if (!Reservoir)
        {
            if (Ready) heatGate.SetActive(false);
            return;
        }
        var p = water.position;
        p.y = Mathf.Lerp(3.55f, -.3f, drain / DrainTime);
        water.position = p;
        drainGate.SetActive(drain < DrainTime);
        returnGate.SetActive(!routed);
        string line = Ready ? "순환 중" : routed ? "복귀로 개방" : "복귀로 차단";
        if (route.text != line) route.text = line;
    }

    internal (bool accepted, string message) Use(Action action, WorkshopCell cell, Transform hand)
    {
        if (draining) return (false, "배수 펌프 작동 중");
        var holder = cell.transform.parent;
        switch (action)
        {
            case Action.CoolingFan:
                if (holder == fanMount)
                {
                    residual = Cold ? HoldTime : 0;
                    spinning = false;
                    charge = 0;
                    cell.Attach(hand);
                    Refresh();
                return (true, Cold ? "팬 전원 분리" : "팬 정지 · 냉각 미완료");
                }
                if (Ready || holder != hand) return (false, "팬 전원 연결 불가");
                cell.Attach(fanMount);
                spinning = true;
                return (true, "냉각 팬 가동");

            case Action.CoolingValve:
                if (!Reservoir) break;
                if (holder == valveMount)
                {
                    cell.Attach(hand);
                    return (true, "셀 회수 · 밸브 고정 유지");
                }
                if (routed) return (false, "순환 밸브 고정됨");
                if (holder != hand || !Cold || drain < DrainTime) return (false, "밸브 잠김 · 냉각과 전력 필요");
                cell.Attach(valveMount);
                routed = true;
                Refresh();
                return (true, "순환 밸브 고정 · 복귀로 개방");

            case Action.CoolingPump:
                if (holder == pumpMount)
                {
                    cell.Attach(hand);
                    return (true, Ready ? "셀 회수 · 압력 유지" : "셀 회수 · 배수 완료");
                }
                if (Ready || holder != hand) return (false, "펌프 전원 연결 불가");
                if (Reservoir && drain < DrainTime)
                {
                    cell.Attach(pumpMount);
                    draining = true;
                    return (true, "하부 수조 배수");
                }
                if (Reservoir && !routed) return (false, "순환 밸브 닫힘");
                if (!Cold) return (false, "과열 · 순환 펌프 정지");
                cell.Attach(pumpMount);
                Ready = true;
                Refresh();
                return (true, "냉각수 순환 안정 · 방벽 개방");
        }
        return (false, "장치 대기");
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(pressureDoor, heatGate, drainGate, returnGate);
        room.Follow(rotor, water);
    }
}
