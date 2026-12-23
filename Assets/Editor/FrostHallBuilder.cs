using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class FrostHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material green, Material amber, Material ice, Material lake)
    {
        var hall = new GameObject("Frost Hall").AddComponent<FrostHall>();
        var root = hall.transform;
        Set(stage, "frost", hall);
        Set(stage, "frostStart", Marker("Frost Start", 0, 4.04f, 1155));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 0, 4.04f, 1215));

        Transform Group(string key, Vector3 at)
        {
            var pivot = Marker("Frost " + key, at.x, at.y, at.z);
            pivot.SetParent(root);
            return pivot;
        }
        GameObject Box(string key, float x, float y, float z, float w, float h, float d,
            Material mat, Transform parent = null, bool solid = true)
        {
            string name = "Frost " + key;
            var obj = solid ? Block(name,x,y,z,w,h,d,mat) : Strip(name,x,y,z,w,h,d,mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        void Device(string key, string title, Action action, float x, float z, Material mat, Transform parent = null)
        {
            string name = "Frost " + key;
            Transform holder = parent ? parent : root;
            CreateDevice(name,x,5.15f,z,mat,steel,action,title,4).transform.SetParent(holder);
            GameObject.Find(name + " Stand").transform.SetParent(holder);
        }
        void Rail(float x, float z, float w, float d) => Box("Rail",x,4.55f,z,w,1.1f,d,steel);

        // The square pool is divided into six-metre lanes. Each wall has one dock opening.
        Box("Water",0,3.05f,1185,42,.2f,42,lake,root,false);
        for (int i = -15; i <= 15; i += 6)
        {
            Box("Seam",i,3.16f,1185,.045f,.015f,42,blue,root,false);
            Box("Seam",0,3.16f,1185+i,42,.015f,.045f,blue,root,false);
        }
        foreach (int s in new[]{-1,1})
        {
            foreach (int e in new[]{-1,1})
            {
                Box("Wall",s*21.3f,6,1185+e*12,.6f,10,18,steel);
                Box("Wall",s*12,6,1185+e*21.3f,18,10,.6f,steel);
                Box("Supply",s*20.96f,9,1185+e*12,.24f,.25f,18,blue);
                Box("Supply",s*12,9,1185+e*20.96f,18,.25f,.24f,blue);
                Rail(s*3,1185+e*27,.15f,12);
                Rail(s*27,1185+e*3,12,.15f);
            }
            Box("Landing",0,3.72f,1185+s*27,6,.56f,12,floor);
            Box("End",0,6.5f,1185+s*33,6,7,.25f,steel);
            Box("Dock",s*27,3.72f,1185,12,.56f,6,floor);
            Box("Housing",s*33,6.5f,1185,.25f,7,6,steel);
            bool left = s < 0;
            string id = left ? "First" : "Second";
            string title = left ? "1번 냉각기" : "2번 냉각기";
            Device(id,title,left ? Action.FrostFirst : Action.FrostSecond,s*27,1185,blue);
            Set(hall,left ? "firstSocket" : "secondSocket",Group(id+" Socket",new Vector3(s*26.65f,5.15f,1185)));
            Set(hall,left ? "firstLamp" : "secondLamp",Box("Indicator",s*27,5.55f,1185,.8f,.13f,.6f,green));
            Label(root,floor,title,s*26.8f,6.08f,1185,s*90,3.1f);
            Label(root,ice,left ? "1번 부두" : "2번 부두",s*21,8,1185,s*90,5.9f);
            for (int i=-1;i<=1;i++)
            {
                Box("Tank",s*31,6,1185+i*1.8f,2,4,1.4f,steel);
                Box("Band",s*31,7,1185+i*1.8f,2.12f,.38f,1.48f,blue);
            }
        }
        for (int i=0;i<FrostHall.Size*FrostHall.Size;i++)
        {
            if (!FrostHall.Blocked(i,2)) continue;
            var p = FrostHall.Center(i);
            bool fixedIce = FrostHall.Blocked(i,0);
            var block = Group("Ice "+i,p);
            Box("Ice Base",p.x,4.28f,p.z,5.76f,2.52f,5.76f,fixedIce ? floor : blue,block);
            Box("Ice Cap",p.x,5.78f,p.z,5.82f,.5f,5.82f,ice,block);
            Box("Frost Line",p.x,4.5f,p.z,5.8f,.18f,5.8f,fixedIce ? ice : green,block);
            if (!fixedIce)
            {
                Set(hall,i == FrostHall.FirstStop ? "firstIce" : "secondIce",block);
                Box("Coil",p.x,3.18f,p.z,5,.04f,5,blue,root,false);
                Box("Coil Core",p.x,3.22f,p.z,4,.04f,4,lake,root,false);
            }
        }

        var deck = Group("Raft",FrostHall.Center(FrostHall.StartDock));
        Set(hall,"raft",deck);
        Box("Float",0,3.43f,1167,5.94f,1.12f,5.94f,amber,deck);
        Box("Deck",0,3.94f,1167,5.55f,.12f,5.55f,steel,deck);
        foreach (int s in new[]{-1,1})
        {
            Set(hall,s<0 ? "left" : "right",Box("Gate",s*2.91f,4.49f,1167,.14f,.98f,5.94f,amber,deck));
            Set(hall,s<0 ? "back" : "front",Box("Gate",0,4.49f,1167+s*2.91f,5.94f,.98f,.14f,amber,deck));
            Box("Deck Stripe",s*2.35f,4.01f,1167,.1f,.015f,4.8f,amber,deck,false);
        }
        Device("Motor","운반대 전원",Action.FrostMotor,0,1167,blue,deck);
        var socket = Group("Motor Cell",new Vector3(0,5.15f,1166.65f));
        socket.SetParent(deck);
        Set(hall,"motor",socket);
        Label(root,ice,"운반대 · 탑승 후 셀 연결",0,7.38f,1164,0,5.8f);
        Label(root,ice,"출구 부두",0,8,1206,0,5.8f);
        Set(hall,"shutter",Box("Shutter",0,5.6f,1212,6,3.2f,.24f,blue));
        Device("Terminal","빙축열실 출구",Action.FrostExit,0,1216,green);
        Label(root,floor,"빙축열실 출구",0,5.98f,1216,0,3.4f);
        hall.Restore(false);
    }
}
