using UnityEngine;

// These rooms use axis-aligned decks and shutters with unit-scale parents.
// Keep the original colliders on the moving surfaces and restore the unsplit
// deck at full travel so the player never walks across a collider seam.
internal sealed class FacilityMotion
{
    private readonly Transform body, opposite, guard;
    private readonly Vector3 home, size, travel, guardHome;
    private readonly FacilityAudio audio;
    private readonly AudioSource motor;
    private readonly float seconds;
    private float progress, target;
    internal bool Moving => progress != target;

    internal FacilityMotion(FacilityAudio audio, GameObject part, Vector3 span = default,
        Transform safety = null)
    {
        this.audio = audio;
        body = part.transform;
        home = body.position;
        size = body.localScale;
        guard = safety;
        if (guard) guardHome = guard.position;
        var center = body.position;
        if (span != Vector3.zero)
        {
            seconds = .82f;
            travel = span;
            opposite = Object.Instantiate(body,body.parent);
            opposite.name = body.name + " extension";
            opposite.gameObject.SetActive(false);
            var deck = body.GetComponentInChildren<Collider>(true);
            center = deck.transform.position;
        }
        else
        {
            seconds = .56f;
            travel = Vector3.up * size.y;
        }
        motor = audio.Mechanism(body.parent,center);
        Set(part.activeSelf,true);
    }

    // For shutters, extended means closed. Restores never replay a motor or lock.
    internal void Set(bool extended, bool instant)
    {
        target = extended ? 1 : 0;
        if (!instant) return;
        motor.Stop();
        progress = target;
        Pose();
    }

    internal void Tick(float dt)
    {
        if (progress == target || dt <= 0) return;
        audio.DriveAt(motor);
        progress = Mathf.MoveTowards(progress,target,dt/seconds);
        Pose();
        if (progress == target) audio.DockAt(motor);
    }

    private void Pose()
    {
        float fraction = Mathf.SmoothStep(0,1,progress);
        if (guard)
        {
            // Sink the interlock only after the leaves meet.
            float lift = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,1,progress));
            guard.position = guardHome - Vector3.up*(1.22f*lift);
            guard.gameObject.SetActive(progress < 1);
            fraction = Mathf.SmoothStep(0,1,Mathf.Min(1,progress/.78f));
        }

        bool split = opposite && progress > 0 && fraction < 1;
        body.gameObject.SetActive(progress > 0);
        if (opposite) opposite.gameObject.SetActive(split);
        if (progress == 0 || fraction >= 1)
        {
            body.position = home;
            body.localScale = size;
            return;
        }

        float length = Mathf.Max(.001f, opposite ? fraction*.5f : fraction);
        var scale = Vector3.Scale(size,Vector3.one - travel.normalized*(1-length));
        var offset = travel*((1-length)*.5f);
        body.localScale = scale;
        body.position = home + offset;
        if (!opposite) return;
        opposite.localScale = scale;
        opposite.position = home - offset;
    }
}
