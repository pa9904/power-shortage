using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class InductionHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin = 2010;
        var hall = new GameObject("Induction Hall").AddComponent<InductionHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "induction", hall);

        Transform Group(string id, float x=0, float y=0, float z=0)
        {
            var t = Marker("IH " + id, x, y, origin+z);
            t.SetParent(root);
            return t;
        }
        Transform Box(string id, float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var obj = solid ? Block("IH "+id,x,y,z+origin,w,h,d,m) : Strip("IH "+id,x,y,z+origin,w,h,d,m);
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
        Set(stage,"inductionStart",Group("Start",-8.4f,h+.04f,-1));
        Box("Pit",0,-5,0,40,.4f,70,steel);
        Box("Ceiling",0,16,0,40,.4f,70,steel);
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
                if (i!=2) Rail(10.74f*s,y,0,.12f,h);
                if (i!=1) Rail(x,y,2.34f,h,.12f);
                if (i!=0 || s<0) Rail(x,y,-2.34f,h,.12f);
            }
            Slope(x,7.2f,zRing,12);
            Deck(outer,2*h,6,h,16.8f);
            Deck(s*10.8f,2*h,16.8f,9.6f,h);
            Rail(s*15.54f,2*h,8.4f,.12f,21.6f);
            Rail(s*10.86f,2*h,zRing,.12f,12);
            Rail(s*6.06f,2*h,16.8f,.12f,h);
            Rail(s*10.8f,2*h,19.14f,9.6f,.12f);
            if (s<0) Rail(outer,2*h,-2.34f,h,.12f);
            for (int j=0;j<24;j++)
            {
                float angle = j*15*Mathf.Deg2Rad;
                float dx = Mathf.Cos(angle), dy = Mathf.Sin(angle);
                for (int k=-1;k<=1;k++)
                    Trim(x+dx*2.22f,8.65f+dy*2.22f,zRing+.24f*k,.24f,.6f,.18f,
                        k==0?blue:amber).rotation = Quaternion.Euler(0,0,j*15);
            }
            Trim(x,12.45f,zRing,.13f,3.4f,.13f,amber);
            Trim(x,14,5.05f,.13f,.13f,6.7f,amber);
            Trim(s*7.1f,14,1.7f,2.6f,.13f,.13f,amber);
            Sign(s<0?"터빈 고리":"발전기 고리",x,11.4f,zRing,2.4f);
            Sign("하층 → 중층 → 상층 → 하층",x,10.55f,18.98f,4);
            Sign(s<0?"←  투입대":"점검대  →",outer,10.55f,18.98f,2.6f);
            if (s<0) Sign("진입대",x,6.9f,-2.28f,2,180);
        }
        Slope(13.2f,h,-14.4f,24);
        Deck(10.8f,0,-28.8f,9.6f,h);
        Deck(8.4f,0,-14.4f,h,24);
        Rail(10.8f,0,-31.14f,9.6f,.12f);
        Rail(15.54f,0,-28.8f,.12f,h);
        Rail(6.06f,0,-16.8f,.12f,28.8f);
        Rail(10.74f,0,-14.4f,.12f,24);
        Sign("하층 직결  ↓",13.2f,11.95f,-2.4f,2.6f,180);
        Sign("반출대  →",13.2f,1.6f,-30.9f,2.6f,180);
        Sign("상층 점검대",8.4f,11.5f,-2.25f,2.5f,180);
        Sign("출구",-6,2.4f,0,2,-90);

        void Panel(string id,float x,float y,Action action,string label)
        {
            Box("Post",x,y+.45f,-1.98f,.18f,.9f,.18f,steel);
            Device(Box(id,x,y+1.16f,-1.98f,.8f,.56f,.38f,mint),action,0,label);
            Sign(label,x,y+1.78f,-2,1.8f,180);
        }
        Panel("Send",-8.4f,2*h,Action.InductionSend,"셀 투입");
        Panel("Take",8.4f,h,Action.InductionTake,"셀 회수");
        Panel("Exit",-8.4f,0,Action.InductionExit,"출구 연결");
        const float track = -3.1f;
        float length = Vector2.Distance(Vector2.zero,new Vector2(16.8f,h));
        foreach (float z in new[]{track-.25f,track+.25f})
            Trim(0,8.42f,z,.14f,length,.14f,blue).rotation =
                Quaternion.Euler(0,0,90-Mathf.Atan(h/16.8f)*Mathf.Rad2Deg);
        var cart = Group("Cart",-8.4f,10.97f,track);
        Box("Carrier",-8.4f,10.97f,track,1,.18f,.8f,steel,cart,false);
        var mount = Group("Mount",-8.4f,11.42f,track);
        mount.SetParent(cart);
        Set(hall,"cart",cart);
        Set(hall,"mount",mount);
        Set(hall,"sender",Group("Sender",-8.4f,10.97f,track));
        Set(hall,"receiver",Group("Receiver",8.4f,6.17f,track));
        gates[0].gameObject.SetActive(false);
    }
}
