using UnityEngine;

public sealed class CentralPowerDistribution : PuzzleMachine
{
    private enum Load { Off, Lift, Door }

    [SerializeField] private PowerSocket input;
    [SerializeField] private MaintenanceLift lift;
    [SerializeField] private SlidingDoor door;
    [SerializeField] private ManualLatch upperRelay;
    [SerializeField] private GameObject inputIndicator;
    [SerializeField] private GameObject liftIndicator;
    [SerializeField] private GameObject doorIndicator;

    private Load load;
    private bool doorRouted;

    internal bool LiftPowered => input.IsPowered && load == Load.Lift;
    internal override bool RouteReady => doorRouted;

    private void OnEnable() => input.PowerChanged += Refresh;
    private void Start() => Refresh();
    private void OnDisable() => input.PowerChanged -= Refresh;

    internal (bool accepted, string feedback) SelectLoad()
    {
        if (!input.IsPowered)
            return (false, "Insert the cell at the central input socket.");
        if (lift.IsMoving)
            return (false, "Wait for the lift to stop before rerouting power.");

        if (load != Load.Lift)
        {
            load = Load.Lift;
            Refresh();
            return (true, "Lift circuit live. Ride upstairs to connect the exit door relay.");
        }
        if (!upperRelay.IsOpen)
            return (false, "The door relay is disconnected. Connect it on the upper landing first.");
        if (!lift.IsParkedBelow)
            return (false, "Bring the lift down before switching power to the exit door.");

        load = Load.Door;
        doorRouted = true;
        Refresh();
        return (true, "Door circuit live. Open the manual bypass beyond the powered door before taking the cell.");
    }

    internal (bool accepted, string feedback) ArmDoor()
    {
        if (upperRelay.IsOpen)
            return (false, "Door relay connected. Switch the load at the ground panel.");
        if (!LiftPowered)
            return (false, "Route power to the lift before connecting the door relay.");

        upperRelay.Open();
        return (true, "Door relay connected. Ride down and switch the load from LIFT to DOOR.");
    }

    internal override void Restore(bool completed)
    {
        load = Load.Off;
        doorRouted = completed;
        Refresh();
    }

    private void Refresh()
    {
        bool doorPowered = input.IsPowered && load == Load.Door && upperRelay.IsOpen;
        door.SetPowered(doorPowered);
        inputIndicator.SetActive(input.IsPowered);
        liftIndicator.SetActive(LiftPowered);
        doorIndicator.SetActive(doorPowered);
    }
}
