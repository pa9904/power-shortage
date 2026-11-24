using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class PowerCell : MonoBehaviour
{
    public bool IsLoose => transform.parent == null;
    public bool IsAt(Transform anchor) => transform.parent == anchor;

    public void AttachTo(Transform anchor)
    {
        transform.SetParent(anchor, false);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        GetComponent<Collider>().enabled = false;
    }
}
