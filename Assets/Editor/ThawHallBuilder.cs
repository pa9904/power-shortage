using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class ThawHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material green, Material amber, Material ice, Material water)
    {
        var hall = new GameObject("Thaw Hall").AddComponent<ThawHall>();
        var root = hall.transform;
        Set(stage,"thaw",hall);
        Set(stage,"thawStart",Marker("Thaw Start",-16,4.04f,1222));
        Set(stage,"coolingFinish",Marker("Cooling Finish",16,8.84f,1270));
        Set(hall,"cold",blue);
        Set(hall,"warm",amber);
        var sockets = new Transform[9];
        var parts = new Transform[12];
        var guards = new GameObject[12];
        var pipes = new MeshRenderer[12];

        Transform Group(string id, Vector3 center)
        {
            var t = Marker("Thaw "+id,center.x,center.y,center.z);
            t.SetParent(root);
            return t;
        }
        GameObject Box(string id, Vector3 center, float w,float h,float d, Material mat, Transform parent=null, bool solid=true)
        {
            string key = "Thaw "+id;
            var obj = solid ? Block(key,center.x,center.y,center.z,w,h,d,mat)
                            : Strip(key,center.x,center.y,center.z,w,h,d,mat);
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

        // The blue inlet and amber outlet are fixed landmarks when the route changes.
        Box("Basin",new Vector3(0,-.5f,1246),50,.6f,54,water);
        foreach (int s in new[]{-1,1})
        {
            Box("Tank Wall",new Vector3(s*25,8,1246),.6f,18,54,steel);
            Box("End Wall",new Vector3(0,8,1246+s*27),50,18,.6f,steel);
            Box("Main Pipe",new Vector3(0,13.9f,1246+s*26.5f),50,.55f,.55f,s<0 ? blue : amber);
            Box("Side Pipe",new Vector3(s*24.5f,13.9f,1246),.55f,.55f,53,floor);
            for (int n=-2;n<=2;n++)
            {
                Box("Rib",new Vector3(s*24.5f,7.5f,1246+n*10),.8f,18,1,floor);
                Box("End Rib",new Vector3(n*10,7.5f,1246+s*26.65f),1,18,.6f,floor);
            }
        }
        for (int node=0;node<9;node++)
        {
            var p = ThawHall.Center(node);
            Box("Island",p-Vector3.up*.3f,8,.6f,8,floor);
            Box("Column",new Vector3(p.x,p.y*.5f-.5f,p.z),6,p.y,6,steel);
            foreach (int side in new[]{-1,1})
            {
                bool xPath = node%3+side >= 0 && node%3+side < 3;
                bool zPath = (node/3+side >= 0 && node/3+side < 3) ||
                    (node==0 && side<0) || (node==8 && side>0);
                foreach (int end in new[]{-1,1})
                {
                    Box("Rail",p+new Vector3(side*3.94f,.55f,end*3),.16f,1.1f,2,steel);
                    Box("Rail",p+new Vector3(end*3,.55f,side*3.94f),2,1.1f,.16f,steel);
                }
                if (!xPath) Box("Rail",p+new Vector3(side*3.94f,.55f,0),.16f,1.1f,4,steel);
                if (!zPath) Box("Rail",p+new Vector3(0,.55f,side*3.94f),4,1.1f,.16f,steel);
            }

            string pair = ThawHall.Pair(node);
            if (pair.Length == 0) continue;
            var post = p+new Vector3(-2.25f,1.15f,2.25f);
            string key = "Thaw Pump "+(node+1);
            var pump = CreateDevice(key,post.x,post.y,post.z,blue,steel,Action.ThawPump,pair,p.y);
            var serial = new SerializedObject(pump);
            serial.FindProperty("tile").intValue=node;
            serial.ApplyModifiedPropertiesWithoutUndo();
            pump.transform.SetParent(root);
            GameObject.Find(key+" Stand").transform.SetParent(root);
            sockets[node]=Group("Socket "+(node+1),post-Vector3.forward*.35f);
            Box("Base",post-Vector3.up*1.05f,1,.2f,1,amber);
            foreach (int s in new[]{-1,1})
                Label(root,ice,$"{node+1}번  {pair}",post.x,p.y+2.03f,post.z+s*.06f,s<0 ? 0 : 180,2.5f).characterSize=.041f;
        }

        for (int i=0;i<parts.Length;i++)
        {
            int a=ThawHall.From(i), b=ThawHall.To(i);
            var start=ThawHall.Center(a);
            var end=ThawHall.Center(b);
            var mid=(start+end)*.5f;
            bool door=ThawHall.IsDoor(i);
            char circuit=(char)('A'+ThawHall.Circuit(i));
            bool alongZ = b-a==3;
            var forward=alongZ ? Vector3.forward : Vector3.right;
            var side=Vector3.Cross(Vector3.up,forward);
            var ramp=forward*8+Vector3.up*(end.y-start.y);
            var rot=Quaternion.LookRotation(ramp);
            var part=parts[i]=Group("Path "+i,mid);
            Transform deck=door ? root : part;

            // The walking surface is flush with both decks even on the inclined links.
            var slab=Box("Deck "+i,mid-rot*Vector3.up*.18f,4,.36f,ramp.magnitude,
                door ? floor : ice,deck);
            slab.transform.rotation=rot;
            for (int j=-1;j<=1;j+=2)
            {
                var rail=Box("Guard",mid+side*j*1.94f+Vector3.up*.51f,.14f,1.02f,ramp.magnitude,steel,deck);
                rail.transform.rotation=rot;
                var rim=mid+side*j*1.97f;
                Box("Post",rim+Vector3.up*1.62f,.22f,4.5f,.22f,steel);
                var sign=mid+forward*j*.29f+Vector3.up*3.56f;
                string title=$"{circuit}{(door ? "문" : "다리")} · {(j<0 ? b : a)+1}번";
                Label(root,ice,title,sign.x,sign.y,sign.z,(alongZ?0:90)+(j<0?0:180),3.5f).characterSize=.05f;
            }
            var pipe=Box("Header",mid+Vector3.up*3.93f,4.2f,.26f,.38f,blue);
            pipe.transform.rotation=Quaternion.LookRotation(forward);
            pipes[i]=pipe.GetComponent<MeshRenderer>();
            if (door)
            {
                var plug=Box("Frozen Door",mid+Vector3.up*1.5f,3.88f,3.8f,.46f,ice,part);
                plug.transform.rotation=Quaternion.LookRotation(forward);
                var band=Box("Seal",mid+Vector3.up*1.5f,3.9f,.18f,.5f,blue,part);
                band.transform.rotation=plug.transform.rotation;
            }
            else
            {
                var fence=Group("Barrier "+i,mid);
                guards[i]=fence.gameObject;
                foreach (int s in new[]{-1,1})
                {
                    var guard=Box("Stop",mid+ramp*(s*.5f)+Vector3.up*.61f,4,1.22f,.16f,steel,fence);
                    guard.transform.rotation=Quaternion.LookRotation(forward);
                }
            }
        }
        Bind("sockets",sockets);
        Bind("movingParts",parts);
        Bind("barriers",guards);
        Bind("pipes",pipes);
        Box("Entrance",new Vector3(-16,3.7f,1222),4,.6f,4,floor);
        Box("Back",new Vector3(-16,6,1220),4,5,.2f,steel);
        Box("Exit",new Vector3(16,8.5f,1268),4,.6f,8,floor);
        Box("End",new Vector3(16,11,1272),4,5,.2f,steel);
        foreach (int s in new[]{-1,1})
        {
            Box("Rail",new Vector3(-16+s*2,4.55f,1222),.16f,1.1f,4,steel);
            Box("Rail",new Vector3(16+s*2,9.35f,1268),.16f,1.1f,8,steel);
        }
        Set(hall,"shutter",Box("Shutter",new Vector3(16,10.4f,1266),4,3.2f,.24f,blue));
        Label(root,ice,"9번 출구 · C 가열",16,12.4f,1265.8f,0,4).characterSize=.045f;
        CreateDevice("Thaw Terminal",16,9.95f,1271,green,steel,Action.ThawExit,"해빙 제어실 출구",8.8f).transform.SetParent(root);
        GameObject.Find("Thaw Terminal Stand").transform.SetParent(root);
        hall.Restore(false);
    }
}
