using UnityEngine;

public sealed class CellConveyor : PuzzleMachine
{
    private enum State { Idle, Aligning, Ready, Rolling, Delivered }

    [SerializeField] private PowerSocket socket;
    [SerializeField] private Transform belt;
    [SerializeField] private Transform carrier;
    [SerializeField] private Transform launch;
    [SerializeField] private Transform receiver;
    [SerializeField] private GameObject personnelGate;
    [SerializeField, Min(0.1f)] private float alignmentTime = 1.3f;
    [SerializeField, Min(0.1f)] private float travelTime = 2f;
    [SerializeField] private float tiltDegrees = 8f;
    [SerializeField] private string deliveryMessage = "The cell is rolling to the far side. Its weight will open the personnel gate.";
    [SerializeField] private string deliveredMessage = "The cell has arrived. Use the open personnel gate.";

    private State state;
    private Quaternion beltRestRotation;
    private float progress;
    private PowerCell rollingCell;

    internal override bool RouteReady => state == State.Delivered;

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
        return (true, "The conveyor is tilting. Wait for it to stop, then take the cell to the loading tray.");
    }

    internal (bool accepted, string feedback) TryLoad(PowerCell carriedCell)
    {
        if (state != State.Ready)
        {
            return state switch
            {
                State.Rolling => (false, "The cell is already on its way."),
                State.Delivered => (false, deliveredMessage),
                _ => (false, "Tilt the conveyor before loading the cell.")
            };
        }
        if (carriedCell == null)
        {
            return (false, "Bring the cell back from the socket and place it on this tray.");
        }

        carrier.position = launch.position;
        carriedCell.AttachTo(carrier);
        rollingCell = carriedCell;
        progress = 0f;
        state = State.Rolling;
        return (true, deliveryMessage);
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
        else if (state == State.Rolling)
        {
            progress = Mathf.MoveTowards(progress, 1f, Time.deltaTime / travelTime);
            carrier.position = Vector3.Lerp(launch.position, receiver.position, progress);
            if (progress == 1f)
            {
                rollingCell.PlaceLoose(receiver.position, receiver.rotation);
                Restore(true);
                Physics.SyncTransforms();
            }
        }
    }

    internal override void Restore(bool delivered)
    {
        rollingCell = null;
        progress = 0f;
        state = delivered ? State.Delivered : State.Idle;
        socket.IsTransferLocked = false;
        SetBeltAngle(delivered ? 1f : 0f);
        if (personnelGate != null)
            personnelGate.SetActive(!delivered);
    }

    private void SetBeltAngle(float fraction) =>
        belt.localRotation = beltRestRotation * Quaternion.Euler(tiltDegrees * fraction, 0f, 0f);
}
