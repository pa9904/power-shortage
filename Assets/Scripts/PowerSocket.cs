using System;
using UnityEngine;

public sealed class PowerSocket : MonoBehaviour
{
    [SerializeField] private Transform mount;
    [SerializeField] private SlidingDoor door;
    [SerializeField] private SlidingDoor inverseDoor;

    public bool IsPowered => mount.GetComponentInChildren<PowerCell>() != null;
    public bool IsTransferLocked { get; set; }
    internal event Action PowerChanged;

    public bool TryTransfer(PowerCell cell, Transform hand)
    {
        if (IsTransferLocked)
        {
            return false;
        }

        if (cell.IsAt(hand) && mount.childCount == 0)
        {
            cell.AttachTo(mount);
            RefreshPower();
            return true;
        }

        if (cell.IsAt(mount) && hand.childCount == 0)
        {
            cell.AttachTo(hand);
            RefreshPower();
            return true;
        }

        return false;
    }

    public void RefreshPower()
    {
        if (door != null)
        {
            door.SetPowered(IsPowered);
        }
        if (inverseDoor != null)
        {
            inverseDoor.SetPowered(!IsPowered);
        }
        PowerChanged?.Invoke();
    }
}
