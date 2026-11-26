using UnityEngine;

public sealed class ConveyorControl : MonoBehaviour
{
    [SerializeField] private CellConveyor conveyor;
    [SerializeField] private bool loadingTray;

    internal (bool accepted, string feedback) Use(PowerCell carriedCell) =>
        loadingTray ? conveyor.TryLoad(carriedCell) : conveyor.TryAlign();
}
