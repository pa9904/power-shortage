using UnityEngine;

public sealed class RotatingBridge : PuzzleMachine
{
    [SerializeField] private Transform platform;
    [SerializeField] private BoxCollider deck;
    [SerializeField] private PowerSocket socket;
    [SerializeField, Min(1f)] private float degreesPerSecond = 48f;

    private PrototypeWalk rider;
    private Quaternion target;
    private bool sideFacing;
    private bool reachedServiceSide;

    public bool IsTurning => rider != null;
    internal override bool RouteReady => reachedServiceSide && !sideFacing && !IsTurning;

    internal (bool accepted, string feedback) Turn(PrototypeWalk player)
    {
        if (IsTurning)
            return (false, "Wait for the bridge to stop.");
        if (!socket.IsPowered)
            return (false, "Install the cell in the bridge socket.");
        if (!player.IsStandingOn(deck))
            return (false, "Stand on the rotating bridge before switching tracks.");

        target = Quaternion.Euler(0f, sideFacing ? 0f : 90f, 0f);
        socket.IsTransferLocked = true;
        rider = player;
        rider.BeginLiftRide(platform);
        return (true, sideFacing ? "Turning toward the north exit." : "Turning toward the east service deck.");
    }

    private void Update()
    {
        if (!IsTurning)
            return;
        platform.localRotation = Quaternion.RotateTowards(platform.localRotation, target, degreesPerSecond * Time.deltaTime);
        if (platform.localRotation != target)
            return;

        sideFacing = !sideFacing;
        reachedServiceSide |= sideFacing;
        Physics.SyncTransforms();
        CancelTravel();
    }

    internal void CancelTravel()
    {
        if (rider != null)
        {
            rider.EndLiftRide();
            rider = null;
        }
        socket.IsTransferLocked = false;
    }

    internal override void Restore(bool completed)
    {
        CancelTravel();
        platform.localRotation = Quaternion.identity;
        sideFacing = false;
        reachedServiceSide = completed;
    }
}
