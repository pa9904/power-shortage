using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class ManifoldHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material power,
        Material mint, Material amber, Material ice, Material water)
    {
        var hall = new GameObject("Manifold Hall").AddComponent<ManifoldHall>();
        var root = hall.transform;
        Set(stage, "manifold", hall);
        Set(stage, "manifoldStart", Marker("Manifold Start", 0, 4.04f, 1277));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 0, 6.04f, 1323));

        GameObject Box(string id, Vector3 p, float w, float h, float d, Material mat, Transform parent = null, bool solid = true)
        {
            string name = "Manifold " + id;
            var box = solid ? Block(name, p.x,p.y,p.z,w,h,d,mat) : Strip(name, p.x,p.y,p.z,w,h,d,mat);
            box.transform.SetParent(parent ? parent : root);
            return box;
        }
        void Sign(string text, Vector3 p, float width, Transform parent, float size = .05f)
        {
            Label(parent, ice, text, p.x,p.y,p.z,0,width).characterSize = size;
        }
        void Device(string id, Vector3 p, Material mat, Action action, int index, Transform parent)
        {
            var device = Box(id,p,.65f,.44f,.42f,mat,parent).AddComponent<WorkshopDevice>();
            var data = new SerializedObject(device);
            data.FindProperty("action").intValue = (int)action;
            data.FindProperty("tile").intValue = index;
            data.FindProperty("label").stringValue = id;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        void Bind(string name, Object[] items)
        {
            var data = new SerializedObject(hall);
            var field = data.FindProperty(name);
            field.arraySize = items.Length;
            for (int i=0; i<items.Length; i++) field.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        Box("Reservoir",new Vector3(0,-.3f,1300),36,.6f,52,water);
        foreach (int s in new[]{-1,1})
        {
            Box("Wall",new Vector3(18*s,7,1300),.5f,16,52,steel);
            Box("End wall",new Vector3(0,7,1300+26*s),36,16,.5f,steel);
            Box("Header",new Vector3(17.5f*s,9,1300),.55f,.55f,52,s<0 ? power : amber);
            for (int j=-2;j<=2;j++)
            {
                Box("Support",new Vector3(17.5f*s,6.5f,1300+10*j),.8f,16,1,floor);
                Box("Duct",new Vector3(6*j,7,1300+25*s),1.35f,15,.9f,floor);
                Box("Coupler",new Vector3(6*j,10.5f,1300+25*s),1.55f,.48f,1.12f,power);
            }
        }
        // Fixed landings. A and C can leave their docks, so both edges need a rail.
        for (int i=0;i<2;i++)
        {
            Vector3 p = new Vector3(0,4+2*i,1278+44*i);
            Box("Landing",p-Vector3.up*.3f,5,.6f,8,floor);
            foreach (int s in new[]{-1,1})
                Box("Rail",p+new Vector3(s*2.41f,.55f,0),.18f,1.1f,8,steel);
        }
        Set(hall,"entryGate",Box("Entry rail",new Vector3(0,4.55f,1281.88f),5,1.1f,.18f,amber));
        Set(hall,"exitGate",Box("Shutter",new Vector3(0,7.6f,1318.15f),5,3.2f,.25f,power));
        Sign("냉매 순환실 출구",new Vector3(0,9.5f,1318),5,root,.062f);
        Box("Terminal stand",new Vector3(0,6.5f,1324),.26f,1,.26f,steel);
        Device("출구 단말",new Vector3(0,7.2f,1324),mint,Action.ManifoldExit,0,root);

        var lamps = new GameObject[2];
        for (int i=0;i<2;i++)
        {
            int lane = i == 0 ? ManifoldHall.Supply : ManifoldHall.Return;
            int z = 1294+12*i;
            float y = 4+2*i;
            string name = i == 0 ? "공급" : "환수";
            Box("Gantry",new Vector3(0,y+4.6f,z),36,.52f,.6f,steel);
            Box("Pipe",new Vector3(0,y+4.9f,z),36,.24f,.28f,power);
            for (int n=0;n<5;n++)
            {
                float x = ManifoldHall.LaneX(n);
                Sign(n==lane ? $"{n+1}번 · {name} 밸브" : $"{n+1}번", new Vector3(x,y+4.6f,z-.36f),n==lane?4.4f:1.5f,root,.062f);
            }
            // Valve heads hang from the fixed supply line above the passing rails.
            var seat = new Vector3(ManifoldHall.LaneX(lane)+1.48f,y,z);
            Box("Valve pipe",seat+Vector3.up*3.03f,.25f,2.85f,.26f,amber);
            Device(name+" 밸브 열기",seat+Vector3.up*1.43f,mint,Action.ManifoldValve,i,root);
            Sign(name,seat+Vector3.up*2.04f-Vector3.forward*.2f,1.45f,root);
            Label(root,ice,name,seat.x,y+2.04f,z+.2f,180,1.45f).characterSize=.05f;
            lamps[i]=Box("Valve open",seat+Vector3.up*2.42f,.94f,.16f,.4f,mint);
        }

        var decks = new Transform[3];
        var sockets = new Transform[3];
        var gates = new GameObject[6];
        var flow = new GameObject[3];
        var start = ManifoldHall.StartLanes();
        for (int i=0;i<3;i++)
        {
            char letter = (char)('A'+i);
            Vector3 p = ManifoldHall.Dock(i,start[i]);
            var deck = decks[i] = Marker("Manifold "+letter,p.x,p.y,p.z);
            deck.SetParent(root);
            var lights = new GameObject("Live pipeline");
            lights.transform.SetParent(deck,false);
            flow[i] = lights;
            Box("Carriage",p-Vector3.up*1.5f,4.4f,1.9f,5,steel,deck);
            foreach (int s in new[]{-1,1})
            {
                Box("Track",new Vector3(0,p.y-2.7f,p.z+2*s),36,.48f,.48f,steel);
                Box("Guide",new Vector3(0,p.y-2.42f,p.z+2*s),36,.08f,.16f,amber);
                var end = p+new Vector3(0,i==1?s:0,s*5.87f);
                gates[2*i+(s+1)/2]=Box("Gate",end+Vector3.up*.55f,4.8f,1.1f,.16f,amber,deck);
            }

            // B climbs two metres, with a level console in the middle.
            void Span(Vector3 a, Vector3 b)
            {
                var mid = (a+b)*.5f;
                float length = (b-a).magnitude;
                var rot = Quaternion.LookRotation(b-a);
                Box("Deck",mid-rot*Vector3.up*.21f,5,.42f,length,floor,deck).transform.rotation=rot;
                foreach (int s in new[]{-1,1})
                {
                    var rim = mid+Vector3.right*(s*2.41f);
                    Box("Rail",rim+Vector3.up*.5f,.18f,1,length,steel,deck).transform.rotation=rot;
                    Box("Pipe",rim+Vector3.up*1.02f,.23f,.13f,length,power,deck,false).transform.rotation=rot;
                    Box("Flow",rim+Vector3.up*1.02f,.25f,.15f,length,mint,lights.transform,false).transform.rotation=rot;
                }
            }
            if (i == 1)
            {
                Span(p+new Vector3(0,-1,-6),p-Vector3.forward*2.8f);
                Span(p-Vector3.forward*2.8f,p+Vector3.forward*2.8f);
                Span(p+Vector3.forward*2.8f,p+new Vector3(0,1,6));
            }
            else Span(p-Vector3.forward*6,p+Vector3.forward*6);

            var console = p+new Vector3(.72f,1.18f,0);
            for (int j=-1;j<=1;j++)
            {
                var point = console+Vector3.right*(.99f*j);
                var action = j<0 ? Action.ManifoldLeft : j>0 ? Action.ManifoldRight : Action.ManifoldSocket;
                string title = j==0 ? $"{letter}교" : j<0 ? "←" : "→";
                Box("Stand",point-Vector3.up*.69f,.2f,.98f,.22f,steel,deck);
                Device($"{letter} {j}",point,j==0?power:mint,action,i,deck);
                Sign(title,point+Vector3.up*.65f,.89f,deck,.06f);
                // Point to fixed track numbers when viewed from the exit side.
                string reverse = j==0 ? title : j<0 ? "1번 쪽" : "5번 쪽";
                Label(deck,ice,reverse,point.x,point.y+.65f,point.z+.08f,180,.89f).characterSize = j == 0 ? .06f : .042f;
            }
            var socket = sockets[i] = Marker("Socket "+letter,console.x,console.y,console.z-.36f);
            socket.SetParent(deck);
            foreach (int s in new[]{-1,1})
                Box("Operating line",p+new Vector3(.72f,.01f,1.65f*s),2.95f,.02f,.14f,amber,deck,false);
        }
        Bind("decks",decks);
        Bind("sockets",sockets);
        Bind("gates",gates);
        Bind("lamps",lamps);
        Bind("flow",flow);
        hall.Restore(false);
    }
}
