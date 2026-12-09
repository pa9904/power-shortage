using UnityEngine;

public sealed class MaintenanceLift : MonoBehaviour
{
    public enum StartResult { Started, NeedsPower, BoardFirst, Moving }

    [SerializeField] private Transform platform;
    [SerializeField] private BoxCollider deck;
    [SerializeField] private Transform upperStop;
    [SerializeField] private GameObject boardingGate;
    [SerializeField] private PowerSocket socket;
    [SerializeField] private CentralPowerDistribution distribution;
    [SerializeField, Min(0.1f)] private float speed = 1.2f;

    private Vector3 lowerPosition;
    private Vector3 destination;
    private PrototypeWalk rider;
    private bool atUpperStop;

    public bool IsMoving => rider != null;
    public bool IsParkedBelow => !IsMoving && !atUpperStop;
    internal string NoPowerFeedback => distribution != null
        ? "Route power to LIFT at the ground panel."
        : "The lift needs a power cell.";

    private void Awake()
    {
        lowerPosition = platform.position;
    }

    public StartResult TryStart(PrototypeWalk player)
    {
        if (IsMoving)
        {
            return StartResult.Moving;
        }

        if (distribution != null ? !distribution.LiftPowered : !socket.IsPowered)
        {
            return StartResult.NeedsPower;
        }

        if (!player.IsStandingOn(deck))
        {
            return StartResult.BoardFirst;
        }

        destination = atUpperStop ? lowerPosition : upperStop.position;
        socket.IsTransferLocked = true;
        boardingGate.SetActive(true);
        rider = player;
        rider.BeginLiftRide(platform);
        return StartResult.Started;
    }

    private void Update()
    {
        if (!IsMoving)
        {
            return;
        }

        platform.position = Vector3.MoveTowards(platform.position, destination, speed * Time.deltaTime);
        if (platform.position != destination)
        {
            return;
        }

        atUpperStop = !atUpperStop;
        boardingGate.SetActive(atUpperStop);
        Physics.SyncTransforms();
        CancelTravel();
    }

    public void CancelTravel()
    {
        if (rider != null)
        {
            rider.EndLiftRide();
            rider = null;
        }

        socket.IsTransferLocked = false;
    }

    public void RestoreStop(bool upper)
    {
        atUpperStop = upper;
        destination = upper ? upperStop.position : lowerPosition;
        platform.position = destination;
        boardingGate.SetActive(upper);
    }
}
