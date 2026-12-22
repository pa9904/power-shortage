using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class PurificationHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber, Material clay)
    {
        var room = new GameObject("Purification Hall").AddComponent<PurificationHall>();
        var root = room.transform;
        Set(stage,"purification",room);
        Set(stage,"pureStart",Marker("Purification Start",0,4.04f,986));
        Set(stage,"coolingFinish",Marker("Cooling Finish",15,4.04f,998));
        Transform Group(string key,float x,float y,float z)
        {
            var part = Marker("Pure "+key,x,y,z);
            part.SetParent(root);
            return part;
        }
        GameObject Box(string key,float x,float y,float z,float w,float h,float d,Material mat,Transform parent=null)
        {
            var block = Block("Pure "+key,x,y,z,w,h,d,mat);
            block.transform.SetParent(parent ? parent : root);
            return block;
        }
        void Device(string key,string label,Action action,float x,float z,Material mat,string socket=null)
        {
            string name = "Pure "+key;
            CreateDevice(name,x,5.15f,z,mat,steel,action,label,4).transform.SetParent(root);
            GameObject.Find(name+" Stand").transform.SetParent(root);
            Label(root,floor,label,x,5.98f,z,0,2.85f);
            if(socket!=null) Set(room,socket,Group(key+" Socket",x,5.15f,z-.35f));
        }
        Box("Control Deck",0,3.7f,990,24,.6f,12,floor);
        Box("Manifold Deck",0,3.7f,1018,24,.6f,12,floor);
        Box("Intake Wall",0,7,984,24,8,.3f,steel);
        Box("Pump Wall",0,7,1024,24,8,.3f,steel);
        Box("Outer Wall",-12,7,1004,.24f,9,40,steel);
        Box("Divider",12,7,1010,.24f,9,28,steel);
        Box("Basin",0,-.18f,1004,24,.36f,16,steel);
        Box("Spine",0,1.9f,1004,.28f,3.8f,16,steel);
        Box("Exit Passage",15,3.7f,993,6,.6f,18,floor);
        Box("Outer Wall",18,7,993,.24f,8,18,steel);
        Box("Exit End",15,7,1002,6,8,.25f,steel);
        Box("Exit Start",15,7,984,6,8,.25f,steel);
        Box("Jamb",12,7,986,.25f,7,4,steel);
        Box("Jamb",12,7,994,.25f,7,4,steel);
        Set(room,"exitGate",Box("Shutter",12,5.6f,990,.25f,3.2f,4,blue));
        Label(root,floor,"냉각수 공급 후 개방",11.8f,7.65f,990,90,4);
        for(int i=0;i<3;i++) Box("Exit Stripe",15,4.01f,992+2*i,2,.02f,.35f,green);
        foreach(int side in new[]{-1,1})
        {
            bool dirty = side<0;
            string id = dirty ? "dirty" : "clean";
            float x = side*6;
            var deck = Group(id+" Bridge",x,4,1004);
            var gates = Group(id+" Gates",x,4,1004);
            Set(room,id+"Deck",deck);
            Set(room,id+"Gates",gates.gameObject);
            Set(room,id+"Water",Box(id+" Water",x,.2f,1004,11.9f,.24f,16,dirty?clay:blue).transform);
            Box("Pontoon",x,3.74f,1004,4,.52f,16,amber,deck);
            for(int j=0;j<8;j++) Box("Tread",x,4.01f,997+2*j,3.8f,.02f,.16f,steel,deck);
            foreach(int edge in new[]{-1,1})
            {
                Box("Guard",x+edge*1.95f,4.52f,1004,.13f,1.04f,16,steel,deck);
                float z = 1004+edge*8;
                Box("Barrier",x,4.69f,z,4,1.38f,.16f,steel,gates);
                Box("Fence",x-4,4.55f,z,4,1.1f,.16f,steel);
                Box("Fence",x+4,4.55f,z,4,1.1f,.16f,steel);
                Label(root,floor,dirty?"오염수 · 복귀교":"정화수 · 만수교 4칸",x,7,z,edge<0?0:180,4);
            }
            for(int j=1;j<=(dirty?7:4);j++)
                Box("Gauge",side*10,.2f+j*(dirty ? .45f : .72f),1004,1,.09f,1,amber);
            Box("Gauge Stand",side*10,2,1004,.22f,4,.22f,steel);
            Box("Header",side*9,6,1022,3,4,3,steel);
            Box("Header Band",side*9,7.1f,1022,3.1f,.4f,3.1f,side<0?clay:blue);
        }
        Device("Fill","오염수 급수",Action.PureFill,-4.8f,991,amber);
        Device("Pump","주 펌프 전원",Action.PurePump,-1.6f,991,blue,"pump");
        Device("Filter","오염 → 정화",Action.PureFilter,1.6f,991,green);
        Device("Drain","정화수 전량 배수",Action.PureDrain,4.8f,991,amber);
        Device("Route","배관 전환",Action.PureRoute,-2,1019,amber);
        Device("Process","필터 전원",Action.PureProcess,2,1019,blue,"manifold");
        Device("Terminal","정화실 운전 확인",Action.PureExit,15,999,green);
        Set(room,"goal",Label(root,floor,"목표",0,7.88f,992,0,6));
        Set(room,"front",Label(root,floor,"수량",0,7.22f,992,0,6));
        Set(room,"rear",Label(root,floor,"수량",0,7.78f,1020,0,6));
        Set(room,"route",Label(root,floor,"배관",0,7.12f,1020,0,6));
        Label(root,floor,"배관 전환 시 복귀교 높이 변경",0,6.57f,1020,0,6);
        Set(room,"washLight",Box("Wash Lamp",2,5.58f,1019,.6f,.12f,.35f,green));
        Set(room,"supplyLight",Box("Supply Lamp",11.8f,7,990,.3f,.2f,3,green));
        room.Restore(false);
    }
}
