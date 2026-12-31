using UnityEngine;
using Command = WorkshopDevice.Action;

public sealed partial class FacilityVisuals
{
    private void InstallStationWiring(Transform cell,Transform hand)
    {
        powerCell=cell;
        gripPoint=hand;
        Physics.SyncTransforms();
        foreach (var station in controls.Values)
        {
            if (station.socket) docks.Add(station);
            if (station.socket || station.device.Command is Command.Send or Command.SortWest or Command.SortEast
                or Command.CrossWest or Command.CrossEast or Command.InductionSend or Command.InductionTake)
                WireStation(station);
            DrawStation(station,1);
        }
    }

    // Explicit pairs only. Physical proximity alone doesn't imply a shared circuit.
    private static bool Supplies(Command from,Command to) => from switch
    {
        Command.Send => to==Command.Route,
        Command.WingSocket => to==Command.WingRoute,
        Command.AnnexSocket => to is Command.AnnexToMiddle or Command.AnnexTrack,
        Command.TestFeed => to==Command.TestSelect,
        Command.IsolationSocket => to==Command.IsolationCycle,
        Command.LoadSocket => to is Command.LoadAccess or Command.LoadExhaust or Command.LoadTransfer,
        Command.ReturnSocket => to==Command.ReturnArm,
        Command.LogisticsLoad => to==Command.LogisticsSend,
        Command.SortWest or Command.SortEast => to==Command.SortRecall,
        Command.LinkSocket => to is Command.Link12 or Command.Link23,
        Command.RailFeed => to is Command.RailFirst or Command.RailSecond,
        Command.PressEntry or Command.PressMiddle or Command.PressEnd => to==Command.PressAdvance,
        Command.FerryEngine => to==Command.FerrySend,
        Command.CoreEngine => to==Command.CoreLaunch,
        Command.ExchangeDrive => to==Command.ExchangeSend,
        Command.PressureCompressor => to==Command.PressurePipe,
        Command.TurbineDrive => to==Command.TurbineBrake,
        Command.BranchPump => to==Command.BranchValve,
        Command.PurePump => to is Command.PureFill or Command.PureFilter or Command.PureDrain,
        Command.PureProcess => to==Command.PureRoute,
        Command.BlowerFeed => to==Command.BlowerDuct,
        Command.SteamInlet => to==Command.SteamSend,
        Command.ManifoldSocket => to is Command.ManifoldLeft or Command.ManifoldRight,
        Command.CascadePump => to==Command.CascadeValve,
        Command.EmergencySocket => to is Command.Starter or Command.Bypass,
        Command.PumpFeed => to==Command.Starter,
        Command.TransformerFeed => to==Command.TransformerLift,
        Command.CableSocket => to==Command.CableFeed,
        Command.OpticalSocket => to==Command.OpticalWinch,
        Command.FeedPort => to==Command.FeedRail,
        Command.GeneratorDock => to==Command.GeneratorRoute,
        _ => false
    };

    private void WireStation(Station station)
    {
        var body=station.device.transform;
        var size=body.lossyScale;
        var root=Child(body,"Station wiring");
        root.localScale=new Vector3(1/size.x,1/size.y,1/size.z);
        var line=station.line=Finish(body.name+" feed",12,station.socket ?
            new Color(.17f,.87f,1f) : new Color(1f,.66f,.14f));
        var top=body.position-Vector3.up*(size.y*.5f-.015f)-body.forward*.15f;
        // Wall panels have no column. Terminate inside the panel itself.
        if (station.device.Command is Command.TransmissionPort or Command.BreakerCar or Command.BreakerWall)
        {
            var panel=body.Find("Panel trim");
            var edge=panel.TransformPoint(0,-.37f,-.51f)-panel.forward*.018f;
            Cable(root,line,0,edge-panel.right*.2f,edge+panel.right*.2f);
            return;
        }

        bool grounded=Physics.Raycast(body.position+body.right*.33f-Vector3.up*.36f,Vector3.down,
            out var hit,1.1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
            && hit.normal.y>.98f && hit.distance>.36f;
        var foot=top;
        foot.y=grounded ? hit.point.y+.022f : top.y-.42f;
        Detail("Conduit backing",root,root.InverseTransformPoint((top+foot)*.5f+body.forward*.05f),
            new Vector3(.21f,top.y-foot.y,.08f),idleLight);
        float run=Cable(root,line,0,top,foot);
        Detail("Cable gland",root,root.InverseTransformPoint(foot),new Vector3(.24f,.09f,.19f),idleLight);
        if (!grounded) return;

        // Connect only across continuous decking on the same moving assembly.
        // Keep the furthest terminal per side to avoid overlapping segments.
        foreach (int side in new[]{-1,1})
        {
            Vector3 end=foot;
            foreach (var target in controls.Keys)
            {
                var other=target.transform;
                if (!Supplies(station.device.Command,target.Command) || other.parent!=body.parent) continue;
                var offset=other.position-body.position;
                if (Mathf.Abs(offset.y)>.08f || Mathf.Abs(offset.z)>1.6f || Mathf.Abs(offset.x)>8.1f
                    || side*offset.x<=Mathf.Abs(end.x-foot.x)) continue;
                var point=foot+offset;
                point.y=foot.y;
                var turn=new Vector3(point.x,foot.y,foot.z);
                if (HasDeck(foot,turn) && HasDeck(turn,point)) end=point;
            }
            if (end==foot) continue;
            var corner=new Vector3(end.x,foot.y,foot.z);
            float length=Cable(root,line,run,foot,corner);
            if (Mathf.Abs(end.z-foot.z)>.08f) Cable(root,line,length,corner,end);
            Detail("Terminal cap",root,root.InverseTransformPoint(end),new Vector3(.25f,.09f,.33f),idleLight);
        }
    }

    private static bool HasDeck(Vector3 from,Vector3 to)
    {
        int steps=Mathf.CeilToInt(Vector3.Distance(from,to)/.32f);
        for (int i=1;i<=steps;i++)
        {
            var sample=Vector3.Lerp(from,to,(float)i/steps);
            if (!Physics.Raycast(sample+Vector3.up*.06f,Vector3.down,.12f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return false;
        }
        return true;
    }
}
