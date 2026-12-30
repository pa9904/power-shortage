using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class RotorHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        const float origin = 1920;
        var hall = new GameObject("Rotor Hall").AddComponent<RotorHall>();
        var root = hall.transform;
        root.position = Vector3.forward * origin;
        Set(stage, "rotor", hall);

        Transform Group(string id, float x=0, float y=0, float z=0)
        {
            var t = Marker("RT " + id, x, y, origin+z);
            t.SetParent(root);
            return t;
        }
        Transform Box(string id, float x,float y,float z,float w,float h,float d,Material m,Transform parent=null,bool solid=true)
        {
            var obj = solid ? Block("RT "+id,x,y,z+origin,w,h,d,m) : Strip("RT "+id,x,y,z+origin,w,h,d,m);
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



        const float step=RotorHall.Step,axis=RotorHall.Axis,len=RotorHall.Length;
        Set(stage,"rotorStart",Group("Start",0,.04f,-3.55f));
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
        Box("Pit Floor",0,-4,15,30,.3f,64,steel);
        Box("Roof",0,18,15,30,.3f,64,steel);
        foreach(int s in new[]{-1,1}){
            Box("Wall",15*s,7,15,.3f,22,64,steel);
            Box("Wall",0,7,15+32*s,30,22,.3f,steel);
        }

        var drum=Group("Drum",0,axis);
        Set(hall,"drum",drum);
        float slope=Mathf.Atan2(2*step,len)*Mathf.Rad2Deg;
        float run=Mathf.Sqrt(len*len+4*step*step);
        Transform Slant(float x,float dy,float width,float height,Material mat,bool solid=false)
        {
            var t=Box("Passage Deck",x,axis+dy,len/2,width,height,run,mat,drum,solid);
            t.localRotation=Quaternion.Euler(-slope,0,0);
            return t;
        }
        // Each pair of opposite faces must work as floors after a quarter turn.
        foreach(int s in new[]{-1,1})
        {
            Slant(0,s*(1.8f+.12f*run/len),3.6f,.24f,floor,true);
            Slant(1.32f,s*1.78f,.085f,.025f,mint);
            Slant(-1.32f,s*1.78f,.085f,.025f,mint);
            Box("Side Deck",s*1.92f,axis,11,.24f,14,len,floor,drum);
            Trim(s*1.776f,axis,11,.035f,.1f,len,blue,drum);
        }
        Slant(0,-1.779f,.18f,.018f,mint);
        Slant(-1.56f,-1.25f,.1f,.08f,amber);
        Slant(-1.25f,-1.56f,.08f,.1f,amber);
        for(int j=0;j<11;j++)
        {
            float z=1+2*j, y=axis-step+z*2*step/len;
            foreach(int s in new[]{-1,1})
            {
                Trim(0,y+1.76f*s,z,3.52f,.036f,.06f,steel,drum);
                Trim(1.76f*s,y,z,.05f,3.53f,.06f,steel,drum);
            }
        }
        var cart=Group("Sled",-1.25f,.55f,0);
        cart.SetParent(drum);
        Set(hall,"cart",cart);
        var mount=Group("Mount",-1.25f,.55f,.05f);
        mount.SetParent(cart);
        Set(hall,"mount",mount);
        Trim(-1.25f,.19f,0,.83f,.12f,.85f,steel,cart);
        Trim(-1.25f,.275f,0,.69f,.05f,.75f,blue,cart);
        // Segmented cladding and two end plates around the offset opening.
        for(int i=0;i<32;i++){
            var arm=Group("Stave",0,axis);
            arm.SetParent(drum);
            Trim(0,axis+7.45f,11,1.49f,.18f,len,steel,arm);
            foreach(float z in new[]{0f,len}){
                Trim(0,axis+7.42f,z,1.49f,.26f,.24f,blue,arm);
                Trim(0,axis+6.98f,z,1.32f,.16f,.2f,i%4==0?amber:steel,arm);
            }
            arm.localRotation=Quaternion.Euler(0,0,i*11.25f);
        }
        var shutters=new GameObject[8];
        var lights=new GameObject[8];
        var lifts=new Transform[2];
        var gates=new GameObject[4];
        var indicators=new GameObject[2];
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            float face=i*len,yaw=i*180;
            float Z(float d)=>face+s*d;
            float X(float x)=>s*x;
            for(int k=-18;k<=18;k++){
                float x=k*.4f;
                float h=Mathf.Sqrt(7.55f*7.55f-x*x);
                if(Mathf.Abs(k)>4)
                    Trim(x,axis,Z(-.14f),.405f,h*2,.12f,steel,drum);
                else{
                    float aperture=axis+s*step;
                    float bottom=aperture-1.8f,top=aperture+1.8f;
                    Trim(x,(axis-h+bottom)/2,Z(-.14f),.405f,bottom-axis+h,.12f,steel,drum);
                    Trim(x,(axis+h+top)/2,Z(-.14f),.405f,axis+h-top,.12f,steel,drum);
                }
            }
            string[] names=i==0?new[]{"투입구","터빈 승강장","터빈 상층","회수창"}:
                new[]{"발전기 상층","발전기 승강장","발전기 하층","반출대"};
            for(int n=0;n<4;n++){
                int id=i*4+n;
                float x=n==1?X(step):n==3?X(-step):0;
                float y=n%2==1?step:(n==0?1+s:1-s)*step;
                // A low barrier leaves the rotating aperture visible from the controls.
                var barrier=Group("Safety rail");
                shutters[id]=barrier.gameObject;
                Box("Port Gate",x,y+.5f,Z(.13f),3.6f,1,.13f,steel,barrier);
                Trim(x,y+1.05f,Z(.13f),3.6f,.09f,.17f,amber,barrier);
                for(int mark=-3;mark<=3;mark++)
                    Trim(x+mark*.31f,y+.64f,Z(.21f),.12f,.35f,.04f,amber,barrier)
                        .localRotation=Quaternion.Euler(0,0,28*s);
                lights[id]=Trim(x,y+2.81f,Z(.17f),3.54f,.1f,.16f,mint).gameObject;
                lights[id].SetActive(false);
                Sign(names[n],x,y+3.16f,Z(.27f),2.75f,yaw);
                foreach(int q in new[]{-1,1})Trim(x+q*1.8f,y+1.54f,Z(.12f),.09f,3.1f,.22f,blue);
                if(id==1||id==2||id==4||id==6){
                    foreach(int turn in new[]{-1,1}){
                        float bx=x+turn*1.28f;
                        Box("Post",bx,y+.5f,Z(1),.14f,1,.14f,steel);
                        Device(Box("Turn"+id+"_"+turn,bx,y+1.14f,Z(1),.58f,.36f,.34f,mint),
                            Action.RotorTurn,turn,"회전");
                        Sign(turn*s<0?"시계 방향":"반시계",bx,y+1.72f,Z(1),1.01f,yaw);
                    }
                }
            }

            // Mid deck approaches the lift head-on. The upper landing meets its side.
            Deck(0,9.6f,Z(3.25f),3.6f,6.5f);
            Deck(X(2.55f),9.6f,Z(5),1.5f,3);
            Deck(X(step),step,Z(1.75f),3.6f,3.5f);
            Sign("승강기  →",0,11.3f,Z(6.48f),2.25f,180-yaw);
            Rail(X(-1.78f),9.6f,Z(3.25f),.1f,6.5f);
            Rail(X(1.78f),9.6f,Z(1.75f),.1f,3.5f);
            Rail(X(2.55f),9.6f,Z(3.54f),1.5f,.1f);
            Rail(X(.75f),9.6f,Z(6.47f),5.1f,.1f);
            foreach(int q in new[]{-1,1})Rail(X(step+q*1.76f),step,Z(1.75f),.1f,3.5f);
            foreach(float a in new[]{3.15f,6.45f})Rail(X(a),step,Z(3.48f),.31f,.1f);
            Rail(X(3.3f),step,Z(5),.1f,3);
            Rail(X(step),9.6f,Z(3.54f),3,.1f);
            gates[2*i]=Box("Lift Gate",X(step),step+.57f,Z(3.46f),3,1.14f,.1f,amber).gameObject;
            gates[2*i+1]=Box("Lift Gate",X(3.26f),10.17f,Z(5),.1f,1.14f,3,amber).gameObject;
            var car=lifts[i]=Group("Lift"+i);
            Box("Lift Deck",X(step),step-.16f,Z(5),3,.32f,3,blue,car);
            Rail(X(6.25f),step,Z(5),.1f,3,car);
            Rail(X(step),step,Z(6.46f),3,.1f,car);
            Trim(X(step),step+.02f,Z(5),2,.03f,.12f,amber,car);
            Device(Box("Ride"+i,X(step),6,Z(6.25f),.68f,.44f,.28f,blue,car),Action.RotorLift,i,"승강기");
            Sign(i==0?"터빈 승강기":"발전기 승강기",X(step),6.52f,Z(6.27f),2.1f,180-yaw,car);
            var power=indicators[i]=Group("Power").gameObject;
            foreach(int q in new[]{-1,1}){
                float px=X(step+q*1.37f);
                Box("Guide",px,7,Z(6.7f),.18f,14,.2f,steel);
                Trim(px,8.6f,Z(6.57f),.1f,8,.05f,amber,power.transform);
            }
            power.SetActive(false);
            if(i==1)car.localPosition=Vector3.up*step;
        }

        ArrayField("shutters",shutters);
        ArrayField("lights",lights);
        ArrayField("lifts",lifts);
        ArrayField("liftGates",gates);
        ArrayField("indicators",indicators);

        Deck(0,0,-2.5f,3.6f,5);
        Rail(0,0,-4.95f,3.6f,.1f);
        Deck(step,step,-2.5f,3.6f,5);
        Rail(step,step,-4.95f,3.6f,.1f);
        foreach(int s in new[]{-1,1}){
            Rail(1.76f*s,0,-2.5f,.1f,5);
            Rail(step+1.76f*s,step,-2.5f,.1f,5);
        }
        Device(Box("Load",-1.25f,.93f,-.66f,.68f,.46f,.29f,blue),Action.RotorPort,0,"장착");
        Sign("셀 장착",-1.25f,1.46f,-.7f,1.12f);
        Device(Box("Take",step+1.25f,step+.93f,-.66f,.68f,.46f,.29f,blue),Action.RotorPort,3,"회수");
        Sign("출구  ←",step,6.5f,-4.94f,2.2f,180);
        Sign("셀 회수",step+1.25f,step+1.46f,-.7f,1.12f);
        Device(Box("Exit",6.36f,6,-3,.24f,.42f,.78f,mint),Action.RotorExit,0,"출구 통과");
        Sign("출구",6.36f,6.52f,-3,1.3f,90);

        Deck(0,0,24,3.6f,4);
        Deck(-step,step,29.5f,3.6f,15);
        Deck(-2.4f,step,38.75f,8.4f,3.5f);
        float rampLength=Mathf.Sqrt(121+step*step);
        var ramp=Group("Ramp",0,2.4f,31.5f);
        Box("Ramp",0,2.4f-.15f*rampLength/11,31.5f,3.6f,.3f,rampLength,floor,ramp);
        foreach(int s in new[]{-1,1}){
            Rail(s*1.76f,0,24,.1f,4);
            Rail(-step+s*1.76f,step,29.5f,.1f,15);
            Rail(s*1.76f,2.4f,31.5f,.1f,rampLength,ramp);
            Rail(-2.4f+s*4.16f,step,38.75f,.1f,3.5f);
        }
        ramp.localRotation=Quaternion.Euler(-Mathf.Atan2(step,11)*Mathf.Rad2Deg,0,0);
        Rail(-2.4f,step,40.46f,8.4f,.1f);
        Rail(-2.4f,step,37,1.2f,.1f);
        Sign("←  반출대",0,6.42f,40,2.4f);
        Sign("회전 조작대  →",-step,6.42f,40,2.4f);
    }
}
