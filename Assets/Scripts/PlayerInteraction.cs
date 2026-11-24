using UnityEngine;

public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private Transform hand;
    [SerializeField] private float reach = 2.25f;
    private string message = "Bring the power cell to the green exit panel.";

    private void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16, 38, Screen.width - 32, 28), message);
    }

    public bool Interact()
    {
        Ray ray = view.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, reach, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        var latch = hit.collider.GetComponentInParent<ManualLatch>();
        if (latch != null)
        {
            latch.Open();
            message = "Inspection passage open. Go back for the cell.";
            return true;
        }

        var carriedCell = hand.GetComponentInChildren<PowerCell>();
        var exit = hit.collider.GetComponentInParent<MaintenanceExit>();
        if (exit != null)
        {
            bool completed = exit.TryComplete(carriedCell);
            message = completed ? "Puzzle complete. Cell recovered." : "Open the inspection passage and bring the cell here.";
            return completed;
        }

        var socket = hit.collider.GetComponentInParent<PowerSocket>();
        if (socket != null)
        {
            var cell = carriedCell != null ? carriedCell : socket.GetComponentInChildren<PowerCell>();
            return cell != null && socket.TryTransfer(cell, hand);
        }

        var looseCell = hit.collider.GetComponentInParent<PowerCell>();
        if (carriedCell != null || looseCell == null || !looseCell.IsLoose)
        {
            return false;
        }

        looseCell.AttachTo(hand);
        return true;
    }
}
