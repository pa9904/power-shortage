using UnityEngine;
using static WorkshopSceneBuilder;

internal static class CircuitRelayBuilder
{
    internal static void Add(MaintenanceTesting testing, Material floor, Material steel, Material blue, Material green)
    {
        var relay = new GameObject("Circuit Relay Hall").AddComponent<CircuitRelay>();
        Set(testing, "relay", relay);
        var root = relay.transform;
        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var block = Block(name, x, y, z, w, h, d, mat);
            block.transform.SetParent(root);
            return block;
        }
        TextMesh Sign(string text, float x, float y, float z, float yaw = 0) =>
            Label(root, floor, text, x, y, z, yaw);

        Piece("Relay South", 13, 2, 81, 16, 4, .25f, steel);
        Piece("Relay North", 13, 2, 105, 16, 4, .25f, steel);
        Piece("Relay East", 21, 2, 93, .25f, 4, 24, steel);
        Piece("Relay Access", 5.9f, -.15f, 93.15f, 1.8f, .3f, 6.3f, floor);
        Piece("Relay Access Rail", 6.78f, .48f, 93.15f, .12f, .96f, 6.3f, steel);
        Piece("Relay Access End", 5.9f, .48f, 96.3f, 1.8f, .96f, .12f, steel);
        Piece("Relay Panel Floor", 13, -.15f, 85.5f, 16, .3f, 9, floor);
        Piece("Relay Pit", 13, -3.6f, 94, 16, .3f, 8, steel);
        Piece("Relay Landing", 13, -.15f, 101.5f, 16, .3f, 7, floor);
        Set(relay, "entrance", Piece("Relay Entry", 5, 1.3f, 94.5f, .2f, 2.6f, 3, blue));
        Sign("회로 중계실", 4.8f, 2.95f, 94.5f, 90);
        Sign("부하 시험실", 5.2f, 2.95f, 101, -90);
        Set(relay, "reference", Sign("기준 미측정", -3.25f, 2.02f, 103.55f));
        Set(relay, "target", Sign("목표", 13, 2.75f, 89.65f));
        Set(relay, "current", Sign("현재", 16, 2.75f, 89.65f));
        var span = new GameObject("Relay Bridge").transform;
        span.SetParent(root);
        Set(relay, "bridge", span.gameObject);
        Piece("Relay Crossing", 8, -.14f, 94, 2.2f, .28f, 8.04f, blue).transform.SetParent(span);
        foreach (float x in new[] { 7f, 9f })
            Piece("Relay Railing", x, .48f, 94, .12f, .96f, 8, steel).transform.SetParent(span);
        foreach (float z in new[] { 89.92f, 98.08f })
        {
            if (z > 94) Piece("Relay West Curb", 5.95f, .48f, z, 1.9f, .96f, .12f, steel);
            Piece("Relay East Curb", 15, .48f, z, 12, .96f, .12f, steel);
        }
        Strip("Relay Return", 6.25f, .014f, 101, 2.5f, .02f, .16f, green);
        var serialized = new UnityEditor.SerializedObject(relay);
        var lines = serialized.FindProperty("lines");
        lines.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            float x = 10 + i * 3;
            Piece("Conduit " + i, x, -.5f, 94, .7f, .36f, 8, steel);
            var live = Strip("Live Line " + (i + 1), x, -.29f, 94, .48f, .07f, 8, green);
            live.transform.SetParent(root);
            Strip("Relay Lamp " + (i + 1), x, 1.06f, 89.92f, .9f, .2f, .2f, green).transform.SetParent(live.transform, true);
            lines.GetArrayElementAtIndex(i).objectReferenceValue = live;
            Sign((i + 1) + "번", x, 1.58f, 89.92f);
            if (i == 3) continue;
            var label = $"{i + 1}  ↔  {i + 2}";
            CreateDevice("Relay Swap " + (i + 1), x + 1.5f, 1.2f, 88, blue, steel,
                (WorkshopDevice.Action)((int)WorkshopDevice.Action.Swap12 + i), label + " 교환");
            Sign(label, x + 1.5f, 1.93f, 88);
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
