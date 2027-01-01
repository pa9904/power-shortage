using UnityEngine;

public sealed class LogisticsRail : MonoBehaviour
{
    private enum Dock { Loading, Inspection, Delivery }

    [SerializeField] private Transform shuttle;
    [SerializeField] private Transform socket;
    [SerializeField] private Transform loading;
    [SerializeField] private Transform inspection;
    [SerializeField] private Transform delivery;
    [SerializeField] private GameObject inspectionLamp;

    [SerializeField] private GameObject inspectionBridge;
    [SerializeField] private GameObject deliveryBridge;
    [SerializeField] private GameObject inspectionBarrier;
    [SerializeField] private GameObject deliveryBarrier;
    [SerializeField] private TextMesh readout;
    [SerializeField] private Transform headA;
    [SerializeField] private Transform headB;

    // Five positions on each dial. Internally the first position is zero.
    public const int Positions = 5;
    public const int TargetA = 1, TargetB = 3;
    private int a, b;
    private Dock dock;
    private Dock destination;
    private bool inTransit;

    internal bool Inspected { get; private set; }

    private void Update()
    {
        if (!inTransit)
            return;
        var target = Stop(destination).position;
        shuttle.position = Vector3.MoveTowards(shuttle.position, target, 4.6f * Time.deltaTime);
        if (shuttle.position != target)
            return;
        dock = destination;
        inTransit = false;
        Refresh();
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (inTransit)
            return (false, "셔틀이 멈출 때까지 기다리세요.");
        if (action == WorkshopDevice.Action.LogisticsLoad)
        {
            if (dock != Dock.Loading || cell.transform.parent != hand)
                return (false, "적재대에 있는 셔틀로 셀을 가져오세요.");
            cell.Attach(socket);
            return (true, "오른쪽 경사로 위에서 셔틀을 호출하면 검사교가 펼쳐집니다.");
        }
        if (cell.transform.parent != socket)
            return (false, "셔틀에 셀을 실으세요.");

        switch (action)
        {
            case WorkshopDevice.Action.LogisticsSend:
                if (dock == Dock.Delivery)
                    return Dispatch(Dock.Inspection, "셔틀을 검사대로 다시 부릅니다.");
                return Dispatch(Dock.Delivery, Inspected ? "인도교가 펼쳐지면 건너가 경사로를 내려가세요."
                    : "검사 전 발송했습니다. 같은 버튼으로 셔틀을 다시 부를 수 있습니다.");
            case WorkshopDevice.Action.LogisticsRecall:
                return Dispatch(Dock.Inspection, "셔틀이 검사대로 이동합니다.");
            case WorkshopDevice.Action.ScanTogether:
            case WorkshopDevice.Action.ScanOpposite:
                if (dock != Dock.Inspection)
                    return (false, "발송 버튼으로 셔틀을 검사대에 다시 부르세요.");
                if (Inspected)
                    return (false, "검사가 끝나 감지기가 고정됐습니다.");
                a = (a + 1) % Positions;
                b = (b + (action == WorkshopDevice.Action.ScanTogether ? 1 : Positions - 1)) % Positions;
                Refresh();
                return (true, a == TargetA && b == TargetB ? "두 감지기가 일치합니다. 검사 버튼을 누르세요."
                    : $"현재 A {a + 1} · B {b + 1}    목표 A {TargetA + 1} · B {TargetB + 1}    5 다음은 1입니다.");
            case WorkshopDevice.Action.LogisticsInspect:
                if (dock != Dock.Inspection)
                    return (false, "검사하려면 셔틀을 이곳으로 부르세요.");
                if (a != TargetA || b != TargetB)
                    return (false, "두 감지기를 노란 표식에 맞추세요. 5 다음은 1입니다.");
                Inspected = true;
                Refresh();
                return (true, "검사 완료. 셔틀을 인도대로 보내세요.");
            case WorkshopDevice.Action.LogisticsReceive:
                if (dock != Dock.Delivery)
                    return (false, "먼저 셔틀을 인도대로 보내세요.");
                if (!Inspected)
                    return (false, "미검사 셀입니다. 위층 다리를 건너 발송 버튼으로 다시 호출하세요.");
                cell.Attach(hand);
                return (true, "검사를 마친 셀을 회수했습니다. 출구 단말로 가져가세요.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(bool completed)
    {
        inTransit = false;
        dock = destination = completed ? Dock.Delivery : Dock.Loading;
        shuttle.position = Stop(dock).position;
        Inspected = completed;
        a = completed ? TargetA : 0;
        b = completed ? TargetB : 0;
        Refresh();
    }

    private void Refresh()
    {
        bool scanning = !inTransit && dock == Dock.Inspection;
        bool receiving = !inTransit && dock == Dock.Delivery;
        inspectionBridge.SetActive(scanning);
        inspectionBarrier.SetActive(!scanning);
        deliveryBridge.SetActive(receiving);
        deliveryBarrier.SetActive(!receiving);
        inspectionLamp.SetActive(Inspected);
        headA.localPosition = Vector3.right * (a - 2) * .72f;
        headB.localPosition = Vector3.right * (b - 2) * .72f;
        readout.text = Inspected ? "검사 완료" : $"A {a + 1}   B {b + 1}    /    목표  A {TargetA + 1}   B {TargetB + 1}";
    }

    private (bool accepted, string message) Dispatch(Dock next, string message)
    {
        if (dock == next)
            return (false, "셔틀이 이미 해당 위치에 있습니다.");
        destination = next;
        inTransit = true;
        Refresh();
        return (true, message);
    }

    private Transform Stop(Dock position) => position switch
    {
        Dock.Inspection => inspection,
        Dock.Delivery => delivery,
        _ => loading
    };

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(inspectionBarrier, deliveryBarrier);
        room.Deck(inspectionBridge, deliveryBridge);
        room.Follow(shuttle);
    }
}
