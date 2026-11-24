using UnityEngine;

public sealed class ManualLatch : MonoBehaviour
{
    [SerializeField] private GameObject gate;
    [SerializeField] private Transform handle;
    [SerializeField] private string openedMessage = "Inspection passage open. Go back for the cell.";

    public bool IsOpen => !gate.activeSelf;
    public string OpenedMessage => openedMessage;

    public void Open()
    {
        gate.SetActive(false);
        handle.localRotation = Quaternion.Euler(0f, 0f, 90f);
    }
}
