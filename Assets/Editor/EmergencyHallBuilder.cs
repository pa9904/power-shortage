using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class EmergencyHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material mint, Material amber, Material ice)
    {
        const float z0 = 1410;
        var hall = new GameObject("Emergency Hall").AddComponent<EmergencyHall>();
        var root = hall.transform;
        Set(stage, "emergency", hall);
        Set(stage, "emergencyStart", Marker("Emergency Start", 0, .04f, z0 - 5));

        GameObject Box(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var obj = Block("Emergency " + name, x, y, z0 + z, w, h, d, mat);
            obj.transform.SetParent(root);
            return obj;
        }
        void Sign(string text, float x, float y, float z, float width)
        {
            Label(root, ice, text, x, y, z0 + z, 0, width).characterSize = .054f;
        }
        void Console(Action action, string text, float x, float z, Material color, string light = null)
        {
            var device = CreateDevice("Emergency " + action, x, 1.18f, z0 + z, color, steel, action, text);
            device.transform.SetParent(root);
            Sign(text, x, 1.94f, z, 2.4f);
            if (light != null)
            {
                var lamp = Strip("Emergency " + light, x, 1.49f, z0 + z, .65f, .09f, .28f, mint);
                lamp.transform.SetParent(root);
                Set(hall, light, lamp);
            }
        }

        Box("Floor", 0,-.2f,5, 24,.4f,24, floor);
        Box("Back Wall", 0,3,-7, 24,6,.4f, steel);
        Box("End Wall", 0,3,17, 24,6,.4f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Box("Wall", 12*side,3,5, .4f,6,24, steel);
            Box("Divider", 4*side,3,11, .4f,6,12, steel);
            Box("Jamb", 10*side,3,5, 4,6,.4f, steel);
            Box("Pier", 3.5f*side,3,5, 3,6,.4f, steel);
            Box("Motor", 9.7f*side,1.8f,12, 2.5f,3.6f,6, steel);
            Box("Motor Band", 9.7f*side,2.6f,12, 2.6f,.3f,6.1f, amber);
            Box("Pipe", 8.9f*side,4.6f,6, .5f,.5f,21, blue);
            Strip("Emergency Guide", 6.5f*side,.012f,z0+6, .1f,.02f,10, mint).transform.SetParent(root);
        }
        Box("Header", 0,4.8f,5, 24,2.4f,.44f, steel);
        Set(hall,"starterGate", Box("Starter Shutter",-6.5f,1.8f,5,3,3.6f,.32f,steel));
        Set(hall,"pumpGate", Box("Pump Shutter",6.5f,1.8f,5,3,3.6f,.32f,steel));
        Set(hall,"exitGate", Box("Exit Shutter",0,1.8f,5,4,3.6f,.32f,steel));
        Sign("기동실",-6.5f,4.1f,4.68f,3);
        Sign("비상 전원 복구",0,4.1f,4.68f,4);
        Sign("펌프실",6.5f,4.1f,4.68f,3);
        Console(Action.EmergencySocket,"배전반",0,-2,blue);
        Set(hall,"socket",Marker("Emergency Socket",0,1.18f,z0-2.36f));
        Console(Action.Starter,"기동기",-3.5f,1,amber,"starterLight");
        Console(Action.Bypass,"보조 회로",0,1,amber,"bypassLight");
        Console(Action.PumpFeed,"펌프",3.5f,1,amber,"pumpLight");
        Console(Action.LatchStarter,"유지 릴레이",-6.5f,12,mint);
        Console(Action.PrimePump,"예압 밸브",6.5f,12,mint);
        Console(Action.EmergencyExit,"전력실 나가기",0,14,mint);
    }
}
