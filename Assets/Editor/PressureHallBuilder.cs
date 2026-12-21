using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class PressureHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber, Material hot)
    {
        var hall = new GameObject("Pressure Hall").AddComponent<PressureHall>();
        var root = hall.transform;
        const float low = PressureHall.Low, top = low + PressureHall.Rise;
        Set(stage, "pressure", hall);
        Set(stage, "pressureStart", Marker("Pressure Start", -12, low + .04f, 827.5f));
        Set(stage, "coolingFinish", Marker("Cooling Finish", 14, low + .04f, 849));

        Transform Group(string name, float x, float y, float z)
        {
            var t = Marker("Pressure " + name, x, y, z);
            t.SetParent(root);
            return t;
        }
        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat, Transform parent = null)
        {
            var go = Block("Pressure " + name, x, y, z, w, height, d, mat);
            go.transform.SetParent(parent ? parent : root);
            return go;
        }
        void Deck(float x, float y, float z, float w, float d) =>
            Part("Deck", x, y - .2f, z, w, .4f, d, floor);
        void Rail(float x, float from, float to) =>
            Part("Rail", x, top + .53f, (from + to) / 2, .14f, 1.06f, to - from, steel);
        void Device(string name, string label, Action action, float x, float y, float z, Material mat,
            int yaw = 0, string mount = null, Transform parent = null)
        {
            string key = "Pressure " + name;
            var group = parent ? parent : root;
            CreateDevice(key, x, y + 1.15f, z, mat, steel, action, label, y).transform.SetParent(group);
            GameObject.Find(key + " Stand").transform.SetParent(group);
            Label(group, floor, label, x, y + 1.96f, z, yaw, 2.5f);
            if (mount != null) Set(hall, mount, Group(name + " Mount", x, y + 1.15f, z + (yaw == 180 ? .34f : -.34f)));
        }
        // Lower passage runs east-west. The same car links the upper decks north-south.
        Deck(-12, low, 840, 8, 28);
        Deck(-5.5f, low, 849.5f, 5, 9);
        Deck(9.5f, low, 850, 13, 6);
        Part("West", -16, 8, 840, .2f, 10, 28, steel);
        Part("Start", -12, 8, 826, 8, 10, .2f, steel);
        Part("Turn", -9.5f, 6.5f, 854, 13, 5, .2f, steel);
        Part("Ramp Divide", -8, 7, 835.5f, .18f, 6, 19, steel);
        Part("East", 16, 6.5f, 850, .2f, 5, 6, steel);
        Part("Hall Edge", -3, 6.5f, 846, .18f, 5, 2, steel);
        Part("North Wall", 6.5f, 6.45f, 853, 19, 4.9f, .14f, steel);
        Part("South Wall", 6.5f, 6.45f, 847, 19, 4.9f, .14f, steel);
        Device("Compressor", "압축기", Action.PressureCompressor, -13.5f, low, 832, blue, 0, "compressor");
        for (int i = 0; i < 2; i++)
        {
            float x = -11.6f + 1.55f * i;
            Part("Tank", x, low + 1.55f, 834, 1.26f, 3.1f, 1.5f, steel);
            foreach (float y in new[]{.36f,2.72f})
                Part("Tank Band", x, low + y, 834, 1.38f, .15f, 1.6f, amber);
        }
        Set(hall, "fullLamp", Part("Full", -10.84f, low + 1.54f, 833.21f, 2.85f, .18f, .12f, green));
        Label(root, floor, "저장 탱크 · 2칸", -11, low + 3.6f, 834, 0, 3.4f);
        Device("Lower Wall", "방벽 압력", Action.PressureWall, -13, low, 848, amber);
        Set(hall, "gauge", Label(root, floor, "압력", -12, low + 3, 849, 0, 6.4f));
        Label(root, floor, "밸브 1회 공급 · 다시 눌러 회수", -12, low + 3.52f, 849, 0, 5.5f);
        Set(hall, "exitDoor", Part("Exit Door", 9, low + 1.8f, 850, .32f, 3.6f, 6, blue));
        Set(hall, "thermalLock", Part("Hot Lock", 6, low + 1.8f, 850, .28f, 3.6f, 6, hot));
        Label(root, floor, "출구 · 순환 냉각 + 방벽 압력", 5.8f, low + 4.05f, 850, 90, 5.4f);
        Device("Terminal", "압력 안정 확인", Action.PressureExit, 14, low, 851, green);

        var car = Group("Car", 0, low, 850);
        Set(hall, "cabin", car);
        Part("Lift Bed", 0, low - .18f, 850, 5.98f, .36f, 5.98f, amber, car);
        Device("Lift", "리프트 압력", Action.PressureLift, 1.55f, low, 851.6f, amber, 0, null, car);
        Label(car, floor, "리프트 압력", 1.55f, low + 1.96f, 851.7f, 180, 2.4f);
        var bottom = Group("Bottom Gates", 0, low, 850);
        var upper = Group("Top Gates", 0, top, 850);
        Set(hall, "lowerGates", bottom.gameObject);
        Set(hall, "upperGates", upper.gameObject);
        foreach (int side in new[]{-1,1})
        {
            Part("Shaft Door", 3.08f * side, low + .6f, 850, .14f, 1.2f, 6, steel, bottom);
            Part("Upper Guard", 0, top + .6f, 850 + side * 3.08f, 6, 1.2f, .14f, steel, upper);
            Rail(side * 3.09f, 846.95f, 853.05f);
            Rail(side * 3, 840, 847);
            Rail(side * 3, 853, 873);
            Part("Gap Fence", side * 3, top + .56f, 837, .14f, 1.12f, 6, steel);
        }
        Set(hall, "liftLamp", Part("Lift Light", 1.55f, low + 1.48f, 851.6f, .6f, .12f, .35f, green, car));
        Deck(0, top, 863, 6, 20);
        Part("Fan Wall", 0, top + 3, 873, 6, 6, .24f, steel);
        Device("Upper Wall", "방벽 압력", Action.PressureWall, -1.65f, top, 857, amber);
        Set(hall, "wallLamp", Part("Wall Light", -1.65f, top + 1.48f, 857, .6f, .12f, .35f, green));
        Set(hall, "fanDoor", Part("Fan Door", 0, top + 1.6f, 861, 6, 3.2f, .25f, blue));
        Label(root, floor, "냉각 팬 · 방벽 압력", 0, top + 3.63f, 860.8f, 0, 4);
        Label(root, floor, "리프트 건너편 · 순환기", 0, top + 3.4f, 855, 180, 4.6f);
        Device("Fan", "냉각 팬", Action.PressureFan, 0, top, 869, blue, 0, "fan");
        Set(hall, "rotor", CoolingStationBuilder.Rotor(root, 0, top, 869, floor, steel, blue, amber));
        Set(hall, "upperGauge", Label(root, floor, "압력", 0, top + 2.85f, 856, 0, 5.8f));

        Deck(0, top, 843.5f, 6, 7);
        Device("Pipe", "냉각수 배관 압력", Action.PressurePipe, 1.65f, top, 844, amber, 180);
        Set(hall, "pipeLamp", Part("Pipe Light", 1.65f, top + 1.48f, 844, .6f, .12f, .35f, green));
        Label(root, floor, "배관 가압 · 점검교 상승", 0, top + 3, 840, 180, 4);
        var span = Group("Span", 0, low - 1, 837);
        Set(hall, "span", span);
        Part("Service Deck", 0, low - 1.2f, 837, 6, .4f, 6, blue, span);
        var guards = Group("Span Gates", 0, top, 837);
        Set(hall, "spanGates", guards.gameObject);
        foreach (int edge in new[]{-1,1})
            Part("Span Guard", 0, top + .55f, 837 + edge * 3, 6, 1.1f, .15f, steel, guards);
        Strip("Coolant", 0, low - 1.4f, 837, 6, .1f, 6, blue).transform.SetParent(root);
        Deck(-2.5f, top, 830, 11, 8);
        Part("Return Wall", -2.5f, top + 2.5f, 826, 11, 5, .2f, steel);
        Rail(3, 826, 834);
        Rail(-8, 826, 834);
        Device("Cooler", "냉각수 순환기", Action.PressureCooler, 1.4f, top, 829, blue, 180, "cooler");
        Set(hall, "flowLamp", Part("Flow", 1.4f, top + 1.48f, 829, .6f, .12f, .35f, green));
        Device("Return", "리프트 압력 회수", Action.PressureReturn, -5.5f, top, 829, green, 180);
        Set(hall, "rampGate", Part("Ramp Gate", -5.5f, top + 1.35f, 834, 5, 2.7f, .2f, blue));
        Label(root, floor, "복귀로 · 하층 정차 시 개방", -5.5f, top + 3, 834, 0, 4.8f);
        var ramp = Part("Ramp", -5.5f, (low + top) / 2, 839.5f, 5, .2f, Mathf.Sqrt(146), floor).transform;
        ramp.rotation = Quaternion.Euler(Mathf.Atan(5f / 11) * Mathf.Rad2Deg, 0, 0);
        ramp.position -= ramp.up * .1f;
        Part("Ramp Rail", -3, low + 3, 839.5f, .14f, 6, 11, steel);
    }
}
