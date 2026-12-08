using UnityEngine;

public sealed class HeatExchanger : PuzzleMachine
{
    private enum State { Full, Draining, Empty, Refilling, Raised }

    [SerializeField] private PowerSocket pumpSocket;
    [SerializeField] private PowerSocket platformSocket;
    [SerializeField] private Transform platform;
    [SerializeField] private BoxCollider deck;
    [SerializeField] private Transform lowStop;
    [SerializeField] private Transform water;
    [SerializeField] private GameObject lowerGate;
    [SerializeField, Min(.1f)] private float transitionSeconds = 3f;

    private State state;
    private PrototypeWalk rider;
    private Vector3 highPosition;
    private Vector3 fullWaterSize;
    private Vector3 fullWaterPosition;
    private float level = 1f;

    internal override bool RouteReady => state == State.Raised;

    private void Awake()
    {
        highPosition = platform.localPosition;
        fullWaterSize = water.localScale;
        fullWaterPosition = water.localPosition;
    }

    internal (bool accepted, string feedback) Drain()
    {
        if (state != State.Full)
            return (false, "The tank is already draining or has changed level.");
        if (!pumpSocket.IsPowered)
            return (false, "Install the cell in the drain pump socket.");

        pumpSocket.IsTransferLocked = true;
        state = State.Draining;
        return (true, "Draining the tank. When the lower gate opens, move the cell to the floating platform.");
    }

    internal (bool accepted, string feedback) Fill(PrototypeWalk player)
    {
        if (state != State.Empty)
            return (false, "The tank must be drained before you can refill from the platform.");
        if (!player.IsStandingOn(deck))
            return (false, "Board the floating platform first.");
        if (!platformSocket.IsPowered)
            return (false, "Move the cell to the platform socket before refilling the tank.");

        platformSocket.IsTransferLocked = true;
        lowerGate.SetActive(true);
        rider = player;
        rider.BeginLiftRide(platform);
        state = State.Refilling;
        return (true, "Refilling the tank. Recover the cell when the platform reaches the upper landing.");
    }

    private void Update()
    {
        if (state == State.Draining)
        {
            SetLevel(Mathf.MoveTowards(level, 0f, Time.deltaTime / transitionSeconds));
            if (level == 0f)
            {
                state = State.Empty;
                pumpSocket.IsTransferLocked = false;
                lowerGate.SetActive(false);
            }
        }
        else if (state == State.Refilling)
        {
            SetLevel(Mathf.MoveTowards(level, 1f, Time.deltaTime / transitionSeconds));
            if (level == 1f)
            {
                state = State.Raised;
                Physics.SyncTransforms();
                CancelTravel();
            }
        }
    }

    internal void CancelTravel()
    {
        if (rider != null)
        {
            rider.EndLiftRide();
            rider = null;
        }
        pumpSocket.IsTransferLocked = false;
        platformSocket.IsTransferLocked = false;
    }

    internal override void Restore(bool completed)
    {
        CancelTravel();
        state = completed ? State.Raised : State.Full;
        SetLevel(1f);
        lowerGate.SetActive(true);
    }

    private void SetLevel(float value)
    {
        level = value;
        platform.localPosition = Vector3.Lerp(lowStop.localPosition, highPosition, level);
        float height = Mathf.Lerp(.035f, fullWaterSize.y, level);
        water.localScale = new Vector3(fullWaterSize.x, height, fullWaterSize.z);
        water.localPosition = fullWaterPosition + Vector3.up * ((height - fullWaterSize.y) / 2f);
    }
}
