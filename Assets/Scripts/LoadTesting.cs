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
                    message = purged ? "Cell recovered. Carry it through the released west passage."
                        : "Cell recovered. The load board is off.";
                }
                else if (cell.transform.parent == hand)
                {
                    cell.Attach(socket);
                    message = $"Load board powered. Switch circuits here. Capacity: {Capacity} kW.";
                }
                else
                    return (false, "Bring the cell to the load board.");
                break;
            case WorkshopDevice.Action.LoadAccess:
                return Toggle(Feed.Access, cell);
            case WorkshopDevice.Action.LoadExhaust:
                return Toggle(Feed.Exhaust, cell);
            case WorkshopDevice.Action.LoadTransfer:
                return Toggle(Feed.Transfer, cell);
            case WorkshopDevice.Action.LoadPurge:
                if (!IsOn(Feed.Access | Feed.Exhaust))
                    return (false, "Purge requires both PURGE ACCESS and EXHAUST.");
                purged = true;
                message = "Purge complete. West passage released. The transfer bay can now verify clearance.";
                break;
            case WorkshopDevice.Action.LoadClearance:
                if (!IsOn(Feed.Transfer))
                    return (false, "Power TRANSFER ACCESS to verify clearance.");
                if (!purged)
                    return (false, "Purge incomplete. Verify exhaust in the west purge bay first.");
                TransferApproved = true;
                message = "Transfer approved. Recover the cell and take the west passage to the north socket.";
                break;
            case WorkshopDevice.Action.ReturnSocket:
                if (cell.transform.parent == returnSocket)
                {
                    cell.Attach(hand);
                    message = ReturnVerified ? "Cell recovered. The final shutter is unlocked."
                        : "Cell recovered. Reconnect it to continue testing the return circuit.";
                }
                else if (cell.transform.parent == hand)
                {
                    cell.Attach(returnSocket);
                    message = returnArmed ? "Return circuit powered. Use the test alcove in the west passage."
                        : "Rear transfer door powered. Enter the transfer bay from this end.";
                }
                else
                    return (false, "Bring the cell to the north socket.");
                break;
            case WorkshopDevice.Action.ReturnArm:
                if (cell.transform.parent != returnSocket)
                    return (false, "Power the circuit at the north socket first.");
                returnArmed = true;
                message = "Return test enabled. The test alcove is open halfway down the west passage.";
                break;
            case WorkshopDevice.Action.ReturnVerify:
                if (!returnArmed || cell.transform.parent != returnSocket)
                    return (false, "Power and arm the return circuit before testing it.");
                ReturnVerified = true;
                message = "Return verified. Recover the cell from the north socket and use the final shutter.";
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
            return (false, "Power the load board with the cell first.");

        Feed next = feeds ^ circuit;
        int requested = Demand(next);
        if (requested > Capacity)
            return (false, $"Requested {requested} / {Capacity} kW. Switch off another circuit first.");

        feeds = next;
        Apply(cell);
        return (true, $"Load board: {requested} / {Capacity} kW in use.");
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
