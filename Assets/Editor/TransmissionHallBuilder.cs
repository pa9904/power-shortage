using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class TransmissionHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin = 1780, pitch = TransmissionHall.Pitch, rise = TransmissionHall.Rise;
        var hall = new GameObject("Transmission Hall").AddComponent<TransmissionHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "transmission", hall);

        Transform Group(string id, float x=0, float y=0, float z=0)
        {
            var t = Marker("TX " + id, x, y, origin+z);
            t.SetParent(root);
            return t;
        }
        Transform Box(string id, float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var obj = solid ? Block("TX "+id,x,y,z+origin,w,h,d,m) : Strip("TX "+id,x,y,z+origin,w,h,d,m);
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
        void Deck(float left,float right,float y,float z1,float z2,Transform t=null)
            => Box("Deck",(left+right)/2,y-.15f,(z1+z2)/2,right-left,.3f,z2-z1,floor,t);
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

        Set(stage,"transmissionStart",Group("Start",-5.2f,.04f,-3.85f));
        Box("Pit Floor",3,-4,-4,36,.3f,30,steel);
        Box("Roof",3,14,-4,36,.3f,30,steel);
        foreach (int side in new[]{-1,1})
        {
            Box("Wall",3+side*18,5,-4,.4f,18,30,steel);
            Box("Wall",3,5,-4+side*15,36,18,.4f,steel);
            for (int i=0;i<6;i++)
            {
                float x=-12+6*i;
                Box("Column",x,5,-4+side*14.4f,.6f,18,.7f,steel);
                Trim(x,6,-4+side*14,.14f,12,.09f,blue);
                Trim(x,13.77f,-4+side*7,3.8f,.08f,.42f,mint);
            }
        }

        // Both lift decks share one parent. The block rides separately to preserve its pose.
        var lift=Group("Lift");
        Set(hall,"carriage",lift);
        Deck(-1.8f,1.8f,pitch,-15.6f,-11.6f,lift);
        Rail(0,pitch,-15.56f,3.5f,.1f,lift);
        Rail(0,pitch,-11.64f,3.5f,.1f,lift);
        foreach (int s in new[]{-1,1})
        {
            Trim(s*1.2f,-.38f,-6.4f,.17f,.35f,12.8f,steel,lift);
            Trim(s*1.2f,1.1f,-12.6f,.17f,2.8f,.38f,steel,lift);
            Trim(s*1.46f,pitch+.02f,-13.6f,.085f,.025f,3.9f,amber,lift);
            var gate=Box("Side Gate",s*1.77f,pitch+.58f,-13.6f,.14f,1.16f,4,amber,lift);
            Bind(s<0?"leftGate":"rightGate",gate);
        }
        var ride=Box("Lift switch",0,pitch+1.18f,-11.97f,.64f,.43f,.4f,mint,lift);
        Device(ride,Action.TransmissionLift,0,"상층으로 이동");
        Sign("상층 승강",0,pitch+1.72f,-11.95f,1.6f,0,lift);
        var power=Group("Lift lamps");
        power.SetParent(lift);
        Bind("lowerLight",power);
        Trim(0,pitch+.84f,-12,1.4f,.12f,.2f,mint,power);
        Trim(0,-.11f,-1.33f,2.55f,.22f,.1f,mint,power);

        // Y=0 inlet and Y=6 outlet are reached on foot along the outer ramps.
        Deck(-11.5f,-3,0,-4.6f,-1.6f);
        Deck(-11.5f,-1.8f,pitch,-15.6f,-11.6f);
        Deck(1.8f,17.5f,rise+pitch,-15.6f,-11.6f);
        Deck(4.8f,17.5f,rise,-4.6f,-1.6f);
        for (int level=0;level<2;level++)
        {
            bool high=level==1;
            float y=rise*level, x=high?16:-10, center=high?5.2f:-4.2f;
            var ramp=Group("Ramp",x,y+pitch/2,-8.1f);
            float length=Mathf.Sqrt(49+pitch*pitch);
            Box("Ramp",x,y+pitch/2-.15f,-8.1f,3,.3f,length,floor,ramp);
            foreach (int s in new[]{-1,1})
            {
                Box("Edge",x+1.44f*s,y+pitch/2+.47f,-8.1f,.12f,1.04f,length,steel,ramp);
                Trim(x+1.44f*s,y+pitch/2+1,-8.1f,.12f,.05f,length,amber,ramp);
                Trim(x+1.20f*s,y+pitch/2+.012f,-8.1f,.05f,.02f,length,mint,ramp);
            }
            ramp.localRotation=Quaternion.Euler(Mathf.Atan2(pitch,7)*Mathf.Rad2Deg,0,0);
            float outer=high?17.46f:-11.46f;
            Rail(outer,y,-3.1f,.1f,3);
            Rail(outer,y+pitch,-13.6f,.1f,4);
            Rail(high?4.84f:-3.04f,y,-3.1f,.1f,3);
            float px=high?10.4f:-5.2f;
            float start=high?4.8f:-11.5f, end=high?17.5f:-3;
            Rail((start+px-.9f)/2,y,-1.64f,px-.9f-start,.1f);
            Rail((end+px+.9f)/2,y,-1.64f,end-px-.9f,.1f);
            Box("Sill",px,y+.34f,-1.64f,1.8f,.68f,.15f,steel);
            Rail(high?9.65f:-5.75f,y,-4.56f,high?9.7f:5.5f,.1f);
            float left=high?1.8f:-8.5f, right=high?14.5f:-1.8f;
            Rail((left+center-1.08f)/2,y+pitch,-11.64f,center-1.08f-left,.1f);
            Rail((right+center+1.08f)/2,y+pitch,-11.64f,right-center-1.08f,.1f);
            Rail(high?9.65f:-6.65f,y+pitch,-15.56f,high?15.7f:9.7f,.1f);
            Sign(high?"←  회수창":"←  조작대",high?14:-7.6f,y+1.6f,-1.57f,1.95f);
            Sign(high?"회수창  →":"←  조작대",x,y+pitch+1.9f,-15.83f,2.25f,180);
            Sign(high?"회수창  ↓":"장착구  ↓",x,y+pitch+1.45f,-10.7f,2.35f);
            Sign(high?"송전 단자":"승강대",high?10.4f:0,y+3.45f,1.15f,2.45f);

            // A single fixed interaction window keeps the player outside the moving volume.
            var port=Box("Port"+level,px,y+1.39f,-1.64f,1.65f,1.18f,.14f,blue);
            port.GetComponent<MeshRenderer>().enabled=false;
            Device(port,Action.TransmissionPort,level*4,high?"회수창":"장착구");
            foreach (int s in new[]{-1,1})
                Trim(px+s*.9f,y+1.29f,-1.64f,.13f,2.6f,.15f,blue);
            Trim(px,y+2.07f,-1.64f,1.9f,.12f,.15f,blue);
            Sign(high?"셀 회수창":"전력 셀 장착구",px,y+2.36f,-1.78f,2.35f);

            int width=high?5:3;
            for (int i=0;i<width;i++)
            for (int j=0;j<(high?3:2);j++)
            {
                if (high && i==0 && j==0) continue;
                float tx=(high?i:i-2)*pitch, tz=j*pitch;
                bool target=i==width-1 && j==0;
                var parent=target&&!high?lift:root;
                Box("Tile",tx,y-.16f,tz,2.57f,.32f,2.57f,floor,parent);
                if (high && i==2 && j==1)
                {
                    Box("Insulator",tx,y+.43f,tz,2.35f,.86f,2.35f,steel);
                    foreach(int s in new[]{-1,1})
                        Trim(tx,y+.89f,tz,.23f,.05f,2.7f,amber).rotation=Quaternion.Euler(0,s*45,0);
                    continue;
                }
                foreach (int s in new[]{-1,1})
                {
                    Trim(tx+1.18f*s,y+.009f,tz,.055f,.015f,2.4f,target?amber:blue,parent);
                    Trim(tx,y+.009f,tz+1.18f*s,2.32f,.015f,.055f,target?amber:blue,parent);
                    if (target) Trim(tx+.56f*s,y+.015f,tz,.25f,.023f,2.19f,amber,parent);
                }
            }

            // The four keys are operable without leaving the centre of the console.
            float cy=y+pitch;
            Box("Console",center,cy+.31f,-11.85f,2.18f,.62f,.53f,steel);
            Sign(high?"송전 조작대":"승강 조작대",center,cy+.29f,-12.16f,1.98f);
            Trim(center,cy+.017f,-13.6f,1.95f,.027f,.12f,amber);
            var panel=Group("Keypad",center,cy+.77f,-11.88f);
            for (int i=0;i<4;i++)
            {
                int tile=level*4+i;
                float cx=center+(i-1.5f)*.51f;
                string arrow=new[]{"←","↑","↓","→"}[i];
                var key=Box("Roll"+tile,cx,cy+.77f,-11.88f,.48f,.43f,.22f,blue,panel);
                Device(key,Action.TransmissionRoll,tile,arrow);
                Sign(arrow,cx,cy+.77f,-12.025f,.42f,0,panel);
            }
            panel.localRotation=Quaternion.Euler(29,0,0);
            float mx=center+(high?1.95f:-1.95f);
            Box("Model stand",mx,cy+.34f,-12,.89f,.68f,.83f,steel);
            var model=MakeCube("Model"+level,mx,cy+1.06f,-12,false);
            model.localScale=Vector3.one*.29f;
            Set(hall,high?"modelHigh":"modelLow",model);
        }
        Bind("cover",Box("Cover",10.4f,7.44f,-1.49f,1.68f,1.15f,.09f,steel));
        // Keep the far row visible from the control deck.
        Bind("exitGate",Box("Exit Gate",7.6f,6.55f,-3.1f,.24f,1.1f,3,blue));
        var lights=Group("Line");
        Bind("upperLight",lights);
        Trim(7.6f,6.02f,-3.1f,.15f,.035f,2.9f,mint,lights);
        Trim(9,6.02f,-2.1f,2.9f,.035f,.13f,mint,lights);
        Trim(10.4f,6.02f,-1.83f,.13f,.035f,.57f,mint,lights);
        var exit=Box("Exit",5.47f,7.2f,-3.1f,.4f,.43f,.64f,mint);
        Device(exit,Action.TransmissionExit,0,"나가기");
        Box("Stand",5.47f,6.5f,-3.1f,.25f,1,.25f,steel);
        Sign("송전실 출구",5.47f,7.85f,-3.1f,2.28f,-90);
        Set(hall,"block",MakeCube("Block",-5.2f,1.3f,0,true));

        Transform MakeCube(string id,float x,float y,float z,bool full)
        {
            var t=Group(id,x,y,z);
            Trim(x,y,z+.37f,2.49f,2.49f,1.75f,steel,t);
            foreach(int s in new[]{-1,1})
            {
                Trim(x+s*.9f,y,z-.88f,.69f,2.49f,.74f,steel,t);
                Trim(x,y+s*.93f,z-.88f,1.13f,.64f,.74f,steel,t);
                Trim(x+s*1.25f,y,z-.86f,.05f,.34f,.65f,blue,t);
                Trim(x+s*.64f,y,z-1.26f,.13f,1.45f,.06f,blue,t);
                Trim(x,y+s*.68f,z-1.26f,1.26f,.13f,.06f,blue,t);
                Trim(x,y+1.25f*s,z-1.03f,1.64f,.05f,.29f,blue,t);
                Trim(x+s*1.25f,y-1.1f,z,.07f,.25f,2.49f,amber,t);
                Trim(x,y-1.1f,z+s*1.25f,2.49f,.25f,.07f,amber,t);
                Trim(x+s*.88f,y-1.285f,z,.14f,.026f,2.36f,steel,t);
            }
            Trim(x,y-1.248f,z,2.49f,.07f,2.49f,amber,t);
            Trim(x,y,z-.51f,1.1f,1.2f,.035f,blue,t);
            Trim(x,y,z-.58f,.76f,1,.13f,steel,t);
            Trim(x,y-.49f,z-.88f,.86f,.12f,.66f,floor,t);
            foreach (int s in new[]{-1,1})
                Trim(x+s*.4f,y,z-.82f,.09f,.85f,.51f,steel,t);
            // Lightning mark on the copper face, inside the two contact strips.
            foreach(int s in new[]{-1,1})
                Trim(x+s*.16f,y-1.291f,z+s*.39f,.17f,.015f,1.03f,steel,t)
                    .rotation=Quaternion.Euler(0,-27,0);
            Trim(x,y-1.291f,z,.88f,.015f,.15f,steel,t);
            for(int i=-1;i<=1;i++)
            {
                Trim(x,y+1.254f,z+i*.31f,1.17f,.024f,.12f,floor,t);
                Trim(x,y+i*.31f,z+1.254f,1.17f,.12f,.024f,floor,t);
                foreach(int s in new[]{-1,1})
                    Trim(x+s*1.254f,y+i*.31f,z,.024f,.12f,1.17f,floor,t);
            }
            // Keep the cell recessed even when its face rolls underneath the block.
            if (full)
            {
                var holder=Group("Mount",x,y,z-.88f);
                holder.SetParent(t);
                Bind("socketLight",Trim(x,y+.81f,z-1.26f,.66f,.075f,.065f,mint,t));
                holder.localScale=Vector3.one*2;
                Set(hall,"mount",holder);
            }
            else Bind(y>rise?"highSample":"lowSample",Trim(x,y,z-.95f,.83f,.95f,.55f,amber,t));
            return t;
        }
    }
}
