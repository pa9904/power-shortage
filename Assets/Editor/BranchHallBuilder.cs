using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class BranchHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var hall = new GameObject("Branch Hall").AddComponent<BranchHall>();
        var root = hall.transform;
        Set(stage, "branch", hall);
        Set(stage, "branchStart", Marker("Branch Start", 0, 4.04f, 932));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 0, 4.04f, 976));
        GameObject Box(string key,float x,float y,float z,float w,float h,float d,Material mat,Transform parent=null)
        {
            var obj = Block("Branch " + key,x,y,z,w,h,d,mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        Transform Group(string key,float x,float y,float z)
        {
            var t = Marker("Branch " + key,x,y,z);
            t.SetParent(root);
            return t;
        }
        void Bind(string field, params Object[] values)
        {
            var data = new SerializedObject(hall);
            var array = data.FindProperty(field);
            array.arraySize = values.Length;
            for (int i=0;i<values.Length;i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        void Device(string key,string title,Action action,float x,float z,Material color)
        {
            string name = "Branch " + key;
            CreateDevice(name,x,5.15f,z,color,steel,action,title,4).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root,floor,title,x,5.98f,z,0,3.2f);
        }
        Box("Hub",0,3.7f,954,12,.6f,12,floor);
        foreach (int s in new[]{-1,1})
        {
            Box("Plant",21*s,3.7f,954,10,.6f,12,floor);
            Box("Dock",0,3.7f,954+21*s,12,.6f,10,floor);
            Box("Outer",26*s,7,954,.3f,9,12,steel);
            Box("End",0,7,954+26*s,12,9,.3f,steel);
            for (int i=-1;i<=1;i+=2)
            {
                Box("Rail",s*6,4.55f,954+i*21,.16f,1.1f,10,steel);
                Box("Rail",s*21,4.55f,954+i*6,10,1.1f,.16f,steel);
            }
        }
        var water = new Transform[4];
        var floats = new Transform[4];
        var barriers = new GameObject[4];
        var pins = new GameObject[2];
        for (int i=0;i<4;i++)
        {
            bool across = i==1 || i==2;
            int s = i<2 ? -1 : 1;
            float x = across ? s*11 : 0, z = across ? 954 : 954+s*11;
            var deck = floats[i] = Group("Deck "+i,x,4,z);
            var gate = Group("Gate "+i,x,4,z);
            barriers[i] = gate.gameObject;
            void Piece(string key,float along,float y,float side,float length,float h,float width,Material mat,Transform parent=null)
                => Box(key,x+(across?along:side),y,z+(across?side:along),across?length:width,h,across?width:length,mat,parent);
            water[i] = Box("Water",x,.3f,z,across?10:12,.3f,across?12:10,blue).transform;
            Piece("Float",0,3.74f,0,10,.52f,4,amber,deck);
            foreach (int edge in new[]{-1,1})
            {
                Piece("Side",0,4.5f,edge*1.95f,10,1,.14f,steel,deck);
                Piece("Guard",edge*5,4.64f,0,.16f,1.28f,4,steel,gate);
                Piece("Bank",edge*5,4.55f,4,.16f,1.1f,4,steel);
                Piece("Bank",edge*5,4.55f,-4,.16f,1.1f,4,steel);
                Piece("Channel",0,1.9f,edge*6,10,4,.2f,steel);
            }
            for(int j=-4;j<=4;j+=2) Piece("Grip",j,4.01f,0,.14f,.02f,3.7f,steel,deck);
            if(across) pins[i-1]=Box("Latch",s*6,4.67f,956,2,.28f,.4f,green);
        }
        Bind("water",water);
        Bind("floats",floats);
        Bind("barriers",barriers);
        Bind("pins",pins);
        Bind("sockets",Group("Pump Cell",2,5.15f,935.65f),Group("Filter Cell",-21,5.15f,955.65f),Group("Return Cell",21,5.15f,955.65f));
        Device("Pump","입구 펌프",Action.BranchPump,2,936,blue);
        Device("Valve","입구 → 여과 수조",Action.BranchValve,0,952,green);
        Device("Filter Pin","여과 부교 고정",Action.BranchPinFilter,-4,956,amber);
        Device("Return Pin","환수 부교 고정",Action.BranchPinReturn,4,956,amber);
        Device("Filter","여과 ↔ 환수 펌프",Action.BranchFilter,-21,956,blue);
        Device("Return","환수 ↔ 출구 펌프",Action.BranchReturn,21,956,blue);
        Device("Terminal","냉각수 공급 확인",Action.BranchExit,0,977,green);
        Set(hall,"display",Label(root,floor,"수조",0,7.6f,956,0,6));
        Label(root,floor,"공용 고정쇠 1개 · 부교 1개만 고정",0,7.05f,956,0,6.5f);
        Label(root,floor,"출구 수조",0,7.2f,971,0,4);
        foreach(int side in new[]{-1,1})
        {
            Label(root,floor,side<0?"여과 수조":"환수 수조",side*18,7,954,side*90,4);
            for(int i=0;i<3;i++)
            {
                Box("Filter Tank",side*24,6.2f,950+i*3,2,5,2,steel);
                Box("Band",side*24,7.6f,950+i*3,2.1f,.35f,2.1f,blue);
            }
        }
        hall.Restore(false);
    }
}
