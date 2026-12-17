using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;

internal static class SortingCraneBuilder
{
    internal static void Add(SortingYard yard, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        const float top = 3.6f;
        var crane = new GameObject("Sorting Crane").AddComponent<SortingCrane>();
        var root = crane.transform;
        root.SetParent(yard.transform);
        Set(yard, "crane", crane);
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var part = Block(name, x, y, z, w, h, d, mat);
            part.transform.SetParent(root, true);
            return part;
        }

        // A side ramp runs back over the entry, leaving the dispatch floor intact.
        Part("West Lower Wall", -5, 1.8f, 183, .25f, 3.6f, 16, steel);
        Part("West Lower End", -5, 1.9f, 198, .25f, 3.8f, 6, steel);
        Part("West Ramp Landing", -7.5f, -.15f, 193, 5, .3f, 4, floor);
        Part("West Ramp Stop", -7.5f, 1.9f, 195, 5, 3.8f, .24f, steel);
        Part("Crane West Wall", -10, 3.4f, 185, .24f, 6.8f, 20, steel);
        Part("Crane South Wall", -2.5f, 5.25f, 175, 15, 3.7f, .24f, steel);
        Part("Crane East Wall", 5, 5.25f, 179, .24f, 3.7f, 8, steel);
        Part("Crane Upper Floor", -2.5f, top - .15f, 179, 15, .3f, 8, floor);
        Part("Crane Observation Rail", 0, top + .42f, 182.93f, 10, .84f, .14f, steel);
        Part("Crane Ramp Rail", -5, top + .45f, 187, .18f, .9f, 8, steel);
        var ramp = Part("Crane Ramp", -7.5f, top / 2, 187, 5, .2f, Mathf.Sqrt(64 + top * top), blue).transform;
        ramp.rotation = Quaternion.Euler(Mathf.Atan(top / 8) * Mathf.Rad2Deg, 0, 0);
        ramp.position -= ramp.up * .1f;
        Set(yard, "rampGate", Part("Crane Gate", -5, 1.28f, 193, .25f, 2.56f, 4, blue));
        Label(root, floor, "크레인 상행", -4.8f, 2.9f, 193, -90);
        Label(root, floor, "발송대 하행", -7.5f, top + 2.45f, 183, 0);
        Label(root, floor, "서쪽 셀 → 크레인", -2.1f, 2.64f, 180, 0, 3.2f);
        Label(root, floor, "동쪽 셀 → 출고", 2.1f, 2.64f, 180, 0, 3.2f);

        Part("Sorting Backboard", 0, 6.35f, 189.85f, 10, 6.05f, .22f, steel);
        Part("Cargo Pad Beam", 0, 4.32f, 186.5f, 10, .42f, 2.74f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Part("Crane Side", side * 5, 6.35f, 186.42f, .18f, 6.05f, 6.95f, steel);
            Part("Crane Sill", side * 4.92f, 4.02f, 186.5f, .18f, .24f, 7, steel);
        }
        Part("Crane Rail", 0, 8.91f, 186.5f, 10, .24f, .42f, steel);
        foreach (int side in new[] { -1, 1 })
            Part("Crane Support", side * 4.94f, 6.1f, 186.5f, .22f, 5.6f, .5f, steel);
        Set(crane, "cable", Part("Crane Cable", -3.2f, 8.65f, 186.5f, .09f, .38f, .09f, steel).transform);
        Set(crane, "hook", Part("Crane Magnet", -3.2f, 8.45f, 186.5f, .9f, .22f, .85f, steel).transform);
        var status = Label(root, floor, "동쪽에 화물 3개 쌓기", 0, 8.85f, 186.23f, 0, 4.3f);
        status.characterSize = .035f;
        Set(crane, "status", status);
        Label(root, floor, "작은 화물만 위에 놓기", 0, 7.32f, 189.6f, 0, 4.1f).characterSize = .036f;

        string[] keys = { "West", "Buffer", "East" };
        string[] names = { "서쪽", "임시", "동쪽" };
        Material[] colors = { amber, blue, green };
        var serialized = new SerializedObject(crane);
        var pads = serialized.FindProperty("pads");
        var crates = serialized.FindProperty("crates");
        var lights = serialized.FindProperty("indicators");
        pads.arraySize = crates.arraySize = lights.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 3.2f;
            Part(keys[i] + " Cargo Pad", x, top + 1.01f, 186.5f, 2.96f, .14f, 2.8f, i == 2 ? green : floor);
            var pad = Marker(keys[i] + " Stack", x, top + 1.4f, 186.5f);
            pad.SetParent(root, true);
            pads.GetArrayElementAtIndex(i).objectReferenceValue = pad;
            float width = 1.1f + i * .72f;
            var crate = Part("Crate " + (i + 1), -3.2f, top + 1.4f + (2 - i) * .66f, 186.5f, width, .64f, width, colors[i]);
            crates.GetArrayElementAtIndex(i).objectReferenceValue = crate.transform;
            string key = "Crane " + keys[i];
            var device = CreateDevice(key, x, top + 1.18f, 182, blue, steel,
                (WorkshopDevice.Action)((int)WorkshopDevice.Action.CraneWest + i), names[i] + " 적재대 선택", top);
            device.transform.SetParent(root, true);
            GameObject.Find(key + " Stand").transform.SetParent(root, true);
            Label(root, floor, names[i], x, top + .72f, 181.8f, 0, 1.14f);
            var light = Strip(key + " Selection", x, top + 1.43f, 182, .6f, .08f, .3f, amber);
            light.transform.SetParent(root, true);
            light.SetActive(false);
            lights.GetArrayElementAtIndex(i).objectReferenceValue = light;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
