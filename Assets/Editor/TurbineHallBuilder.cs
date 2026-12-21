using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class TurbineHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float c = TurbineHall.Center;
        var hall = new GameObject("Turbine Hall").AddComponent<TurbineHall>();
        var root = hall.transform;
        Set(stage, "turbine", hall);
        Set(stage, "turbineStart", Marker("Turbine Start", 0, 4.04f, 881.5f));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 0, 4.04f, 923));
        Set(hall, "idle", steel);
        Set(hall, "cold", blue);
        Set(hall, "running", green);
        Transform Group(string key, float y)
        {
            var t = Marker("Turbine " + key, 0, y, c);
            t.SetParent(root);
            return t;
        }
        GameObject Part(string key, float x, float y, float z, float w, float height, float d, Material mat, Transform parent = null)
        {
            var part = Block("Turbine " + key, x, y, z, w, height, d, mat);
            part.transform.SetParent(parent ? parent : root);
            return part;
        }
        void Device(string key, string title, Action action, float x, float z, Material mat, string socket = null)
        {
            string name = "Turbine " + key;
            CreateDevice(name, x, 5.15f, z, mat, steel, action, title, 4).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root, floor, title, x, 5.95f, z, 0, 2.25f);
            if (socket != null) Set(hall, socket, Marker(key + " Cell", x, 5.15f, z - .35f));
        }
        void Rail(float x, float z, float w, float d) => Part("Rail", x, 4.53f, z, w, 1.06f, d, steel);
        Part("Hub", 0, 3.7f, c, 12, .6f, 12, floor);
        Part("Entry", 0, 3.7f, 887, 4, .6f, 14, floor);
        Part("Entry Wall", 0, 6, 880, 4, 4, .22f, steel);
        Part("Exit Dock", 0, 3.7f, 920, 10, .6f, 12, floor);
        Part("End", 0, 7, 926, 10, 6, .2f, steel);
        Part("Intake Basin", 0, -.7f, 903, 48, .25f, 46, blue);
        foreach (int side in new[]{-1,1})
        {
            Rail(side * 2, 887, .14f, 14);
            Rail(side * 4, 894, 4, .14f);
            Rail(side * 4, 906, 4, .14f);
            Rail(side * 5, 920, .14f, 12);
            Rail(side * 3.5f, 914, 3, .14f);
            Part("Dock", side * 19, 3.7f, c, 10, .6f, 10, floor);
            Part("Housing", side * 24, 7, c, .2f, 6, 10, steel);
            foreach (int edge in new[]{-1,1})
            {
                Rail(side * 6, c + edge * 4, .14f, 4);
                Rail(side * 14, c + edge * 3.5f, .14f, 3);
                Rail(side * 19, c + edge * 5, 10, .14f);
            }
            Label(root, floor, side < 0 ? "흡기 팬" : "응축기", side * 15, 7.4f, c, side * 90, 3);
        }
        var bridge = Group("Bridge", 4);
        Set(hall, "bridge", bridge);
        Part("Arm", 0, 3.75f, 910, 4, .5f, 8, amber, bridge);
        foreach (int side in new[]{-1,1})
            Part("Arm Guard", side * 1.94f, 4.5f, 910, .12f, 1, 8, steel, bridge);
        for (int i = 0; i < 8; i++)
            Strip("Tread", 0, 4.01f, 906.5f + i, 3.8f, .02f, .1f, steel).transform.SetParent(bridge);
        var shaft = Group("Shaft", .5f);
        Set(hall, "shaft", shaft);
        for (int i = 0; i < 12; i++)
        {
            var rot = Quaternion.Euler(0, i * 30, 0);
            var p = shaft.position + rot * Vector3.forward * 8;
            var vane = Strip("Vane", p.x, p.y, p.z, 1.1f, .5f, 6, floor).transform;
            vane.rotation = rot * Quaternion.Euler(0, 22, 0);
            vane.SetParent(shaft);
        }
        var data = new SerializedObject(hall);
        var gates = data.FindProperty("gates");
        gates.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            var pair = Group("Gate " + i, 4);
            foreach (float z in new[]{905.94f,914.06f})
                Part("Safety", 0, 4.65f, z, 4, 1.3f, .14f, steel, pair);
            pair.rotation = Quaternion.Euler(0, i == 0 ? 0 : i == 1 ? -90 : 90, 0);
            gates.GetArrayElementAtIndex(i).objectReferenceValue = pair.gameObject;
        }
        data.ApplyModifiedPropertiesWithoutUndo();

        Device("Drive", "터빈 전원", Action.TurbineDrive, 0, 898, blue, "engine");
        Device("Brake", "회전교 제동", Action.TurbineBrake, 0, 902.7f, amber);
        Device("Feed", "흡기 압력", Action.TurbineFeed, -2.85f, 902.7f, amber);
        Device("Return", "환수 압력", Action.TurbineReturn, 2.85f, 902.7f, amber);
        Set(hall, "route", Label(root, floor, "회전교", 0, 7.8f, 903, 0, 5.7f));
        Set(hall, "manifold", Label(root, floor, "냉기", 0, 7.25f, 903, 0, 4.5f));
        Set(hall, "brakeLight", Part("Brake Lamp", 0, 5.5f, 902.7f, .6f, .12f, .36f, green));
        foreach (int side in new[]{-1,1})
        {
            Set(hall, side < 0 ? "intakeLight" : "returnLight",
                Part("Valve Lamp", 2.85f * side, 5.5f, 902.7f, .6f, .12f, .36f, green));
            Set(hall, side < 0 ? "feedPipe" : "returnPipe",
                Part("Duct", side * 10.7f, 3.3f, 904.6f, 10.6f, .5f, .55f, steel).GetComponent<MeshRenderer>());
        }
        Device("Fan", "흡기 팬 전원", Action.TurbineFan, -20, 902, blue, "fan");
        Set(hall, "blades", CoolingStationBuilder.Rotor(root, -20, 4, 902, floor, steel, blue, amber));
        Device("Condenser", "응축기 전원", Action.TurbineCondenser, 20, 902, blue, "condenser");
        for (int i = 0; i < 7; i++)
            Part("Fin", 17.9f + .7f * i, 6.5f, 903.7f, .3f, 4.8f, 1, steel);
        Part("Supply", 20, 7.45f, 903.12f, 5.2f, .24f, .25f, blue);
        Label(root, floor, "응축기 · 환수 압력", 20, 7, 902, 0, 3.5f);
        Set(hall, "shutter", Part("Shutter", 0, 5.55f, 919, 10, 3.1f, .2f, blue));
        Label(root, floor, "터빈실 출구", 0, 7.6f, 918.85f, 0, 3.4f);
        Device("Terminal", "터빈 운전 확인", Action.TurbineExit, 0, 924, green);
    }
}
