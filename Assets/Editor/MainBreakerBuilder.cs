using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class MainBreakerBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material mint, Material amber)
    {
        const float origin = 1580, mid = MainBreakerHall.Rise, top = mid * 2;
        var hall = new GameObject("Main Breaker Hall").AddComponent<MainBreakerHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage,"breaker",hall);

        Transform Group(string id, float x=0, float y=0, float z=0, Transform parent=null)
        {
            var t = Marker("Breaker "+id,x,y,z+origin);
            t.SetParent(parent ? parent : root);
            return t;
        }
        Transform Bound(string id, bool group=false)
        {
            var t = Group(id);
            if (group) Set(hall,id,t.gameObject);
            else Set(hall,id,t);
            return t;
        }
        Transform Box(string id,float x,float y,float z,float w,float h,float d,Material mat,
            Transform parent=null,bool solid=true)
        {
            var part = solid ? Block("Breaker "+id,x,y,z+origin,w,h,d,mat)
                             : Strip("Breaker "+id,x,y,z+origin,w,h,d,mat);
            part.transform.SetParent(parent ? parent : root);
            return part.transform;
        }
        Transform Trim(float x,float y,float z,float w,float h,float d,Material mat,Transform parent=null)
            => Box("Trim",x,y,z,w,h,d,mat,parent,false);
        void Walk(float x,float y,float z,float w,float d,Material mat,Transform parent=null)
            => Box("Deck",x,y-.16f,z,w,.32f,d,mat,parent);
        void Sign(string text,float x,float y,float z,float yaw,float width,Transform parent=null)
        {
            var label = Label(parent ? parent : root,floor,text,x,y,z+origin,yaw,width);
            label.characterSize=width<2 ? .034f : .051f;
        }
        void SocketLabel(string title,float x,float y,float z,float yaw,Transform parent)
        {
            // A compact plate below the opening stays clear of the reticle and overhead HUD.
            var group=Group("Socket Label",x,y,z,parent);
            Sign(title,x,y,z,yaw,1.84f,group);
            group.localScale=new Vector3(.8f,.78f,.8f);
        }
        void Device(Transform target,Action command,string title,int tile=0)
        {
            var data = new SerializedObject(target.gameObject.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue=(int)command;
            data.FindProperty("tile").intValue=tile;
            data.FindProperty("label").stringValue=title;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        void Fence(float x,float y,float z,float w,float d,Transform parent=null,bool gate=false)
        {
            // Continuous collision below a see-through handrail.
            var rail=Group("Rail",x,y,z,parent);
            var collision=rail.gameObject.AddComponent<BoxCollider>();
            collision.center=Vector3.up*.53f;
            collision.size=new Vector3(w,1.06f,d);
            Trim(x,y+.1f,z,w,.2f,d,steel,rail);
            Trim(x,y+.98f,z,w,.09f,d,steel,rail);
            Trim(x,y+1.04f,z,w,.035f,d,gate ? amber : blue,rail);
            Trim(x,y+.55f,z,w,gate ? .19f : .05f,d,gate ? amber : steel,rail);
            int count=Mathf.CeilToInt(Mathf.Max(w,d)/2.5f);
            for(int i=0;i<=count;i++)
            {
                float f=(float)i/count-.5f;
                Trim(x+(w-.12f)*f,y+.52f,z+(d-.12f)*f,.12f,1,.12f,steel,rail);
            }
        }
        void Stripes(float x,float y,float z,Transform parent=null)
        {
            for(int i=-2;i<=2;i++)
                Trim(x+.26f*i,y+.014f,z,.12f,.022f,.63f,amber,parent).localRotation=Quaternion.Euler(0,28,0);
        }

        Set(stage,"breakerStart",Group("Start",0,.04f,-10));
        Box("Pit Floor",0,-4.25f,1,30,.5f,30,steel);
        Box("Ceiling",0,14,1,30,.5f,30,steel);
        foreach(int s in new[]{-1,1})
        {
            Box("Wall",15*s,5,1,.35f,18,30,steel);
            Box("Wall",0,5,1+15*s,30,18,.35f,steel);
            for(int i=-1;i<=1;i++)
            {
                Box("Column",s*14.5f,5,1+9*i,.6f,18,1,steel);
                Trim(s*14.15f,8,1+9*i,.08f,5,.11f,mint);
                Box("Column",10*i,5,1+s*14.5f,1,18,.6f,steel);
                Trim(10*i,7,1+s*14.16f,.12f,7,.08f,mint);
            }
            for(int i=0;i<2;i++)
            {
                Box("Beam",0,12.7f,6*s+i*.52f,30,.36f,.27f,steel);
                Trim(0,12.49f,6*s+i*.52f,7,.08f,.12f,mint);
            }
        }

        // The bottom deck and two independent paths around the middle of the shaft.
        Walk(0,0,-7.5f,6,9,floor);
        Fence(0,0,-12,6,.12f);
        foreach(int s in new[]{-1,1})
        {
            Fence(2.96f*s,0,-7.5f,.12f,9);
            Walk(5*s,mid,0,4,6,floor);
            Walk(2*s,mid,-5*s,10,4,floor);
            Fence(2*s,mid,-7*s,10,.12f);
            Fence(-3*s,mid,-5*s,.12f,4);
            Trim(.96f*s,.015f,-7.5f,.072f,.022f,8.9f,blue);
            Trim(.96f*s,mid+.015f,4.35f,.075f,.022f,2.7f,blue);
            Trim(.96f*s,mid+.015f,-4.35f,.075f,.022f,2.7f,blue);
            Trim(2.54f*s,mid+.015f,-5*s,4.98f,.022f,.075f,blue);
            Trim(5*s,mid+.015f,-3.4f*s,.075f,.022f,3.2f,blue);
        }
        Fence(-7,mid,3.5f,.12f,7);
        Fence(-7,mid,-3,8,.12f);
        Fence(5,mid,3,4,.12f);
        Trim(0,mid+.018f,3.55f,5.9f,.02f,.08f,amber);
        Sign("안쪽 승강장",0,6.58f,6.5f,0,3);
        Sign("입구 쪽 승강장",0,6.58f,-6.5f,180,3.4f);
        Sign("중층 점검로",-5,6.5f,6.5f,0,3);
        Sign("승강기",0,2.68f,-3.18f,0,2.4f);

        // Landing barriers stay on the building, not on the moving deck.
        var lower=Bound("lowerGate",true);
        var ends=Bound("carGates",true);
        var middle=Bound("middleGates",true);
        var upper=Bound("upperGates",true);
        Fence(0,0,-3.08f,6,.12f,lower,true);
        var car=Bound("car");
        Walk(0,0,0,6,6,blue,car);
        Walk(0,mid,0,6,6,amber,car);
        foreach(int s in new[]{-1,1})
        {
            Fence(0,mid,s*3.08f,6,.12f,ends,true);
            Fence(s*3.08f,mid,0,.12f,6,middle,true);
            Fence(s*3.08f,top,0,.12f,6,upper,true);
            Fence(0,mid,2.93f*s,6,.12f,car);
            Fence(2.93f*s,0,0,.12f,6,car);
            Trim(.96f*s,.015f,0,.072f,.022f,6,mint,car);
            Trim(0,mid+.015f,1.45f*s,5.98f,.022f,.085f,amber,car);
            for(int i=-1;i<=1;i+=2)
            {
                Box("Car Upright",2.89f*s,1.84f,2.87f*i,.19f,3.68f,.19f,steel,car);
                Trim(2.78f*s,1.84f,2.87f*i,.04f,3.2f,.05f,mint,car);
                Trim(2.9f*s,2.86f,2.4f*i,.1f,.085f,.92f,steel,car);
                Stripes(2.19f*s,mid,1.45f*i,car);
                foreach(float level in new[]{mid,top})
                {
                    Stripes(3.84f*s,level,1.45f*i);
                    Trim(5.2f*s,level+.013f,1.45f*i,1.28f,.022f,.085f,amber);
                }
            }
        }
        // The cabin only has a forward stop at ground level.
        Fence(0,0,3.08f,6,.12f);
        Trim(0,3.48f,2.82f,5.68f,.22f,.21f,steel,car);
        Trim(0,3.34f,2.82f,2.48f,.065f,.14f,mint,car);
        var socket=Group("Car Socket",-1.55f,1.25f,2.6f,car);
        Set(hall,"carSocket",socket);
        Box("Stand",-1.55f,.44f,2.6f,.25f,.88f,.29f,steel,car);
        foreach(int s in new[]{-1,1})
        {
            Trim(-1.55f+s*.42f,1.25f,2.6f,.12f,.84f,.54f,blue,car);
            Trim(-1.55f,1.25f+s*.36f,2.6f,.81f,.12f,.54f,blue,car);
            SocketLabel("승강기 소켓",-1.55f,.67f,2.6f+.19f*s,s>0?180:0,car);
            Trim(-1.55f+s*.22f,1.13f,2.6f,.096f,.26f,.3f,steel,car);
            Trim(-1.55f+s*.29f,1.25f,2.6f,.14f,.1f,.28f,steel,car);
        }
        Trim(-1.55f,1.007f,2.6f,.58f,.118f,.42f,steel,car);
        var carHit=Box("Car Socket Face",-1.55f,1.25f,2.6f,.98f,.9f,.56f,steel,car);
        carHit.GetComponent<MeshRenderer>().enabled=false;
        Device(carHit,Action.BreakerCar,"승강기 소켓");

        // Parallel slopes. The left foot meets the gallery, the right foot is behind the wall.
        foreach(int s in new[]{-1,1})
        {
            Walk(5*s,top,5,4,16,floor);
            Walk(9*s,top,11.5f,4,3,floor);
            Walk(9*s,mid,-1.5f,4,3,floor);
            Fence(7*s,top,13,8,.12f);
            Fence(3*s,top,8,.12f,10);
            Fence(5*s,top,-3,4,.12f);
            Fence(7*s,top,3.5f,.12f,13);
            Fence(11*s,top,11.5f,.12f,3);
            Fence(11*s,mid,-1.5f,.12f,3);
            var ramp=Group("Incline",9*s,6,5);
            float length=Mathf.Sqrt(116);
            Box("Ramp",9*s,5.83f,5,4,.34f,length+.09f,blue,ramp);
            foreach(int side in new[]{-1,1})
            {
                Trim(9*s+side*1.41f,6.015f,5,.1f,.022f,length,mint,ramp);
                Box("Ramp Rail",9*s+side*1.94f,6.54f,5,.12f,1.1f,length+.15f,steel,ramp);
                Trim(9*s+side*1.94f,7.11f,5,.14f,.06f,length,amber,ramp);
            }
            ramp.localRotation=Quaternion.Euler(-Mathf.Atan2(4,10)*Mathf.Rad2Deg,0,0);
            for(int i=0;i<3;i++)
                Box("Pier",6.72f*s,1.85f,2.72f+i*4,.48f,11.7f,.48f,steel);
            Trim(5*s,top+.018f,6.6f,.085f,.02f,9.8f,mint);
            Trim(7*s,top+.018f,11.5f,4,.02f,.085f,mint);
        }
        Sign("상층 점검로",-9,6.55f,.1f,0,3);
        Sign("차단기 반출로",5,10.48f,0,90,3.5f);
        Sign("회수구 방향",9,10.44f,10,180,3);
        Sign("상층 점검로",-5,10.48f,0,-90,3);
        Sign("점검로",-6.81f,6.37f,2.2f,-90,2.2f);

        // One through-socket, two selectable faces. The cell stays in the middle of the window.
        Box("Wall",7,6,-4.55f,.4f,4,4.9f,steel);
        Box("Wall",7,6,1.05f,.4f,4,3.9f,steel);
        Box("Sill",7,4.35f,-1.5f,.4f,.7f,1.2f,steel);
        Box("Header",7,6.9f,-1.5f,.4f,2.2f,1.2f,steel);
        var wall=Group("Wall Socket",7,5.25f,-1.5f);
        wall.localRotation=Quaternion.Euler(0,90,0);
        Set(hall,"wallSocket",wall);
        Trim(7,4.91f,-1.5f,.48f,.31f,.45f,steel);
        Trim(7,5.02f,-1.5f,.58f,.085f,.64f,steel);
        foreach(int s in new[]{-1,1})
        {
            bool back=s>0;
            float x=7+s*.27f;
            SocketLabel(back?"셀 회수구":"셀 투입구",x,4.54f,-1.5f,-90*s,root);
            Trim(7,5.16f,-1.5f+.27f*s,.32f,.25f,.12f,steel);
            Trim(7,5.25f,-1.5f+.406f*s,.27f,.12f,.22f,steel);
            foreach(int side in new[]{-1,1})
            {
                Trim(x,5.25f,-1.5f+side*.56f,.2f,1.1f,.12f,blue);
                Trim(x,5.25f+side*.5f,-1.5f,.2f,.12f,1.1f,blue);
            }
            var face=Box(back?"Receive":"Feed",x,5.25f,-1.5f,.16f,1.1f,1.24f,steel);
            face.GetComponent<MeshRenderer>().enabled=false;
            Device(face,Action.BreakerWall,back?"셀 회수구":"셀 투입구",back?1:0);
            Trim(7+1.15f*s,4.016f,-1.5f,1.9f,.02f,.11f,amber);
        }
        var blade=Group("Disconnect Arm",6.65f,4.92f,.28f);
        Set(hall,"blade",blade);
        Box("Contact",6.72f,4.92f,.28f,.21f,.32f,.4f,steel);
        Box("Contact",6.72f,6.37f,.28f,.21f,.32f,.4f,steel);
        Trim(6.53f,5.65f,.28f,.17f,1.48f,.17f,amber,blade);
        Trim(6.47f,6.36f,.28f,.26f,.23f,.41f,steel,blade);
        Trim(6.74f,6.68f,.28f,.09f,.32f,.1f,blue);
        Trim(6.74f,6.84f,.04f,.09f,.1f,.56f,blue);
        Trim(4.91f,6.84f,-.22f,3.67f,.1f,.1f,blue);
        Trim(6.74f,4.92f,-.4f,.09f,.09f,1.23f,blue);

        // Service door on the far side. No second approval switch.
        Walk(9,mid,-6,4,6,floor);
        foreach(int s in new[]{-1,1})
        {
            Box("Service Wall",9+s*2,6,-6,.18f,4,6,steel);
            Box("Door Frame",9+s*1.78f,5.5f,-5,.4f,3,.48f,steel);
        }
        Box("Exit Wall",9,6,-9,4,4,.2f,steel);
        Box("Header",9,7.36f,-5,4,1.1f,.48f,steel);
        Set(hall,"exitGate",Box("Service Gate",9,5.4f,-5,3.2f,2.8f,.24f,blue).gameObject);
        var live=Bound("live",true);
        var isolated=Bound("isolated",true);
        Sign("정비문 · 통전 중",9,7.3f,-4.72f,180,3.4f,live);
        Sign("정비문 · 차단",9,7.3f,-4.72f,180,3.4f,isolated);
        Trim(9,6.93f,-4.73f,3.2f,.11f,.08f,amber,live);
        Trim(9,6.93f,-4.73f,3.2f,.11f,.08f,mint,isolated);
        Sign("주 차단기실 출구",9,6.14f,-8,180,3.3f);
        Box("Stand",9,4.5f,-8,.24f,1,.24f,steel);
        Device(Box("Exit",9,5.2f,-8,.64f,.43f,.4f,mint),Action.BreakerExit,"주 차단기실 나가기");
        Sign("정비문",9,6.65f,-9.18f,0,3.25f);
    }
}
