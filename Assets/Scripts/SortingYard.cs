using UnityEngine;

public sealed class SortingYard : MonoBehaviour
{
    [SerializeField] private Transform carrier;
    [SerializeField] private Transform origin;
    [SerializeField] private Transform west;
    [SerializeField] private Transform east;
    [SerializeField] private GameObject westBridge;
    [SerializeField] private GameObject eastBridge;
    [SerializeField] private GameObject crossing;
    [SerializeField] private GameObject exitGate;

    [SerializeField] private SortingCrane crane;
    [SerializeField] private GameObject rampGate;

    private void OnEnable() => crane.Balanced += Apply;
    private void OnDisable() => crane.Balanced -= Apply;

    private Transform dock;
    private Transform target;
    private WorkshopCell returningCell;
    private Transform returnHand;
    private bool linked;
    internal bool Released { get; private set; }

    private void Update()
    {
        if (target == null)
            return;
        carrier.position = Vector3.MoveTowards(carrier.position, target.position, 6 * Time.deltaTime);
        if (carrier.position != target.position)
            return;
        dock = target;
        target = null;
        if (dock == origin)
        {
            returningCell.Attach(returnHand);
            returningCell = null;
            returnHand = null;
        }
        Apply();
    }

    internal void Restore(bool complete)
    {
        target = null;
        returningCell = null;
        returnHand = null;
        linked = Released = complete;
        crane.Restore(complete);
        dock = complete ? east : origin;
        carrier.position = dock.position;
        Apply();
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (target != null)
            return (false, "운반대가 멈출 때까지 기다리세요.");
        if (Released)
            return (false, "출고가 끝났습니다. 셀을 들고 출구 단말로 가세요.");
        if (action >= WorkshopDevice.Action.CraneWest && action <= WorkshopDevice.Action.CraneEast)
        {
            if (!linked || dock != west)
                return (false, "서쪽에 셀을 보내야 크레인이 작동합니다.");
            return crane.Select((int)action - (int)WorkshopDevice.Action.CraneWest);
        }
        switch (action)
        {
            case WorkshopDevice.Action.SortWest:
            case WorkshopDevice.Action.SortEast:
                if (dock != origin || cell.transform.parent != hand)
                    return (false, "가운데 반송 버튼으로 셀을 다시 부르세요.");
                cell.Attach(carrier);
                target = action == WorkshopDevice.Action.SortWest ? west : east;
                if (linked && crane.Ready && target == west)
                    return (true, "출고대는 동쪽입니다. 반송 후 동쪽으로 다시 보내세요.");
                if (linked)
                    return (true, crane.Ready ? "서쪽 고정교를 건너 연결교로 가세요."
                        : "서쪽 다리는 고정됐습니다. 크레인 전원은 서쪽 셀에서 옵니다.");
                return (true, target == west ? "서쪽으로 발송합니다. 도착하면 서쪽 다리가 펼쳐집니다."
                    : "동쪽으로 발송합니다. 도착하면 동쪽 다리가 펼쳐집니다.");
            case WorkshopDevice.Action.SortRecall:
                if (dock == origin)
                    return (false, "반송할 셀이 없습니다.");
                if (crane.Moving)
                    return (false, "크레인이 화물을 내려놓을 때까지 기다리세요.");
                crane.CancelSelection();
                returningCell = cell;
                returnHand = hand;
                target = origin;
                dock = null;
                Apply();
                return (true, "셀을 반송합니다. 도착하면 자동으로 회수합니다.");
            case WorkshopDevice.Action.SortLink:
                if (linked)
                    return (false, crane.Ready ? "입구에서 셀을 반송하고 동쪽으로 보내세요." : "서쪽 다리는 고정됐습니다. 위층에서 동쪽 적재대를 채우세요.");
                if (dock != west)
                    return (false, "서쪽에 셀이 있어야 다리를 고정할 수 있습니다.");
                linked = true;
                Apply();
                return (true, "서쪽 다리를 고정했습니다. 옆 경사로를 올라가 화물 세 개를 동쪽에 쌓으세요.");
            case WorkshopDevice.Action.SortRelease:
                if (!linked)
                    return (false, "서쪽 연결기를 먼저 고정하세요. 입구에서 셀을 반송할 수 있습니다.");
                if (!crane.Ready)
                    return (false, "상층 크레인으로 동쪽 적재대를 채우세요.");
                if (dock != east)
                    return (false, "동쪽에 셀이 없습니다. 입구에서 반송한 뒤 동쪽으로 보내세요.");
                cell.Attach(hand);
                Released = true;
                Apply();
                return (true, "셀을 회수했습니다. 열린 출구로 이동하세요.");
            default:
                return (false, string.Empty);
        }
    }

    private void Apply()
    {
        westBridge.SetActive(linked || dock == west);
        eastBridge.SetActive(!linked && dock == east);
        rampGate.SetActive(!linked);
        crossing.SetActive(crane.Ready);
        exitGate.SetActive(!Released);
    }
}
