using UnityEngine;

public sealed class ManualLatch : MonoBehaviour
{
    [SerializeField] private GameObject gate;
    [SerializeField] private Transform handle;

    public bool IsOpen => !gate.activeSelf;

    public void Open()
    {
        gate.SetActive(false);
        handle.localRotation = Quaternion.Euler(0f, 0f, 90f);
    }
}
