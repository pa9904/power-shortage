using UnityEngine;

public sealed class PowerSocket : MonoBehaviour
{
    [SerializeField] private Transform mount;
    [SerializeField] private SlidingDoor door;

    public bool TryTransfer(PowerCell cell, Transform hand)
    {
        if (cell.IsAt(hand) && mount.childCount == 0)
        {
            cell.AttachTo(mount);
            door.SetPowered(true);
            return true;
        }

        if (cell.IsAt(mount) && hand.childCount == 0)
        {
            cell.AttachTo(hand);
            door.SetPowered(false);
            return true;
        }

        return false;
    }
}
