using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class GeneratorHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin = 2100;
        var hall = new GameObject("Generator Hall").AddComponent<GeneratorHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "generator", hall);

        Transform Group(string id, float x=0, float y=0, float z=0)
        {
            var t = Marker("GH " + id, x, y, origin+z);
            t.SetParent(root);
            return t;
        }
        Transform Box(string id, float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var obj = solid ? Block("GH "+id,x,y,z+origin,w,h,d,m) : Strip("GH "+id,x,y,z+origin,w,h,d,m);
            obj.transform.SetParent(parent ? parent : root);
            return obj.transform;
        }
        Transform Trim(float x,float y,float z,float w,float h,float d,Material m,Transform t=null)
            => Box("Trim",x,y,z,w,h,d,m,t,false);
        void Sign(string text,float x,float y,float z,float w,float yaw=0,Transform t=null)
        {
            var mesh = Label(t ? t : root,floor,text,x,y,z+origin,yaw,w);
            mesh.characterSize = w < .8f ? .056f : .043f;
        }
        void Device(Transform t, Action a, int tile, string label)
        {
            var data = new SerializedObject(t.gameObject.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue = (int)a;
            data.FindProperty("tile").intValue = tile;
            data.FindProperty("label").stringValue = label;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        void Rail(float x,float y,float z,float w,float d,Transform t=null)
        {
            var rail = Box("Guard",x,y+.46f,z,w,.92f,d,steel,t);
            rail.GetComponent<MeshRenderer>().enabled = false;
            foreach (float dy in new[]{.12f,.52f,.89f}) Trim(x,y+dy,z,w,.075f,d,steel,t);
            Trim(x,y+.94f,z,w,.045f,d,mint,t);
            int count = Mathf.CeilToInt(Mathf.Max(w,d)/2.8f);
            for (int i=0;i<=count;i++)
                Trim(x+(w-.1f)*(i/(float)count-.5f),y+.47f,z+(d-.1f)*(i/(float)count-.5f),.1f,.94f,.1f,steel,t);
        }



        void ArrayField(string id,UnityEngine.Object[] values)
        {
            var so=new SerializedObject(hall);
            var prop=so.FindProperty(id);
            prop.arraySize=values.Length;
            for(int i=0;i<values.Length;i++)prop.GetArrayElementAtIndex(i).objectReferenceValue=values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        void Deck(float x,float y,float z,float w,float d)
            => Box("Deck",x,y-.15f,z,w,.3f,d,floor);

        const float h = InductionHall.Rise, zRing = InductionHall.CoilZ;
        Set(stage,"generatorStart",Group("Start",-8.4f,.04f,0));
        Box("Pit",0,-5,0,40,.4f,70,steel);

        var gates = new Transform[3];
        for (int i=0;i<3;i++) gates[i] = Group("Gate"+i);
        ArrayField("gates",gates);
        var bridge = Group("Bridge");
        Set(hall,"bridge",bridge);
        Box("Lift",0,-.18f,0,12,.36f,3,floor,bridge);
        foreach (int s in new[]{-1,1})
        {
            Box("Wall",20*s,5,0,.5f,22,70,steel);
            Box("Wall",0,5,35*s,40,22,.5f,steel);
            Rail(0,0,s*1.45f,12,.1f,bridge);
            Trim(0,.012f,s*1.2f,12,.022f,.14f,amber,bridge);
            Trim(5.8f*s,6,1.7f,.14f,20,.14f,steel);
            Trim(5.8f*s,14,1.7f,.55f,.75f,.55f,amber);
        }

        void Slope(float x,float y,float z,float run)
        {
            float length = run * Mathf.Sqrt(1.16f);
            var tilt = Quaternion.Euler(-Mathf.Atan(.4f)*Mathf.Rad2Deg,0,0);
            Box("Ramp",x,y-.162f,z,4.8f,.3f,length,floor).rotation = tilt;
            foreach (int dir in new[]{-1,1})
            {
                Box("Side",x+dir*2.33f,y+.46f,z,.14f,.94f,length,steel).rotation = tilt;
                Trim(x+dir*2.33f,y+.98f,z,.14f,.06f,length,mint).rotation = tilt;
                Trim(x+dir*1.92f,y+.015f,z,.1f,.02f,length,mint).rotation = tilt;
            }
        }
        foreach (int s in new[]{-1,1})
        {
            float x = s*8.4f, outer = s*13.2f;
            for (int i=0;i<3;i++)
            {
                float y = i*h;
                Deck(x,y,0,h,h);
                foreach (int end in new[]{-1,1}) Rail(6.06f*s,y,1.95f*end,.12f,.9f);
                Box("Barrier",6.06f*s,y+.56f,0,.12f,1.12f,3,steel,gates[i]);
                Trim(6.06f*s,y+1.14f,0,.14f,.05f,3,amber,gates[i]);
                if (i==0 || (i==2 && s<0)) Rail(10.74f*s,y,0,.12f,h);
                if (i!=0 && (i!=2 || s>0)) Rail(x,y,2.34f,h,.12f);
                Rail(x,y,-2.34f,h,.12f);
            }
            Slope(x,2.4f,zRing,12);
            Deck(outer,h,6,h,16.8f);
            Deck(s*10.8f,h,16.8f,9.6f,h);
            Rail(s*15.54f,h,8.4f,.12f,21.6f);
            Rail(s*10.86f,h,zRing,.12f,12);
            Rail(s*6.06f,h,16.8f,.12f,h);
            Rail(s*10.8f,h,19.14f,9.6f,.12f);
            if (s<0) Rail(outer,h,-2.34f,h,.12f);
            for (int j=0;j<24;j++)
            {
                float angle = j*15*Mathf.Deg2Rad;
                float dx = Mathf.Cos(angle), dy = Mathf.Sin(angle);
                for (int k=-1;k<=1;k++)
                    Trim(x+dx*2.22f,3.85f+dy*2.22f,zRing+.24f*k,.24f,.6f,.18f,
                        k==0?blue:amber).rotation = Quaternion.Euler(0,0,j*15);
            }

            Sign("유도 고리",x,6.5f,zRing,2.6f);
            Sign(s<0?"← 축 연결대":"기동기 →",x,6.2f,19,2.7f);
        }
        var current=Group("Live");
        current.SetParent(bridge);
        Trim(0,.025f,0,12,.04f,.6f,amber,current);
        Set(hall,"current",current);
        var ports=new Transform[5];
        var routes=new Transform[4];
        string[] names={"급전대","냉각 펌프","축 연결대","기동기","주 발전기"};
        Transform Panel(string id,float x,float y,float z,Action action,int tile,string label,Material m,Transform parent=null)
        {
            var p=Group(id+" Frame",x,y,z);
            if(parent) p.SetParent(parent);
            Box("Post",x,y+.43f,z,.14f,.86f,.14f,steel,p);
            Device(Box(id,x,y+1.14f,z,.65f,.58f,.32f,m,p),action,tile,label);
            Sign(label,x,y+1.76f,z,1.28f,z>0?0:180,p);
            return p;
        }
        for(int j=0;j<5;j++)
        {
            float x=j%2==0?-8.4f:8.4f,y=j/2*h;
            Sign(names[j],x,y+2.46f,-2.25f,2.8f,180);
            Panel("Dock"+j,x,y,-1.7f,Action.GeneratorDock,j,j==4?"본선 송전":"전력 셀",blue);
            ports[j]=Group("Port"+j,x,y+1,-1.29f);
            if(j==4) break;
            Transform Link(int other,int side) => Panel("Line"+j+other,x+side*1.36f,y,-1.7f,
                Action.GeneratorRoute,j*10+other,names[other],amber);
            if(j==0){Link(1,-1); routes[0]=Link(3,1);}
            if(j==1){Link(0,-1); Link(2,1);}
            if(j==2){Link(1,-1); routes[2]=Link(3,1);}
            if(j==3){routes[1]=Link(0,-1); routes[3]=Link(2,-1);}
            if(j==1 || j==2)
            {
                float px=j==1?7.05f:-7.05f;
                Panel("Start"+j,px,y,1.7f,Action.GeneratorStart,j,j==1?"펌프 시동":"주축 연결",mint);
                var lamp=Group("Active"+j);
                Trim(px,y+2.08f,1.7f,1.25f,.13f,.12f,mint,lamp);
                Set(hall,j==1?"pump":"shaft",lamp);
            }
        }
        ArrayField("ports",ports);
        ArrayField("routes",routes);
        Set(hall,"carrier",Group("Carrier"));
        Trim(0,1,-3,16.8f,.13f,.13f,amber);
        Trim(0,3.4f,-4,Mathf.Sqrt(16.8f*16.8f+h*h),.13f,.13f,amber).rotation=
            Quaternion.Euler(0,0,-Mathf.Atan2(h,16.8f)*Mathf.Rad2Deg);
        Set(hall,"track",Trim(0,3.4f,-5,1,.12f,.12f,amber));
        var drum=Group("Rotor",-8.4f,10.9f,-6);
        Set(hall,"rotor",drum);
        for(int j=0;j<16;j++)
        {
            float angle=j*Mathf.PI/8;
            Trim(-8.4f+1.95f*Mathf.Cos(angle),10.9f+1.95f*Mathf.Sin(angle),-6,.8f,.66f,2,
                j%2==0?amber:steel,drum).rotation=Quaternion.Euler(0,0,j*22.5f);
        }
        Trim(-8.4f,10.9f,-6,.55f,3.7f,1,steel,drum);
        var lamps=new Transform[4];
        string[] wings={"정비동","물류동","냉각동","발전동"};
        for(int j=0;j<4;j++)
        {
            float x=-4.5f+3*j;
            Sign(wings[j],x,12.85f,6.85f,2.5f);
            lamps[j]=Group("Power"+j);
            Trim(x,12.45f,6.85f,2.5f,.22f,.25f,mint,lamps[j]);
        }
        ArrayField("lamps",lamps);
        Deck(13.2f,2*h,0,h,h);
        Rail(13.2f,2*h,2.34f,h,.12f);
        Rail(15.54f,2*h,0,.12f,h);
        Sign("정비 승강기",13.2f,7.23f,-2.4f,2.6f,180);
        Sign("송전탑",8.4f,11.4f,-2.3f,2.4f,180);
        Sign("지상행",-8.4f,12.2f,2.4f,2.4f);
        void Car(bool exit)
        {
            float x=exit?-8.4f:13.2f,y=exit?2*h:h,z=exit?4.4f:-4.4f;
            var car=Group(exit?"Cabin":"LiftCar",x,y,z);
            Set(hall,exit?"cabin":"lift",car);
            Box("Floor",x,y-.14f,z,h,.28f,4,floor,car);
            foreach(int side in new[]{-1,1})
                Rail(x+side*2.34f,y,z,.12f,4,car);
            Rail(x,y,exit?6.34f:-6.34f,h,.12f,car);
            var button=Panel(exit?"Exit":"Ride",x,y,exit?5.96f:-5.96f,exit?Action.Surface:Action.GeneratorLift,0,exit?"지상 출발":"층 이동",mint,car);
            if(exit)
            {
                Set(hall,"outlet",button);
                var hatch=Group("Hatch");
                hatch.SetParent(car,false);
                hatch.localPosition=Vector3.zero;
                Box("Shutter",x,y+1.55f,6.27f,h,3.1f,.1f,steel,hatch);
                Trim(x,y+1.2f,6.2f,h,.14f,.05f,amber,hatch);
                Set(hall,"hatch",hatch);
                foreach(int side in new[]{-1,1})
                    Trim(x+side*2.34f,y+1.5f,z,.14f,3,4,steel,car);
            }
            Box(exit?"GateExit":"GateLow",x,y+1,exit?2.4f:-2.4f,h,2,.14f,steel);
        }
        Car(false);
        Car(true);
        Set(hall,"shutter",root.Find("GH GateExit"));
        Set(hall,"lowerDoor",root.Find("GH GateLow"));
        Set(hall,"upperDoor",Box("GateHigh",13.2f,10.6f,-2.4f,h,2,.14f,steel));
        Trim(1.65f,13,4.4f,15,.2f,.22f,steel);
        var surface=Group("Daylight");
        Set(hall,"surface",surface);
        Trim(-8.4f,23.55f,15,30,.1f,19,floor,surface);
        for(int j=-1;j<=1;j+=2)
        {
            float x=-8.4f+j*4;
            Trim(x,24.25f,16,.22f,1.4f,18,steel,surface);
            Trim(x,25,16,.3f,.12f,18,amber,surface);
            Trim(x,23.65f,15,.15f,.03f,16,mint,surface);
            for(int i=0;i<4;i++)
            {
                float z=12+i*5;
                Trim(x,26,z,.18f,5,.18f,steel,surface);
                Trim(x-j*.7f,28.5f,z,1.65f,.14f,.32f,mint,surface);
                Trim(x+6*j,23,z,4,4+i%3*2,4,steel,surface);
            }
        }
        Sign("지상  ·  전력 복구",-8.4f,26.4f,12,4,0,surface);
        var sun=Group("Surface Light",-8.4f,27,8);
        sun.SetParent(surface);
        var light=sun.gameObject.AddComponent<Light>();
        light.range=15;
        light.intensity=5;
        bridge.localPosition=Vector3.up*2*h;
        gates[2].gameObject.SetActive(false);
        surface.gameObject.SetActive(false);
    }
}
