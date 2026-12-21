using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class LogisticsCoreBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float h = LogisticsCore.Floor, top = LogisticsCore.Rise;
        var core = new GameObject("Logistics Core").AddComponent<LogisticsCore>();
        var root = core.transform;
        Set(stage, "core", core);
        Set(stage, "coreStart", Marker("Core Start", -7, h + .04f, 651.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", -18, h + top + .04f, 667.5f));

        Transform Group(string name, float x, float y, float z)
        {
            var t = Marker(name, x, h + y, z);
            t.SetParent(root);
            return t;
        }
        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat, Transform parent = null)
        {
            var obj = Block(name, x, h + y, z, w, height, d, mat);
            obj.transform.SetParent(parent ? parent : root);
            return obj;
        }
        void Deck(string name, float x, float y, float z, float w, float d, Transform parent = null) =>
            Part(name, x, y - .17f, z, w, .34f, d, floor, parent);
        void Rail(float x, float y, float from, float to, Transform parent = null) =>
            Part("Guard", x, y + .45f, (from + to) / 2, .14f, .9f, to - from, steel, parent);
        void Device(string name, string label, Action action, Material mat, float x, float y, float z,
            string mount = null, Transform parent = null)
        {
            var group = parent ? parent : root;
            CreateDevice(name, x, h + y + 1.15f, z, mat, steel, action, label, h + y).transform.SetParent(group);
            GameObject.Find(name + " Stand").transform.SetParent(group);
            Label(group, floor, label, x, h + y + 1.91f, z, 0, 2.2f);
            if (mount != null)
            {
                var socket = Marker(name + " Mount", x, h + y + 1.15f, z - .34f);
                socket.SetParent(group);
                Set(core, mount, socket);
            }
        }

        Deck("Intake", -7, 0, 654.5f, 6, 9);
        Deck("Lower Passage", -7, 0, 680.5f, 6, 43);
        Part("Entry Wall", -9, 3.5f, 650, 26, 9, .22f, steel);
        Part("End Wall", -3, 3.5f, 702, 14, 9, .22f, steel);
        Part("Basin Wall", 4, 3.5f, 676, .22f, 9, 52, steel);
        Part("Lower Wall", -10, 1.85f, 679, .18f, 4.3f, 46, steel);
        Part("Upper Wall", -10, top + 1.5f, 687, .18f, 4, 30, steel);
        Rail(-4, 0, 650, 702);
        Part("Top Back Rail", -7, top + .55f, 658.92f, 6, 1.1f, .14f, steel);
        Rail(-4, top, 665, 674);
        Rail(-4, top, 680, 686);
        Part("Lift Guide", -10, top + 1, 661, .18f, 3, 10, steel);

        var cabin = Group("Core Lift", -7, 0, 662);
        Set(core, "cabin", cabin);
        Part("Lift Bed", -7, -.18f, 662, 5.97f, .36f, 5.98f, blue, cabin);
        Rail(-4.19f, 0, 659, 665, cabin);
        Device("Lift Drive", "리프트 전원", Action.CoreLift, blue, -5.3f, 0, 662.6f, "liftMount", cabin);
        Set(core, "shaftGate", Part("Lower Safety", -7, .55f, 659, 6, 1.1f, .12f, steel));
        Set(core, "landingGate", Part("Landing Safety", -7, top + .55f, 665, 6, 1.1f, .12f, steel));
        Set(core, "brakeBar", Part("Lift Lock", -7, top - .42f, 660, 6, .22f, .38f, green));
        Set(core, "rampGate", Part("Ramp Gate", -12.5f, 1.5f, 655.9f, 5, 3, .14f, blue));
        Label(root, floor, "상층 브레이크 연동", -12.5f, h + 3.3f, 656, 0, 3.1f);
        Deck("Lower Turn", -12.5f, 0, 653, 5, 6);
        Part("Ramp Wall", -15, 3, 658, .2f, 8, 16, steel);
        var ramp = Part("Service Ramp", -12.5f, top / 2, 661, 5, .2f, Mathf.Sqrt(100 + top * top), floor).transform;
        ramp.rotation = Quaternion.Euler(-Mathf.Atan(top / 10) * Mathf.Rad2Deg, 0, 0);
        ramp.position -= ramp.up * .1f;

        Deck("Upper Control", -7, top, 669.5f, 6, 9);
        Deck("Control Wing", -15, top, 669, 10, 6);
        Part("Wing Wall", -20, top + 2, 669, .2f, 4, 6, steel);
        Part("Wing Wall", -15, top + 2, 672, 10, 4, .2f, steel);
        Part("Wing Wall", -17.5f, top + 2, 666, 5, 4, .2f, steel);
        Set(core, "shutter", Part("Core Shutter", -15, top + 1.6f, 669, .24f, 3.2f, 6, blue));
        Label(root, floor, "중앙 통제실", -14.7f, h + top + 3.52f, 669, -90, 3);
        Device("Core Terminal", "물류 운전 재개", Action.CoreExit, green, -18, top, 670);
        Device("Core Brake", "상층 브레이크", Action.CoreBrake, green, -8.6f, top, 667.6f);
        Device("Core Pump", "수조 양방향 펌프", Action.CorePump, blue, -8.6f, top, 671.4f, "pumpMount");
        Set(core, "levelSign", Label(root, floor, "수위", -7, h + top + 3, 673, 0, 2.8f));
        Set(core, "cargoSign", Label(root, floor, "접안", -7, h + top + 3.52f, 673, 0, 3.7f));
        Label(root, floor, "하층 정비로", -7, h + 3.2f, 665, 0, 3);

        var floating = Group("Core Pontoon", -7, top, 677);
        Set(core, "pontoon", floating);
        Part("Floating Walk", -7, top - .24f, 677, 6, .48f, 6, amber, floating);
        Rail(-4.18f, top, 674, 680, floating);
        Deck("Relay Deck", -7, top, 683, 6, 6);
        Part("Relay Guard", -7, top + .5f, 686, 6, 1, .15f, steel);
        Set(core, "floodGate", Part("Flood Gate", -7, 1.5f, 673.9f, 6, 3, .2f, blue));
        Set(core, "upperGate", Part("Near Guard", -7, top + .55f, 674, 6, 1.1f, .16f, steel));
        Set(core, "farGate", Part("Far Guard", -7, top + .55f, 680, 6, 1.1f, .16f, steel));
        Set(core, "pin", Part("Pontoon Pin", -9.55f, top + .22f, 680, .7f, .42f, 2, green));
        Device("Core Pin", "부교 고정쇠", Action.CorePin, amber, -8.8f, top, 682.3f);
        Set(core, "lockSign", Label(root, floor, "부교", -8.8f, h + top + 2.42f, 682.3f, 0));
        Device("Balance Valve", "평형 밸브", Action.CoreValve, amber, -8.8f, top, 685);
        Device("Core Relay", "최종 부두 출항", Action.CoreRelay, green, -5.8f, top, 685);
        Device("Core Launch", "중계 부두 출항", Action.CoreLaunch, green, -8.7f, 0, 655);

        var water = Group("Core Water", 0, top - .72f, 676);
        Set(core, "water", water);
        Strip("Canal", 0, h + top - .72f, 676, 8, .12f, 52, blue).transform.SetParent(water);
        Strip("Flooded Passage", -7, h + top - .72f, 688, 6, .12f, 28, blue).transform.SetParent(water);
        Part("Low Span", 0, top + .6f, 668, 8, 1.8f, 4, steel);
        Label(root, floor, "교각 · 저수 통항", 0, h + top + .6f, 665.9f, 0, 3);
        Part("Sill", 0, .92f, 690, 8, 2.6f, 1, amber);
        Label(root, floor, "수중 턱 · 만수 통항", 0, h + 3, 689.4f, 0, 3.4f);
        Label(root, floor, "최종 부두", -7, h + 3, 700, 0);
        var ship = Group("Core Carrier", 0, top, LogisticsCore.Dock(0));
        Set(core, "ship", ship);
        Part("Cargo Hull", 0, top - .52f, 655, 7.5f, 1.04f, 4, amber, ship);
        Device("Core Engine", "화물선 동력", Action.CoreEngine, blue, -3.35f, top, 655, "engine", ship);
        Label(ship, floor, "화물선 동력", -3.45f, h + top + 2.4f, 655, 90, 2.4f);
    }
}
