using UnityEngine;
using static WorkshopSceneBuilder;

internal static class WorkshopHubBuilder
{
    private const float Upper = 3.4f;

    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        var hub = new GameObject("Maintenance Hub").AddComponent<WorkshopHub>();
        Set(stage, "hub", hub);
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var part = Block(name, x, y, z, w, h, d, mat);
            part.transform.SetParent(hub.transform, true);
            return part;
        }

        foreach (int side in new[] { -1, 1 })
        {
            string wing = side < 0 ? "West" : "East";
            Part(wing + " Entry Wall", side * 5, 1.9f, 3, .25f, 3.8f, 10, steel);
            Part(wing + " Hall Wall", side * 5, 1.9f, 23.1f, .25f, 3.8f, 22.2f, steel);
            Part(wing + " Wing Floor", side * 10.5f, -.15f, 15, 11, .3f, 18, floor);
            Part(wing + " Wing Wall", side * 16, 3.5f, 15, .25f, 7, 18, steel);
            Part(wing + " South", side * 10.5f, 3.5f, 6, 11, 7, .25f, steel);
            Part(wing + " North", side * 10.5f, 3.5f, 24, 11, 7, .25f, steel);
            Part(wing + " Gallery", side * 10.5f, Upper - .15f, 10, 11, .3f, 4, floor);
            Part(wing + " Balcony Rail", side * 10.5f, Upper + .5f, 8, 11, 1, .12f, steel);
            Part(wing + " Inner Rail", side * 5.55f, Upper + .5f, 12, 1.1f, 1, .12f, steel);
            Part(wing + " Ramp Wall", side * 11.1f, 2.15f, 16, .16f, 4.3f, 8, steel);
            if (side < 0)
                Part("West Divider", -8, 1.5f, 12, 6, 3, .2f, steel);
            else
                Part("East Divider", 13.55f, 1.5f, 12, 4.8f, 3, .2f, steel);
            Part(wing + " Pillar", side * 15.5f, Upper / 2, 8.4f, .55f, Upper, .55f, steel);
            // Rotate the ramp about its top surface so both edges meet the floors.
            float angle = side * Mathf.Atan2(Upper, 8) * Mathf.Rad2Deg;
            var slope = Part(wing + " Ramp", side * 13.55f, Upper / 2, 16, 4.8f, .2f,
                Mathf.Sqrt(64 + Upper * Upper), blue);
            slope.transform.rotation = Quaternion.Euler(angle, 0, 0);
            slope.transform.position -= slope.transform.up * .1f;
        }
        Part("West Landing", -10.5f, Upper - .15f, 22, 11, .3f, 4, floor);
        Part("West Upper Return", -8.05f, Upper - .15f, 16, 6.1f, .3f, 8, floor);
        Part("West Overlook Rail", -5.1f, Upper + .5f, 18, .16f, 1, 12, steel);
        Part("East Balcony Rail", 8, Upper + .5f, 12, 6, 1, .12f, steel);
        Part("East Ramp Return", 6, 1.5f, 15.9f, 2, 3, 7.6f, steel);
        Set(hub, "shortcut", Part("Hub Shortcut", 5, 1.6f, 10, .24f, 3.2f, 4, steel));
        Set(hub, "freightScreen", Part("Hub Freight Door", 0, 1.25f, 13.8f, 2.8f, 2.5f, .24f, blue));
        var span = new GameObject("Hub Bridge").transform;
        span.SetParent(hub.transform);
        Part("Hub Deck", 0, Upper - .13f, 10, 10.02f, .26f, 3, blue).transform.SetParent(span, true);
        foreach (float z in new[] { 8.55f, 11.45f })
            Part("Hub Railing", 0, Upper + .5f, z, 10, 1, .1f, steel).transform.SetParent(span, true);
        Set(hub, "bridge", span.gameObject);

        var guards = new GameObject("Hub Bridge Gates").transform;
        guards.SetParent(hub.transform);
        Set(hub, "barriers", guards.gameObject);
        foreach (int side in new[] { -1, 1 })
        {
            var rail = Part("Hub Safety Gate", side * 5.12f, Upper + .52f, 10, .16f, 1.04f, 4, steel);
            rail.transform.SetParent(guards, true);
            Strip("Gate Stripe", side * 5.12f, Upper + 1.04f, 10, .18f, .08f, 4, amber).transform.SetParent(guards, true);
        }

        // Floor markings lead around the blind turns at the ends of the ramps.
        void Guide(float x, float y, float z, float w, float d)
        {
            Strip("Hub Guide", x, y + .012f, z, w, .018f, d, mint).transform.SetParent(hub.transform, true);
        }
        Guide(-11.25f, 0, 10, 4.65f, .13f);
        Guide(-13.5f, 0, 11, .13f, 2);
        Guide(-13.5f, Upper, 21, .13f, 2);
        Guide(-10.75f, Upper, 22, 5.63f, .13f);
        Guide(-8, Upper, 16, .13f, 12);
        Guide(-6.5f, Upper, 10, 3, .13f);
        Guide(9.25f, Upper, 10, 8.63f, .13f);
        Guide(13.5f, Upper, 11, .13f, 2);
        Guide(13.5f, 0, 21, .13f, 2);
        Guide(11.25f, 0, 22, 4.63f, .13f);
        Guide(9, 0, 16, .13f, 12);
        Guide(7, 0, 10, 4, .13f);
        CreateDevice("Hub Feed", -9, 1.23f, 8, blue, steel, WorkshopDevice.Action.HubFeed, "서쪽 전력 소켓");
        Set(hub, "mount", Marker("Hub Mount", -9, 1.23f, 8.3f));
        CreateDevice("Hub Relay", 9, Upper + 1.23f, 11.45f, mint, steel, WorkshopDevice.Action.HubRoute, "상층 다리와 화물문 전환");
        CreateDevice("Hub Return", 8.5f, 1.23f, 8.3f, mint, steel, WorkshopDevice.Action.HubReturn, "중앙 복귀 통로 개방");
        CreateDevice("Hub Latch", -1.92f, 1.27f, 12.25f, amber, steel, WorkshopDevice.Action.HubLock, "화물문 고정");
        Set(hub, "relayLamp", Strip("Hub Power Lamp", 0, 2.66f, 13.7f, 2.6f, .14f, .15f, blue));
        Set(hub, "lockLamp", Strip("Hub Lock Lamp", -1.92f, 1.61f, 12.25f, .58f, .12f, .14f, mint));

        Label("중앙 정비동", 0, 2.96f, 8.42f, 0);
        Label("서쪽 전력실", -4.8f, 2.48f, 10, -90);
        Label("동쪽 복귀로", 4.8f, 2.48f, 10, 90);
        Label("화물문 고정", -1.92f, 1.96f, 12.25f, 0);
        Label("검사실 진입", 1.92f, 1.96f, 12.25f, 0);
        Label("전력 소켓", -9, 1.9f, 8, 180);
        Label("상층 진입", -13.5f, 2.5f, 12, 0);
        Label("동쪽 제어실", 5, Upper + 2.45f, 10, 90);
        Label("다리 / 화물문", 9, Upper + 1.91f, 11.45f, 0);
        Label("복귀로 개방", 8.5f, 1.91f, 8.3f, 180);
        Label("복귀로", 8.95f, 2.43f, 19.7f, 180);
        Label("중앙 정비동", 5.2f, 2.48f, 10, -90);

        void Label(string text, float x, float y, float z, float yaw)
        {
            var plate = Strip(text + " Panel", x, y, z, 2.4f, .38f, .06f, floor);
            plate.transform.SetParent(hub.transform);
            plate.transform.rotation = Quaternion.Euler(0, yaw, 0);
            var label = new GameObject(text + " Sign");
            label.transform.SetPositionAndRotation(plate.transform.position - plate.transform.forward * .04f, plate.transform.rotation);
            label.transform.SetParent(hub.transform);
            var mesh = label.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.fontSize = 48;
            mesh.characterSize = .025f;
            Set(label.AddComponent<WorkshopSign>(), "shader", Shader.Find("Unlit/Transparent"));
        }
    }
}
