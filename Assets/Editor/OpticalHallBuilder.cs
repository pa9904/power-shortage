using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class OpticalHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin=1710;
        var hall=new GameObject("Optical Hall").AddComponent<OpticalHall>();
        var root=hall.transform;
        root.position=Vector3.forward*origin;
        Set(stage,"optics",hall);
        Transform Group(string name,float x=0,float y=0,float z=0)
        {
            var t=Marker("Optical "+name,x,y,z+origin);
            t.SetParent(root);
            return t;
        }
        Transform Box(string name,float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var o=solid?Block("Optical "+name,x,y,z+origin,w,h,d,m):Strip("Optical "+name,x,y,z+origin,w,h,d,m);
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
        var start=Group("Start",-6,.04f,-7.4f);
        start.rotation=Quaternion.Euler(0,41,0);
        Set(stage,"opticalStart",start);
        void Link(string field,Transform part)=>Set(hall,field,part);
        Box("Pit",6,-3,-5,34,.4f,26,steel);
        Box("Roof",6,13,-5,34,.4f,26,steel);
        foreach(int s in new[]{-1,1})
        {
            Box("Wall",6+17*s,5,-5,.4f,16,26,steel);
            Box("Wall",6,5,-5+13*s,34,16,.4f,steel);
            for(int i=0;i<6;i++)
            {
                float x=-8+i*5.5f;
                Box("Rib",x,5,-5+12.55f*s,.6f,16,.6f,steel);
                Bar(x,8,-5+12.2f*s,.18f,6,.06f,blue);
                Bar(x,12.7f,-5+7*s,3,.09f,.4f,mint);
            }
        }
        Deck(-1.5f,0,-3,15,4);
        Deck(-5,0,-7,8,4);
        Fence(-9,0,-5,.14f,8);
        Fence(-5,0,-9,8,.14f);
        Fence(-1,0,-7,.14f,4);
        Fence(.5f,0,-5,3,.14f);
        Fence(6,0,-3,.14f,4);
        Fence(-1.5f,0,-1,15,.14f);
        Deck(13.5f,6,-3,15,4);
        Fence(6,6,-3,.14f,4);
        Fence(21,6,-3,.14f,4);
        Fence(13.5f,6,-1,15,.14f);
        Fence(15.5f,6,-5,11,.14f);

        // Two opposing slopes share the landing behind the inspection lane.
        Deck(6,3,-15,8,4);
        Fence(6,3,-17,8,.14f);
        Fence(2,3,-15,.14f,4);
        Fence(10,3,-15,.14f,4);
        for(int i=0;i<2;i++)
        {
            float x=4+4*i,y=1.5f+3*i;
            var ramp=Group("Slope",x,y,-9);
            Box("Ramp",x,y-.15f,-9,4,.3f,8.56f,floor,ramp);
            foreach(int s in new[]{-1,1})
            {
                Box("Side",x+s*1.93f,y+.5f,-9,.13f,1.04f,8.56f,steel,ramp);
                Bar(x+s*1.93f,y+1.04f,-9,.13f,.04f,8.56f,amber,ramp);
                Bar(x+s*1.54f,y+.01f,-9,.07f,.02f,8.46f,mint,ramp);
            }
            ramp.localRotation=Quaternion.Euler((1-2*i)*Mathf.Atan2(3,8)*Mathf.Rad2Deg,0,0);
        }
        Sign("상층 점검로",4,4.7f,-16.7f,180,3);
        Sign("상층 소켓",8,8.5f,-1,0,2.6f);
        void Mirror(float x,float y,float angle,Transform parent)
        {
            Bar(x,y,.13f,1.92f,.32f,.22f,steel,parent).rotation=Quaternion.Euler(0,0,angle);
            Bar(x,y,-.02f,1.78f,.17f,.12f,mint,parent).rotation=Quaternion.Euler(0,0,angle);
        }
        for(int i=0;i<2;i++)
        {
            float x=i*10,y=i*6;
            var door=Group("Mirror gate "+i);
            Link(i==0?"lower":"upper",door);
            Box("Shutter",x,y+1.5f,-3,.25f,3,4,steel,door);
            for(int j=0;j<8;j++) Bar(x,y+.19f+j*.37f,-3,.28f,.06f,4,floor,door);
            Bar(x,y+1.5f,-1,.32f,.21f,2,steel,door);
            Mirror(x,y+1.5f,i==0?45:-45,door);
            Box("Header",x,y+3.36f,-3,.45f,.7f,4.4f,steel);
            Sign(i==0?"하층 반사문":"상층 반사문",x-.26f,y+3.4f,-3,90,3);
            Link(i==0?"lowPower":"highPower",Bar(x,y+3.04f,-4,.48f,.1f,1.8f,blue));
            Link(i==0?"lowHold":"highHold",Bar(x,y+3.04f,-2,.48f,.1f,1.8f,mint));
            float sx=i==0?-4:7;
            Button("Socket"+i,sx,y,-1.6f,1,blue,Action.OpticalSocket,i,"전력 셀");
            Link(i==0?"lowMount":"highMount",Group("Mount",sx,y+1.18f,-1.94f));
            Button("Winch"+i,x+4,y,-1.6f,1,amber,Action.OpticalWinch,i,"권양기");
            for(int j=0;j<12;j++)
            {
                float angle=j*Mathf.PI/6;
                Bar(x+4+.4f*Mathf.Cos(angle),y+1.18f+.4f*Mathf.Sin(angle),-1.6f,.09f,.23f,.13f,steel)
                    .rotation=Quaternion.Euler(0,0,j*30);
            }
        }
        Mirror(0,11,45,root);
        Mirror(10,11,-45,root);
        foreach(float x in new[]{0,10}) Bar(x,12,.18f,.16f,2,.18f,steel);
        var beam=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/OpticalBeam.mat");
        if(!beam)
        {
            beam=new Material(Shader.Find("Unlit/Color")){color=new Color(1,.44f,.04f)};
            AssetDatabase.CreateAsset(beam,"Assets/Materials/OpticalBeam.mat");
        }
        Transform Ray(float x,float y,float w,float h,Transform parent=null)=>Bar(x,y,0,w,h,.09f,beam,parent);
        Bar(-8,1.5f,0,.75f,.9f,.8f,steel);
        Bar(-7.6f,1.5f,0,.1f,.5f,.5f,amber);
        Ray(-4,1.5f,8,.09f);
        var overhead=Group("Overhead beam");
        Link("ceilingRay",overhead);
        Ray(0,6.25f,.09f,9.5f,overhead);
        Ray(5,11,10,.09f,overhead);
        Ray(10,9.25f,.09f,3.5f,overhead);
        Link("straightRay",Ray(4,1.5f,8,.09f));
        Link("lowMiss",Ray(9,1.5f,2,.09f));
        Link("fallingRay",Ray(10,6.25f,.09f,2.5f));
        Link("highMiss",Ray(10,3.25f,.09f,3.5f));
        Link("exitRay",Ray(14,7.5f,8,.09f));
        Bar(10,1.5f,0,.54f,.54f,.54f,steel);
        Bar(9,3.25f,.45f,4.1f,.2f,.2f,steel).rotation=Quaternion.Euler(0,0,60.26f);
        var head=Group("Receiver",8,1.5f,0);
        Link("sensor",head);
        Bar(8,1.5f,0,.65f,.94f,.65f,steel,head);
        Bar(7.64f,1.5f,0,.13f,.77f,.73f,blue,head);
        Link("lit",Bar(8,1.5f,-.36f,.46f,.64f,.09f,mint,head));
        Bar(18,7.5f,0,.7f,.8f,.66f,steel);
        Box("Exit header",18,9.5f,-3,.48f,.86f,4,steel);
        Sign("광축 검사실 출구",17.72f,9.55f,-3,90,3.8f);
        var end=Group("Exit door");
        Link("exit",end);
        Box("Exit shutter",18,7.5f,-3,.26f,3,4,blue,end);
        Link("signal",Bar(18,9.12f,-3,.55f,.14f,4.2f,mint));
        Button("Exit",20,6,-1.6f,1,mint,Action.OpticalExit,0,"나가기");
    }
}
