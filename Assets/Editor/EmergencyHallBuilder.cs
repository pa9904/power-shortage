using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class EmergencyHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material mint, Material amber, Material water)
    {
        const float origin = 1430, top = EmergencyHall.Height;
        var hall = new GameObject("Emergency Hall").AddComponent<EmergencyHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "emergency", hall);

        Transform Group(string name, float x, float y, float z)
        {
            var t = Marker("Emergency "+name,x,y,z+origin);
            t.SetParent(root);
            return t;
        }
        void Bind(string name, GameObject obj) => Set(hall,name,obj);
        GameObject Box(string name, float x,float y,float z, float w,float h,float d, Material mat,
            Transform parent=null, bool solid=true)
        {
            string id = "Emergency "+name;
            var obj = solid ? Block(id,x,y,z+origin,w,h,d,mat) : Strip(id,x,y,z+origin,w,h,d,mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        void Guard(float x,float z,float w,float d,Transform parent=null,float level=top)
        {
            Box("Guard",x,level+.53f,z,w,1.06f,d,steel,parent);
            Box("Stripe",x,level+1.07f,z,w,.04f,d,amber,parent,false);
        }
        void Sign(string text,float x,float y,float z,float width,float yaw=0,Transform parent=null)
        {
            Label(parent ? parent : root,floor,text,x,y,origin+z,yaw,width).characterSize=.053f;
        }
        void Console(string id, Action action,string title,float x,float y,float z,Material mat,
            string lamp=null,Transform parent=null,bool both=false)
        {
            var holder = parent ? parent : root;
            var d = CreateDevice("Emergency "+id,x,y+1.18f,z+origin,mat,steel,action,title,y);
            d.transform.SetParent(holder);
            GameObject.Find("Emergency "+id+" Stand").transform.SetParent(holder);
            float yaw = y == top && z > 2 && Mathf.Abs(x) > 10 ? Mathf.Sign(x)*32 : 0;
            Sign(title,x,y+1.94f,z,2.26f,yaw,holder);
            if (both) Sign(title,x,y+1.94f,z+.08f,2.26f,180,holder);
            if (lamp!=null) Bind(lamp,Box("Lamp",x,y+1.51f,z,.7f,.1f,.24f,mint,holder,false));
        }

        Set(stage,"emergencyStart",Group("Start",0,.04f,-23.8f));
        Set(hall,"socket",Group("Socket",0,1.18f,-20.36f));
        Box("South Floor",0,-.22f,-18.5f,38,.4f,13,floor);
        Box("Basin",0,-.8f,3,38,.4f,30,steel);
        Box("South Wall",0,5,-25,38,12,.4f,steel);
        Box("North Wall",0,5,18,38,12,.4f,steel);
        foreach (int side in new[]{-1,1})
        {
            Box("Wall",side*19,5,-3.5f,.4f,12,43,steel);
            Box("Pipe",side*18.4f,9,-3,.42f,.42f,40,side<0?blue:amber);
            Box("Support",side*8,4,-11,1,9,1,steel);
            Guard(side*7,-12,10,.14f,null,0);
            Guard(side*2,-14,.14f,4,null,0);
            Box("Channel Wall",side*12,1.55f,-8,.25f,3.2f,20,steel);
            Box("Wall",side*17.75f,1.65f,-18,2.5f,3.4f,.3f,steel);
            Box("Wall",side*12.75f,1.65f,-18,1.5f,3.4f,.3f,steel);
        }
        foreach (int z in new[]{-19,-9,1,11})
        {
            Box("Header",0,10.4f,z,38,.6f,.5f,steel);
            Box("Light",0,10.05f,z,26,.08f,.25f,mint,null,false);
        }
        Console("SocketPanel",Action.EmergencySocket,"배전반",0,0,-20,blue);
        Console("Main",Action.Starter,"기동기 직결",-3.7f,0,-18.5f,amber,"starterLight");
        Console("Aux",Action.Bypass,"보조 회로",3.7f,0,-18.5f,amber,"bypassLight");
        Sign("복귀 수로",-15,3.8f,-18,3.5f);
        Sign("배전반으로",-15,3.8f,-17.92f,3.5f,180);
        Sign("발전동 출구",15,3.8f,-18,3.5f);
        Bind("exitGate",Box("Exit Shutter",15,1.65f,-18,3,3.4f,.25f,blue));
        Box("Exit Floor",15.5f,-.22f,-7,7,.4f,10,floor);
        Box("End Wall",15.5f,1.65f,-2,7,3.4f,.3f,steel);
        Console("Exit",Action.EmergencyExit,"전력실 나가기",15,0,-5,mint);

        // The south lift docks directly against the longitudinal bridge.
        Guard(0,-11.96f,4,.12f,null,0);
        var lift=Group("Lift",0,0,-14);
        Set(hall,"lift",lift);
        Box("Lift Deck",0,-.2f,-14,4,.4f,4,amber,lift);
        foreach(int side in new[]{-1,1})
        {
            Guard(1.93f*side,-14,.12f,4,lift,0);
            Box("Guide",2.24f*side,3.6f,-13,.32f,7.2f,.4f,steel);
            Guard(1.94f*side,-11,.12f,2);
            Box("Line",1.58f*side,.015f,-14,.08f,.02f,3.4f,mint,lift,false);
        }
        Bind("liftBack",Box("Rear Gate",0,.55f,-15.94f,4,1.1f,.12f,steel,lift));
        Bind("liftFront",Box("Front Gate",0,.55f,-12.06f,4,1.1f,.12f,steel,lift));
        Console("LiftControl",Action.EmergencyLift,"승강기",1.12f,0,-13.15f,mint,null,lift,true);
        Box("Landing",0,top-.2f,-11,4,.4f,2,floor);
        var bridge=Group("Bridge",0,top,0);
        Set(hall,"bridge",bridge);
        Box("Bridge Deck",0,top-.22f,0,5,.44f,20,blue,bridge);
        foreach(int side in new[]{-1,1})
        {
            Guard(2.43f*side,0,.14f,20,bridge);
            Box("Guide",side*.85f,top+.012f,0,.06f,.02f,20,mint,bridge,false);
        }
        Console("Drive",Action.Starter,"기동기 직결",-1.6f,top,0,amber,null,bridge,true);
        Console("Switch",Action.PumpFeed,"펌프 전력",1.6f,top,0,blue,"pumpLight",bridge,true);

        // Visible from both levels, independent of the bridge bearing.
        var rotor=Group("Rotor",0,2.3f,0);
        Set(hall,"rotor",rotor);
        Box("Bearing",0,2.4f,0,3,5.6f,3,steel);
        for (int i=0;i<12;i++)
        {
            var q=Quaternion.Euler(0,30*i,0);
            var p=q*Vector3.forward*4.2f;
            Box("Vane",p.x,2.3f,p.z,1.4f,.7f,5.4f,i%3==0?amber:steel,rotor,false)
                .transform.rotation=q*Quaternion.Euler(0,12,18);
        }

        Box("Relay Floor",0,top-.2f,14,10,.4f,8,floor);
        foreach(int side in new[]{-1,1})
        {
            Guard(4.94f*side,14,.12f,8);
            Guard(3.75f*side,10,2.5f,.12f);
            Box("Wing Floor",14.5f*side,top-.2f,0,9,.4f,10,floor);
            Guard(10*side,3.75f,.12f,2.5f);
            Guard(10*side,-3.75f,.12f,2.5f);
            Guard(14.5f*side,4.94f,9,.12f);
        }
        Sign("기동실",0,9,17.64f,4);
        Console("Relay",Action.LatchStarter,"유지 릴레이",-1.8f,top,15,mint,"relayLight");
        Console("Reserve",Action.Bypass,"보조 회로",1.8f,top,15,amber);
        Sign("펌프실",18.1f,8.48f,0,4,90);
        Guard(14.5f,-4.94f,9,.12f);
        Console("Relief",Action.ReliefValve,"감압 밸브",13,top,2.75f,blue);
        Console("Prime",Action.PrimePump,"펌프 예압",16.4f,top,2.75f,mint);
        Sign("취수실",-18.1f,8.48f,0,4,-90);
        Console("Two",Action.IntakeTwo,"취수 2",-16.6f,top,2.8f,blue);
        Console("Three",Action.IntakeThree,"취수 3",-13.2f,top,2.8f,blue);
        Console("Drain",Action.DrainSluice,"배수 수문",-11.7f,top,-3.1f,mint,null,null,true);

        // The last walkway lies below the initial waterline.
        Guard(-17.75f,-4.94f,2.5f,.12f);
        Guard(-11.75f,-4.94f,3.5f,.12f);
        Bind("upperGate",Box("Sluice Gate",-15,top+.58f,-4.94f,3,1.16f,.12f,amber));
        Bind("lowerGate",Box("Flood Shutter",-15,1.65f,-18,3,3.4f,.25f,blue));
        var flood=Group("Water",0,2.4f,0);
        Set(hall,"water",flood);
        Box("Water Surface",-15.5f,2.4f,-11.5f,6.9f,.12f,12.9f,water,flood,false);
        float length=Mathf.Sqrt(12*12 + top*top);
        var slope=Quaternion.LookRotation(new Vector3(0,top,12));
        var centre=new Vector3(-15,top/2,-11);
        void Ramp(string name, float x,float y,float w,float h,Material material)
        {
            var p=centre+slope*new Vector3(x,y,0);
            Box(name,p.x,p.y,p.z,w,h,length,material).transform.rotation=slope;
        }
        Ramp("Return Deck",0,-.15f,3,.3f,mint);
        foreach(int side in new[]{-1,1}) Ramp("Return Guard",side*1.46f,.55f,.12f,1.1f,steel);
    }
}
