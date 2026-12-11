using UnityEngine;

public sealed class ServiceWing : MonoBehaviour
{
    [SerializeField] private Transform socket;
    [SerializeField] private GameObject serviceDoor;
    [SerializeField] private Transform bridge;
    [SerializeField] private GameObject inputLamp;
    [SerializeField] private GameObject serviceLamp;
    [SerializeField] private GameObject bridgeLamp;
    [SerializeField] private GameObject relayLamp;
    [SerializeField] private GameObject catchLamp;

    private bool bridgeSelected;
    private bool relayArmed;
    private bool bridgeCaught;
    private bool bridgePowered;
    private float extension;

    internal bool Cleared => bridgeCaught && extension == 1;

    private void Update()
    {
        float target = bridgePowered || bridgeCaught ? 1 : 0;
        if (extension != target)
            SetExtension(Mathf.MoveTowards(extension, target, Time.deltaTime / 1.35f));
    }

    internal (bool accepted, string message) Use(WorkshopDevice.Action command, WorkshopCell cell, Transform hand)
    {
        switch (command)
        {
            case WorkshopDevice.Action.WingSocket:
                if (cell.transform.parent == socket)
                {
                    cell.Attach(hand);
                    RefreshPower(cell);
                    return (true, bridgeCaught ? "Cell recovered. The catch holds the bridge." : "Cell recovered. Unsecured equipment loses power.");
                }
                if (cell.transform.parent != hand)
                    return (false, "Bring the cell to the feed socket.");
                cell.Attach(socket);
                RefreshPower(cell);
                return (true, bridgeSelected ? "Bridge feed selected." : "Service feed live. Check the side room.");
            case WorkshopDevice.Action.WingRoute:
                if (cell.transform.parent != socket)
                    return (false, "Insert the cell before changing the power feed.");
                bridgeSelected = !bridgeSelected;
                RefreshPower(cell);
                if (!bridgeSelected)
                    return (true, "Service feed live. Enter the side room to reach the relay.");
                return (true, relayArmed ? "Bridge feed live. Cross and secure it before removing the cell."
                    : "Bridge feed selected. The relay inside the service room is still open.");
            case WorkshopDevice.Action.WingRelay:
                if (serviceDoor.activeSelf || cell.transform.parent != socket)
                    return (false, "Select the service feed to arm this relay.");
                relayArmed = true;
                RefreshPower(cell);
                return (true, "Bridge relay armed. Return to the selector and switch to BRIDGE.");
            case WorkshopDevice.Action.WingCatch:
                if (extension != 1)
                    return (false, "Fully extend the bridge before locking the catch.");
                bridgeCaught = true;
                RefreshPower(cell);
                return (true, "Bridge locked. Return to the feed socket and bring the cell across.");
            default:
                return (false, string.Empty);
        }
    }

    internal void Restore(WorkshopCell cell, bool completed)
    {
        bridgeSelected = false;
        relayArmed = completed;
        bridgeCaught = completed;
        RefreshPower(cell);
        SetExtension(completed ? 1 : 0);
    }

    private void RefreshPower(WorkshopCell cell)
    {
        bool hasPower = cell.transform.parent == socket;
        bool servicePowered = hasPower && !bridgeSelected;
        bridgePowered = hasPower && bridgeSelected && relayArmed;
        serviceDoor.SetActive(!servicePowered);
        inputLamp.SetActive(hasPower);
        serviceLamp.SetActive(servicePowered);
        bridgeLamp.SetActive(bridgePowered);
        relayLamp.SetActive(relayArmed);
        catchLamp.SetActive(bridgeCaught);
    }

    private void SetExtension(float fraction)
    {
        extension = fraction;
        bridge.localScale = new Vector3(1, 1, Mathf.Lerp(.04f, 1, extension));
    }
}
