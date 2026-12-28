using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class StarterCableBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin=1640;
        var hall=new GameObject("Starter Cable Hall").AddComponent<StarterCableHall>();
        var root=hall.transform;
        root.position=Vector3.forward*origin;
        Set(stage,"cable",hall);
        void Bind(string field,Transform[] items)
        {
            var data=new SerializedObject(hall);
            var a=data.FindProperty(field);
            a.arraySize=items.Length;
            for(int i=0;i<items.Length;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=items[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        Transform Group(string name,float x=0,float y=0,float z=0)
        {
            var t=Marker("Cable "+name,x,y,z+origin);
            t.SetParent(root);
            return t;
        }
        Transform Box(string name,float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var o=solid?Block("Cable "+name,x,y,z+origin,w,h,d,m):Strip("Cable "+name,x,y,z+origin,w,h,d,m);
            o.transform.SetParent(parent?parent:root);
            return o.transform;
        }
        Transform Bar(float x,float y,float z,float w,float h,float d,Material m,Transform parent=null)
            => Box("Trim",x,y,z,w,h,d,m,parent,false);
        void Sign(string text,float x,float y,float z,float yaw,float w,Transform parent=null)
        {
            var mesh=Label(parent?parent:root,floor,text,x,y,z+origin,yaw,w);
            mesh.characterSize=w<1.5f ? .032f : .05f;
        }
        void Fence(float x,float y,float z,float w,float d,Transform parent=null)
        {
            var t=Box("Rail",x,y+.5f,z,w,1,d,steel,parent);
            t.GetComponent<MeshRenderer>().enabled=false;
            foreach(float h in new[]{.12f,.52f,.96f})Bar(x,y+h,z,w,.09f,d,steel,parent);
            Bar(x,y+1.02f,z,w,.035f,d,blue,parent);
            int n=Mathf.CeilToInt(Mathf.Max(w,d)/2);
            for(int i=0;i<=n;i++)Bar(x+(w-.12f)*((float)i/n-.5f),y+.5f,z+(d-.12f)*((float)i/n-.5f),.12f,1,.12f,steel,parent);
        }
        void Deck(float x,float y,float z,float w,float d)=>Box("Deck",x,y-.15f,z,w,.3f,d,floor);
        void Button(string id,float x,float y,float z,int dir,Material m,Action action,int tile,string label)
        {
            var t=Box(id,x,y+1.18f,z,.64f,.43f,.4f,m);
            Box("Post",x,y+.5f,z,.23f,1,.24f,steel);
            var data=new SerializedObject(t.gameObject.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue=(int)action;
            data.FindProperty("label").stringValue=label;
            data.FindProperty("tile").intValue=tile;
            data.ApplyModifiedPropertiesWithoutUndo();
            Sign(label,x,y+1.83f,z,dir==1?0:180,1.28f);
        }
        Set(stage,"cableStart",Group("Start",3,.04f,-9));
        Box("Pit Floor",10,-4,1,32,.4f,28,steel);
        Box("Ceiling",10,12,1,32,.4f,28,steel);
        foreach(int side in new[]{-1,1})
        {
            Box("Wall",10+16*side,4,1,.4f,16,28,steel);
            Box("Wall",10,4,1+14*side,32,16,.4f,steel);
            for(int i=0;i<4;i++){
                Box("Beam",i*7,10.8f,1+side*10,.54f,2,1,steel);
                TrimLight(i*7,side);
            }
        }
        void TrimLight(float x,int side)
        {
            Bar(x,9.76f,1+side*10,.55f,.08f,.92f,mint);
            Box("Column",x,4,1+side*13.4f,.75f,16,.6f,steel);
            Bar(x,5,1+side*13,.12f,8,.09f,blue);
        }
        Deck(2,0,1,8,22);
        Fence(-2,0,1,.14f,22);
        Fence(2,0,-10,8,.14f);
        Fence(2,0,12,8,.14f);
        Fence(6,0,-1,.14f,18);
        var ramp=Group("Ramp",11,2,10);
        Box("Ramp",11,1.85f,10,10.86f,.3f,4,blue,ramp);
        foreach(int s in new[]{-1,1})
        {
            Box("Ramp Rail",11,2.52f,10+s*1.94f,10.9f,1.06f,.12f,steel,ramp);
            Bar(11,3.08f,10+s*1.94f,10.9f,.06f,.14f,amber,ramp);
        }
        ramp.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(4,10)*Mathf.Rad2Deg);
        Deck(18,4,10,4,4);
        Deck(13,4,5,14,6);
        Deck(15,4,-4,10,12);
        Fence(18,4,12,4,.14f);
        Fence(20,4,1,.14f,22);
        Fence(11,4,8,10,.14f);
        Fence(6,4,5,.14f,6);
        Fence(8,4,2,4,.14f);
        Fence(10,4,-4,.14f,12);
        Fence(15,4,-10,10,.14f);
        Sign("중계대",17.7f,6.5f,10,90,2.4f);
        Sign("하층 릴",1.8f,2.6f,-4,0,3);
        Sign("중계대",9,6.6f,4,180,3);
        Sign("기동대",12.4f,6.6f,-4.8f,180,3);

        var orange=new Material(amber){name="Starter Cable",color=new Color(1,.23f,.018f)};
        const string materialPath="Assets/Materials/StarterCable.mat";
        var existing=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if(existing){Object.DestroyImmediate(orange);orange=existing;}
        else AssetDatabase.CreateAsset(orange,materialPath);
        var gates=new Transform[2];
        var rollers=new Transform[2];
        for(int i=0;i<2;i++)
        {
            float x=4+i*8,y=i*4;
            gates[i]=Group("Safety Gate "+i);
            rollers[i]=Group("Rollers "+i);
            var barrier=Box("Safety Lock",x,y+.58f,0,4,1.16f,.16f,steel,gates[i]);
            barrier.GetComponent<MeshRenderer>().enabled=false;
            Bar(x,y+.41f,0,4,.13f,.18f,amber,gates[i]);
            for(int j=-3;j<=3;j++)
                Bar(x+j*.52f,y+.41f,0,.14f,.14f,.2f,steel,gates[i]);
            if(i==0)Fence(0,0,0,4,.14f);
            else Fence(17,4,0,6,.14f);
            foreach(int side in new[]{-1,1})
            {
                float a=x+side*2;
                Box("Guide",a,y+2.36f,0,.28f,4.72f,.44f,steel);
                Bar(a,y+2.38f,.24f,.085f,4.55f,.045f,amber);
                Bar(a,y+2.38f,-.24f,.085f,4.55f,.045f,amber);
                Bar(a,y+1,0,.58f,.47f,.68f,steel,rollers[i]);
                Bar(a,y+1,.36f*side,.3f,.3f,.045f,blue,rollers[i]);
                Sign(i==0?"하층 통로":"상층 통로",x,y+4.66f,.27f*side,side==1?180:0,2.9f);
            }
            Box("Gantry",x,y+4.65f,0,4.6f,.55f,.46f,steel);
            Bar(x,y+4.34f,0,3.2f,.06f,.12f,mint);
            Bar(x,y+1.24f,0,8,.06f,.06f,steel);
            foreach(int side in new[]{-1,1})
                Bar(x,y+.015f,side*.64f,3.69f,.023f,.09f,amber);
        }
        Bind("gates",gates);
        Bind("rollers",rollers);
        Bar(8,3,.24f,.07f,4,.07f,steel);
        Bar(16,5.24f,-2,.06f,.06f,4,steel);
        Bar(19,5.24f,-4,6,.06f,.06f,steel);
        Fence(16,4,-2,.15f,4);
        Fence(18,4,-4,4,.15f);
        var lines=new Transform[13];
        for(int i=0;i<lines.Length;i++)lines[i]=Bar(0,1,0,.1f,.1f,.1f,orange);
        Bind("lines",lines);
        var plug=Group("Plug",0,1,0);
        Set(hall,"plug",plug);
        Bar(0,1,0,.5f,.4f,.4f,steel,plug);
        Bar(0,1,0,.2f,.46f,.46f,mint,plug);

        Box("Reel Base",-.72f,.08f,0,1.6f,.16f,1.22f,steel);
        foreach(int s in new[]{-1,1})
            Box("Reel Post",-.72f,.7f,s*.46f,.21f,1.36f,.13f,steel);
        var drum=Group("Drum",-.72f,1.28f,0);
        Set(hall,"drum",drum);
        Box("Hub",-.72f,1.28f,0,.45f,.45f,1,steel,drum);
        var coils=new Transform[5];
        var gauge=new Transform[5];
        for(int i=0;i<5;i++)
        {
            coils[i]=Group("Winding "+i);
            coils[i].SetParent(drum);
            float radius=.42f+i*.16f;
            for(int j=0;j<16;j++)
            {
                float angle=j*Mathf.PI/8;
                Bar(-.72f+radius*Mathf.Cos(angle),1.28f+radius*Mathf.Sin(angle),0,.145f,radius*.41f,.6f,orange,coils[i]).rotation=Quaternion.Euler(0,0,j*22.5f);
            }
            gauge[i]=Group("Remaining "+i);
            for(int j=0;j<3;j++)
            {
                float x=(j==0?1.8f:j==1?9:12.4f)+(i-2)*.46f;
                float y=j==0?2.21f:6.21f,z=j==0?-4:j==1?4:-4.8f;
                Bar(x,y,z,.44f,.22f,.1f,steel);
                Bar(x,y,z+(j==0?-.07f:.07f),.39f,.14f,.04f,orange,gauge[i]);
            }
        }
        Bind("coils",coils);
        Bind("gauge",gauge);
        var sockets=new Transform[3];
        for(int i=0;i<3;i++)
        {
            float x=i==0?.5f:i==1?7:11,y=i==0?0:4,z=i==0?-4:i==1?4:-4.8f;
            int dir=i==0?1:-1;
            Button("Socket"+i,x,y,z,dir,blue,Action.CableSocket,i,"전력 셀");
            sockets[i]=Group("Mount",x,y+1.18f,z-dir*.33f);
            Button("Feed"+i,x+1.38f,y,z,dir,mint,Action.CableFeed,i,i==0?"중계대 송출":i==1?"기동대 송출":"발전기 연결");
            Button("Guide"+i,x+2.76f,y,z,dir,amber,Action.CableGuide,i*2+(i==2?1:0),i==2?"상층 롤러":"하층 롤러");
        }
        Bind("sockets",sockets);
        Button("Upper",11.14f,4,4,-1,amber,Action.CableGuide,3,"상층 롤러");
        var generator=Group("Generator Frame",22,5,-4);
        var fan=Group("Fan",22,5,-4);
        fan.SetParent(generator);
        Set(hall,"fan",fan);
        Box("Generator",22,5,-6,5,5,3.5f,steel,generator);
        Box("Shaft",22,5,-4,.7f,.7f,.72f,steel,generator);
        for(int i=0;i<8;i++)
        {
            float a=i*Mathf.PI/4;
            Bar(22+Mathf.Cos(a)*1.03f,5+Mathf.Sin(a)*1.03f,-4,.56f,1.7f,.19f,blue,fan).rotation=Quaternion.Euler(0,0,45*i-74);
        }
        Sign("발전기",22,7.1f,-4,180,2.6f,generator);
        Set(hall,"lamp",Bar(22,7.45f,-4,3,.13f,.16f,mint,generator));
        generator.rotation=Quaternion.Euler(0,-60,0);
        Box("Wall",16,5.7f,-8.5f,.23f,3.4f,3,steel);
        Box("Header",18,7.16f,-7,4,.58f,.4f,steel);
        Set(hall,"shutter",Box("Exit Gate",18,5.45f,-7,4,2.9f,.22f,blue));
        Sign("기동 케이블실 출구",18,7.18f,-6.75f,180,3.85f);
        Button("Exit",18,4,-9.55f,-1,mint,Action.CableExit,0,"나가기");
    }
}
