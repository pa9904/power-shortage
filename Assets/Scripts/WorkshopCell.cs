using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class WorkshopCell : MonoBehaviour
{
    private Transform model, hand;

    internal void SetModel(Transform casing, Transform grip)
    {
        model = casing;
        hand = grip;
        GetComponent<MeshRenderer>().enabled = false;
        OnTransformParentChanged();
    }

    private void OnTransformParentChanged()
    {
        if (!model) return;
        bool held = transform.parent == hand;
        model.localScale = Vector3.one * (held ? .64f : 1f);
        model.localPosition = held ? new Vector3(.14f, -.055f, .07f) : Vector3.zero;
    }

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
