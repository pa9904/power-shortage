using UnityEngine;

public sealed class CellConveyor : PuzzleMachine
{
    private enum State { Idle, Aligning, Ready, Rolling, Delivered, Returning }

    [SerializeField] private PowerSocket socket;
    [SerializeField] private Transform belt;
    [SerializeField] private Transform carrier;
    [SerializeField] private Transform launch;
    [SerializeField] private Transform receiver;
    [SerializeField] private GameObject personnelGate;
    [SerializeField, Min(0.1f)] private float alignmentTime = 1.3f;
    [SerializeField, Min(0.1f)] private float travelTime = 2f;
    [SerializeField] private float tiltDegrees = 8f;

    private State state;
    private Quaternion beltRestRotation;
    private float progress;
    private PowerCell cargo;
    private bool walkwayOpen;

    internal override bool RouteReady => state == State.Delivered && walkwayOpen;

    private void Awake() => beltRestRotation = belt.localRotation;

    internal (bool accepted, string feedback) TryAlign()
    {
        if (state == State.Aligning)
        {
            return (false, "The conveyor is still tilting.");
        }
        if (state != State.Idle)
        {
            return (false, "The conveyor is already aligned.");
        }
        if (!socket.IsPowered)
        {
            return (false, "Install the cell in the blue conveyor socket first.");
        }

        socket.IsTransferLocked = true;
        state = State.Aligning;
        progress = 0f;
        return (true, "Conveyor tilting. The same socket also powers the walkway release.");
    }

    internal (bool accepted, string feedback) TryReleaseWalkway()
    {
        if (walkwayOpen)
        {
            return (false, "The walkway is already open.");
        }
        if (!socket.IsPowered)
        {
            return (false, "Power the socket to release the walkway.");
        }

        walkwayOpen = true;
        personnelGate.SetActive(false);
        return (true, "Walkway unlocked. It will stay open when you remove the cell.");
    }

    internal (bool accepted, string feedback) TryLoad(PowerCell carriedCell)
    {
        if (state != State.Ready)
        {
            return state switch
            {
                State.Rolling => (false, "The cell is already on its way."),
                State.Delivered => (false, walkwayOpen ? "The cell is at the receiving cradle." : "Walkway locked. Use the return cable."),
                State.Returning => (false, "The return cable is bringing the cell back."),
                _ => (false, "Tilt the conveyor before loading the cell.")
            };
        }
        if (carriedCell == null)
        {
            return (false, "Bring the cell back from the socket and place it on this tray.");
        }

        StartTransport(carriedCell, launch, State.Rolling);
        return (true, walkwayOpen ? "The cell is on its way. Take the walkway."
            : "The cell is on its way, but the walkway is locked. Use the return cable after delivery.");
    }

    internal (bool accepted, string feedback) TryReturnCell()
    {
        if (walkwayOpen)
        {
            return (false, "The walkway is open. Pick up the cell on the other side.");
        }
        if (state != State.Delivered || cargo == null || !cargo.IsLoose)
        {
            return (false, "The return cable can pull the cell back once it reaches the far cradle.");
        }

        StartTransport(cargo, receiver, State.Returning);
        return (true, "The cable is pulling the cell back to the loading tray.");
    }

    private void StartTransport(PowerCell cell, Transform origin, State movement)
    {
        carrier.position = origin.position;
        cell.AttachTo(carrier);
        cargo = cell;
        progress = 0f;
        state = movement;
    }

    private void Update()
    {
        if (state == State.Aligning)
        {
            progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / alignmentTime);
            SetBeltAngle(progress);
            if (progress == 1f)
            {
                socket.IsTransferLocked = false;
                state = State.Ready;
            }
        }
        else if (state == State.Rolling || state == State.Returning)
        {
            bool returning = state == State.Returning;
            Transform origin = returning ? receiver : launch;
            Transform destination = returning ? launch : receiver;
            progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / travelTime);
            carrier.position = Vector3.Lerp(origin.position, destination.position, progress);
            if (progress == 1f)
            {
                cargo.PlaceLoose(destination.position, destination.rotation);
                state = returning ? State.Ready : State.Delivered;
                Physics.SyncTransforms();
            }
        }
    }

    internal override void Restore(bool delivered)
    {
        cargo = null;
        progress = 0f;
        state = delivered ? State.Delivered : State.Idle;
        walkwayOpen = delivered;
        socket.IsTransferLocked = false;
        SetBeltAngle(delivered ? 1f : 0f);
        personnelGate.SetActive(!delivered);
    }

    private void SetBeltAngle(float fraction) =>
        belt.localRotation = beltRestRotation * Quaternion.Euler(tiltDegrees * fraction, 0f, 0f);
}
