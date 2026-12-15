using UnityEngine;
using static WorkshopSceneBuilder;

internal static class BypassDeckBuilder
{
    internal static void Add(MaintenanceTesting testing, GameObject south, GameObject north,
        Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float top = BypassDeck.Height;
        var lift = new GameObject("Isolation Gantry").AddComponent<BypassDeck>();
        var root = lift.transform;
        Set(testing, "bypass", lift);
        Set(lift, "bottomEntry", south);
        Set(lift, "bottomExit", north);

        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var block = Block(name, x, y, z, w, h, d, mat);
            block.transform.SetParent(root);
            return block;
        }
        void Sign(string text, float x, float y, float z, float yaw) =>
            Label(root, floor, text, x, y, z, yaw);

        // The deck crosses east-west upstairs, then carries traffic north-south below.
        var deck = Marker("Bypass Platform", 0, 0, 0);
        deck.SetParent(root);
        Set(lift, "deck", deck);
        Part("Bypass Deck", -3.55f, -.12f, 112, 2.86f, .24f, 4.01f, amber).transform.SetParent(deck);
        foreach (float x in new[] { -4.57f, -2.53f })
            Strip("Deck Edge", x, .014f, 112, .09f, .02f, 3.9f, steel).transform.SetParent(deck);
        var guards = new GameObject("Upper Shaft Gates").transform;
        guards.SetParent(root);
        Set(lift, "upperGates", guards.gameObject);
        foreach (float x in new[] { -5.12f, -1.98f })
            Part("Upper Stop", x, top + .54f, 112, .14f, 1.08f, 4, amber).transform.SetParent(guards);
        foreach (float z in new[] { 110.07f, 113.93f })
            Part("Gallery Rail", 0, top + .52f, z, 30, 1.04f, .14f, steel);
        Part("East Overpass", 6.45f, top - .13f, 112, 17.1f, .26f, 4, floor);
        Part("West Overpass", -10, top - .13f, 112, 10, .26f, 4, floor);

        CreateDevice("Upper Clutch", -10, top + 1.22f, 111, amber, steel,
            WorkshopDevice.Action.UnlockBypassDeck, "상층 발판 잠금 해제", top);
        Set(lift, "releaseLamp", Strip("Clutch Released", -10, top + 1.55f, 111, .46f, .1f, .22f, green));
        Set(lift, "lockLamp", Strip("Deck Locked", -4.53f, 1.55f, 114.46f, .48f, .11f, .2f, green));
        Set(lift, "westReturn", Part("West Ramp Door", -5, 1.3f, 118, .22f, 2.6f, 3, blue));

        foreach (int side in new[] { -1, 1 })
        {
            string name = side < 0 ? "West" : "East";
            Part(name + " Outer Wall", side * 19, 3.7f, 115.5f, .25f, 7.4f, 11.4f, steel);
            Part(name + " Ramp End", side * 12, 3.7f, 121.2f, 14, 7.4f, .25f, steel);
            Part(name + " Ramp Front", side * 17, 3.7f, 110, 4, 7.4f, .25f, steel);
            Part(name + " High Landing", side * 17, top - .13f, 115.5f, 4, .26f, 11, floor);
            Part(name + " Low Landing", side * 6, -.15f, 118, 2, .3f, 5, floor);
            Part(name + " Ramp Guard", side * 10, 2.7f, 115.5f, 10, 5.4f, .16f, steel);
            Part(name + " Corner Rail", side * 15, top + .52f, 114.75f, .14f, 1.04f, 1.5f, steel);
            Part(name + " Low Guard", side * 12, 2.7f, 120.5f, 10, 5.4f, .16f, steel);
            var ramp = Part(name + " Airlock Ramp", side * 11, top / 2, 118, Mathf.Sqrt(64 + top * top), .2f, 4.98f, blue);
            ramp.transform.rotation = Quaternion.Euler(0, 0, side * Mathf.Atan2(top, 8) * Mathf.Rad2Deg);
            ramp.transform.position -= ramp.transform.up * .1f;
            Strip(name + " Turn", side * 17, top + .012f, 115, .18f, .02f, 6, green);
            Strip(name + " Landing Line", side * 16, top + .012f, 118, 2, .02f, .18f, green);
        }
        Strip("Upper East Trace", 7.45f, top + .012f, 112, 19.1f, .02f, .16f, green);
        Strip("Upper West Trace", -11, top + .012f, 112, 12, .02f, .16f, green);
        Sign("상층 진입", 4.8f, 2.95f, 118, 90);
        Sign("하층 복귀", -4.8f, 2.95f, 118, -90);
        Sign("발판 잠금", -10, top + 1.93f, 111, -90);
        Sign("에어록 복귀", -15.8f, top + 2.14f, 118, 90);
    }
}
