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
            return (true, "셀을 실었습니다. 검사대로 이동하거나 셔틀을 발송하세요.");
        }
        if (cell.transform.parent != socket)
            return (false, "셔틀에 셀을 실으세요.");

        switch (action)
        {
            case WorkshopDevice.Action.LogisticsSend:
                return Dispatch(Dock.Delivery, "셔틀이 인도대로 이동합니다.");
            case WorkshopDevice.Action.LogisticsRecall:
                return Dispatch(Dock.Inspection, "셔틀이 검사대로 이동합니다.");
            case WorkshopDevice.Action.LogisticsInspect:
                if (dock != Dock.Inspection)
                    return (false, "검사하려면 셔틀을 이곳으로 부르세요.");
                Inspected = true;
                inspectionLamp.SetActive(true);
                return (true, "검사 완료. 셔틀을 인도대로 보내세요.");
            case WorkshopDevice.Action.LogisticsReceive:
                if (dock != Dock.Delivery)
                    return (false, "먼저 셔틀을 인도대로 보내세요.");
                if (!Inspected)
                    return (false, "미검사 셀은 꺼낼 수 없습니다. 검사대로 돌아가 셔틀을 다시 부르세요.");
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
        inspectionLamp.SetActive(completed);
    }

    private (bool accepted, string message) Dispatch(Dock next, string message)
    {
        if (dock == next)
            return (false, "셔틀이 이미 해당 위치에 있습니다.");
        destination = next;
        inTransit = true;
        return (true, message);
    }

    private Transform Stop(Dock position) => position switch
    {
        Dock.Inspection => inspection,
        Dock.Delivery => delivery,
        _ => loading
    };
}
