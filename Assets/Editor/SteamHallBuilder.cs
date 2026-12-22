using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class SteamHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber, Material hot)
    {
        var hall = new GameObject("Steam Hall").AddComponent<SteamHall>();
        var root = hall.transform;
        Set(stage,"steam",hall);
        Set(stage,"steamStart",Marker("Steam Start",0,4.04f,1080));
        Set(stage,"coolingFinish",Marker("Cooling Finish",0,4.04f,1147));
        Transform Group(string key,float x,float y,float z)
        {
            var t=Marker("Steam "+key,x,y,z);
            t.SetParent(root);
            return t;
        }
        GameObject Box(string key,float x,float y,float z,float w,float h,float d,Material mat,Transform group=null)
        {
            var b=Block("Steam "+key,x,y,z,w,h,d,mat);
            b.transform.SetParent(group ? group : root);
            return b;
        }
        void Rail(float x,float y,float z,float w,float d,Transform parent=null)
            => Box("Rail",x,y+.58f,z,w,1.16f,d,steel,parent);
        void Device(string key,string title,Action action,float x,float y,float z,Material color)
        {
            string name="Steam "+key;
            CreateDevice(name,x,y+1.15f,z,color,steel,action,title,y).transform.SetParent(root);
            GameObject.Find(name+" Stand").transform.SetParent(root);
            Label(root,floor,title,x,y+1.95f,z,0,3.1f);
        }
        void Curtain(string key,string title,float x,float y,float z)
        {
            var curtain=Group(key,x,y,z);
            Set(hall,key,curtain.gameObject);
            var barrier=curtain.gameObject.AddComponent<BoxCollider>();
            barrier.size=new Vector3(6,3.6f,.42f);
            barrier.center=Vector3.up*1.55f;
            foreach(int s in new[]{-1,1})
            {
                Box("Pipe",x+s*2.9f,y+1.5f,z,.28f,3.6f,.4f,steel);
                Label(root,floor,title,x,y+3.9f,z+s*.22f,s<0?0:180,4);
            }
            Box("Header",x,y+3.37f,z,6,.36f,.42f,steel);
            Box("Heat",x,y+3.1f,z,5.6f,.2f,.3f,hot,curtain);
            for(int i=-4;i<=4;i++)
            {
                float u=x+.6f*i;
                Strip("Nozzle",u,y+.15f,z,.46f,.3f,.43f,hot).transform.SetParent(curtain);
                var jet=Strip("Jet",u,y+1.53f,z,.24f,2.87f,.18f,floor).transform;
                jet.SetParent(curtain);
                jet.rotation=Quaternion.Euler(0,0,i%2==0 ? -5 : 5);
            }
        }
        Box("Basin",0,-.5f,1104,32,.4f,36,blue);
        Box("Intake Deck",0,3.7f,1083,28,.6f,10,floor);
        Box("Back",0,7,1078,28,8,.2f,steel);
        Box("Dispatch Deck",0,3.7f,1125,28,.6f,10,floor);
        Box("Exit",0,3.7f,1140,8,.6f,20,floor);
        Box("End",0,7,1150,8,7,.2f,steel);
        foreach(int s in new[]{-1,1})
        {
            float x=s*10;
            Box("Gallery",x,7.7f,1104,8,.6f,8,floor);
            Rail(s*14,8,1104,.16f,8);
            Rail(s*14,4,1083,.16f,10);
            Rail(s*14,4,1125,.16f,10);
            Rail(s*9,4,1130,10,.16f);
            Rail(s*4,4,1140,.16f,20);
            foreach(int end in new[]{-1,1})
            {
                float z=1104+end*10;
                var slope=Quaternion.Euler(end*Mathf.Atan(1f/3)*Mathf.Rad2Deg,0,0);
                Box("Ramp",x,5.89f,z,6,.22f,Mathf.Sqrt(160),floor).transform.rotation=slope;
                foreach(int edge in new[]{-1,1})
                {
                    Box("Guard",x+edge*2.96f,6.5f,z,.16f,1.1f,Mathf.Sqrt(160),steel).transform.rotation=slope;
                    Rail(x+edge*3.5f,8,1104+end*4,1,.16f);
                }
                Rail(s*6,8,1104+end*3,.16f,2);
                Rail(s*13.5f,4,1104+end*16,1,.16f);
            }
        }
        Rail(0,4,1088,14,.16f);
        Rail(0,4,1120,14,.16f);
        var span=Group("Span",0,2,1104);
        var gates=Group("Gates",0,8,1104);
        Set(hall,"span",span);
        Set(hall,"gates",gates.gameObject);
        Box("Lift Bridge",0,1.75f,1104,12,.5f,4,amber,span);
        foreach(int s in new[]{-1,1})
        {
            Rail(0,2,1104+s*1.94f,12,.15f,span);
            Rail(s*6,8,1104,.2f,4,gates);
        }
        Curtain("intakeSteam","점검로 · 입구 팬",-10,6,1094);
        Curtain("returnSteam","복귀로 · 복귀 팬",-10,6.33f,1113);
        Curtain("first","1번 진입로",10,6,1094);
        Curtain("second","2번 이송로",10,6,1114);
        Curtain("third","3번 반출로",0,4,1132);
        Device("Intake","입구 배기 팬",Action.SteamInlet,-6,4,1086,blue);
        Device("Drive","점검교 전원",Action.SteamBridge,12,8,1106,blue);
        Device("Exhaust","복귀 팬",Action.SteamExhaust,-2,4,1126,blue);
        Device("Valve","분배 밸브 전환",Action.SteamSelect,-12,8,1106,amber);
        Device("Send","셀 반출",Action.SteamSend,-8,8,1106,green);
        Device("Pickup","반출 셀 회수",Action.SteamPickup,-2,4,1142,blue);
        Device("Terminal","증기 차단실 출구",Action.SteamExit,0,4,1148.5f,green);
        Set(hall,"inlet",Group("Inlet",-6,5.15f,1085.65f));
        Set(hall,"drive",Group("Drive Mount",12,9.15f,1105.65f));
        Set(hall,"origin",Group("Loading",-2,5.15f,1125.65f));
        Set(hall,"receiver",Group("Unload",-2,5.15f,1141.65f));
        var cart=Group("Cart",-2,5.15f,1125.65f);
        Set(hall,"trolley",cart);
        Box("Cradle",-2,4.86f,1125.65f,.89f,.13f,.85f,amber,cart);
        Box("Track",-2,4.35f,1133.65f,1,.7f,16,steel);
        Set(hall,"fanA",CoolingStationBuilder.Rotor(root,-6,4,1086,floor,steel,blue,amber));
        Set(hall,"fanB",CoolingStationBuilder.Rotor(root,-6,4,1126,floor,steel,blue,amber));
        var gate=Group("Receiving Gate",0,4,1136);
        Set(hall,"door",gate.gameObject);
        Box("Panel",1.35f,5.5f,1136,5.3f,3,.25f,blue,gate);
        Box("Panel",-3.35f,5.5f,1136,1.3f,3,.25f,blue,gate);
        Box("Panel",-2,6.55f,1136,1.4f,.9f,.25f,blue,gate);
        Set(hall,"shutter",Box("Shutter",0,5.5f,1145,8,3,.24f,blue));
        Set(hall,"selected",Label(root,floor,"현재",-10,11.5f,1107,0,5));
        Set(hall,"next",Label(root,floor,"다음",-10,10.93f,1107,0,5));
        Set(hall,"receiverSign",Label(root,floor,"수신",-2,6.62f,1142,0,3));
        Label(root,floor,"입구 팬 ←     → 1번 진입로",0,7.4f,1087,0,6);
        Label(root,floor,"← 분배 밸브",6,10.8f,1104,90,3);
        Label(root,floor,"반출 부두 · 복귀 팬",-6,9.15f,1127,0,4);
        hall.Restore(false);
    }
}
