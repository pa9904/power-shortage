using UnityEngine;

public sealed class EmergencyReserve : PuzzleMachine
{
    [SerializeField] private PowerSocket socket;
    [SerializeField] private ManualLatch innerHatch;
    [SerializeField] private ManualLatch outerHatch;
    [SerializeField] private GameObject chargeIndicator;
    [SerializeField] private GameObject ventIndicator;

    private bool charged;
    private bool equalized;

    internal override bool RouteReady => outerHatch.IsOpen;

    internal (bool accepted, string feedback) Charge()
    {
        if (charged)
            return (false, "Reserve full. Use the stored charge at a hatch.");
        if (!socket.IsPowered)
            return (false, "Insert the cell in the reserve socket first.");

        charged = true;
        chargeIndicator.SetActive(true);
        return (true, equalized
            ? "Reserve restored. Recover the cell and release the outer hatch."
            : "Reserve full. Recover the cell and release the service hatch.");
    }

    internal (bool accepted, string feedback) OpenInner()
    {
        if (innerHatch.IsOpen)
            return (false, "The service hatch is already latched open.");
        if (!charged)
            return (false, "Charge the reserve to release the service hatch.");

        Release(innerHatch);
        return (true, "Service hatch open. The reserve is empty. Equalize the vestibule inside.");
    }

    internal (bool accepted, string feedback) Equalize()
    {
        if (equalized)
            return (false, "Vestibule equalized. Recharge the reserve for the outer hatch.");
        if (!innerHatch.IsOpen)
            return (false, "Open the service hatch before equalizing the vestibule.");

        equalized = true;
        ventIndicator.SetActive(true);
        return (true, "Vestibule equalized. Recharge the reserve, then take the cell to the outer hatch.");
    }

    internal (bool accepted, string feedback) OpenOuter()
    {
        if (outerHatch.IsOpen)
            return (false, "The outer hatch is already open. Take the cell to the surface terminal.");
        if (!equalized)
            return (false, "Equalize the vestibule before releasing the outer hatch.");
        if (!charged)
            return (false, "The reserve is empty. Recharge it at the blue socket.");

        Release(outerHatch);
        return (true, "Outer hatch open. Bring the cell to the surface terminal.");
    }

    internal override void Restore(bool completed)
    {
        charged = false;
        equalized = completed;
        chargeIndicator.SetActive(false);
        ventIndicator.SetActive(completed);
        if (completed)
        {
            innerHatch.Open();
            outerHatch.Open();
        }
        else
        {
            innerHatch.Close();
            outerHatch.Close();
        }
    }

    private void Release(ManualLatch hatch)
    {
        charged = false;
        chargeIndicator.SetActive(false);
        hatch.Open();
    }
}
