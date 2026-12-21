using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class DrainHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float h = DrainHall.Height, depth = DrainHall.Depth;
        var hall = new GameObject("Drain Hall").AddComponent<DrainHall>();
        var root = hall.transform;
        Set(stage, "drain", hall);
        Set(stage, "drainStart", Marker("Drain Entry", 0, h + .04f, 541.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 0, h + .04f, 592));

        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat, Transform parent = null)
        {
            var obj = Block(name, x, h + y, z, w, height, d, mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        void Device(string name, float x, float z, Action action, string label, Material mat, Transform group = null)
        {
            var parent = group ? group : root;
            CreateDevice(name, x, h + 1.15f, z, mat, steel, action, label, h).transform.SetParent(parent);
            GameObject.Find(name + " Stand").transform.SetParent(parent);
            Label(parent, floor, label, x, h + 1.96f, z, 0, 2.24f);
        }
        foreach (int side in new[]{-1,1})
        {
            Part("Tank Wall", 9 * side, 1, 567, .2f, 11, 54, steel);
            Part("End Wall", 0, 3, 567 + side * 27, 18, 6, .2f, steel);
        }
        Part("Entry Deck", 0, -2.25f, 544, 18, 4.5f, 8, floor);
        Part("Valve Deck", 0, -2.25f, 566, 18, 4.5f, 8, floor);
        Part("Shipping Deck", 0, -2.25f, 588, 18, 4.5f, 12, floor);
        Part("Sump Floor", 0, -depth - .2f, 555, 18, .4f, 14, floor);
        Part("Outlet Floor", 0, -depth - .2f, 576, 18, .4f, 12, steel);
        var ramp = Part("Drain Incline", -7, -2, 552, 4, .2f, Mathf.Sqrt(80), floor).transform;
        ramp.rotation = Quaternion.Euler(Mathf.Atan(.5f) * Mathf.Rad2Deg, 0, 0);
        ramp.position -= ramp.up * .1f;
        Part("Slope Rail", -5, -1.5f, 552, .2f, 5, 8, steel);
        Set(hall, "rampGate", Part("Ramp Gate", -7, .62f, 547.92f, 4, 1.24f, .16f, blue));
        Label(root, floor, "하부 점검로", -7, h + 2.65f, 548, 0);
        foreach (int z in new[]{548,562,570,582})
        {
            bool entry = z == 548;
            Part("Left Rail", entry ? -3.5f : -5.5f, .5f, z, entry ? 3 : 7, 1, .16f, steel);
            Part("Right Rail", 5.5f, .5f, z, 7, 1, .16f, steel);
        }
        void Basin(string id, float z, float length)
        {
            var water = Strip("Water " + id, 0, h - .65f, z, 17.9f, .12f, length, blue).transform;
            water.SetParent(root);
            Set(hall, "water" + id, water);
            var deck = Marker("Pontoon " + id, 0, h, z);
            deck.SetParent(root);
            Set(hall, "bridge" + id, deck);
            Part("Float Deck", 0, -.27f, z, 4, .54f, length, amber, deck);
            foreach (int side in new[]{-1,1})
            {
                Part("Float Rail", side * 1.95f, .52f, z, .14f, 1.04f, length, steel, deck);
                for (int i = 0; i < 4; i++)
                    Part("Level Mark", side * 8.85f, -i - .38f, z, .16f, .12f, 2.5f, amber);
            }
            for (float offset = 1; offset < length; offset += 2)
                Strip("Deck Tie", 0, h + .005f, z - length / 2 + offset, 3.8f, .01f, .08f, steel).transform.SetParent(deck);
            var fences = Marker("Fence " + id, 0, h, z);
            fences.SetParent(root);
            foreach (int side in new[]{-1,1})
                Part("Safety Rail", 0, .6f, z + side * length / 2, 4, 1.2f, .16f, blue, fences);
            Set(hall, "fence" + id, fences.gameObject);
            Set(hall, "pin" + id, Part("Lock " + id, -2.16f, .66f, z + length / 2 - .28f, 1.2f, .32f, .32f, green));
        }
        Basin("A", 555, 14);
        Basin("B", 576, 12);
        Device("Drain Pump", 3, 545, Action.DrainPump, "양방향 펌프", blue);
        Set(hall, "pumpMount", Marker("Pump Mount", 3, h + 1.15f, 544.65f));
        Set(hall, "gauge", Label(root, floor, "수위", 0, h + 3.2f, 548, 0, 4.5f));
        Device("Drain Lock A", -3, 565, Action.DrainPinA, "입구 부교 고정", green);
        Device("Drain Lock B", -3, 585, Action.DrainPinB, "출구 부교 고정", green);
        Device("Return Valve", 3, 566, Action.DrainReturn, "환수 밸브", amber);
        var buoy = Marker("Cell Buoy", 5, h, 561);
        buoy.SetParent(root);
        Part("Buoy Base", 5, -.22f, 561, 1.6f, .44f, 1.6f, amber, buoy);
        Device("Float Socket", 5, 561, Action.DrainFloat, "셔터 전원 부표", blue, buoy);
        Label(buoy, floor, "부표 · 셀 회수", 5, h + 1.96f, 561.12f, 180);
        var mount = Marker("Buoy Mount", 5, h + 1.15f, 560.68f);
        mount.SetParent(buoy);
        Set(hall, "floatMount", mount);
        Set(hall, "floatSocket", buoy);
        foreach (int side in new[]{-1,1})
            Part("Shipping Wall", 5.5f * side, 2, 588, 7, 4, .36f, steel);
        Set(hall, "shutter", Part("Drain Shutter", 0, 1.5f, 588, 4, 3, .32f, blue));
        Part("Shipping Header", 0, 3.5f, 588, 4, 1, .36f, steel);
        Label(root, floor, "부표 전원 · 상단 접속", 0, h + 3.55f, 587.76f, 0, 4);
        Device("Drain Terminal", 0, 593, Action.DrainExit, "물류 출구", green);
    }
}
