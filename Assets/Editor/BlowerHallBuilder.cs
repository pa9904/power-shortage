using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class BlowerHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var room = new GameObject("Blower Hall").AddComponent<BlowerHall>();
        var root = room.transform;
        Set(stage,"blower",room);
        Set(stage,"blowerStart",Marker("Blower Start",-10,4.04f,1032));
        Set(stage,"coolingFinish",Marker("Cooling Finish",-20,16.04f,1065));
        Transform Group(string key,float x,float y,float z)
        {
            var t=Marker("Blower "+key,x,y,z);
            t.SetParent(root);
            return t;
        }
        GameObject Box(string key,float x,float y,float z,float w,float h,float d,Material mat,Transform group=null)
        {
            var obj=Block("Blower "+key,x,y,z,w,h,d,mat);
            obj.transform.SetParent(group ? group : root);
            return obj;
        }
        void Rail(float x,float y,float z,float w,float d,Transform group=null)
            => Box("Rail",x,y+.58f,z,w,1.16f,d,steel,group);
        void Device(string key,string title,Action action,float x,float y,float z,Material mat,Transform group=null)
        {
            string n="Blower "+key;
            var parent=group ? group : root;
            CreateDevice(n,x,y+1.15f,z,mat,steel,action,title,y).transform.SetParent(parent);
            GameObject.Find(n+" Stand").transform.SetParent(parent);
            Label(parent,floor,title,x,y+1.95f,z,0,3);
        }
        void Lift(bool first,float x,float y,float z)
        {
            string id=first ? "A" : "B";
            var deck=Group(id,x,y,z);
            Set(room,first ? "lower" : "upper",deck);
            Box("Lift",x,y-.2f,z,5.98f,.4f,5.98f,amber,deck);
            Rail(x+2.92f,y,z,.16f,6,deck);
            if(!first) Rail(x-2.92f,y,z,.16f,6,deck);
            for(int i=0;i<3;i++)
                Box("Vent",x-1+i,y+.01f,z,.25f,.02f,4,steel,deck);
            Device(id+" Switch",first?"1호기 승강":"2호기 승강",first?Action.BlowerFirst:Action.BlowerSecond,x+1.45f,y,z+1.45f,green,deck);
            var bottom=Group(id+" Bottom",x,y,z);
            var top=Group(id+" Top",x,y+6,z);
            Set(room,"bottom"+id,bottom.gameObject);
            Set(room,"top"+id,top.gameObject);
            Rail(x,y,z-3,6,.15f,bottom);
            Rail(x,y+6,z+3,6,.15f,top);
            Rail(x,y,z+3,6,.15f);
            Rail(x,y+6,z-3,6,.15f);
            if(first)
            {
                Rail(x-3,y,z,.15f,6);
                Rail(x-3,y+6,z,.15f,6,top);
            }
        }
        Box("Sump",-4,-.6f,1050,46,.5f,44,blue);
        Box("Start",-10,3.7f,1035.5f,12,.6f,11,floor);
        Box("Back",-10,7,1030,12,7,.25f,steel);
        foreach(int s in new[]{-1,1})
        {
            Rail(-10+s*6,4,1035.5f,.16f,11);
            Rail(-10+s*4.5f,4,1041,3,.16f);
            Rail(s*14,10,1051,.16f,8);
            Rail(-17,10,1044+s*3,8,.16f);
        }
        Lift(true,-10,4,1044);
        Lift(false,10,10,1058);
        Box("Duct Platform",-17,9.7f,1044,8,.6f,6,floor);
        Rail(-21,10,1044,.16f,6);
        Box("Control Deck",0,9.7f,1051,28,.6f,8,floor);
        Rail(-13.5f,10,1047,1,.16f);
        Rail(3.5f,10,1047,21,.16f);
        Rail(-3.5f,10,1055,21,.16f);
        Rail(13.5f,10,1055,1,.16f);
        Box("Upper Deck",10,15.7f,1065,8,.6f,8,floor);
        Rail(14,16,1065,.16f,8);
        Rail(6.5f,16,1061,1,.16f);
        Rail(13.5f,16,1061,1,.16f);
        Box("Exit Dock",-14,15.7f,1065,16,.6f,8,floor);
        Box("End",-22,18,1065,.2f,5,8,steel);
        var bridge=Group("Bridge",0,10,1065);
        var gates=Group("Bridge Gates",0,16,1065);
        Set(room,"bridge",bridge);
        Set(room,"spanGates",gates.gameObject);
        Box("Bridge Floor",0,9.75f,1065,12,.5f,4,amber,bridge);
        foreach(int s in new[]{-1,1})
        {
            Rail(s*6,16,1065,.16f,4,gates);
            Rail(s*6,16,1062,.16f,2);
            Rail(s*6,16,1068,.16f,2);
            Rail(0,10,1065+s*1.95f,12,.16f,bridge);
            Rail(-14,16,1065+s*4,16,.16f);
        }
        Rail(10,16,1069,8,.16f);
        Set(room,"shutter",Box("Shutter",-16,17.6f,1065,.25f,3.2f,8,blue));
        Device("Feed","하층 송풍기",Action.BlowerFeed,-13.6f,4,1037,blue);
        Device("Duct","회송 덕트 전환",Action.BlowerDuct,-18,10,1045,amber);
        Device("Link","1호기 ↔ 2호기",Action.BlowerLink,-6,10,1053,blue);
        Device("Send","회송 ↔ 2호기",Action.BlowerSend,11,16,1067,green);
        Device("Receive","셀 수신 · 회수",Action.BlowerReceive,-12,16,1067,blue);
        Device("Terminal","송풍실 운전 확인",Action.BlowerExit,-20,16,1067,green);
        Set(room,"inlet",Group("Inlet",-13.6f,5.15f,1036.65f));
        Set(room,"booster",Group("Booster",12,11.15f,1052.65f));
        Set(room,"outlet",Group("Outlet",-12,17.15f,1066.65f));
        Set(room,"carrier",Group("Capsule",-13.6f,5.15f,1036.65f));
        Box("Motor",12,10.6f,1053,1.3f,1.2f,.5f,blue);
        Set(room,"rotorA",CoolingStationBuilder.Rotor(root,-13.6f,4,1037,floor,steel,blue,amber));
        Set(room,"rotorB",CoolingStationBuilder.Rotor(root,12,10,1053,floor,steel,blue,amber));
        Set(room,"route",Label(root,floor,"회송", -18,12.65f,1045,0,4.6f));
        Set(room,"indicator",Label(root,floor,"셀",-6,12.72f,1053,0,5.2f));
        Set(room,"liftLamp",Box("Lift Lamp",-18.5f,11.55f,1045,.44f,.12f,.3f,green));
        Set(room,"bridgeLamp",Box("Bridge Lamp",-17.5f,11.55f,1045,.44f,.12f,.3f,green));
        Label(root,floor,"← 회송 덕트",-12.6f,12.7f,1044,90,3.5f);
        Label(root,floor,"1호기 발판 ← 덕트 점검대",-10,13.3f,1047,180,5);
        Label(root,floor,"송전 시 1호기 하강",-6,13.28f,1053,0,4.5f);
        Label(root,floor,"출구 수신기",-6,18.8f,1065,90,4);
        void Track(Vector3 from, Vector3 to)
        {
            var p = (from+to)*.5f + Vector3.right*.39f;
            var rail = Strip("Cell Rail",p.x,p.y,p.z,.16f,.16f,(to-from).magnitude,blue);
            rail.transform.SetParent(root);
            rail.transform.rotation = Quaternion.FromToRotation(Vector3.forward,to-from);
        }
        Vector3 source = new Vector3(-13.6f,20,1036.65f);
        Track(new Vector3(-13.6f,5.15f,1036.65f),source);
        foreach (var dock in new[]{new Vector3(12,11.15f,1052.65f),new Vector3(-12,17.15f,1066.65f)})
        {
            var elbow = new Vector3(dock.x,20,dock.z);
            Track(source,elbow);
            Track(elbow,dock);
        }
        room.Restore(false);
    }
}
