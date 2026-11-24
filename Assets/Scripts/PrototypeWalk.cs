using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PrototypeWalk : MonoBehaviour
{
    [SerializeField] private Camera view;
    private CharacterController controller;
    private float pitch;
    private float verticalSpeed;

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

        Vector3 move = transform.right * Input.GetAxisRaw("Horizontal") +
                       transform.forward * Input.GetAxisRaw("Vertical");
        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed - 20f * Time.deltaTime;
        controller.Move((Vector3.ClampMagnitude(move, 1f) * 3f + Vector3.up * verticalSpeed)
                        * Time.deltaTime);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16, 12, 500, 28),
            Cursor.lockState == CursorLockMode.Locked
                ? "WASD Move   E Interact   Esc Release cursor"
                : "Click to look around");
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            GUI.Label(new Rect(Screen.width / 2f - 4f, Screen.height / 2f - 10f, 20, 20), "+");
        }
    }
}
