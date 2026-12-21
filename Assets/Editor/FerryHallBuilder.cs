using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class FerryHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float h = FerryHall.Height;
        var room = new GameObject("Ferry Hall").AddComponent<FerryHall>();
        var root = room.transform;
        Set(stage, "ferry", room);
        Set(stage, "ferryStart", Marker("Ferry Entry", -6, h + .04f, 601.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", -7, h + .04f, 646));

        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat, Transform group = null)
        {
            var obj = Block(name, x, h + y, z, w, height, d, mat);
            obj.transform.SetParent(group ? group : root);
            return obj;
        }
        Transform Group(string name, float x, float z)
        {
            var t = Marker(name, x, h, z);
            t.SetParent(root);
            return t;
        }
        void Device(string name, float x, float z, Action action, string label, Material mat, float level = 0, Transform parent = null)
        {
            var group = parent ? parent : root;
            CreateDevice(name, x, h + level + 1.15f, z, mat, steel, action, label, h + level).transform.SetParent(group);
            GameObject.Find(name + " Stand").transform.SetParent(group);
            Label(group, floor, label, x, h + level + 1.95f, z, 0, 2.15f);
        }
        void Quay(string name, float x, float start, float end)
        {
            float z = (start + end) / 2;
            Part(name, x, -1, z, 6, 2, end - start, floor);
            Part(name + " Wall", x > 0 ? 10 : -10, 2.5f, z, .2f, 5, end - start, steel);
            foreach (float edge in new[]{start, end})
                Part("Bank End", x, edge == 600 || edge == 648 ? 2 : .5f, edge, 6, edge == 600 || edge == 648 ? 4 : 1, .16f, steel);
        }
        Quay("Loading", -7, 600, 616);
        Quay("Transfer", 7, 608, 636);
        Quay("Arrival", -7, 628, 648);
        Strip("Canal Surface", 0, h - .84f, 624, 22, .1f, 48, blue).transform.SetParent(root);
        foreach (int z in new[]{600,648}) Part("Canal Wall", 0, 1.5f, z, 8, 6, .25f, steel);
        void Rail(float x, float start, float end) =>
            Part("Quay Rail", x, .45f, (start + end) / 2, .12f, .9f, end - start, steel);
        Rail(-4,600,610); Rail(-4,614,616); Rail(-4,628,630); Rail(-4,634,648);
        Rail(4,608,610); Rail(4,614,620); Rail(4,624,630); Rail(4,634,636);

        void Drawbridge(string key, float z)
        {
            var fences = Group(key + " Fences", 0, z);
            Set(room, key + "Fences", fences.gameObject);
            foreach (int side in new[]{-1,1})
            {
                var hinge = Group(key + (side < 0 ? " Left" : " Right"), 4 * side, z);
                Set(room, key + (side < 0 ? "Left" : "Right"), hinge);
                Part("Raising Deck", 2 * side, -.16f, z, 4, .32f, 4, floor, hinge);
                foreach (int edge in new[]{-1,1})
                    Part("Bridge Rail", 2 * side, .47f, z + edge * 1.94f, 4, .94f, .12f, steel, hinge);
                Strip("Bridge Stripe", 2 * side, h + .01f, z, 4, .02f, .18f, amber).transform.SetParent(hinge);
                Part("Bridge Gate", side * 4.06f, .6f, z, .14f, 1.2f, 4, blue, fences);
            }
        }
        Drawbridge("entry", 612);
        Drawbridge("exit", 632);
        var ship = Group("Freight Ferry", 0, FerryHall.Berth(0));
        Set(room, "ship", ship);
        Part("Ferry Hull", 0, -.53f, 606, 5.6f, 1.06f, 4, amber, ship);
        foreach (int edge in new[]{-1,1})
            Part("Ferry Rail", 0, .5f, 606 + edge * 1.93f, 5.6f, 1, .14f, steel, ship);
        Device("Ferry Engine", -2.54f, 606.8f, Action.FerryEngine, "화물선 동력", blue, 0, ship);
        Label(ship, floor, "셀 장착 · 회수", -2.83f, h + 2.45f, 606.8f, 90, 1.65f);
        var engine = Marker("Engine Mount", -2.54f, h + 1.15f, 606.44f);
        engine.SetParent(ship);
        Set(room, "engine", engine);
        Device("First Dispatch", -8, 604, Action.FerrySend, "중앙 부두 출항", green);
        Device("Entry Lever", -8, 608, Action.FerryEntryBridge, "입구 다리 개폐", amber);
        Device("Last Dispatch", 7.6f, 622, Action.FerryForward, "출구 부두 출항", green);
        Device("Bridge Catch", 7, 627, Action.FerryCatch, "출구 다리 고정쇠", amber);
        Set(room, "indicator", Label(root, floor, "고정 해제", 7, h + 2.43f, 627, 0, 2.3f));
        Set(room, "pawl", Part("Lock Pin", 4.35f, 1.56f, 631, 1, .32f, .45f, green));

        var gates = Group("Gangway Gates", 0, 622);
        Set(room, "gangwayFences", gates.gameObject);
        foreach (int side in new[]{-1,1})
        {
            Part("Boarding", side * 3.42f, -.16f, 622, 1.2f, .32f, 4, floor);
            Part("Gangway Gate", side * 4, .6f, 622, .16f, 1.2f, 4, blue, gates);
            foreach (int edge in new[]{-1,1})
                Part("Boarding Rail", side * 3.42f, .5f, 622 + edge * 1.93f, 1.2f, 1, .14f, steel);
        }
        Part("Winch Landing", -5.5f, -.16f, 622, 3, .32f, 4, floor);
        var slope = Part("Winch Ramp", -11, 1.8f, 622, Mathf.Sqrt(64 + 3.6f * 3.6f), .2f, 4, blue).transform;
        slope.rotation = Quaternion.Euler(0, 0, -Mathf.Atan(3.6f / 8) * Mathf.Rad2Deg);
        slope.position -= slope.up * .1f;
        Part("Winch Platform", -17.5f, 3.44f, 622, 5, .32f, 4, floor);
        Part("Winch Wall", -20, 5.6f, 622, .2f, 4, 4, steel);
        foreach (int edge in new[]{-1,1})
        {
            float z = 622 + edge * 1.94f;
            Part("Landing Rail", -5.5f, .5f, z, 3, 1, .12f, steel);
            Part("Slope Rail", -11, 2.3f, z, 8.8f, 1, .12f, steel).transform.rotation = slope.rotation;
            Part("Platform Rail", -17.5f, 4.1f, z, 5, 1, .12f, steel);
        }
        Device("Ferry Winch", -18, 622.8f, Action.FerryWinch, "출구 다리 권양기", blue, 3.6f);
        Label(root, floor, "출구 다리 권양기", -18.6f, h + 6.35f, 622, -90, 3.4f);
        Set(room, "winch", Marker("Winch Mount", -18, h + 4.75f, 622.44f));
        Set(room, "shutter", Part("Ferry Shutter", -7, 1.5f, 643, 6, 3, .25f, blue));
        Label(root, floor, "화물선에서 셀 회수", -7, h + 3.34f, 643, 0, 3.4f);
        Device("Ferry Terminal", -7, 647, Action.FerryExit, "물류 출구", green);
    }
}
