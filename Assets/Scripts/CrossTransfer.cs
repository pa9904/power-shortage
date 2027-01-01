using UnityEngine;

public sealed class CrossTransfer : MonoBehaviour
{
    internal const string Hint = "셀이 없는 두 정거장만 연결됩니다. 양쪽 검수대에서 맞은편 셀을 확인하세요.";

    [SerializeField] private Transform tray;
    [SerializeField] private Transform hub;
    [SerializeField] private Transform west;
    [SerializeField] private Transform east;
    [SerializeField] private Transform receiver;
    [SerializeField] private GameObject westBridge;
    [SerializeField] private GameObject eastBridge;
    [SerializeField] private GameObject link;
    [SerializeField] private GameObject outbound;
    [SerializeField] private GameObject westLamp;
    [SerializeField] private GameObject eastLamp;

    [SerializeField] private ExchangeDeck deck;
    [SerializeField] private GameObject upperGate;
    [SerializeField] private GameObject descentGate;

    private bool UpperPowered => westChecked && eastChecked && dock == hub && target == null;
    private Transform dock;
    private Transform target;
    private bool westChecked;
    private bool eastChecked;
    internal bool Collected { get; private set; }

    internal void Restore(bool complete)
    {
        target = null;
        deck.Restore(complete);
        westChecked = eastChecked = Collected = complete;
        dock = complete ? receiver : null;
        tray.position = complete ? receiver.position : hub.position;
        Apply();
    }

    private void Update()
    {
        if (target == null)
            return;
        tray.position = Vector3.MoveTowards(tray.position, target.position, 5f * Time.deltaTime);
        if (tray.position != target.position)
            return;
        dock = target;
        target = null;
        Apply();
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        if (target != null)
            return (false, "셀을 이송하고 있습니다. 정차 후 다리가 연결됩니다.");
        if (dock == receiver)
        {
            if (action != WorkshopDevice.Action.CrossCollect || Collected)
                return (false, Collected ? "회수한 셀을 출구 단말로 가져가세요." : "출고대에 셀이 도착했습니다.");
            cell.Attach(hand);
            Collected = true;
            return (true, "셀을 회수했습니다. 출구 단말로 이동하세요.");
        }

        if (ExchangeDeck.Handles(action))
        {
            if (!UpperPowered) return (false, "양쪽 검수를 마치고 셀을 입구로 돌려보내세요.");
            return deck.Use(action);
        }

        switch (action)
        {
            case WorkshopDevice.Action.CrossWest:
            case WorkshopDevice.Action.CrossEast:
                if (dock != null || cell.transform.parent != hand)
                    return (false, "이미 발송했습니다. 연결된 다리를 건너 검수대에서 이송하세요.");
                cell.Attach(tray);
                return Move(action == WorkshopDevice.Action.CrossWest ? west : east);
            case WorkshopDevice.Action.CrossSwapWest:
                return Move(dock == east ? hub : east);
            case WorkshopDevice.Action.CrossSwapEast:
                return Move(dock == west ? hub : west);
            case WorkshopDevice.Action.CrossCheckWest:
                if (dock != east)
                    return (false, "서쪽 검수대는 동쪽에 있는 셀만 읽을 수 있습니다.");
                westChecked = true;
                break;
            case WorkshopDevice.Action.CrossCheckEast:
                if (dock != west)
                    return (false, "동쪽 검수대는 서쪽에 있는 셀만 읽을 수 있습니다.");
                eastChecked = true;
                break;
            case WorkshopDevice.Action.CrossDispatch:
                if (!westChecked || !eastChecked)
                    return (false, "양쪽 검수대의 녹색 등이 모두 켜져야 출고할 수 있습니다.");
                if (dock != hub)
                    return (false, "출고 선로는 입구에서 시작합니다. 셀을 입구로 돌려보내세요.");
                if (!deck.Locked) return (false, "위층 발판을 먼저 연결하세요.");
                return Move(receiver);
            default:
                return (false, "출고를 먼저 마치세요.");
        }

        Apply();
        if (westChecked && eastChecked)
            return (true, "양쪽 검수 완료. 셀을 입구로 돌려보내면 서쪽 경사로가 열립니다.");
        return (true, "검수 완료. 셀을 입구로 보내면 두 검수대가 연결됩니다.");
    }

    private (bool accepted, string message) Move(Transform next)
    {
        target = next;
        Apply();
        if (next == receiver)
            return (true, "출고 중입니다. 셀이 도착하면 옆 경사로를 내려가 출고대로 건너가세요.");
        if (next == hub && westChecked && eastChecked)
            return (true, "입구로 이송 중입니다. 정차하면 서쪽 경사로를 올라가 두 색의 발판을 맞바꾸세요.");
        if (next == hub)
            return (true, "입구로 이송합니다. 서쪽과 동쪽 검수대가 연결됩니다.");
        return (true, next == west ? "서쪽으로 이송합니다. 동쪽 다리가 연결됩니다."
            : "동쪽으로 이송합니다. 서쪽 다리가 연결됩니다.");
    }

    private void Apply()
    {
        bool stopped = target == null;
        upperGate.SetActive(!UpperPowered && dock != receiver && target != receiver);
        descentGate.SetActive(dock != receiver);
        westBridge.SetActive(stopped && dock == east);
        eastBridge.SetActive(stopped && dock == west);
        link.SetActive(stopped && (dock == hub || dock == receiver));
        outbound.SetActive(stopped && dock == receiver);
        westLamp.SetActive(westChecked);
        eastLamp.SetActive(eastChecked);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(upperGate, descentGate);
        room.Deck(westBridge, eastBridge, link, outbound);
        room.Follow(tray);
        deck.BindMotion(room);
    }
}
