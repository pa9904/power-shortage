using UnityEngine;

public sealed class PowerSocket : MonoBehaviour
{
    [SerializeField] private Transform mount;
    [SerializeField] private SlidingDoor door;

    public bool IsPowered => mount.GetComponentInChildren<PowerCell>() != null;
    public bool IsTransferLocked { get; set; }

    public bool TryTransfer(PowerCell cell, Transform hand)
    {
        if (IsTransferLocked)
        {
            return false;
        }

        if (cell.IsAt(hand) && mount.childCount == 0)
        {
            cell.AttachTo(mount);
            if (door != null)
            {
                door.SetPowered(true);
            }
            return true;
        }

        if (cell.IsAt(mount) && hand.childCount == 0)
        {
            cell.AttachTo(hand);
            if (door != null)
            {
                door.SetPowered(false);
            }
            return true;
        }

        return false;
    }
}
