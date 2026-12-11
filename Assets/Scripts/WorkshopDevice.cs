using UnityEngine;

public sealed class WorkshopDevice : MonoBehaviour
{
    public enum Action
    {
        Power, Release, WorkshopExit, Route, Send, CargoExit,
        WingSocket, WingRoute, WingRelay, WingCatch, WingExit,
        AnnexSocket, AnnexToMiddle, AnnexTrack, AnnexWalkway, AnnexToExit, AnnexRecall, AnnexExit
    }

    [SerializeField] private Action action;
    [SerializeField] private string label;

    internal Action Command => action;
    internal string Label => label;
}
