using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PrototypeWalk : MonoBehaviour
{
    [SerializeField] private Camera view;
    private CharacterController controller;
    private float pitch;
    private float verticalSpeed;
    private Transform parentBeforeRide;
    private bool ridingLift;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
            return;
        }

        transform.Rotate(0f, Input.GetAxisRaw("Mouse X") * 2f, 0f);
        pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 2f, -80f, 80f);
        view.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        if (ridingLift)
        {
            return;
        }

        Vector3 move = transform.right * Input.GetAxisRaw("Horizontal") +
                       transform.forward * Input.GetAxisRaw("Vertical");
        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed - 20f * Time.deltaTime;
        controller.Move((Vector3.ClampMagnitude(move, 1f) * 3f + Vector3.up * verticalSpeed)
                        * Time.deltaTime);
    }

    internal bool IsStandingOn(BoxCollider deck)
    {
        Vector3 feet = transform.position;
        Bounds bounds = deck.bounds;
        float clearance = controller.radius;
        return Mathf.Abs(feet.y - bounds.max.y) <= 0.15f
            && feet.x >= bounds.min.x + clearance && feet.x <= bounds.max.x - clearance
            && feet.z >= bounds.min.z + clearance && feet.z <= bounds.max.z - clearance;
    }

    public void BeginLiftRide(Transform platform)
    {
        parentBeforeRide = transform.parent;
        ridingLift = true;
        // Platform carries the player. The walking controller takes over again at the stop.
        controller.enabled = false;
        transform.SetParent(platform, true);
    }

    public void EndLiftRide()
    {
        transform.SetParent(parentBeforeRide, true);
        controller.enabled = true;
        verticalSpeed = 0f;
        ridingLift = false;
    }

    public void MoveToEntry(Transform entry)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(entry.position, entry.rotation);
        view.transform.localRotation = Quaternion.identity;
        pitch = 0f;
        verticalSpeed = 0f;
        controller.enabled = true;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16, 12, 500, 28),
            Cursor.lockState == CursorLockMode.Locked
                ? "WASD Move   E Interact   R Reset puzzle   Esc Release cursor"
                : "Click to look around");
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            GUI.Label(new Rect(Screen.width / 2f - 4f, Screen.height / 2f - 10f, 20, 20), "+");
        }
    }
}
