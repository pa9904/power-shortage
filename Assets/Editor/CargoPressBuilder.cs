using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class CargoPressBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float h = CargoPress.Height;
        var room = new GameObject("Cargo Press").AddComponent<CargoPress>();
        var root = room.transform;
        Set(stage, "press", room);
        Set(stage, "pressStart", Marker("Press Start", 0, h + .04f, 501.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 0, h + .04f, 534));
        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat, Transform group = null)
        {
            var obj = Block(name, x, h + y, z, w, height, d, mat);
            obj.transform.SetParent(group ? group : root);
            return obj;
        }
        void Device(string name, float x, float z, Action action, string label, Material mat, string mount = null)
        {
            CreateDevice(name, x, h + 1.15f, z, mat, steel, action, label, h).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root, floor, label, x, h + 1.95f, z, 0, 1.92f);
            if (mount != null) Set(room, mount, Marker(name + " Mount", x, h + 1.15f, z - .32f));
        }
        Part("Press Floor", 0, -.16f, 518, 8, .32f, 36, floor);
        foreach (int end in new[]{500,536}) Part("End Wall", 0, 3, end, 8, 6, .2f, steel);
        Part("Rail Wall", -4, 3, 518, .2f, 6, 36, steel);
        foreach (int z in new[]{507,529}) Part("Side Wall", 4, 3, z, .2f, 6, 14, steel);
        Part("Service Floor", 7, -.16f, 518, 6, .32f, 8, floor);
        Part("Service Wall", 10, 2, 518, .2f, 4, 8, steel);
        foreach (int z in new[]{514,522}) Part("Service Wall", 7, 2, z, 6, 4, .2f, steel);
        Part("Service Partition", 4, 2, 520, .2f, 4, 4, steel);
        Part("Service Header", 4, 3.5f, 516, .2f, 1, 4, steel);
        Set(room, "serviceGate", Part("Press Service Gate", 4, 1.5f, 516, .2f, 3, 4, blue));
        Label(root, floor, "점검실 · 하중 감지", 3.84f, h + 3.4f, 516, 90, 3);
        Device("Track Lock", 8, 520.8f, Action.PressBrake, "선로 잠금 해제", blue, "brake");
        Part("Track Fence", -1.94f, .52f, 518, .12f, 1.04f, 36, steel);
        foreach (float x in new[]{-3.62f,-2.38f}) Part("Track", x, .04f, 516, .12f, .08f, 28, steel);
        foreach (int z in new[]{516,528})
        {
            Part("Weight Sensor", -3, .035f, z, 1.9f, .07f, 2.6f, green);
            Strip("Sensor Line", 1, h + .012f, z, 6, .02f, .18f, green).transform.SetParent(root);
        }
        Set(room, "stopBar", Part("Track Stop", -3, .85f, 518, 1.94f, 1.7f, .28f, blue));
        var cart = Marker("Press Cart", -3, h, 504);
        cart.SetParent(root);
        Set(room, "cart", cart);
        Part("Load Base", -3, .23f, 504, 1.8f, .3f, 2.3f, amber, cart);
        Part("Load Cap", -3, CargoPress.Clearance - .15f, 504, 1.8f, .3f, 2.3f, amber, cart);
        foreach (float z in new[]{503.22f,504.78f}) Part("Support", -3, 1.3f, z, 1.55f, 2, .42f, amber, cart);

        foreach (string id in new[]{"A","B"})
        {
            float z = CargoPress.StopZ(id == "A" ? 1 : 3);
            var head = Marker("Press " + id, 0, h, z);
            head.SetParent(root);
            Set(room, "press" + id, head);
            Part("Press Plate", 0, 1.55f, z, 7.8f, 3.1f, 2, steel, head);
            Part("Piston", 0, 4.9f, z, 1.5f, 4, 1.5f, blue, head);
            Part("Gantry", 0, 7, z, 8, .6f, 2.5f, steel);
            for (int i = -4; i <= 4; i++) Part("Warning", i * .85f, .2f, z, .46f, .32f, 2.04f, amber, head);
            Label(head, floor, id + " 압축기", .8f, h + 1.7f, z - 1.05f, 0, 2.5f);
            Set(room, "guard" + id, Part("Safety " + id, 1, .65f, z, 6, 1.3f, 2.12f, blue));
        }
        Device("Entry Power", 2, 504, Action.PressEntry, "압축기 전원", blue, "entry");
        Device("Middle Power", 2, 516, Action.PressMiddle, "중앙 전원", blue, "middle");
        Device("Exit Power", 2, 528, Action.PressEnd, "출구 전원", blue, "exit");
        foreach (int z in new[]{504,516,528})
            Device("Advance " + z, -1, z, Action.PressAdvance, z == 528 ? "받침 당기기" : "화물대 이송", green);
        Part("Exit Header", 0, 3.6f, 531, 8, 1.2f, .3f, steel);
        Label(root, floor, "출구 · 하중 감지", 0, h + 3.55f, 530.8f, 0, 3);
        Set(room, "shutter", Part("Press Shutter", 0, 1.5f, 531, 8, 3, .24f, blue));
        Device("Press Terminal", 0, 535, Action.PressExit, "물류 출구", green);
    }
}
