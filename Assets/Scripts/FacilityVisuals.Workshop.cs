using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Command = WorkshopDevice.Action;

public sealed partial class FacilityVisuals
{
    private WorkshopHub maintenanceHub;
    private readonly Dictionary<Command,Transform> hubControls = new();
    private readonly Dictionary<Command,MeshRenderer> statusLights = new();
    private Material supplyLine, bridgeLine, doorLine, idleLight, liveLight, faultLight;
    private Transform latch, leftClamp, rightClamp;
    private Coroutine motion, pulse;
    private Transform pressed;
    private float clampAmount, latchAmount;

    private void WireWorkshop(WorkshopHub hub, Material frame)
    {
        maintenanceHub = hub;
        var cyan = new Color(.17f,.87f,1f);
        supplyLine = Finish("Workshop feeder",12,cyan);
        bridgeLine = Finish("Bridge circuit",12,cyan);
        doorLine = Finish("Freight circuit",12,new Color(1f,.66f,.14f));
        idleLight = Finish("Standby",5,new Color(.13f,.2f,.23f));
        liveLight = Finish("Online",5,new Color(.3f,1f,.7f));
        faultLight = Finish("Interlock",5,new Color(1f,.15f,.05f));

        // The pair of risers hugs the fixed east divider. Only the middle span
        // travels with the retractable bridge. All cable channels are visual only.
        const float floor=.022f, upper=3.422f;
        Cable(hub.transform,supplyLine,0,
            new(-9,floor,8),new(-9,floor,7.3f),new(11.8f,floor,7.3f),
            new(11.8f,floor,11.81f),new(11.8f,upper,11.81f),new(9,upper,11.81f),new(9,upper,11.45f));
        float run=Cable(hub.transform,bridgeLine,0,
            new(9,upper,11.45f),new(9,upper,10.85f),new(5,upper,10.85f));
        Cable(hub.Bridge,bridgeLine,run,new(5,upper,10.85f),new(-5,upper,10.85f));
        Cable(hub.transform,doorLine,0,
            new(9,upper,11.45f),new(12.12f,upper,11.45f),new(12.12f,upper,11.81f),
            new(12.12f,floor,11.81f),new(12.12f,floor,11.48f),new(4.5f,floor,11.48f),
            new(4.5f,floor,13.25f),new(-1.92f,floor,13.25f),new(-1.92f,floor,12.25f));
        Cable(hub.transform,doorLine,0,new(-1.49f,floor,13.25f),new(-1.49f,floor,13.44f),
            new(-1.49f,2.53f,13.44f),new(0,2.53f,13.44f));

        foreach (var pair in hubControls)
        {
            var indicator = pair.Key==Command.HubFeed
                ? new Vector3(0,-.39f,-.146f) : new Vector3(0,-.194f,-.145f);
            var strip=Detail("Status bezel",pair.Value,indicator,new Vector3(.38f,.054f,.037f),frame);
            var lamp=Detail("Status light",strip,new Vector3(0,0,-.55f),new Vector3(.86f,.68f,.14f),idleLight);
            statusLights.Add(pair.Key,lamp.GetComponent<MeshRenderer>());
        }
        latch=Pivot(Command.HubLock,"Lock pivot",new Vector3(0,0,-.142f),"Grip","Grip index","Toggle");
        foreach (Command key in new[]{Command.HubRoute,Command.HubReturn,Command.WorkshopExit})
            Pivot(key,"Plunger",Vector3.zero,"Push button","Key index");
        var socket=hubControls[Command.HubFeed];
        leftClamp=Child(socket,"Left clamp");
        rightClamp=Child(socket,"Right clamp");
        foreach (Transform part in socket.GetComponentsInChildren<Transform>())
            if (part.name is "Socket jaw" or "Contact")
                part.SetParent(part.localPosition.x<0 ? leftClamp : rightClamp,true);
        hub.StateApplied+=RefreshWorkshop;
        RefreshWorkshop(true);
    }

    private static Transform Child(Transform parent,string title)
    {
        var pivot=new GameObject(title).transform;
        pivot.SetParent(parent,false);
        return pivot;
    }

    private Transform Pivot(Command key,string title,Vector3 position,params string[] parts)
    {
        var root=hubControls[key];
        var pivot=Child(root,title);
        pivot.localPosition=position;
        foreach (var part in parts) root.Find(part).SetParent(pivot,true);
        return pivot;
    }

    private float Cable(Transform owner,Material material,float offset,params Vector3[] points)
    {
        var properties=new MaterialPropertyBlock();
        for (int i=1;i<points.Length;i++)
        {
            var delta=points[i]-points[i-1];
            float length=delta.magnitude;
            var part=Detail("Recessed conduit",owner,owner.InverseTransformPoint((points[i]+points[i-1])*.5f),
                new Vector3(.16f,.044f,length+.008f),material);
            part.rotation=Quaternion.LookRotation(delta,Mathf.Abs(delta.y)>.01f ? Vector3.forward : Vector3.up);
            properties.SetFloat("_Run",offset);
            part.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
            offset+=length;
        }
        return offset;
    }

    private void RefreshWorkshop(bool restoring)
    {
        var hub=maintenanceHub;
        supplyLine.SetFloat("_Power",hub.Powered ? 1 : 0);
        bridgeLine.SetFloat("_Power",hub.Powered && !hub.Diverted ? 1 : 0);
        doorLine.SetFloat("_Power",hub.Powered && hub.Diverted ? 1 : 0);
        CancelPulse();
        if (motion!=null) StopCoroutine(motion);
        float clamp=hub.Powered ? 1 : 0;
        float locked=hub.Secured ? 1 : 0;
        if (restoring) { motion=null; Pose(clamp,locked); }
        else motion=StartCoroutine(Actuate(clamp,locked));
    }

    private void Pose(float clamp,float locked)
    {
        clampAmount=clamp;
        latchAmount=locked;
        leftClamp.localPosition=Vector3.left*(1-clamp)*.065f;
        rightClamp.localPosition=-leftClamp.localPosition;
        latch.localRotation=Quaternion.Euler(Mathf.Lerp(25,-55,locked),0,0);
    }

    private IEnumerator Actuate(float clamp,float locked)
    {
        float start=clampAmount, angle=latchAmount;
        for (float t=0;t<1;t+=Time.deltaTime/.23f)
        {
            Pose(Mathf.SmoothStep(start,clamp,t),Mathf.SmoothStep(angle,locked,t));
            yield return null;
        }
        Pose(clamp,locked);
        motion=null;
    }

    private void CancelPulse()
    {
        if (pulse!=null) StopCoroutine(pulse);
        if (pressed) pressed.localPosition=Vector3.zero;
        pressed=null;
        pulse=null;
        var hub=maintenanceHub;
        statusLights[Command.HubFeed].sharedMaterial=hub.Powered ? liveLight : idleLight;
        statusLights[Command.HubRoute].sharedMaterial=hub.Powered ? liveLight : idleLight;
        statusLights[Command.HubReturn].sharedMaterial=hub.ReturnOpen ? liveLight : idleLight;
        statusLights[Command.HubLock].sharedMaterial=hub.Secured ? liveLight : idleLight;
        statusLights[Command.WorkshopExit].sharedMaterial=hub.Secured && !hub.Powered ? liveLight : idleLight;
    }

    internal void PulseWorkshopControl(Command key,bool accepted)
    {
        if (!hubControls.ContainsKey(key)) return;
        CancelPulse();
        pulse=StartCoroutine(Press(key,accepted));
    }

    private IEnumerator Press(Command key,bool accepted)
    {
        pressed=hubControls[key].Find("Plunger");
        statusLights[key].sharedMaterial=accepted ? liveLight : faultLight;
        for (float t=0;t<1;t+=Time.deltaTime/.28f)
        {
            if (pressed) pressed.localPosition=Vector3.forward*(Mathf.Sin(t*Mathf.PI)*.029f);
            yield return null;
        }
        pulse=null;
        CancelPulse();
    }
}
