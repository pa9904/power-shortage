using UnityEngine;

public sealed class PumpControl : MonoBehaviour
{
    [SerializeField] private CoolingPump pump;
    [SerializeField] private bool drainValve;

    internal (bool accepted, string feedback) Use() =>
        drainValve ? pump.TryIsolate() : pump.TryDrain();
}
