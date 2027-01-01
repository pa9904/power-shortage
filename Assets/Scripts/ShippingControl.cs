using UnityEngine;

public sealed class ShippingControl : MonoBehaviour
{
    internal const string Hint = "출하 제어실에 도착했습니다. 셀 하나로 교량과 셔틀에 전력을 나눠 주세요.";
    [SerializeField] private Transform tray;
    [SerializeField] private Transform mount;
    [SerializeField] private Transform loading;
    [SerializeField] private Transform middle;
    [SerializeField] private Transform delivery;
    [SerializeField] private GameObject bridge;
    [SerializeField] private GameObject gate;
    [SerializeField] private GameObject bridgeLight;
    [SerializeField] private GameObject lockLight;
    [SerializeField] private GameObject railLight;
    [SerializeField] private GameObject latchLight;

    [SerializeField] private ShippingHydraulics hydraulics;
    [SerializeField] private GameObject descentGate;
    private int phase;
    private Transform dock;
    private Transform target;
    private bool bridgeOn;
    private bool lockOn;
    private bool railOn;
    private bool latched;
    private bool inspected;
    internal bool Collected { get; private set; }

    internal void Restore(bool completed)
    {
        target = null;
        hydraulics.Restore(completed);
        dock = completed ? delivery : loading;
        tray.position = dock.position;
        bridgeOn = lockOn = railOn = false;
        latched = inspected = Collected = completed;
        Apply();
    }

    private void Update()
    {
        if (target == null)
            return;
        Vector3 stop = target.position;
        if (target == delivery && phase < 2)
            stop = (phase == 0 ? middle : delivery).position + Vector3.up * ShippingHydraulics.TrackHeight;
        tray.position = Vector3.MoveTowards(tray.position, stop, 5.5f * Time.deltaTime);
        if (tray.position != stop)
            return;
        if (target == delivery && phase < 2)
        {
            phase++;
            return;
        }
        dock = target;
        target = null;
        Apply();
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (target != null)
            return (false, "셔틀이 멈춘 뒤 조작하세요.");
        if (Collected)
            return (false, "셀을 회수했습니다. 출구 단말로 가세요.");
        if (action == WorkshopDevice.Action.ShipSocket)
        {
            if (dock != loading)
                return (false, "반송 버튼으로 셔틀을 먼저 불러 주세요.");
            if (cell.transform.parent == mount)
            {
                cell.Attach(hand);
                bridgeOn = lockOn = railOn = false;
                Apply();
                return (true, "셀을 회수했습니다. 전원이 꺼졌습니다.");
            }
            if (cell.transform.parent != hand)
                return (false, "셀을 가져오세요.");
            cell.Attach(mount);
            return (true, "셀을 장착했습니다. 세 회로에 최대 5 kW를 배분할 수 있습니다.");
        }
        if (cell.transform.parent != mount)
            return (false, "입구 셔틀에 셀을 먼저 꽂으세요.");

        if (hydraulics.Moving)
            return (false, "물 이송이 끝날 때까지 기다리세요.");
        if (ShippingHydraulics.Handles(action))
        {
            if (!inspected || dock != middle || !railOn)
                return (false, "셔틀을 중앙에 보내 출하 검사를 마치세요.");
            return hydraulics.Use(action);
        }

        switch (action)
        {
            case WorkshopDevice.Action.ShipBridge:
            case WorkshopDevice.Action.ShipLockPower:
            case WorkshopDevice.Action.ShipRail:
                if (dock != loading)
                    return (false, "셔틀을 반송한 뒤 전력을 조정하세요.");
                bool nextBridge = bridgeOn ^ (action == WorkshopDevice.Action.ShipBridge);
                bool nextLock = lockOn ^ (action == WorkshopDevice.Action.ShipLockPower);
                bool nextRail = railOn ^ (action == WorkshopDevice.Action.ShipRail);
                int load = (nextBridge ? 3 : 0) + (nextLock ? 2 : 0) + (nextRail ? 4 : 0);
                if (load > 5)
                    return (false, $"필요 전력 {load} kW가 한도 5 kW를 넘습니다. 다른 회로를 끄세요.");
                bridgeOn = nextBridge;
                lockOn = nextLock;
                railOn = nextRail;
                Apply();
                return (true, $"사용 전력  {load} / 5 kW");
            case WorkshopDevice.Action.ShipLock:
                if (latched)
                    return (false, "교량이 이미 고정되어 있습니다.");
                if (!bridgeOn || !lockOn)
                    return (false, "교량과 고정 장치에 동시에 전력이 필요합니다.");
                latched = true;
                Apply();
                return (true, "교량 고정 완료. 전력을 끊어도 이 길로 건널 수 있습니다.");
            case WorkshopDevice.Action.ShipSend:
                if (!railOn || dock != loading)
                    return (false, "셔틀을 입구에 놓고 선로에 전력을 공급하세요.");
                target = middle;
                return (true, "셔틀이 중앙으로 출발합니다. 서쪽 교량이 접혀 있다면 반송하세요.");
            case WorkshopDevice.Action.ShipRecall:
                if (dock != middle)
                    return (false, "중앙에 정차한 셔틀만 반송할 수 있습니다.");
                target = loading;
                return (true, "셔틀을 입구로 반송합니다.");
            case WorkshopDevice.Action.ShipInspect:
                if (dock != middle || !latched)
                    return (false, "교량을 고정하고 중앙에 셔틀을 정차시키세요.");
                inspected = true;
                Apply();
                return (true, "검사 완료. 동쪽 경사로로 올라가 남은 1 kW로 수조를 조절하세요.");
            case WorkshopDevice.Action.ShipForward:
                if (!inspected || dock != middle)
                    return (false, "중앙 셔틀의 출하 검사를 먼저 마치세요.");
                if (!hydraulics.Aligned)
                    return (false, "A와 B에 각각 4 L를 채워 고가 선로를 맞추세요.");
                phase = 0;
                target = delivery;
                return (true, "셔틀이 도착하면 수조 뒤 하행로를 따라가 셀을 회수하세요.");
            case WorkshopDevice.Action.ShipCollect:
                if (dock != delivery || !inspected)
                    return (false, "검사대에서 셔틀을 출하한 뒤 회수하세요.");
                cell.Attach(hand);
                railOn = false;
                Collected = true;
                Apply();
                return (true, "셀을 회수했습니다. 출구 단말로 가세요.");
            default:
                return (false, string.Empty);
        }
    }

    private void Apply()
    {
        bridge.SetActive(bridgeOn || latched);
        bridgeLight.SetActive(bridgeOn);
        lockLight.SetActive(lockOn);
        railLight.SetActive(railOn);
        latchLight.SetActive(latched);
        gate.SetActive(!inspected);
        descentGate.SetActive(dock != delivery);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(gate, descentGate);
        room.Deck(bridge);
        room.Follow(tray);
        hydraulics.BindMotion(room);
    }
}
