using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class BridgeStackBuilder
{
    internal static void Add(LinkedBridges room, Material floor, Material steel,
        Material blue, Material amber, Material green)
    {
        const float h = BridgeStack.Height;
        var stack = new GameObject("Upper Bridge Workshop").AddComponent<BridgeStack>();
        var root = stack.transform;
        root.SetParent(room.transform);
        Set(room, "stack", stack);
        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat)
        {
            var part = Block(name, x, y, z, w, height, d, mat);
            part.transform.SetParent(root);
            return part;
        }
        void Button(string name, float x, float z, Action action, string text, Material material)
        {
            var button = CreateDevice(name, x, h + 1, z, material, steel, action, text, h);
            button.transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
        }
        foreach (int side in new[] { -1, 1 })
        {
            float z = side < 0 ? 306 : 294;
            float south = z - 1.2f, north = z + 1.2f;
            Part("Linked Wall South", side * 5, 1.9f, (267 + south) / 2, .25f, 3.8f, south - 267, steel);
            Part("Linked Wall North", side * 5, 1.9f, (309 + north) / 2, .25f, 3.8f, 309 - north, steel);
            var slope = Part("Assembly Ramp", side * 9, h / 2, z, Mathf.Sqrt(64 + h*h), .2f, 2.4f, blue).transform;
            slope.rotation = Quaternion.Euler(0, 0, side * Mathf.Atan(h / 8) * Mathf.Rad2Deg);
            slope.position -= slope.up * .1f;
            foreach (int edge in new[] { -1, 1 })
                Part("Ramp Guard", 9 * side, 2.6f, z + edge * 1.25f, 8, 5.2f, .12f, steel);
            Part("Landing Guard", 14.5f * side, h + .5f, z - side * 1.2f, 3, 1, .12f, steel);
            Part("Upper Rail", 4, h + .46f, 298 + .84f * side, 18, .92f, .09f, steel);
        }
        Set(stack, "upGate", Part("Assembly Up Gate", -5, 1.3f, 306, .22f, 2.6f, 2.4f, blue));
        Set(stack, "downGate", Part("Assembly Down Gate", 5, 1.3f, 294, .22f, 2.6f, 2.4f, blue));
        Set(stack, "barrier", Part("Assembly Barrier", -5, h + .7f, 298, .18f, 1.4f, 1.8f, amber));
        Part("Assembly Landing", -14.5f, h - .15f, 306, 3, .3f, 2.4f, floor);
        Part("Assembly Deck", -10.5f, h - .15f, 299.9f, 11, .3f, 9.8f, floor);
        Part("West Guard", -16, h + .5f, 301.1f, .12f, 1, 12.2f, steel);
        Part("Front Guard", -10.5f, h + .5f, 295, 11, 1, .12f, steel);
        Part("South Jamb", -5, h + .5f, 296.1f, .12f, 1, 2.2f, steel);
        Part("North Jamb", -5, h + .5f, 301.8f, .12f, 1, 6, steel);
        Part("East Landing", 14.5f, h - .15f, 296, 3, .3f, 6.4f, floor);
        Part("East Guard", 16, h + .5f, 296, .12f, 1, 6.4f, steel);
        Part("East Turn", 14.5f, h + .5f, 299.2f, 3, 1, .12f, steel);
        Part("East Inner", 13, h + .5f, 296.2f, .12f, 1, 2, steel);
        Label(root, floor, "하층 복귀", 15.8f, h + 1.8f, 298, 90);
        Button("Stack Undo", -14.9f, 300, Action.StackUndo, "한 수 되돌리기", amber);
        Label(root, floor, "되돌리기", -14.9f, h + 1.65f, 300, 0, 1.5f);
        Button("Upper Pair", -6, 296.1f, Action.Link23, "하층 2 + 3 전환", blue);
        Set(stack, "route", Label(root, floor, "하층 배치", -7, h + 1.74f, 296, 180, 4));
        Set(stack, "status", Label(root, floor, "교량판 조립", -10, h + 2.7f, 302, 0, 8.6f));
        var data = new SerializedObject(stack);
        var lamps = data.FindProperty("lamps");
        var plates = data.FindProperty("plates");
        lamps.arraySize = 3;
        plates.arraySize = 4;
        for (int i = 0; i < 3; i++)
        {
            float x = -13 + i * 3;
            string id = ((char)('A' + i)).ToString();
            Part("Rack " + id, x, h + .15f, 302, 2.6f, .3f, 1.3f, i == 2 ? green : steel);
            Button("Rack Button " + id, x, 300, Action.StackWest + i, id + " 받침 선택", i == 2 ? green : blue);
            Label(root, floor, i == 2 ? "C  목표" : id, x, h + .61f, 299.77f, 0, 1);
            var lamp = Strip("Rack Light", x, h + 1.27f, 300, .6f, .08f, .35f, green);
            lamp.transform.SetParent(root);
            lamps.GetArrayElementAtIndex(i).objectReferenceValue = lamp;
        }
        for (int i = 0; i < 4; i++)
            plates.GetArrayElementAtIndex(i).objectReferenceValue =
                Part("Bridge Plate " + i, -13, h + 1.48f - i * .34f, 302, 1.08f + .42f * i, .28f, 1, i % 2 == 0 ? amber : blue).transform;
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
