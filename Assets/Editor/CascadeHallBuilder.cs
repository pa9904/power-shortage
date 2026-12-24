using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class CascadeHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material mint, Material amber, Material ice, Material water)
    {
        var hall = new GameObject("Cascade Hall").AddComponent<CascadeHall>();
        var root = hall.transform;
        Set(stage,"cascade",hall);
        Set(stage,"cascadeStart",Marker("Cascade Start",-21,4.04f,1328.5f));
        Set(stage,"coolingFinish",Marker("Cooling Finish",21,10.04f,1389));

        Transform Group(string id, Vector3 p)
        {
            var t = Marker("Cascade "+id,p.x,p.y,p.z);
            t.SetParent(root);
            return t;
        }
        GameObject Box(string id, Vector3 p, float w, float h, float d, Material mat, Transform parent=null, bool solid=true)
        {
            string key = "Cascade "+id;
            var obj = solid ? Block(key,p.x,p.y,p.z,w,h,d,mat) : Strip(key,p.x,p.y,p.z,w,h,d,mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        void Bind(string name, Object[] values)
        {
            var data = new SerializedObject(hall);
            var field = data.FindProperty(name);
            field.arraySize = values.Length;
            for (int i=0;i<values.Length;i++) field.GetArrayElementAtIndex(i).objectReferenceValue=values[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        void Plate(Vector3 p, string text, float yaw, float width)
        {
            Label(root,ice,text,p.x,p.y,p.z,yaw,width).characterSize=.058f;
        }
        void Station(string id, string title, int node, Vector3 p, Material color, Action action)
        {
            Box("Stand",p-Vector3.up*.71f,.24f,.98f,.24f,steel);
            Box("Base",p-Vector3.up*1.1f,1.12f,.2f,1.12f,color);
            var device = Box(id,p,.82f,.52f,.56f,color).AddComponent<WorkshopDevice>();
            var data = new SerializedObject(device);
            data.FindProperty("action").intValue = (int)action;
            data.FindProperty("tile").intValue = node;
            data.FindProperty("label").stringValue = title;
            data.ApplyModifiedPropertiesWithoutUndo();
            foreach (int s in new[]{-1,1})
                Plate(p+new Vector3(0,.84f,s*.05f),title,s<0?0:180,2.6f);
        }

        Box("Basin",new Vector3(0,.5f,1359),60,1,64,water);
        foreach (int s in new[]{-1,1})
        {
            Box("Wall",new Vector3(30*s,10,1359),.4f,22,64,steel);
            Box("End",new Vector3(0,10,1359+32*s),60,22,.4f,steel);
            for (int j=0;j<4;j++)
            {
                var p=CascadeHall.Center(4*j+j);
                Box("Buttress",new Vector3(29*s,10,p.z),1.85f,22,2.5f,floor);
                Box("Intake",new Vector3(p.x,10,1359+31.5f*s),2.5f,22,.94f,floor);
                Box("Intake band",new Vector3(p.x,16,1359+31.5f*s),2.6f,.46f,1.08f,blue);
                Box("Beam",new Vector3(0,19.5f,p.z),58,1,1.1f,steel);
                Box("Strip light",new Vector3(0,18.95f,p.z),50,.18f,.5f,ice);
            }
            Box("Pipe",new Vector3(28*s,15,1359),.68f,.68f,64,blue);
            Box("Return",new Vector3(28*s,14,1359),.44f,.44f,64,amber);
        }

        var arrows = new Transform[16];
        var lights = new GameObject[16];
        for (int i=0;i<16;i++)
        {
            var p=CascadeHall.Center(i);
            Box("Island "+(i+1),p-Vector3.up*.28f,8,.56f,8,floor);
            Box("Plinth",new Vector3(p.x,p.y/2-.5f,p.z),5.8f,p.y,5.8f,steel);
            Box("Skirt",p-Vector3.up*.7f,7.85f,.33f,7.85f,blue);
            var lit=Group("Flow "+(i+1),p);
            lights[i]=lit.gameObject;
            foreach(int s in new[]{-1,1})
            {
                bool side = i%4+s>=0 && i%4+s<4;
                bool end = (i/4+s>=0 && i/4+s<4) || (i==0 && s<0) || (i==15 && s>0);
                if(!side) Box("Side rail",p+new Vector3(3.9f*s,.55f,0),.2f,1.1f,4,steel);
                if(!end) Box("End rail",p+new Vector3(0,.55f,3.9f*s),4,1.1f,.2f,steel);
                foreach(int t in new[]{-1,1})
                {
                    Box("Rail",p+new Vector3(3.9f*s,.55f,3*t),.2f,1.1f,2,steel);
                    Box("Rail",p+new Vector3(3*t,.55f,3.9f*s),2,1.1f,.2f,steel);
                    Box("Lit rail",p+new Vector3(3.9f*s,1.14f,3*t),.22f,.08f,2,mint,lit,false);
                    Box("Lit rail",p+new Vector3(3*t,1.14f,3.9f*s),2,.08f,.22f,mint,lit,false);
                }
            }
            var arrow=arrows[i]=Group("Arrow "+(i+1),p);
            var paint=CascadeHall.Switchable(i) ? mint : ice;
            Box("Arrow shaft",p+new Vector3(0,.015f,-.1f),.27f,.025f,2.2f,paint,arrow,false);
            foreach(int s in new[]{-1,1})
                Box("Arrow tip",p+new Vector3(.37f*s,.021f,.76f),.24f,.03f,1.18f,paint,arrow,false)
                    .transform.rotation=Quaternion.Euler(0,-45*s,0);

            if (CascadeHall.Switchable(i))
                Station("Valve "+(i+1),$"{i+1}번 밸브",i,p+new Vector3(-2.35f,1.2f,2.35f),mint,Action.CascadeValve);
            if (i==0 || i==3 || i==15)
            {
                var port=p+new Vector3(2.35f,1.2f,2.35f);
                string title=i==0 ? "1번 펌프" : $"{i+1}번 수신기";
                Station("Port "+(i+1),title,i,port,blue,i==0?Action.CascadePump:Action.CascadeReceive);
                Set(hall,i==0?"inlet":i==3?"booster":"receiver",Group("Cell "+(i+1),port-Vector3.forward*.43f));
            }
            if (i==0 || i==12)
            {
                var tank=p+new Vector3(-2.85f,0,-2.85f);
                Box("Chiller",tank+Vector3.up*1.55f,1.4f,3.1f,1.4f,steel);
                for(int j=0;j<3;j++)
                {
                    var band=tank+Vector3.up*(.55f+j*.78f);
                    Box("Heat fin",band,1.5f,.28f,1.5f,amber);
                    Box("Cold fin",band,1.53f,.31f,1.53f,mint,lit,false);
                }
                Plate(tank+new Vector3(0,2.74f,-.73f),$"{i+1}번 냉각기",0,2.5f);
            }
        }

        var spans=new Transform[24];
        var fences=new GameObject[24];
        for(int i=0;i<24;i++)
        {
            int a=CascadeHall.From(i), b=CascadeHall.To(i);
            var mid=(CascadeHall.Center(a)+CascadeHall.Center(b))*.5f;
            bool uphill=b-a==4;
            var dir=uphill?Vector3.forward:Vector3.right;
            var side=Vector3.Cross(Vector3.up,dir);
            var ramp=6*dir+Vector3.up*(uphill?2:0);
            var rotation=Quaternion.LookRotation(ramp);
            var span=spans[i]=Group("Bridge "+i,mid);
            var guard=Group("Stops "+i,mid);
            fences[i]=guard.gameObject;
            Box("Ice",mid-rotation*Vector3.up*.18f,4,.36f,ramp.magnitude,ice,span).transform.rotation=rotation;
            foreach(int s in new[]{-1,1})
            {
                var rim=mid+side*(s*1.92f);
                Box("Bridge rail",rim+Vector3.up*.5f,.16f,1,ramp.magnitude,blue,span).transform.rotation=rotation;
                Box("Stop",mid+ramp*(s*.5f)+Vector3.up*.58f,4,1.16f,.14f,steel,guard)
                    .transform.rotation=Quaternion.LookRotation(dir);
                Box("Post",rim+Vector3.up*.5f,.2f,6,.2f,steel);
                int target=s<0?b:a;
                string title=$"{target+1}번";
                if(target==0 || target==12) title+=" 냉각기";
                if(target==3 || target==15) title+=" 수신기";
                Plate(mid+dir*(s*.17f)+Vector3.up*3.2f,title,(uphill?0:90)+(s<0?0:180),3.7f);
            }
            Box("Crossbar",mid+Vector3.up*3.2f,4,.48f,.25f,steel).transform.rotation=Quaternion.LookRotation(dir);
        }

        Bind("arrows",arrows);
        Bind("lights",lights);
        Bind("spans",spans);
        Bind("fences",fences);
        Set(hall,"carriage",Group("Carrier",Vector3.zero));
        foreach(int s in new[]{-1,1})
        {
            var p=CascadeHall.Center(s<0?0:15)+Vector3.forward*(7.5f*s);
            Box("Landing",p-Vector3.up*.3f,4,.6f,7,floor);
            foreach(int t in new[]{-1,1})
                Box("Landing rail",p+Vector3.right*(1.92f*t)+Vector3.up*.55f,.16f,1.1f,7,steel);
        }
        Set(hall,"shutter",Box("Shutter",new Vector3(21,11.6f,1385),4,3.2f,.24f,blue));
        Plate(new Vector3(21,13.5f,1384.9f),"중앙 제어실 출구",0,4);
        Station("Terminal","출구 단말",15,new Vector3(21,11.2f,1389.9f),mint,Action.CascadeExit);
        hall.Restore(false);
    }
}
