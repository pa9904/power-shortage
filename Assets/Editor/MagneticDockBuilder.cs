using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class MagneticDockBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float h = MagneticDock.Height, rise = 3.6f;
        var dock = new GameObject("Magnetic Dock").AddComponent<MagneticDock>();
        var root = dock.transform;
        Set(stage, "dock", dock);
        Set(stage, "dockStart", Marker("Dock Entry", 0, h + .04f, 459.55f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 0, h + .04f, 496.5f));

        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, height, d, mat);
            obj.transform.SetParent(root);
            return obj;
        }
        void Device(string name, float x, float y, float z, float yaw, Action action, string label, Material mat)
        {
            CreateDevice(name, x, y + 1.15f, z, mat, steel, action, label, y).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root, floor, label, x, y + 1.92f, z, yaw, 2);
        }
        Part("Dock Entry Wall", 0, h + 3, 458, 8, 6, .2f, steel);
        Part("Dock Apron", 0, h - .16f, 462, 8, .32f, 8, floor);
        Part("Dock Hub", 0, h - .16f, 476, 8, .32f, 8, floor);
        Part("Dock Shipping", 0, h - .16f, 492.5f, 8, .32f, 13, floor);
        Part("Dock Pit", 3, -3, 476, 32, .4f, 22, steel);
        Part("Dock End", 0, h + 3, 499, 8, 6, .2f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Part("Dock Side", 4 * side, h + 1, 462, .16f, 2, 8, steel);
            Part("Dock Side", 4 * side, h + 2, 492.5f, .16f, 4, 13, steel);
            foreach (float z in new[] { 466f, 472f, 480f, 486f })
                Part("Dock Corner", 3.5f * side, h + .5f, z, 1, 1, .15f, steel);
            foreach (float z in new[] { 469f, 483f })
                Part("Lane Rail", 3.08f * side, h + .5f, z, .14f, 1, 6, steel);
            Part("Service Corner", 4, h + .5f, 476 + side * 3.5f, .14f, 1, 1, steel);
            Part("Service Rail", 7, h + .5f, 476 + side * 3.08f, 6, 1, .14f, steel);
            Part("Ramp Rail", 16.5f, h + 1.9f, 476 + side * 3.08f, 13, 5.8f, .14f, steel);
        }
        Part("Storage Guard", -4, h + .5f, 476, .14f, 1, 8, steel);
        Part("Storage Stand", -7, h - 1, 476, 5, 1, 5, steel);
        Part("Service Deck", 20.5f, h + rise - .16f, 476, 5, .32f, 6, floor);
        Part("Service Wall", 23, h + rise + 1.5f, 476, .22f, 3, 6, steel);
        var ramp = Part("Service Incline", 14, h + rise / 2, 476, Mathf.Sqrt(64 + rise * rise), .2f, 6, blue).transform;
        ramp.rotation = Quaternion.Euler(0, 0, Mathf.Atan(rise / 8) * Mathf.Rad2Deg);
        ramp.position -= ramp.up * .1f;

        var platform = Part("Dock Platform", -7, h - .25f, 476, 6, .5f, 6, amber);
        var pivot = Marker("Pallet Pivot", -7, h, 476);
        pivot.SetParent(root);
        platform.transform.SetParent(pivot);
        Set(dock, "platform", pivot);
        for (int i = -2; i <= 2; i++)
            Strip("Deck Strip", -7 + i, h + .01f, 476, .08f, .015f, 5.8f, steel).transform.SetParent(pivot);
        Part("Crane Spine", 0, h + 6.95f, 476, .48f, .36f, 15, steel);
        Part("Crane Beam", 0, h + 6.95f, 476, 15, .36f, .48f, steel);
        var hoist = Part("Dock Magnet", -7, h + 6.4f, 476, 2.4f, .66f, 2.4f, blue).transform;
        Set(dock, "hoist", hoist);
        Part("Magnet Arm", -7, h + 5.52f, 476, .48f, 1.12f, .48f, steel).transform.SetParent(hoist);
        Part("Magnet Shoe", -7, h + 4.9f, 476, 2.2f, .2f, 2.2f, green).transform.SetParent(hoist);
        Set(dock, "stop", Part("Rail Stopper", 0, h + 5.65f, 481, 3, 2.2f, .33f, steel));
        Set(dock, "readyLamp", Part("Dock Ready", 0, h + 2.86f, 480, 2.8f, .12f, .16f, green));
        Set(dock, "display", Label(root, floor, "중앙 하역대", 0, h + 2.5f, 480, 0, 3.7f));
        Label(root, floor, "자력 하역실", 0, h + 3, 465, 0);
        Label(root, floor, "정비로 ↑", 10, h + 2.25f, 476, 90);

        Device("Return Feed", 21.45f, h + rise, 477.6f, 90, Action.MagnetSend, "셀 반송 · 잠금 해제", blue);
        Device("Return Pickup", 1.8f, h, 478.25f, 0, Action.MagnetReceive, "중앙 수신기", green);
        var sender = Marker("Sender Mount", 21.45f, h + rise + 1.16f, 477.3f);
        var receiver = Marker("Receiver Mount", 1.8f, h + 1.16f, 477.95f);
        Set(dock, "sender", sender);
        Set(dock, "receiver", receiver);
        var rail = receiver.position - sender.position;
        var track = Part("Return Rail", 11.625f, h + 2.63f, 477.625f, .28f, .16f, rail.magnitude, steel);
        track.transform.rotation = Quaternion.LookRotation(rail);
        var trolley = Marker("Return Trolley", sender.position.x, sender.position.y, sender.position.z);
        trolley.SetParent(root);
        Part("Return Tray", sender.position.x, sender.position.y - .23f, sender.position.z,
            .6f, .08f, .6f, blue).transform.SetParent(trolley);
        Set(dock, "trolley", trolley);

        Part("Hatch Wall", -2.7f, h + 2, 492.5f, 2.6f, 4, .35f, steel);
        Part("Hatch Wall", 2.7f, h + 2, 492.5f, 2.6f, 4, .35f, steel);
        Part("Hatch Header", 0, h + 3.4f, 492.5f, 2.8f, 1.2f, .35f, steel);
        Set(dock, "shutter", Part("Dock Shutter", 0, h + 1.4f, 492.5f, 2.8f, 2.8f, .25f, blue));
        Device("Hatch Front", -2.5f, h, 492.1f, 0, Action.HatchFeed, "셔터 전원", blue);
        Device("Hatch Back", -2.5f, h, 492.9f, 180, Action.HatchTake, "셀 회수", green);
        Set(dock, "hatchFront", Marker("Hatch In", -2.5f, h + 1.15f, 491.78f));
        Set(dock, "hatchBack", Marker("Hatch Out", -2.5f, h + 1.15f, 493.22f));
        Label(root, floor, "통과 후 뒤쪽에서 셀 회수", 0, h + 3.2f, 492.26f, 0, 3.6f);
        Device("Dock Terminal", 0, h, 497.8f, 0, Action.DockExit, "물류 출구", green);

        var data = new SerializedObject(dock);
        var sockets = data.FindProperty("sockets");
        var fences = data.FindProperty("fences");
        sockets.arraySize = fences.arraySize = 3;
        void Port(int i, float x, float z, string name, string label)
        {
            Device(name, x, h, z, 0, Action.MagnetEntry + i, label, blue);
            sockets.GetArrayElementAtIndex(i).objectReferenceValue = Marker(name + " Mount", x, h + 1.15f, z - .31f);
            var pair = new GameObject("Dock Fence " + i).transform;
            pair.SetParent(root);
            fences.GetArrayElementAtIndex(i).objectReferenceValue = pair.gameObject;
            var center = MagneticDock.Berth(i);
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 p = center + (i == 1 ? Vector3.right : Vector3.forward) * (side * 3.1f);
                Part("Drop Guard", p.x, h + .6f, p.z, i == 1 ? .16f : 6, 1.2f,
                    i == 1 ? 6 : .16f, steel).transform.SetParent(pair);
            }
        }
        Port(0, -1.65f, 462.9f, "Entry Magnet", "입구 전자석");
        Port(1, 1.35f, 474.25f, "Service Magnet", "정비로 전자석");
        Port(2, -2.25f, 477.3f, "Exit Magnet", "출구 전자석");
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
