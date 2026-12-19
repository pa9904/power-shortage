using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class CounterweightHallBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float low = CounterweightHall.Low, mid = CounterweightHall.Middle, high = CounterweightHall.High;
        var hall = new GameObject("Counterweight Hall").AddComponent<CounterweightHall>();
        var root = hall.transform;
        Set(stage, "lifts", hall);
        Set(stage, "liftStart", Marker("Lift Entry", -4, low + .04f, 436.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 4, high + .04f, 437.5f));

        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, h, d, mat);
            obj.transform.SetParent(root);
            return obj;
        }
        void Device(Transform parent, string name, float x, float y, float z, float yaw, Action action, string label, Material mat)
        {
            CreateDevice(name, x, y + 1.15f, z, mat, steel, action, label, y).transform.SetParent(parent);
            GameObject.Find(name + " Stand").transform.SetParent(parent);
            Label(parent, floor, label, x, y + 1.94f, z, yaw, 1.95f);
        }
        void Guard(string field, Transform car, float x, float y, float z)
        {
            var guard = Part("Lift " + field, x, y + .56f, z, 6, 1.12f, .14f, steel);
            guard.transform.SetParent(car);
            Set(hall, field, guard);
        }

        Part("Lift South", 0, 8, 435, 14, 16, .22f, steel);
        Part("Lift North", 0, 8, 458, 14, 16, .22f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Part("Lift Wall", side * 7, 8, 446.5f, .2f, 16, 23, steel);
            Part("Balcony Edge", side, (side < 0 ? low : high) + .55f, 439, .16f, 1.1f, 8, steel);
            Part("Shaft Guide", side * .78f, 7.9f, 446, .16f, 10, .16f, amber);
        }
        Part("Lift Lower Lobby", -4, low - .16f, 439, 6, .32f, 8, floor);
        Part("Lift Upper Lobby", 4, high - .16f, 439, 6, .32f, 8, floor);
        Part("Lift Mid Landing", 0, mid - .16f, 453.5f, 14, .32f, 9, floor);
        Part("Lift Void Guard", 0, mid + .55f, 449, 2, 1.1f, .18f, steel);
        Part("Lift Pit", 0, -3.5f, 446, 14, .3f, 6, steel);

        void Car(bool first)
        {
            string id = first ? "A" : "B";
            float x = first ? -4 : 4, y = first ? low : high;
            var car = Marker("Lift Car " + id, x, y, 446);
            car.SetParent(root);
            Set(hall, "lift" + id, car);
            Part("Car Deck " + id, x, y - .2f, 446, 6, .4f, 6, blue).transform.SetParent(car);
            Part("Car Side " + id, first ? -1.08f : 1.08f, y + .52f, 446, .14f, 1.04f, 6, steel).transform.SetParent(car);
            Guard(first ? "lowerGuard" : "upperGuard", car, x, y, 443.08f);
            Guard(first ? "middleA" : "middleB", car, x, y, 448.92f);
            float sx = first ? -2.2f : 5.8f;
            Device(car, "Car Socket " + id, sx, y, 446, first ? 30 : 150,
                first ? Action.BalanceLiftA : Action.BalanceLiftB, id + " 리프트 전원", amber);
            var holder = Marker("Car Mount " + id, sx, y + 1.15f, first ? 445.68f : 446.32f);
            holder.SetParent(car);
            Set(hall, "mount" + id, holder);
            Strip("Boarding Mark", x, y + .01f, 446, 1.2f, .02f, .18f, green).transform.SetParent(car);
        }
        Car(true);
        Car(false);
        Label(root, floor, "균형 승강실  ·  A 탑승", -4, low + 2.7f, 442, 0, 3.4f);
        Label(root, floor, "B 탑승  ·  상층행", 4, mid + 2.7f, 449, 180, 3.2f);
        Device(root, "Lift Brake", -5.95f, mid, 451.3f, -45, Action.BalanceBrake, "A 브레이크", green);
        Set(hall, "brakeLamp", Part("Brake Lamp", -5.95f, mid + 1.47f, 451.3f, .6f, .08f, .35f, amber));
        Device(root, "Lift Door Socket", -3, mid, 453.5f, 0, Action.BalanceShutter, "셔터 전원", blue);
        Set(hall, "shutterMount", Marker("Lift Shutter Mount", -3, mid + 1.15f, 453.17f));
        Part("Divider Start", 0, mid + 2, 449.6f, .28f, 4, 1.2f, steel);
        Part("Divider Center", 0, mid + 2, 453.5f, .28f, 4, 1.6f, steel);
        Part("Divider End", 0, mid + 2, 457.4f, .28f, 4, 1.2f, steel);
        Part("Divider Header", 0, mid + 3.3f, 453.5f, .28f, 1.4f, 9, steel);
        Set(hall, "shutter", Part("Lift Shutter", 0, mid + 1.3f, 451.45f, .25f, 2.6f, 2.5f, blue));
        Set(hall, "bypass", Part("Lift Bypass", 0, mid + 1.3f, 455.55f, .25f, 2.6f, 2.5f, steel));
        foreach (int side in new[] { -1, 1 })
        {
            Label(root, floor, "전력 셔터", .18f * side, mid + 2.95f, 451.45f, -90 * side, 1.92f);
            Label(root, floor, "복귀로", .18f * side, mid + 2.95f, 455.55f, -90 * side, 1.92f);
        }
        Device(root, "Lift Release", 3.5f, mid, 456.8f, 0, Action.BalanceBypass, "복귀로 개방", green);
        Set(hall, "returnLamp", Part("Bypass Lamp", 3.5f, mid + 1.47f, 456.8f, .6f, .08f, .35f, amber));
        Strip("Bypass Line", 0, mid + .01f, 455.55f, 7.1f, .02f, .14f, green).transform.SetParent(root);
        Device(root, "Lift Terminal", 4, high, 436.1f, 180, Action.BalanceExit, "물류 출구", green);
    }
}
