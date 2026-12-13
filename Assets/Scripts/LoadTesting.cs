using System;
using UnityEngine;

public sealed class LoadTesting : MonoBehaviour
{
    [Flags]
    private enum Feed { None = 0, Access = 1, Exhaust = 2, Transfer = 4 }

    public const int Capacity = 5;
    public const int AccessLoad = 2;
    public const int ExhaustLoad = 3;
    public const int TransferLoad = 4;

    [SerializeField] private Transform socket;
    [SerializeField] private GameObject accessDoor;
    [SerializeField] private GameObject transferDoor;
    [SerializeField] private GameObject returnGate;
    [SerializeField] private GameObject exitGate;
    [SerializeField] private GameObject accessLamp;
    [SerializeField] private GameObject exhaustLamp;
    [SerializeField] private GameObject transferLamp;
    [SerializeField] private GameObject returnLamp;
    [SerializeField] private Transform returnSocket;
    [SerializeField] private GameObject rearTransferDoor;
    [SerializeField] private GameObject returnAlcoveDoor;
    [SerializeField] private GameObject returnAlcoveLamp;

    private Feed feeds;
    private bool purged;
    private bool returnArmed;

    internal bool TransferApproved { get; private set; }
    internal bool ReturnVerified { get; private set; }

    internal (bool accepted, string message) Use(WorkshopDevice.Action action, WorkshopCell cell, Transform hand)
    {
        string message;
        switch (action)
        {
            case WorkshopDevice.Action.LoadSocket:
                if (cell.transform.parent == socket)
                {
                    cell.Attach(hand);
                    feeds = Feed.None;
                    message = purged ? "셀을 회수했습니다. 열린 서쪽 통로로 이동하세요."
                        : "셀을 회수해 부하 시험반의 전원이 꺼졌습니다.";
                }
                else if (cell.transform.parent == hand)
                {
                    cell.Attach(socket);
                    message = $"부하 시험반이 켜졌습니다. 최대 {Capacity} kW까지 쓸 수 있습니다.";
                }
                else
                    return (false, "부하 시험반에 셀을 가져오세요.");
                break;
            case WorkshopDevice.Action.LoadAccess:
                return Toggle(Feed.Access, cell);
            case WorkshopDevice.Action.LoadExhaust:
                return Toggle(Feed.Exhaust, cell);
            case WorkshopDevice.Action.LoadTransfer:
                return Toggle(Feed.Transfer, cell);
            case WorkshopDevice.Action.LoadPurge:
                if (!IsOn(Feed.Access | Feed.Exhaust))
                    return (false, "배기실 출입문과 배기 장치에 모두 전력이 필요합니다.");
                purged = true;
                message = "배기 완료. 서쪽 통로가 열렸습니다. 이제 반출 승인을 받을 수 있습니다.";
                break;
            case WorkshopDevice.Action.LoadClearance:
                if (!IsOn(Feed.Transfer))
                    return (false, "반출 승인을 받으려면 반출실 출입문에 전력을 공급하세요.");
                if (!purged)
                    return (false, "서쪽 배기실에서 먼저 배기를 확인하세요.");
                TransferApproved = true;
                message = "반출 승인 완료. 셀을 회수해 서쪽 통로 끝의 북쪽 소켓으로 가져가세요.";
                break;
            case WorkshopDevice.Action.ReturnSocket:
                if (cell.transform.parent == returnSocket)
                {
                    cell.Attach(hand);
                    message = ReturnVerified ? "셀을 회수했습니다. 최종 셔터가 열려 있습니다."
                        : "셀을 회수했습니다. 복귀 회로를 점검하려면 다시 꽂으세요.";
                }
                else if (cell.transform.parent == hand)
                {
                    cell.Attach(returnSocket);
                    message = returnArmed ? "복귀 회로에 전력이 들어왔습니다. 서쪽 통로의 점검실로 가세요."
                        : "반출실 뒷문이 열렸습니다. 이쪽에서 반출실로 들어가세요.";
                }
                else
                    return (false, "북쪽 소켓에 셀을 가져오세요.");
                break;
            case WorkshopDevice.Action.ReturnArm:
                if (cell.transform.parent != returnSocket)
                    return (false, "먼저 북쪽 소켓에 셀을 꽂으세요.");
                returnArmed = true;
                message = "복귀 회로를 연결했습니다. 서쪽 통로 중간의 점검실이 열렸습니다.";
                break;
            case WorkshopDevice.Action.ReturnVerify:
                if (!returnArmed || cell.transform.parent != returnSocket)
                    return (false, "전원을 켜고 복귀 회로를 연결한 뒤 점검하세요.");
                ReturnVerified = true;
                message = "복귀 회로 점검 완료. 북쪽 소켓에서 셀을 회수해 최종 셔터로 가세요.";
                break;
            default:
                return (false, string.Empty);
        }

        Apply(cell);
        return (true, message);
    }

    internal void Restore(WorkshopCell cell, bool transferApproved, bool completed)
    {
        feeds = Feed.None;
        purged = TransferApproved = transferApproved;
        returnArmed = ReturnVerified = completed;
        Apply(cell);
    }

    private (bool accepted, string message) Toggle(Feed circuit, WorkshopCell cell)
    {
        if (cell.transform.parent != socket)
            return (false, "부하 시험반에 셀부터 꽂으세요.");

        Feed next = feeds ^ circuit;
        int requested = Demand(next);
        if (requested > Capacity)
            return (false, $"전력 부족. {requested} kW가 필요하지만 한도는 {Capacity} kW입니다. 다른 회로를 먼저 끄세요.");

        feeds = next;
        Apply(cell);
        return (true, $"사용 전력  {requested} / {Capacity} kW");
    }

    private static int Demand(Feed selected) =>
        ((selected & Feed.Access) != 0 ? AccessLoad : 0) +
        ((selected & Feed.Exhaust) != 0 ? ExhaustLoad : 0) +
        ((selected & Feed.Transfer) != 0 ? TransferLoad : 0);

    private bool IsOn(Feed circuit) => (feeds & circuit) == circuit;

    private void Apply(WorkshopCell cell)
    {
        accessLamp.SetActive(IsOn(Feed.Access));
        exhaustLamp.SetActive(IsOn(Feed.Exhaust));
        transferLamp.SetActive(IsOn(Feed.Transfer));
        accessDoor.SetActive(!IsOn(Feed.Access));
        transferDoor.SetActive(!IsOn(Feed.Transfer));
        returnGate.SetActive(!purged);
        returnLamp.SetActive(purged);
        bool returnPowered = cell.transform.parent == returnSocket;
        rearTransferDoor.SetActive(!returnPowered);
        returnAlcoveDoor.SetActive(!returnPowered || !returnArmed);
        returnAlcoveLamp.SetActive(returnPowered && returnArmed);
        exitGate.SetActive(!ReturnVerified);
    }
}
