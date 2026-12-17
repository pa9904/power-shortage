using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class BridgeCircuitBuilder
{
    internal static void Add(LinkedBridges room, Material floor, Material steel,
        Material blue, Material amber, Material green)
    {
        const float h = BridgeCircuit.Height;
        var circuit = new GameObject("Upper Bridge Workshop").AddComponent<BridgeCircuit>();
        var root = circuit.transform;
        root.SetParent(room.transform);
        Set(room, "circuit", circuit);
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
        Set(circuit, "upGate", Part("Assembly Up Gate", -5, 1.3f, 306, .22f, 2.6f, 2.4f, blue));
        Set(circuit, "downGate", Part("Assembly Down Gate", 5, 1.3f, 294, .22f, 2.6f, 2.4f, blue));
        Set(circuit, "barrier", Part("Assembly Barrier", -5, h + .7f, 298, .18f, 1.4f, 1.8f, amber));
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
        Set(circuit, "firstHalf", Part("West Half", -.5f, h - .14f, 298, 9.01f, .28f, 1.68f, blue));
        Set(circuit, "secondHalf", Part("East Half", 8.5f, h - .14f, 298, 9.01f, .28f, 1.68f, green));
        Part("Panel Back", -10, h + 1.68f, 300.2f, 6.6f, 3.36f, .16f, steel);
        Button("Trace Undo", -11.9f, 300, Action.CircuitUndo, "한 칸 취소", amber);
        Button("Trace Reset", -8.1f, 300, Action.CircuitReset, "현재 판 초기화", blue);
        Label(root, floor, "한 칸 취소", -11.9f, h + 1.42f, 300, 0, 1.24f);
        Label(root, floor, "현재 판 초기화", -8.1f, h + 1.42f, 300, 0, 1.48f);
        Label(root, floor, "노랑에서 상하좌우로", -12.28f, h + 2.4f, 300, 0, 2);
        Label(root, floor, "모든 칸 한 번씩", -12.28f, h + 2, 300, 0, 2);
        Label(root, floor, "1+2  두 다리 전환", -7.72f, h + 2.4f, 300, 0, 2);
        Label(root, floor, "A1  상단 접속 필요", -7.72f, h + 2, 300, 0, 2);
        Label(root, floor, "A 정비선   B 출하선", -10, h + .25f, 300, 0, 2.4f);
        Label(root, floor, "배전판은 반대편", -10, h + 2, 300.32f, 180, 2.6f);
        Set(circuit, "status", Label(root, floor, "하층", -10, h + 2.96f, 300, 0, 5.3f));
        Strip("Panel Mark", -10, h + .01f, 298.48f, 1.1f, .02f, .18f, amber).transform.SetParent(root);
        Set(circuit, "idle", floor);
        Set(circuit, "live", green);
        Set(circuit, "head", amber);
        Set(circuit, "gate", blue);
        var data = new SerializedObject(circuit);
        var tiles = data.FindProperty("tiles");
        var labels = data.FindProperty("labels");
        tiles.arraySize = labels.arraySize = 25;
        for (int i = 0; i < 25; i++)
        {
            var tile = Part("Trace " + i, -10, h, 300, .45f, .4f, .12f, floor);
            var device = new SerializedObject(tile.AddComponent<WorkshopDevice>());
            device.FindProperty("action").intValue = (int)Action.CircuitTile;
            device.FindProperty("tile").intValue = i;
            device.FindProperty("label").stringValue = "회로 연결 / 이전 칸 취소";
            device.ApplyModifiedPropertiesWithoutUndo();
            var label = Label(root, floor, "·", -10, h, 299.965f, 0, .42f);
            Object.DestroyImmediate(root.Find("· Panel").gameObject);
            label.transform.SetParent(tile.transform, true);
            label.characterSize = .019f;
            tiles.GetArrayElementAtIndex(i).objectReferenceValue = tile.GetComponent<MeshRenderer>();
            labels.GetArrayElementAtIndex(i).objectReferenceValue = label;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
