using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class WorkshopPlayer : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private WorkshopStage stage;
    private CharacterController controller;
    private float pitch;
    private float fallSpeed;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            stage.HandleEscape();
            return;
        }
        if (!stage.IsPlaying || stage.OpeningDoor)
            return;
        if (stage.Driving)
        {
            if (Input.GetKeyDown(KeyCode.R)) stage.ResetPuzzle();
            else stage.DriveInput();
            return;
        }
        // Reacquire the cursor if the editor released it.
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Input.GetMouseButtonDown(0))
                SetCursor(true);
            return;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            stage.ResetPuzzle();
            return;
        }

        transform.Rotate(0, Input.GetAxisRaw("Mouse X") * 2, 0);
        pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 2, -80, 80);
        view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        if (stage.Sailing)
        {
            stage.SailInput();
            return;
        }
        if (stage.Riding) return;
        Vector3 walk = transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical");
        fallSpeed = controller.isGrounded ? -2 : fallSpeed - 22 * Time.deltaTime;
        controller.Move((Vector3.ClampMagnitude(walk, 1) * 3.2f + Vector3.up * fallSpeed) * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    internal bool Interact()
    {
        if (!TryTarget(out var hit))
            return false;
        var device = hit.collider.GetComponentInParent<WorkshopDevice>();
        if (device != null)
            return stage.Use(device.Command, device.Tile);
        var cell = hit.collider.GetComponentInParent<WorkshopCell>();
        return cell != null && stage.Take(cell);
    }

    internal WorkshopDevice TargetDevice() =>
        TryTarget(out var hit) ? hit.collider.GetComponentInParent<WorkshopDevice>() : null;

    internal string TargetLabel()
    {
        if (!TryTarget(out var hit))
            return null;
        var device = hit.collider.GetComponentInParent<WorkshopDevice>();
        if (device != null)
            return stage.TargetLabel(device);
        return hit.collider.GetComponentInParent<WorkshopCell>() != null ? "셀 집기" : null;
    }

    private bool TryTarget(out RaycastHit hit) =>
        Physics.Raycast(view.ViewportPointToRay(new Vector3(.5f, .5f, 0)), out hit, 2.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

    internal void RideTo(float height)
    {
        controller.enabled = false;
        var p = transform.position;
        transform.position = new Vector3(p.x, height + .04f, p.z);
        fallSpeed = 0;
        controller.enabled = true;
    }

    internal void RideTo(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        fallSpeed = 0;
        controller.enabled = true;
    }

    internal void MoveTo(Transform marker)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(marker.position, marker.rotation);
        view.transform.localRotation = Quaternion.identity;
        pitch = 0;
        fallSpeed = 0;
        controller.enabled = true;
    }

    internal static void SetCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
