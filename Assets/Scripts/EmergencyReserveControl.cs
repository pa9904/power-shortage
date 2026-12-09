using UnityEngine;

public sealed class EmergencyReserveControl : MonoBehaviour
{
    public enum Action { Charge, ServiceHatch, Equalize, OuterHatch }

    [SerializeField] private EmergencyReserve reserve;
    [SerializeField] private Action action;

    internal (bool accepted, string feedback) Use() => action switch
    {
        Action.Charge => reserve.Charge(),
        Action.ServiceHatch => reserve.OpenInner(),
        Action.Equalize => reserve.Equalize(),
        _ => reserve.OpenOuter()
    };
}
