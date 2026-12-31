using System;
using System.Collections.Generic;
using UnityEngine;
using Command = WorkshopDevice.Action;

public sealed partial class FacilityVisuals
{
    private readonly List<Mesh> controlMeshes = new();
    private enum Control { Socket, Lever, Blue, Green, Left, Right }

    private static Control ControlFor(Command action, string finish)
    {
        switch (action)
        {
            case Command.SortWest: case Command.CrossWest: return Control.Left;
            case Command.SortEast: case Command.CrossEast: return Control.Right;
            case Command.BalanceLiftA: case Command.BalanceLiftB: case Command.BalanceShutter:
            case Command.PressBrake: case Command.DrainFloat: case Command.CoreLift:
            case Command.CoolingValve: case Command.ExchangeInlet: case Command.ExchangeOutlet:
            case Command.SteamExhaust: case Command.MagnetSend:
            case Command.HubFeed: case Command.WingSocket: case Command.AnnexSocket: case Command.TestFeed:
            case Command.IsolationSocket: case Command.LoadSocket: case Command.ReturnSocket:
            case Command.LogisticsLoad: case Command.ShipSocket: case Command.LinkSocket:
            case Command.YardFeed: case Command.CanalFeed: case Command.RailFeed:
            case Command.MagnetEntry: case Command.MagnetService: case Command.MagnetExit:
            case Command.HatchFeed: case Command.PressEntry: case Command.PressMiddle:
            case Command.PressEnd: case Command.DrainPump: case Command.FerryEngine:
            case Command.FerryWinch: case Command.CoreEngine: case Command.CorePump:
            case Command.CoolingFan: case Command.CoolingPump: case Command.ExchangeFan:
            case Command.ExchangeDrive: case Command.PressureCompressor: case Command.PressureFan:
            case Command.PressureCooler: case Command.TurbineDrive: case Command.TurbineFan:
            case Command.TurbineCondenser: case Command.BranchPump: case Command.BranchFilter:
            case Command.BranchReturn: case Command.PurePump: case Command.PureProcess:
            case Command.BlowerFeed: case Command.SteamInlet: case Command.SteamBridge:
            case Command.FrostMotor: case Command.FrostFirst: case Command.FrostSecond:
            case Command.ThawPump: case Command.ManifoldSocket: case Command.CascadePump:
            case Command.EmergencySocket: case Command.PumpFeed: case Command.TransformerFeed:
            case Command.CableSocket: case Command.OpticalSocket: case Command.FeedPort:
            case Command.RotorPort: case Command.GeneratorDock:
                return Control.Socket;
            default:
                if (finish.EndsWith("Cell",StringComparison.Ordinal)) return Control.Lever;
                return finish.EndsWith("Power",StringComparison.Ordinal) ? Control.Blue : Control.Green;
        }
    }

    // Build each face once from the same parts as the hub. Share the meshes across all rooms.
    private GameObject BuildFace(Control kind, Material frame, Action<Transform,Control> face)
    {
        var parts = new GameObject("Control parts");
        parts.SetActive(false);
        Detail("Inset",parts.transform,new Vector3(0,0,-.116f),new Vector3(.59f,.38f,.04f),frame);
        face(parts.transform,kind);
        // Do not weld buttons to their bezels or opposing socket jaws together.
        var groups = new Dictionary<(Material finish, string joint),List<CombineInstance>>();
        foreach (Transform part in parts.transform)
        {
            var mat = part.GetComponent<MeshRenderer>().sharedMaterial;
            var key=(mat,JointFor(part));
            if (!groups.TryGetValue(key,out var group)) groups[key]=group=new List<CombineInstance>();
            group.Add(new CombineInstance {mesh=part.GetComponent<MeshFilter>().sharedMesh,transform=part.localToWorldMatrix});
        }
        var model = new GameObject(kind+" control");
        model.SetActive(false);
        foreach (var pair in groups)
        {
            var mesh = new Mesh {name=kind+" "+pair.Key.finish.name};
            mesh.CombineMeshes(pair.Value.ToArray());
            controlMeshes.Add(mesh);
            var part=Detail(mesh.name,model.transform,Vector3.zero,Vector3.one,pair.Key.finish);
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
            MountJoint(part,pair.Key.joint);
        }
        Destroy(parts);
        return model;
    }

    // Scene builders create the backplate immediately before the live lettering.
    // Index by position, not caption: names repeat and several displays change during play.
    private void DressStations(List<WorkshopDevice> devices,Transform hub,Transform yard,Material housing,
        Material frame,Material sign,Action<Transform,Control> face)
    {
        var stations = new Dictionary<WorkshopDevice,List<Transform>>();
        var models = new Dictionary<Control,GameObject>();
        var boards = new List<Transform>();
        var rails = Finish("Brushed rails",5,new Color(.29f,.41f,.48f));
        var byDepth = new Dictionary<int,List<WorkshopDevice>>();
        WorkshopSign template=null;
        foreach (var device in devices)
        {
            // These are puzzle pieces or integrated wall panels, not free-standing controls.
            if (device.Command is Command.CircuitTile or Command.YardSlide or Command.TransmissionRoll
                or Command.BreakerWall or Command.BreakerCar or Command.TransmissionPort)
            {
                RegisterPanel(device);
                continue;
            }
            stations.Add(device,new List<Transform>(2));
            int bucket=Mathf.FloorToInt(device.transform.position.z);
            if (!byDepth.TryGetValue(bucket,out var row)) byDepth[bucket]=row=new List<WorkshopDevice>();
            row.Add(device);
        }
        foreach (var label in FindObjectsByType<WorkshopSign>(FindObjectsInactive.Include))
        {
            var t = label.transform;
            if (!t.parent || t.IsChildOf(hub) || t.IsChildOf(yard) || t.GetSiblingIndex()==0) continue;
            var panel = t.parent.GetChild(t.GetSiblingIndex()-1);
            if (!panel.name.EndsWith(" Panel",StringComparison.Ordinal) || panel.lossyScale.z>.1f) continue;
            if (t.parent.name=="TX Keypad" || t.parent.name.StartsWith("Pallet ",StringComparison.Ordinal)) continue;
            if (!template && label.GetComponent<TextMesh>().anchor==TextAnchor.MiddleCenter && t.childCount==0)
                template=label;
            var center = panel.position;
            WorkshopDevice owner = null;
            float best = float.MaxValue;
            int z=Mathf.FloorToInt(center.z);
            for (int i=z-1;i<=z+1;i++)
            {
                if (!byDepth.TryGetValue(i,out var row)) continue;
                foreach (var device in row)
                {
                    var delta = center - device.transform.position;
                    if (delta.y>.96f || Mathf.Abs(delta.y)<.27f || delta.y<-.52f) continue;
                    float distance = delta.x*delta.x + delta.z*delta.z;
                    if (distance>.18f) continue;
                    float score = distance + .05f*Mathf.Abs(Mathf.Abs(delta.y)-.58f);
                    if (device.transform.parent!=t.parent) score+=.25f;
                    if (score>=best) continue;
                    best=score;
                    owner=device;
                }
            }
            if (owner && !stations[owner].Exists(other=>Vector3.Dot(panel.forward,other.forward)>.9f))
                stations[owner].Add(panel);
            else boards.Add(panel);
        }

        foreach (var pair in stations)
        {
            var device=pair.Key;
            var body=device.transform;
            var renderer=device.GetComponent<MeshRenderer>();
            var kind=ControlFor(device.Command,renderer.sharedMaterial.name);
            if (!models.TryGetValue(kind,out var model)) models[kind]=model=BuildFace(kind,frame,face);
            renderer.sharedMaterial=housing;
            var size=body.lossyScale;
            // Cancel the primitive's dimensions so moving decks carry the complete assembly.
            var mount=new GameObject("Console mount").transform;
            mount.SetParent(body,false);
            mount.localScale=new Vector3(1/size.x,1/size.y,1/size.z);
            bool sideways=size.z>size.x;
            float depth=sideways ? size.x : size.z;
            float width=sideways ? size.z : size.x;
            float scale=Mathf.Min(1,width/.61f,size.y/.4f);
            void AddFace(Quaternion rotation)
            {
                var key=Instantiate(model,mount,false);
                key.transform.rotation=rotation;
                key.transform.localScale=Vector3.one*scale;
                key.transform.position=body.position-key.transform.forward*(depth*.5f-.102f*scale);
                key.SetActive(true);
                RegisterFace(device,key.transform,kind);
            }

            if (pair.Value.Count==0)
            {
                // Some early controls only had an interaction prompt. Use its existing wording.
                if (template && !string.IsNullOrWhiteSpace(device.Label))
                {
                    string caption=device.Label;
                    var plate=Detail(caption+" Panel",mount,Vector3.up*.55f,new Vector3(2.1f,.31f,.04f),sign);
                    var copy=Instantiate(template,mount,false);
                    copy.name=caption+" Sign";
                    copy.transform.localScale=Vector3.one;
                    copy.GetComponent<TextMesh>().text=caption;
                    copy.gameObject.SetActive(true);
                    FitNameplate(plate,mount,depth,width,size.y,frame,sign,rails);
                }
                AddFace(body.rotation);
                AddFace(body.rotation*Quaternion.Euler(0,180,0));
            }
            foreach (var panel in pair.Value)
            {
                AddFace(panel.rotation);
                FitNameplate(panel,mount,depth,width,size.y,frame,sign,rails);
            }
        }
        foreach (var model in models.Values) Destroy(model);
        foreach (var panel in boards) AnchorBoard(panel,frame,sign,rails);
    }

    private void FitNameplate(Transform panel,Transform mount,float depth,float width,float height,Material frame,Material sign,Material rails)
    {
        var text=panel.parent.GetChild(panel.GetSiblingIndex()+1).GetComponent<TextMesh>();
        var support=new GameObject("Nameplate mount").transform;
        support.SetParent(mount,false);
        support.rotation=panel.rotation;
        // The blower's cell rail rises through the normal upper sign position.
        bool lower=panel.position.y<mount.position.y || panel.name=="하층 송풍기 Panel";
        float y=lower ? -.43f : Mathf.Max(.53f,height*.5f+.25f);
        float z=-depth*.5f;
        float span=Mathf.Min(panel.lossyScale.x,Mathf.Clamp(.24f+text.text.Length*.192f,.8f,2.25f));
        // Leave room for the changing measurement on the reference meter.
        if (panel.name=="기준 미측정 Panel") span=panel.lossyScale.x;
        if (panel.name=="배전반 Panel") span=1.22f;
        float offset=lower ? .27f : .31f;
        foreach (int side in new[]{-1,1})
            Detail("Bracket",support,new Vector3(side*Mathf.Min(.32f,width*.42f),y*.56f,z+.07f),
                new Vector3(.075f,Mathf.Abs(y)*.76f,.125f),rails);
        Detail("Nameplate rim",support,new Vector3(0,y,z+.035f),new Vector3(span+.06f,offset+.055f,.09f),frame);
        panel.position=support.TransformPoint(new Vector3(0,y,z-.023f));
        panel.localScale=new Vector3(span,offset,.04f);
        panel.GetComponent<MeshRenderer>().sharedMaterial=sign;
        text.transform.position=panel.position-panel.forward*.028f+Vector3.up*.018f;
        text.characterSize=Mathf.Min(.041f,span/(5.5f*Mathf.Max(1,text.text.Length)));
    }

    // Keep live readouts in place. Short standoffs meet walls, high signs hang from
    // the nearest slab, and low signs use posts on the same platform as their owner.
    private void AnchorBoard(Transform panel,Material frame,Material sign,Material rails)
    {
        var size=panel.lossyScale;
        var parent=panel.parent;
        if (size.x<.6f || parent.name=="Breaker Socket Label") return;
        var pos=panel.position;
        var renderer=panel.GetComponent<MeshRenderer>();
        var label=parent.GetChild(panel.GetSiblingIndex()+1).GetComponent<TextMesh>();
        // The water meters update during play. Give the longest reading room on a single line.
        if (parent.name=="Purification Hall" && size.x>5.9f)
        {
            label.characterSize=.054f;
            label.transform.position+=Vector3.up*.02f;
            bool entrance=pos.z<1000;
            if (panel.name=="수량 Panel")
            {
                var center=new Vector3(pos.x,entrance?7.55f:7.175f,pos.z+.11f);
                float height=entrance?1.25f:1.79f;
                Detail("Meter cabinet",parent,parent.InverseTransformPoint(center),new Vector3(6.2f,height,.15f),frame);
                foreach (int side in new[]{-1,1})
                    Detail("Meter rail",parent,parent.InverseTransformPoint(center+Vector3.right*side*3.07f),
                        new Vector3(.1f,height,.19f),rails);
            }
        }
        else if (size.x>=1.8f && label.characterSize<.034f)
            label.characterSize=.034f;
        renderer.sharedMaterial=sign;
        var mount=new GameObject("Sign bracket").transform;
        mount.SetParent(parent,false);
        mount.SetPositionAndRotation(pos,panel.rotation);
        var scale=parent.lossyScale;
        mount.localScale=new Vector3(1/scale.x,1/scale.y,1/scale.z);
        float back=size.z*.5f+.024f;
        Detail("Board rim",mount,new Vector3(0,0,back),new Vector3(size.x+.055f,size.y+.055f,.06f),frame);
        if (parent.name=="Purification Hall" && size.x>5.9f && panel.name!="수량 Panel") return;
        if (parent.name=="Freight Ferry")
        {
            // Short arm to the cabinet, so the support moves with the ship.
            Detail("Deck bracket",mount,new Vector3(0,-.4f,.24f),new Vector3(.08f,.8f,.09f),rails);
            Detail("Bracket cap",mount,new Vector3(0,0,.14f),new Vector3(.08f,.08f,.24f),rails);
            return;
        }
        if (Physics.Raycast(pos,panel.forward,out var wall,.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
        {
            if (wall.distance>back)
                Detail("Wall bracket",mount,new Vector3(0,0,wall.distance/2),new Vector3(size.x*.55f,.13f,wall.distance),frame);
            return;
        }
        float roof=pos.z<170 || (pos.z>1400 && pos.z<1448) ? 10.91f : pos.z>2070 ? 15.91f : 21.91f;
        float length=Mathf.Max(.3f,roof-pos.y);
        Vector3 origin=pos+panel.forward*back;
        if (Physics.Raycast(origin,Vector3.up,out var above,length,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            length=above.distance;
        if (pos.y<roof && Physics.Raycast(origin,Vector3.down,out var below,Mathf.Min(length,2.15f),Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            length=-below.distance;
        if (Mathf.Abs(length)<size.y*.5f) return;
        foreach (int side in new[]{-1,1})
            Detail("Sign rail",mount,new Vector3(side*size.x*.39f,length/2,back),
                new Vector3(.06f,Mathf.Abs(length),.065f),rails);
    }
}
