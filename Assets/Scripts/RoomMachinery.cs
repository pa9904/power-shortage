using System.Collections.Generic;
using UnityEngine;

// Only the current checkpoint binds machinery. Puzzle scripts retain ownership
// of timing, colliders and activeSelf (several interlocks read it directly).
internal sealed class RoomMachinery
{
    private readonly FacilityAudio audio;
    private readonly Transform owner, listener;
    private readonly HashSet<AudioSource> leased = new();
    private readonly List<Machine> machines = new();
    private readonly List<AudioSource> voices = new();
    private const int VoiceLimit = 6;
    internal bool Moving { get; private set; }

    internal RoomMachinery(FacilityAudio audio, Transform owner, Transform listener)
    {
        this.audio = audio;
        this.listener = listener;
        this.owner = owner;
    }

    internal void Gate(params GameObject[] parts)
    {
        foreach (var part in parts)
            if (part) machines.Add(new Machine(part.transform, Kind.Gate));
    }

    internal void Deck(params GameObject[] parts)
    {
        foreach (var part in parts)
            if (part) machines.Add(new Machine(part.transform, Kind.Deck));
    }

    internal void Follow(params Transform[] parts)
    {
        foreach (var part in parts)
            if (part) machines.Add(new Machine(part, Kind.Moving));
    }

    // Some builders put the pivot at the scene origin or at the hinge.
    // Follow the moving floor slab instead so sound travels with the deck.
    internal void FollowDeck(Transform root)
    {
        var slab = root.GetComponentInChildren<BoxCollider>(true);
        Follow(slab ? slab.transform : root);
    }

    internal void Reset()
    {
        Moving = false;
        foreach (var machine in machines) machine.Restore();
        machines.Clear();
        leased.Clear();
        foreach (var voice in voices) voice.Stop();
    }

    internal void Tick(float dt, FacilityAudio.Drive drive)
    {
        if (dt > 0) Moving = false;
        foreach (var machine in machines) machine.Tick(this, dt, drive);
    }

    private AudioSource Rent(Vector3 position, FacilityAudio.Drive drive)
    {
        if (!audio.Enabled || (listener.position-position).sqrMagnitude >= 24*24) return null;
        AudioSource source = null;
        foreach (var voice in voices)
            if (!leased.Contains(voice) && !voice.isPlaying) { source = voice; break; }
        if (!source)
        {
            if (voices.Count >= VoiceLimit) return null;
            source = audio.Mechanism(owner,position);
            voices.Add(source);
        }
        source.transform.position = position;
        leased.Add(source);
        source.clip = audio.MotorClip(drive);
        source.volume = .145f;
        audio.DriveAt(source);
        return source;
    }

    private enum Kind { Gate, Deck, Moving }

    private sealed class Machine
    {
        private readonly Transform part;
        private readonly Kind kind;
        private readonly List<(MeshRenderer renderer, Mesh mesh)> panels = new();
        private readonly Bounds bounds;
        private Vector3 position, scale;
        private Quaternion rotation;
        private float progress, coast;
        private AudioSource voice;
        private bool drawing;

        internal Machine(Transform part, Kind kind)
        {
            this.part = part;
            this.kind = kind;
            position = part.position;
            rotation = part.rotation;
            scale = part.localScale;
            if (kind == Kind.Moving) return;

            progress = part.gameObject.activeSelf ? 1 : 0;
            Bounds extent = default;
            foreach (var panel in part.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!panel.enabled || !panel.TryGetComponent<MeshFilter>(out var filter) || !filter.sharedMesh) continue;
                if (panels.Count == 0) extent = panel.bounds;
                else extent.Encapsulate(panel.bounds);
                panels.Add((panel,filter.sharedMesh));
            }
            bounds = extent;
        }

        internal void Restore()
        {
            if (!drawing) return;
            foreach (var (panel, _) in panels) panel.forceRenderingOff = false;
            drawing = false;
        }

        // Draw only the transition. At rest Unity renders the original mesh.
        // The safety collider still locks immediately, even on a timed reversal.
        private bool Animate(float dt)
        {
            float target = part.gameObject.activeSelf ? 1 : 0;
            progress = Mathf.MoveTowards(progress,target,dt/(kind == Kind.Gate ? .32f : .48f));
            if (progress == target)
            {
                Restore();
                return false;
            }

            float amount = Mathf.Clamp(Mathf.SmoothStep(0,1,progress),.001f,.999f);
            var axis = bounds.size.x > bounds.size.z ? Vector3.right : Vector3.forward;
            var reach = Vector3.Scale(bounds.extents,axis);
            var pivot = bounds.center;
            if (kind == Kind.Deck)
            {
                Draw(pivot-reach,axis,amount*.5f);
                Draw(pivot+reach,axis,amount*.5f);
            }
            else
            {
                pivot.y = bounds.max.y;
                Draw(pivot,Vector3.up,amount);
            }
            drawing = true;
            return true;
        }

        private void Draw(Vector3 pivot, Vector3 axis, float amount)
        {
            var matrix = Matrix4x4.TRS(pivot,Quaternion.identity,Vector3.one-axis*(1-amount))
                * Matrix4x4.Translate(-pivot);
            foreach (var (panel, mesh) in panels)
            {
                panel.forceRenderingOff = true;
                var settings = new RenderParams(panel.sharedMaterial) { layer = panel.gameObject.layer };
                Graphics.RenderMesh(settings,mesh,0,matrix * panel.localToWorldMatrix);
            }
        }

        internal void Tick(RoomMachinery room, float dt, FacilityAudio.Drive drive)
        {
            bool moving = kind == Kind.Moving
                ? part.gameObject.activeInHierarchy && (position != part.position || rotation != part.rotation || scale != part.localScale)
                : Animate(dt);
            if (dt <= 0) return;
            if (moving) room.Moving = true;
            position = part.position;
            rotation = part.rotation;
            scale = part.localScale;
            if (!room.audio.Enabled)
            {
                if (voice) room.leased.Remove(voice);
                voice = null;
                return;
            }
            if (moving)
            {
                coast = .055f;
                var source = kind == Kind.Moving || panels.Count == 0 ? position : bounds.center;
                if (!voice) voice = room.Rent(source,drive);
                if (voice)
                {
                    voice.transform.position = source;
                    if (!voice.isPlaying) room.audio.DriveAt(voice);
                }
            }
            else if (voice && (coast -= dt) <= 0)
            {
                room.audio.DockAt(voice);
                room.leased.Remove(voice);
                voice = null;
            }
        }
    }
}
