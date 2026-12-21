using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class HeatExchangeBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber, Material hot)
    {
        var room = new GameObject("Heat Exchange").AddComponent<HeatExchange>();
        var root = room.transform;
        Set(stage, "exchange", room);
        Set(stage, "exchangeStart", Marker("Exchange Start", -6, 4.04f, 781.5f));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 6, 4.04f, 818));
        Set(room, "stable", green);
        Set(room, "cold", blue);
        Set(room, "hot", hot);

        GameObject Box(string name, float x, float y, float z, float w, float h, float d, Material mat, Transform group = null)
        {
            var part = Block("Exchange " + name, x, 4 + y, z, w, h, d, mat);
            part.transform.SetParent(group ? group : root);
            return part;
        }
        void Device(string name, string label, float x, float z, Action action, Material mat, string socket = null, Transform group = null)
        {
            string key = "Exchange " + name;
            var parent = group ? group : root;
            CreateDevice(key, x, 5.15f, z, mat, steel, action, label, 4).transform.SetParent(parent);
            GameObject.Find(key + " Stand").transform.SetParent(parent);
            Label(parent, floor, label, x, 5.92f, z, 0, 2.28f);
            if (socket == null) return;
            var mount = Marker(key + " Mount", x, 5.15f, z - .35f);
            mount.SetParent(parent);
            Set(room, socket, mount);
        }
        void Rail(float x, float start, float end) =>
            Box("Rail", x, .52f, (start + end) / 2, .16f, 1.04f, end - start, steel);
        Box("Entry", -6.5f, -.25f, 789, 7, .5f, 18, floor);
        Box("Entry Wall", -10, 3, 789, .22f, 6, 18, steel);
        Box("Entry End", -6.5f, 2, 798, 7, 4, .2f, steel);
        Box("Start", 0, 3.2f, 780, 20, 6.4f, .2f, steel);
        Box("Gallery", 6.5f, -.25f, 800, 7, .5f, 40, floor);
        Box("Outer Wall", 10, 3, 800, .2f, 6, 16, steel);
        Box("Outer Wall", 10, 3, 784, .2f, 6, 8, steel);
        Box("Outer Wall", 10, 3, 816, .2f, 6, 8, steel);
        Box("End", 6.5f, 3, 820, 7, 6, .2f, steel);
        Strip("Exchange Basin", -3.5f, 2.1f, 800, 13, .1f, 40, blue).transform.SetParent(root);
        Box("Basin Wall", -10, 1, 809, .22f, 6, 22, steel);
        Box("Basin End", -3.5f, 1, 820, 13, 6, .2f, steel);
        foreach (int sign in new[]{-1,1})
        {
            Rail(3 * sign, 780, 781.5f);
            Rail(3 * sign, 784.5f, 788);
            Box("Service Rail", 0, .5f, 783 + sign * 1.46f, 6, 1, .12f, steel);
            Box("Runner", 2.25f * sign, -.84f, 799, .22f, .24f, 22, steel);
        }
        Rail(-3, 792, 798);
        Rail(3, 792, 806);
        Rail(3, 810, 820);
        Box("Service Deck", 0, -.17f, 783, 6, .34f, 3, floor);
        Set(room, "serviceGate", Box("Service Gate", 0, 1.44f, 783, .24f, 2.88f, 3, blue));
        Label(root, floor, "정비교 · 입구 압력", -.2f, 7.25f, 783, 90, 3);
        Set(room, "boardingGate", Box("Loading Gate", -3, .58f, 790, .14f, 1.16f, 4, steel));
        Set(room, "nearGate", Box("Near Gate", 3, .58f, 790, .14f, 1.16f, 4, steel));
        Set(room, "farGate", Box("Far Gate", 3, .58f, 808, .14f, 1.16f, 4, steel));
        var cart = Marker("Thermal Carriage", 0, 4, HeatExchange.Intake);
        cart.SetParent(root);
        Set(room, "carriage", cart);
        Box("Carrier", 0, -.34f, 790, 5.98f, .68f, 4, amber, cart);
        Set(room, "cover", Box("Insulation", 0, 1.35f, 790, 5.94f, 2.7f, 3.8f, blue, cart));
        Set(room, "plate", Box("Thermal Plate", 0, .005f, 790, 5.55f, .01f, 3.6f, hot, cart).GetComponent<MeshRenderer>());
        foreach (int side in new[]{-1,1})
            Box("Cart Rail", 0, .5f, 790 + 1.94f * side, 6, 1, .12f, steel, cart);
        // The outer edge must be guarded at the far berth without obstructing boarding at the near berth.
        Set(room, "endRail", Box("End Rail", -2.92f, .5f, 790, .14f, 1, 4, steel, cart));
        Device("Drive", "이송대 동력", -2.25f, 790.96f, Action.ExchangeDrive, blue, "drive", cart);
        Device("Fan", "이송대 냉각 팬", -7.65f, 790, Action.ExchangeFan, blue, "fan");
        Set(room, "rotor", CoolingStationBuilder.Rotor(root, -7.65f, 4, 790, floor, steel, blue, amber));
        Set(room, "display", Label(root, floor, "입구 정박", -7.65f, 9.3f, 791, 0, 4.2f));
        Device("Send", "출구로 이송", -6, 794, Action.ExchangeSend, green);
        Device("Recall", "입구로 반송", 6, 805, Action.ExchangeRecall, amber);
        Device("Inlet", "입구 열교환기", 7.8f, 791, Action.ExchangeInlet, blue, "inlet");
        Device("Outlet", "출구 열교환기", 7.8f, 809, Action.ExchangeOutlet, blue, "outlet");
        void Header(string field, float z)
        {
            Set(room, field, Box("Header", 8, 2.8f, z, 3.6f, .5f, .6f, hot).GetComponent<MeshRenderer>());
            for (int i = 0; i < 8; i++)
                Box("Fin", 6.6f + i * .4f, 3.65f, z, .18f, 1.25f, .45f, steel);
        }
        Header("inletPipe", 792);
        Header("outletPipe", 810);

        // A pair of opposed ramps bypasses the shutter. Its latch is on the far side.
        foreach (int side in new[]{-1,1})
        {
            float z = 800 + side * 4;
            var ramp = Box("Incline", 13, 1.8f, z, 6, .2f, Mathf.Sqrt(64 + 3.6f * 3.6f), floor).transform;
            ramp.rotation = Quaternion.Euler(side * Mathf.Atan(3.6f / 8) * Mathf.Rad2Deg, 0, 0);
            ramp.position -= ramp.up * .1f;
            Box("Turn", 13, -.17f, 800 + side * 10, 6, .34f, 4, floor);
            Box("End Wall", 13, 3, 800 + side * 12, 6, 6, .2f, steel);
        }
        Box("Ramp Wall", 16, 3.2f, 800, .2f, 6.4f, 24, steel);
        Set(room, "rampGate", Box("Ramp Gate", 10, 1.5f, 790, .24f, 3, 4, blue));
        Label(root, floor, "상층 우회로", 9.8f, 7.4f, 790, 90, 3);
        Box("Door Frame", 6.5f, 3.8f, 800, 7, 1.6f, .4f, steel);
        Set(room, "shortcut", Box("Direct Gate", 6.5f, 1.5f, 800, 7, 3, .28f, steel));
        Label(root, floor, "점검문 · 반대편 개방", 6.5f, 7.65f, 799.7f, 0, 3.6f);
        Device("Bypass", "점검문 고정", 8.7f, 800.65f, Action.ExchangeBypass, green);
        Label(root, floor, "점검문 고정", 8.7f, 5.92f, 800.78f, 180, 2.2f);
        Set(room, "shutter", Box("Exit", 6.5f, 1.5f, 814, 7, 3, .3f, blue));
        Label(root, floor, "순환 압력 방벽", 6.5f, 7.3f, 814, 0, 3.2f);
        Device("Terminal", "열교환 운전 확인", 6, 819, Action.ExchangeExit, green);
    }
}
