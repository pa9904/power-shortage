using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class DualFeedHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin = 1850;
        var hall = new GameObject("Dual Feed Hall").AddComponent<DualFeedHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "dualFeed", hall);

        Transform Group(string id, float x=0, float y=0, float z=0)
        {
            var t = Marker("DF " + id, x, y, origin+z);
            t.SetParent(root);
            return t;
        }
        Transform Box(string id, float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var obj = solid ? Block("DF "+id,x,y,z+origin,w,h,d,m) : Strip("DF "+id,x,y,z+origin,w,h,d,m);
            obj.transform.SetParent(parent ? parent : root);
            return obj.transform;
        }
        Transform Trim(float x,float y,float z,float w,float h,float d,Material m,Transform t=null)
            => Box("Trim",x,y,z,w,h,d,m,t,false);
        void Bind(string name,Transform t) => Set(hall,name,t.gameObject);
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


        Set(stage,"dualFeedStart",Group("Start",-1.3f,.04f,-1.65f));
        Transform State(string id)
        {
            var t = Group(id);
            Bind(id,t);
            return t;
        }
        var entry = State("entryLock");
        var end = State("exitLock");
        var occupied = State("relayOn");
        var empty = State("relayOff");
        var lower = State("lowerOn");
        var slope = State("slopeOn");
        var cart = Group("Carrier");
        var mount = Group("Socket",0,.79f,0);
        mount.SetParent(cart);
        Set(hall,"cart",cart);
        Set(hall,"mount",mount);
        Trim(0,.28f,0,1.03f,.24f,1.03f,steel,cart);
        Trim(0,.43f,0,.86f,.07f,.86f,blue,cart);
        foreach (int s in new[]{-1,1})
        {
            Trim(s*.46f,.12f,0,.12f,.24f,.86f,steel,cart);
            Trim(s*.48f,.38f,0,.07f,.08f,.98f,amber,cart);
            Box("Wall",16+s*22,5,9,.4f,21,32,steel);
            Box("Wall",16,5,9+s*16,44,21,.4f,steel);
        }
        Box("Pit Floor",16,-5,9,44,.4f,32,steel);
        Box("Roof",16,15,9,44,.4f,32,steel);
        for(int i=0;i<6;i++)
        {
            int col=i/2;
            bool high=i%2==1;
            float x=16*col,y=high?6:0,z=high?18:0;
            Box("Deck",x,y-.15f,z,4.8f,.3f,4.8f,floor);
            Box("Pier",x,(y-5)/2,z,2.6f,y+5,2.6f,steel);
            Rail(x,y,z+(high?2.35f:-2.35f),4.8f,.1f);
            foreach(int s in new[]{-1,1})
            {
                Rail(x+s*1.9f,y,z+(high?-2.35f:2.35f),1,.1f);
                if ((col==0 && s<0)||(col==2 && s>0))
                    Rail(x+s*2.35f,y,z,.1f,4.8f);
                else foreach(int edge in new[]{-1,1})
                    Rail(x+s*2.35f,y,z+edge*1.9f,.1f,1);
            }
            if(high) Sign(new[]{"입구 데크","중앙 데크","출구 데크"}[col],x,8.9f,20.3f,3.1f);
            else Sign(new[]{"투입대","중계대","인양대"}[col],x,2.8f,-2.33f,2.6f,180);
        }

        void Gate(float x,float y,float z,bool acrossX,Transform state)
        {
            float w=acrossX?2.84f:.16f,d=acrossX?.16f:2.84f;
            var barrier = Box("Barrier",x,y+.64f,z,w,1.28f,d,steel,state);
            // Keep the cell visible through the centre of the rail gate.
            if (state == root || state == lower || state == slope)
            {
                barrier.GetComponent<MeshRenderer>().enabled = false;
                foreach (int side in new[]{-1,1})
                {
                    float px=x+(acrossX?side:0), pz=z+(acrossX?0:side);
                    Trim(px,y+.62f,pz,acrossX?.72f:.18f,1.24f,acrossX?.18f:.72f,steel,state);
                    Trim(px,y+1.26f,pz,acrossX?.76f:.2f,.08f,acrossX?.2f:.76f,amber,state);
                }
                return;
            }
            Trim(x,y+1.31f,z,w,.08f,d,amber,state);
            for(int i=-3;i<=3;i++)
                Trim(x+(acrossX?i*.38f:0),y+.85f,z+(acrossX?0:i*.38f),
                    acrossX?.14f:.18f,.36f,acrossX?.18f:.14f,amber,state);
        }
        Gate(0,0,2.38f,true,entry);
        Gate(32,6,15.62f,true,end);
        Gate(29.62f,6,18,false,end);

        void Span(float x,float y,float z,float length,Transform live,Transform walk,bool rail,bool ramp=false)
        {
            var section=Group("Span");
            float incline=ramp?Mathf.Atan2(6,13.2f)*Mathf.Rad2Deg:0;
            // Construct in local coordinates, then rotate the deck and its two indicator layers together.
            // The slope meets both flat platforms at their top edges.
            Box("Walkway",0,-.15f,0,2.8f,.3f,length,floor,section);
            foreach(int s in new[]{-1,1})
            {
                Rail(s*1.39f,0,0,.12f,length,section);
                if(rail) Trim(s*.46f,.035f,0,.11f,.065f,length,steel,section);
            }
            for(float j=.4f;j<length;j+=.8f)
                if(rail) Trim(0,.012f,j-length/2,1.22f,.025f,.14f,steel,section);
            Transform Layer(Transform state)
            {
                var t=Group("Indicators");
                t.SetParent(state?state:root);
                return t;
            }
            var stripes=Layer(walk);
            for(float j=.44f;j<length;j+=.85f)
                Trim(0,.045f,j-length/2,.18f,.04f,.46f,mint,stripes);
            var power=Layer(live);
            if(live)
            {
                foreach(int s in new[]{-1,1})
                    Trim(s*.72f,.035f,0,.105f,.055f,length,amber,power);
            }
            else power.gameObject.SetActive(false);
            foreach(var t in new[]{section,stripes,power})
                t.SetLocalPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(-incline,ramp?0:90,0));
            if(!live)return;
            if(ramp)
            {
                Gate(x,0,2.38f,true,live);
                Gate(x,6,15.62f,true,live);
            }
            else foreach(int s in new[]{-1,1})Gate(x+s*5.62f,y,z,false,live);
        }
        foreach(int x in new[]{0,16,32})Span(x,3,9,Mathf.Sqrt(13.2f*13.2f+36),x==32?slope:null,x==32?lower:null,x==32,true);
        Span(8,6,18,11.2f,occupied,empty,false);
        Span(24,6,18,11.2f,empty,occupied,false);
        var never=Group("Fixed rail");
        never.gameObject.SetActive(false);
        Span(8,0,0,11.2f,root,never,true);
        Span(24,0,0,11.2f,lower,slope,true);
        Sign("입구교",8,8.4f,18,2);
        Sign("출구교",24,8.4f,18,2);
        Sign("이중 송전로",16,11,24,5);
        Sign("중계대  /  출구교 개방",16,3.55f,2.2f,3.8f,180,occupied);
        Sign("중계대  /  입구교 개방",16,3.55f,2.2f,3.8f,180,empty);

        Transform Panel(string id,string title,int station,float dx,Action command,int tile,Material m)
        {
            var p=DualFeedHall.Station(station);
            float x=p.x+dx,z=p.z+1.52f;
            Box("Post",x,p.y+.5f,z,.14f,1,.14f,steel);
            var key=Box(id,x,p.y+1.15f,z,.62f,.36f,.34f,m);
            Device(key,command,tile,title);
            Sign(title,x,p.y+1.81f,z,1.24f);
            return key;
        }
        Panel("Load","셀 장착",0,-1.3f,Action.FeedPort,0,blue);
        Panel("Send","중계대",0,1.3f,Action.FeedRail,0,mint);
        Panel("RelayIn","투입대",1,-1.3f,Action.FeedRail,1,mint);
        Panel("RelayOut","인양대",1,1.3f,Action.FeedRail,2,mint);
        Panel("HoistIn","중계대",2,-1.3f,Action.FeedRail,3,mint);
        Panel("HoistOut","출구 데크",2,1.3f,Action.FeedRail,4,mint);
        Panel("Call","인양대",3,-1.35f,Action.FeedRail,5,mint);
        Panel("Lever","전원 전환",3,0,Action.FeedLever,0,amber);
        var lever=Group("Handle",32,7.1f,19.31f);
        Set(hall,"lever",lever);
        Trim(32,7.24f,19.31f,.065f,.34f,.08f,steel,lever);
        Trim(32,7.42f,19.31f,.18f,.12f,.12f,amber,lever);
        Panel("Take","셀 회수",3,1.35f,Action.FeedPort,3,blue);
        Device(Box("Exit",34.18f,7.16f,18,.3f,.46f,.8f,mint),Action.FeedExit,0,"출구 통과");
        Sign("출구",34.18f,7.89f,18,1.1f,90);
        entry.gameObject.SetActive(true);
        occupied.gameObject.SetActive(false);
        lower.gameObject.SetActive(false);
        end.gameObject.SetActive(false);
    }
}
