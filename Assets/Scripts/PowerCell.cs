using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class PowerCell : MonoBehaviour
{
    private Vector3 pedestalPosition;
    private Quaternion pedestalRotation;

    public bool IsLoose => transform.parent == null;
    public bool IsAt(Transform anchor) => transform.parent == anchor;

    private void Awake()
    {
        pedestalPosition = transform.position;
        pedestalRotation = transform.rotation;
    }

    public void AttachTo(Transform anchor)
    {
        transform.SetParent(anchor, false);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        GetComponent<Collider>().enabled = false;
    }

    public void ReturnToPedestal() => PlaceLoose(pedestalPosition, pedestalRotation);

    internal void PlaceLoose(Vector3 position, Quaternion rotation)
    {
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(position, rotation);
        GetComponent<Collider>().enabled = true;
    }
}
