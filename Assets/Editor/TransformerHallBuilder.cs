using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class TransformerHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material mint, Material amber)
    {
        const float origin = 1500, mid = TransformerHall.Service, top = TransformerHall.Lookout;
        const float high = TransformerHall.Upper, track = TransformerHall.Track;
        var hall = new GameObject("Transformer Hall").AddComponent<TransformerHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage,"transformer",hall);

        Transform Group(string id, float x, float y, float z)
        {
            var t = Marker("Transformer "+id,x,y,z+origin);
            t.SetParent(root);
            return t;
        }
        void Bind(string field, Object value) => Set(hall, field, value);
        void Array(string field, Object[] objects)
        {
            var data = new SerializedObject(hall);
            var values = data.FindProperty(field);
            values.arraySize = objects.Length;
            for (int i=0; i<objects.Length; i++) values.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        GameObject Box(string id, float x, float y, float z, float w, float h, float d, Material mat,
            Transform parent=null, bool solid=true)
        {
            string name = "Transformer "+id;
            var o = solid ? Block(name,x,y,z+origin,w,h,d,mat) : Strip(name,x,y,z+origin,w,h,d,mat);
            o.transform.SetParent(parent ? parent : root);
            return o;
        }
        GameObject Trim(float x,float y,float z,float w,float h,float d,Material mat,Transform parent=null) =>
            Box("Trim",x,y,z,w,h,d,mat,parent,false);
        GameObject Guard(float x,float y,float z,float w,float d,Transform parent=null,float h=.96f)
        {
            var rail=Box("Guard",x,y+h/2,z,w,h,d,steel,parent);
            Trim(x,y+h,z,w,.055f,d,amber,rail.transform);
            return rail;
        }
        void Sign(string title,float x,float y,float z,float width,float yaw=0,Transform parent=null)
        {
            var label=Label(parent ? parent : root,floor,title,x,y,z+origin,yaw,width);
            label.characterSize=.053f;
        }
        void Control(string id,Action action,int tile,string title,float x,float y,float z,
            Material mat,float yaw=0,Transform parent=null)
        {
            bool crane = action == Action.TransformerRoute;
            float height = crane ? .6f : 1.18f;
            float stand = height-.2f;
            Box("Post",x,y+stand/2,z,.21f,stand,.21f,steel,parent);
            var obj=Box(id,x,y+height,z,.64f,.43f,.4f,mat,parent);
            obj.transform.rotation=Quaternion.Euler(0,yaw,0);
            var data=new SerializedObject(obj.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue=(int)action;
            data.FindProperty("tile").intValue=tile;
            data.FindProperty("label").stringValue=title;
            data.ApplyModifiedPropertiesWithoutUndo();
            if (crane)
                Sign(title,x-.24f,y+.22f,z,1.52f,yaw,parent);
            else Sign(title,x,y+1.98f,z,1.96f,yaw,parent);
        }

        Set(stage,"transformerStart",Group("Start",0,.04f,-17));
        Box("Pit Floor",0,-4.26f,10,50,.5f,60,steel);
        Box("Roof",0,19,10,50,.5f,60,steel);
        foreach (int s in new[]{-1,1})
        {
            Box("Wall",25*s,7.5f,10,.3f,23,60,steel);
            Box("Wall",0,7.5f,10+30*s,50,23,.3f,steel);
        }
        TransformerScenery.Add(root,floor,steel,blue,mint,amber);

        // Lower entrance and the lift carrying both the cell and the player.
        Box("Loading Floor",0,-.2f,-16,12,.4f,8,floor);
        var lift=Group("LiftDeck",0,0,-9.5f);
        Bind("lift",lift);
        Box("Lift Deck",0,-.2f,-9.5f,5,.4f,5,amber,lift);
        foreach(int s in new[]{-1,1})
        {
            Guard(5.93f*s,0,-16,.14f,8);
            Guard(4.25f*s,0,-12.06f,3.5f,.12f);
            Guard(2.43f*s,0,-9.5f,.14f,5,lift);
            Trim(2*s,.015f,-9.5f,.055f,.022f,4,mint,lift);
            Box("Guide",2.75f*s,2.5f,-8,.38f,12,.42f,steel);
            Trim(2.75f*s,2.5f,-8.23f,.12f,12,.04f,mint);
        }
        Bind("liftFront",Guard(0,0,-7.06f,5,.12f,lift));
        Bind("liftRear",Guard(0,0,-11.94f,5,.12f,lift));
        Control("Feed",Action.TransformerFeed,0,"이송 소켓",-1.38f,0,-9.3f,blue,0,lift);
        Control("Lift",Action.TransformerLift,0,"승강기",1.38f,0,-9.3f,mint,0,lift);

        // A visible trolley moves on the same rail all the way to the exit.
        var cart=Group("Carriage",-1.38f,1.18f,-9.66f);
        Bind("carriage",cart);
        var mount=Group("Mount",-1.38f,1.18f,-9.66f);
        mount.SetParent(cart);
        Bind("mount",mount);
        Trim(-1.38f,.9f,-9.66f,.78f,.11f,.52f,steel,cart);
        foreach(int s in new[]{-1,1})
            Trim(-1.38f+s*.36f,1.12f,-9.66f,.065f,.42f,.52f,amber,cart);
        const float railY = TransformerHall.RailHeight + .61f, railZ = TransformerHall.CrossRailZ;
        Trim(-1.38f,railY,(railZ-9.66f)/2,.14f,.14f,railZ+9.66f,steel);
        Trim(0,railY,railZ,30,.16f,.25f,steel);
        foreach (int side in new[]{-1,1})
        {
            Trim(15*side,railY,(railZ-2.65f)/2,.18f,.16f,railZ+2.65f,steel);
            Trim(15*side,14.7f,railZ,.12f,8.8f,.12f,steel);
        }
        Trim(15,16.55f,14.9f,.23f,.28f,35.1f,steel);
        Trim(13.65f,16.55f,32.44f,2.93f,.28f,.23f,steel);

        Box("Dispatch Floor",0,mid-.2f,-1,10,.4f,12,floor);
        Guard(0,mid,4.94f,10,.12f);
        foreach(int s in new[]{-1,1})
        {
            Guard(3.75f*s,mid,-6.94f,2.5f,.12f);
            Guard(4.94f*s,mid,-4.5f,.12f,5);
            Guard(4.94f*s,mid,3.5f,.12f,3);
            var color=s<0?blue:amber;
            Trim(2.5f*s,mid+.015f,0,5,.025f,.12f,color);
            Trim(3*s,mid+.015f,1.5f,.12f,.025f,3,color);
            Control(s<0?"Primary":"Secondary",Action.TransformerSend,s<0?0:1,
                s<0?"1차 송전":"2차 송전",3*s,mid,3,color);
            var bridge=Group(s<0?"LeftSpan":"RightSpan",8.5f*s,0,0);
            Bind(s<0?"primaryBridge":"secondaryBridge",bridge);
            Bind(s<0?"primaryGuard":"secondaryGuard",Guard(4.95f*s,mid,0,.1f,4));
            Box("Moving Bridge",8.5f*s,-.21f,0,7,.42f,4,color,bridge);
            foreach(int side in new[]{-1,1}) Guard(8.5f*s,0,1.94f*side,7,.12f,bridge);
            Box("Winding Floor",16*s,mid-.2f,1,8,.4f,10,floor);
            Box("Winding Base",16*s,.65f,1,6,9.8f,8,steel);
            Guard(16*s,mid,-3.94f,8,.12f);
            Guard(19.94f*s,mid,1,.12f,10);
            Guard(12.06f*s,mid,-3,.12f,2);
            Guard(12.06f*s,mid,4,.12f,4);
            Box("Dock",15*s,mid+.48f,-3.04f,2,.96f,1.2f,steel);
            Box("Contact",15*s,7.26f,-3.15f,1.4f,.64f,.44f,color);
            Bind(s<0?"primaryLamp":"secondaryLamp",Trim(15*s,7.78f,-3,1.45f,.18f,.5f,mint));
            Sign(s<0?"1차 변압기":"2차 변압기",15*s,8.5f,-3.25f,3.4f,s*124);
            Sign(s<0?"1차 점검교":"2차 점검교",11.8f*s,9,0,3.4f,90*s);
        }
        Control("Recall",Action.TransformerRecall,0,"셀 복귀",0,mid,3,mint);
        Control("Pin",Action.TransformerClamp,0,"점검교 고정",18,mid,3.2f,mint,53);
        Bind("pin",Trim(18,mid+1.51f,3.2f,.82f,.12f,.38f,mint));

        // The primary wing overlooks the three transverse tracks.
        Guard(-18.5f,mid,5.94f,3,.12f);
        Guard(-12.5f,mid,5.94f,1,.12f);
        float rise=top-mid;
        var q=Quaternion.LookRotation(new Vector3(0,rise,12));
        float length=Mathf.Sqrt(144+rise*rise);
        void Ramp(string id,float x,float y,float width,float height,Material mat)
        {
            var p=new Vector3(x,mid+rise/2,12)+q*Vector3.up*y;
            Box(id,x,p.y,p.z,width,height,length,mat).transform.rotation=q;
        }
        Ramp("Access Deck",-15,-.16f,4,.32f,blue);
        foreach(int side in new[]{-1,1}) Ramp("Safety",-15+side*1.94f,.5f,.12f,1,steel);
        Sign("크레인 조작실",-15,top+2.1f,18,4);
        Box("Crane Floor",-9.5f,top-.2f,21,21,.4f,6,floor);
        Guard(-19.94f,top,21,.12f,6);
        Guard(-18.5f,top,18.06f,3,.12f);
        Guard(-6,top,18.06f,14,.12f);
        Guard(-9.5f,top,23.94f,21,.12f);
        Guard(.94f,top,21,.12f,6,null,.53f);
        Control("Pull",Action.TransformerRoute,-1,"당기기",.34f,top,19,mint,90);
        Control("Grip",Action.TransformerRoute,0,"집게 이동",.34f,top,21,amber,90);
        Control("Push",Action.TransformerRoute,1,"밀기",.34f,top,23,mint,90);

        // Secondary lift and the route across the crane's movable plates.
        Guard(18.75f,mid,5.94f,2.5f,.12f);
        Guard(12.25f,mid,5.94f,.5f,.12f);
        var cage=Group("ExportDeck",track,mid,8.5f);
        Bind("cage",cage);
        Box("Export Deck",track,mid-.2f,8.5f,5,.4f,5,amber,cage);
        foreach (int s in new[]{-1,1})
        {
            Guard(track+2.43f*s,mid,8.5f,.14f,5,cage);
            Guard(track+2.25f*s,mid,10.94f,.5f,.12f,cage);
            Trim(track+2*s,mid+.015f,8.5f,.055f,.022f,4,mint,cage);
            Box("Mast",track+2.78f*s,7,9,.38f,13,.42f,steel);
        }
        Bind("cageRear",Guard(track,mid,6.06f,5,.12f,cage));
        Bind("cageFront",Guard(track,mid,10.94f,5,.12f,cage));
        Control("Export",Action.TransformerLift,1,"동시 반출",16.4f,mid,8.5f,mint,0,cage);
        Sign("반출 승강기",17.35f,9.12f,5.75f,3.6f,28);
        // Continuous supports run alongside the three cross tracks.
        foreach(int side in new[]{-1,1})
        {
            Box("Header",track+8*side,high-.97f,20,.45f,.55f,20,steel);
            foreach(int z in new[]{11,29})
                Box("Column",track+8*side,3,z,.56f,14,.56f,steel);
        }
        var spans=new Transform[3];
        var magnets=new GameObject[3];
        for(int i=0;i<3;i++)
        {
            float z=14+6*i;
            float x=track+(i==1?-1:1)*TransformerHall.Pitch;
            var span=spans[i]=Group("Plate "+i,x,high,z);
            Box("Steel Deck",x,high-.22f,z,4,.44f,6,blue,span);
            foreach(int side in new[]{-1,1})
            {
                Guard(x+1.94f*side,high,z,.12f,6,span,.72f);
                Box("Rail",track,high-.61f,z+side*2,16,.32f,.3f,steel);
                Trim(track,high-.435f,z+side*2,4,.025f,.26f,amber);
            }
            Box("Hoist Rail",track,16.9f,z,20,.25f,.3f,steel);
            Box("Trolley",x,16.65f,z,1.8f,.32f,.64f,steel,span);
            foreach(int side in new[]{-1,1})
                Trim(x+side*.56f,15.18f,z,.06f,2.84f,.06f,steel,span);
            Trim(x,high+2.75f,z,3.8f,.2f,.48f,steel,span);
            foreach(int side in new[]{-1,1})
                Trim(x+1.78f*side,high+1.42f,z,.095f,2.63f,.13f,steel,span);
            var magnet=Group("Magnet "+i,x,high,z);
            magnet.SetParent(span);
            magnets[i]=magnet.gameObject;
            Trim(x,high+.02f,z,3.65f,.03f,5.75f,amber,magnet);
            Trim(x,high+2.75f,z,3.85f,.24f,.54f,amber,magnet);
            foreach(int side in new[]{-1,1})
                Trim(x+1.78f*side,high+1.42f,z,.14f,2.62f,.18f,amber,magnet);
        }
        Array("spans",spans);
        Array("magnets",magnets);
        Bind("pathLamp",Trim(track,high+.03f,20,.2f,.045f,18,mint));
        Box("Receiving Floor",track,high-.2f,34.5f,12,.4f,11,floor);
        foreach(int side in new[]{-1,1})
        {
            Guard(track+5.94f*side,high,34.5f,.12f,11);
            Guard(track+4*side,high,29.06f,4,.12f);
            Box("Wall",track+4*side,high+2,35,4,4,.32f,steel);
        }
        Bind("exitGate",Box("Exit Shutter",track,high+2,35,4,4,.25f,blue));
        Sign("반출대",track,high+4.35f,35,4);
        Control("Receive",Action.TransformerFeed,1,"셀 회수",12.3f,high,32.8f,blue);
        Control("Exit",Action.TransformerExit,0,"정비실 출구",track,high,38,mint);
    }
}
