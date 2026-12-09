using UnityEngine;

public sealed class CentralPowerControl : MonoBehaviour
{
    [SerializeField] private CentralPowerDistribution distribution;
    [SerializeField] private bool doorRelay;

    internal (bool accepted, string feedback) Use() =>
        doorRelay ? distribution.ArmDoor() : distribution.SelectLoad();
}
