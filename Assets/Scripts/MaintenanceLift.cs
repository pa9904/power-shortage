using UnityEngine;

public sealed class MaintenanceLift : MonoBehaviour
{
    public enum StartResult { Started, NeedsPower, BoardFirst, Moving }

    [SerializeField] private Transform platform;
    [SerializeField] private BoxCollider deck;
    [SerializeField] private Transform upperStop;
    [SerializeField] private GameObject boardingGate;
    [SerializeField] private PowerSocket socket;
    [SerializeField, Min(0.1f)] private float speed = 1.2f;

    private Vector3 lowerPosition;
    private Vector3 destination;
    private PrototypeWalk rider;
    private bool atUpperStop;

    public bool IsMoving => rider != null;
    public bool IsParkedBelow => !IsMoving && !atUpperStop;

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

        if (!socket.IsPowered)
        {
            return StartResult.NeedsPower;
        }

        if (!IsStandingOnDeck(player))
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

    private bool IsStandingOnDeck(PrototypeWalk player)
    {
        Vector3 feet = player.transform.position;
        Bounds bounds = deck.bounds;
        float clearance = player.GetComponent<CharacterController>().radius;
        return Mathf.Abs(feet.y - bounds.max.y) <= 0.15f
            && feet.x >= bounds.min.x + clearance && feet.x <= bounds.max.x - clearance
            && feet.z >= bounds.min.z + clearance && feet.z <= bounds.max.z - clearance;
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
