using UnityEngine;
using static WorkshopSceneBuilder;

internal static class SwingBridgeBuilder
{
    internal static void Add(ServiceWing wing, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var room = new GameObject("West Switchyard").AddComponent<SwingBridge>();
        Set(wing, "swing", room);
        Transform root = room.transform;
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var block = Block(name, x, y, z, w, h, d, mat);
            block.transform.SetParent(root, true);
            return block;
        }
        void Sign(string text, float x, float y, float z, float yaw = 0) =>
            Label(root, floor, text, x, y, z, yaw);

        Part("Yard South", -13, 2, 26, 16, 4, .25f, steel);
        Part("Yard West", -21, 2, 35, .25f, 4, 18, steel);
        Part("Yard North", -13, 2, 44, 16, 4, .25f, steel);
        Part("Yard Pit", -13, -3.55f, 35, 16, .3f, 18, steel);
        Part("Yard Loading", -13, -.15f, 29.25f, 16, .3f, 6.5f, floor);
        Part("Yard Island", -17.75f, -.15f, 41.25f, 6.5f, .3f, 5.5f, floor);
        Part("Yard Contact", -6.75f, -.15f, 41.25f, 3.5f, .3f, 5.5f, floor);
        Set(room, "entry", Part("Yard Entry", -5, 1.3f, 36.5f, .2f, 2.6f, 3, blue));
        Set(room, "shortcut", Part("Yard Shortcut", -5, 1.3f, 41, .2f, 2.6f, 3, blue));

        // The turntable is centred on the island. Both landings are 8.5 m from the axis.
        var pivot = Marker("Swing Pivot", -17, 0, 41);
        pivot.SetParent(root);
        Set(room, "pivot", pivot);
        Part("Swing Deck", -11.5f, -.14f, 41, 6.02f, .28f, 2.5f, blue).transform.SetParent(pivot, true);
        foreach (float z in new[] { 39.8f, 42.2f })
            Part("Swing Rail", -11.5f, .45f, z, 5.92f, .9f, .1f, steel).transform.SetParent(pivot, true);
        var cable = Strip("Swing Conductor", -11.5f, .018f, 41, 6, .025f, .16f, green);
        cable.transform.SetParent(pivot, true);
        Set(room, "cable", cable);
        Strip("Contact Stripe", -6.75f, .018f, 41, 3.5f, .025f, .16f, amber);
        Strip("Call Stripe", -13, .018f, 30.5f, 15.8f, .025f, .14f, green);
        Strip("Dock Stripe", -17, .018f, 31.5f, .14f, .025f, 2, green);

        Part("South Guard Left", -19.6f, .48f, 32.4f, 2.8f, .96f, .14f, steel);
        Part("Yard Access", -6.1f, -.15f, 35.25f, 2.2f, .3f, 5.5f, floor);
        Part("Access Rail", -7.15f, .48f, 35.2f, .14f, .96f, 5.6f, steel);
        Part("Access End", -6.1f, .48f, 38, 2.2f, .96f, .14f, steel);
        Part("South Guard Right", -11.5f, .48f, 32.4f, 8.6f, .96f, .14f, steel);
        Part("Contact Guard", -6.75f, .48f, 38.6f, 3.5f, .96f, .14f, steel);
        Part("Island Guard", -19.6f, .48f, 38.6f, 2.8f, .96f, .14f, steel);
        Set(room, "southGate", Part("South Stop", -17, .5f, 32.4f, 2.4f, 1, .15f, amber));
        Set(room, "eastGate", Part("East Stop", -8.4f, .5f, 41, .15f, 1, 2.5f, amber));
        Set(room, "islandSouth", Part("Island South Stop", -16.95f, .5f, 38.6f, 4.9f, 1, .15f, amber));
        Set(room, "islandEast", Part("Island East Stop", -14.6f, .5f, 41.25f, .15f, 1, 5.5f, amber));

        CreateDevice("Swing Call", -19.25f, 1.22f, 30.5f, green, steel, WorkshopDevice.Action.SwingCall, "회전교 호출");
        CreateDevice("Swing Turn", -19, 1.22f, 41, blue, steel, WorkshopDevice.Action.SwingTurn, "회전교 방향 전환");
        CreateDevice("Swing Connect", -17, 1.22f, 43, amber, steel, WorkshopDevice.Action.SwingConnect, "동쪽 접점 연결");
        Sign("서쪽 회전교", -4.78f, 2.96f, 36.5f, -90);
        Sign("다리 호출", -19.25f, 1.92f, 30.5f, -90);
        Sign("방향 전환", -19, 1.92f, 41, -90);
        Sign("접점 연결", -17, 1.92f, 43);
        Sign("동쪽 배선실", -5.25f, 2.96f, 41, 90);
        Sign("점검실", 3.5f, 2.84f, 40.06f);
        Sign("교량 전환", 1.62f, 2.12f, 37.55f);
    }
}
