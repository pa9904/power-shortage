using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class WorkshopCell : MonoBehaviour
{
    public void Attach(Transform holder)
    {
        transform.SetParent(holder, false);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        GetComponent<BoxCollider>().enabled = false;
    }

    public void Place(Transform marker)
    {
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(marker.position, marker.rotation);
        GetComponent<BoxCollider>().enabled = true;
    }
}
