using System.Collections.Generic;
using UnityEngine;
using Command = WorkshopDevice.Action;

public sealed partial class FacilityVisuals
{
    // One device can have two faces. Keep each instance independent of other
    // buttons with the same command on another floor.
    private sealed class Station
    {
        public WorkshopDevice device;
        public readonly List<Transform> joints = new();
        public readonly List<MeshRenderer> lights = new();
        public bool socket, accepted, active;
        public float elapsed, grip;
        public Material line;
    }

    private readonly Dictionary<WorkshopDevice,Station> controls = new();
    private readonly List<Station> changing = new();
    private readonly List<Station> docks = new();
    private Transform powerCell, gripPoint, lastHolder;
    private Vector3 lastPosition, contactOffset;
    private Station powered, remoteDock;

    private static string JointFor(Transform part) => part.name switch
    {
        "Socket jaw" or "Contact" => part.localPosition.x<0 ? "Left jaw" : "Right jaw",
        "Grip" or "Grip index" or "Toggle" => "Handle",
        "Push button" or "Key index" or "Send key" or "Shaft" or "Arrow" => "Press",
        _ => null
    };

    private static void MountJoint(Transform part,string joint)
    {
        if (joint==null) return;
        var root=part.parent;
        var pivot=root.Find(joint);
        if (!pivot)
        {
            pivot=Child(root,joint);
            if (joint=="Handle") pivot.localPosition=new Vector3(0,0,-.142f);
        }
        part.SetParent(pivot,true);
    }

    private void RegisterFace(WorkshopDevice device,Transform root,Control kind)
    {
        if (!controls.TryGetValue(device,out var station))
            controls.Add(device,station=new Station {device=device, socket=kind==Control.Socket});
        foreach (Transform part in root)
            if (part.name is "Left jaw" or "Right jaw" or "Handle" or "Press") station.joints.Add(part);
        var lamp=Detail("Control light",root,new Vector3(0,.18f,-.15f),new Vector3(.32f,.04f,.03f),idleLight);
        station.lights.Add(lamp.GetComponent<MeshRenderer>());
    }

    private void RegisterPanel(WorkshopDevice device)
    {
        // Puzzle faces can slide, rotate or change colour independently.
        var station=new Station {device=device, socket=device.Command is Command.BreakerWall or Command.BreakerCar or Command.TransmissionPort};
        var panel=Child(device.transform,"Panel trim");
        if (device.Command==Command.BreakerWall) panel.localRotation=Quaternion.Euler(0,device.name=="Breaker Feed" ? 90 : -90,0);
        var lamp=Detail("Panel signal",panel,new Vector3(0,.414f,-.51f),
            new Vector3(.54f,.066f,.04f),idleLight);
        station.lights.Add(lamp.GetComponent<MeshRenderer>());
        controls.Add(device,station);
    }

    private void Animate(Station station,bool accepted)
    {
        station.accepted=accepted;
        station.elapsed=0;
        if (!station.active) changing.Add(station);
        station.active=true;
        DrawStation(station,0);
    }

    internal void Operate(WorkshopDevice device,bool accepted,bool inserted)
    {
        if (!controls.TryGetValue(device,out var station)) return;
        if (accepted && inserted && station.socket)
        {
            // Some consoles load a carrier several metres away.
            remoteDock=station;
            contactOffset=powerCell.position-device.transform.position;
        }
        RefreshDock();
        Animate(station,accepted);
    }

    private void RefreshDock()
    {
        lastHolder=powerCell.parent;
        lastPosition=powerCell.position;
        Station next=null;
        if (lastHolder && lastHolder!=gripPoint)
        {
            if (remoteDock!=null && (lastPosition-remoteDock.device.transform.position-contactOffset).sqrMagnitude<.0025f)
                next=remoteDock;
            else
            {
                float closest=.6f*.6f;
                foreach (var dock in docks)
                {
                    float distance=(dock.device.transform.position-lastPosition).sqrMagnitude;
                    if (distance>=closest || !dock.device.gameObject.activeInHierarchy) continue;
                    next=dock;
                    closest=distance;
                }
            }
        }
        if (next!=remoteDock) remoteDock=null;
        if (powered==next) return;
        var old=powered;
        powered=next;
        if (old!=null) Animate(old,true);
        if (next!=null) Animate(next,true);
    }

    private void LateUpdate()
    {
        if (!powerCell || Time.deltaTime<=0) return;
        if (powerCell.parent!=lastHolder || (lastHolder && lastHolder!=gripPoint && lastPosition!=powerCell.position))
            RefreshDock();
        for (int i=changing.Count-1;i>=0;i--)
        {
            var station=changing[i];
            station.elapsed+=Time.deltaTime;
            station.active=station.elapsed<.36f;
            DrawStation(station,Time.deltaTime);
            if (!station.active) changing.RemoveAt(i);
        }
    }

    private void DrawStation(Station station,float delta)
    {
        bool live=powered==station;
        bool error=station.active && !station.accepted;
        var light=error ? faultLight : live || station.active ? liveLight : idleLight;
        foreach (var lamp in station.lights) lamp.sharedMaterial=light;
        if (station.line) station.line.SetFloat("_Power",live || (!station.socket && station.active && !error) ? 1 : 0);
        station.grip=Mathf.MoveTowards(station.grip,live ? 1 : 0,delta*6);
        float stroke=station.active ? Mathf.Sin(Mathf.PI*Mathf.Min(1,station.elapsed/.26f)) : 0;
        if (error) stroke*=.23f;
        foreach (var joint in station.joints)
        {
            switch (joint.name)
            {
                case "Handle": joint.localRotation=Quaternion.Euler(19-64*stroke,0,0); break;
                case "Press": joint.localPosition=Vector3.forward*(.028f*stroke); break;
                default:
                    float gap=.055f*(1-station.grip);
                    joint.localPosition=Vector3.right*(joint.name=="Left jaw" ? -gap : gap);
                    break;
            }
        }
        if (station.joints.Count==0)
            foreach (var lamp in station.lights) lamp.transform.localScale=new Vector3(.54f+.34f*stroke,.066f,.04f);
    }

    internal void ResetStationFeedback()
    {
        var previous=powered;
        powered=remoteDock=null;
        lastHolder=null;
        foreach (var station in changing)
        {
            station.active=false;
            DrawStation(station,1);
        }
        changing.Clear();
        if (previous!=null) DrawStation(previous,1);
    }
}
