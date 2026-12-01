using UnityEngine;

public sealed class ConveyorControl : MonoBehaviour
{
    public enum Action { Align, Load, ReleaseWalkway, ReturnCell }

    [SerializeField] private CellConveyor conveyor;
    [SerializeField] private Action action;

    internal string Label => action switch
    {
        Action.Load => "Load cell",
        Action.ReleaseWalkway => "Unlock walkway",
        Action.ReturnCell => "Pull return cable",
        _ => "Tilt conveyor"
    };

    internal (bool accepted, string feedback) Use(PowerCell carriedCell) => action switch
    {
        Action.Load => conveyor.TryLoad(carriedCell),
        Action.ReleaseWalkway => conveyor.TryReleaseWalkway(),
        Action.ReturnCell => conveyor.TryReturnCell(),
        _ => conveyor.TryAlign()
    };
}
