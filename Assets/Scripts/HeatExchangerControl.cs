using UnityEngine;

public sealed class HeatExchangerControl : MonoBehaviour
{
    [SerializeField] private HeatExchanger exchanger;
    [SerializeField] private bool refill;

    internal (bool accepted, string feedback) Use(PrototypeWalk player) =>
        refill ? exchanger.Fill(player) : exchanger.Drain();
}
