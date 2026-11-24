using UnityEngine;

public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private Transform hand;
    [SerializeField] private float reach = 2.25f;

    private void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    public bool Interact()
    {
        Ray ray = view.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, reach, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        var carriedCell = hand.GetComponentInChildren<PowerCell>();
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
