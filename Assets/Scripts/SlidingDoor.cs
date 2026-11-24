using UnityEngine;

public sealed class SlidingDoor : MonoBehaviour
{
    [SerializeField] private Transform panel;
    [SerializeField] private Vector3 openOffset = Vector3.up * 2.6f;
    private Vector3 closedPosition;

    private void Awake()
    {
        closedPosition = panel.localPosition;
    }

    public void SetPowered(bool powered)
    {
        panel.localPosition = powered ? closedPosition + openOffset : closedPosition;
    }
}
