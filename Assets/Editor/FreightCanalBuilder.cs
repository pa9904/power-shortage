using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class FreightCanalBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float h = TransferYard.Deck;
        var canal = new GameObject("Freight Canal").AddComponent<FreightCanal>();
        Transform root = canal.transform;
        Set(stage, "canal", canal);
        Set(stage, "canalStart", Marker("Canal Entry", -5.4f, h + .04f, 345.55f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 5.7f, h + .04f, 382.6f));

        GameObject Part(string name, float x, float y, float z, float w, float height, float depth, Material mat)
        {
            var part = Block(name, x, y, z, w, height, depth, mat);
            part.transform.SetParent(root);
            return part;
        }
        void Button(string name, int station, float y, float z, Action action, Material mat, string label)
        {
            var key = Part(name, -3.75f, h + y, z, .28f, .44f, .75f, mat);
            var data = new SerializedObject(key.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue = (int)action;
            data.FindProperty("tile").intValue = station;
            data.FindProperty("label").stringValue = label;
            data.ApplyModifiedPropertiesWithoutUndo();
            Label(root, floor, label, -3.91f, h + y, z, 90, .71f);
        }

        Part("Canal Walk", -5.4f, h - .15f, 364.5f, 5.2f, .3f, 41, floor);
        Part("Canal Landing", 5.4f, h - .15f, 380, 5.2f, .3f, 10, floor);
        Part("Canal Intake Wall", -2.6f, 3, 344, 10.8f, 7, .22f, steel);
        Part("Canal End", 0, 3, 385, 16, 7, .22f, steel);
        Part("Canal Far Wall", 2.9f, 3, 359.5f, .2f, 7, 31, steel);
        Part("Dock End", 5.4f, 3, 375, 5.2f, 7, .2f, steel);
        Part("Canal Rail", -2.86f, h + .51f, 361.75f, .12f, 1.02f, 35.5f, steel);
        Part("Landing Rail", 2.86f, h + .51f, 377.25f, .12f, 1.02f, 4.5f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Part("Canal Wall", side * 8, 3, 364.5f, .2f, 7, 41, steel);
            Part("Canal Retaining Wall", side * 2.9f, 1.55f, 364.5f, .2f, 3.8f, 41, steel);
            Part("Dock Rail", side * 2.86f, h + .51f, 383.25f, .12f, 1.02f, 3.5f, steel);
        }
        Set(canal, "boardingGate", Part("Boarding Gate", -2.86f, h + .7f, 380.5f, .16f, 1.4f, 2, amber));
        Label(root, floor, "화물 갑문실", -5.4f, h + 3, 350, 0, 2.6f);
        CreateDevice("Canal Socket", -3.75f, h + 1.2f, 346.3f, blue, steel, Action.CanalFeed, "바지선에 셀 장착", h);
        Label(root, floor, "셀 장착", -3.75f, h + 1.8f, 346.3f, 60, 1.2f);
        CreateDevice("Canal Terminal", 5.7f, h + 1.2f, 383.9f, green, steel, Action.CanalExit, "물류 구역 완료", h);
        Label(root, floor, "물류 출구", 5.7f, h + 1.94f, 383.9f, 0, 2);

        Transform boat = Marker("Canal Barge", 0, h, 380);
        boat.SetParent(root);
        Set(canal, "boat", boat);
        Part("Barge Deck", 0, h - .28f, 380, 5.6f, .56f, 4, amber).transform.SetParent(boat);
        foreach (float z in new[] { 378.08f, 381.92f })
            Part("Barge Rail", 0, h + .48f, z, 5.6f, .96f, .14f, steel).transform.SetParent(boat);
        CreateDevice("Canal Collect", 1.65f, h + 1.16f, 379.1f, blue, steel, Action.CanalCollect, "전력 셀 회수", h)
            .transform.SetParent(boat);
        GameObject.Find("Canal Collect Stand").transform.SetParent(boat);
        var mount = Marker("Canal Mount", 1.65f, h + 1.58f, 379.1f);
        mount.SetParent(boat);
        Set(canal, "mount", mount);
        Label(boat, floor, "셀 회수", 1.65f, h + 2.1f, 379.1f, 210, 1.25f);

        var data = new SerializedObject(canal);
        void Assign(string field, int index, Object value)
        {
            var array = data.FindProperty(field);
            array.arraySize = index + 1;
            array.GetArrayElementAtIndex(index).objectReferenceValue = value;
        }
        for (int i = 0; i < 4; i++)
        {
            string id = "ABCD"[i].ToString();
            float z = 350 + 10 * i;
            var water = Strip("Water " + id, 0, .1f, z, 5.6f, .24f, 9.98f, blue);
            water.transform.SetParent(root);
            Assign("water", i, water.transform);
            if (i < 3)
            {
                Assign("gates", i, Part("Sluice " + id, 0, 2.5f, z + 5, 5.6f, 6, .25f, steel).transform);
                Assign("fences", i, Part("Walk Gate " + id, -5.4f, h + 1.1f, z + 5, 5.2f, 2.2f, .2f, blue));
                Label(root, floor, id + " → " + "BCD"[i], -5.4f, h + 2.52f, z + 5, 0, 1.8f);
            }
            else z = 377.5f;
            Part("Canal Desk " + id, -3.5f, h + 1.29f, z, .22f, 2.58f, 3.7f, steel);
            Label(root, floor, id + " 선착장   ·   한 번에 한 칸 이송", -3.7f, h + 2.88f, z, 90, 3.7f);
            Assign("lamps", i, Part("Dock Light " + id, -3.74f, h + 2.61f, z, .1f, .08f, 3.5f, green));
            Assign("targets", i, Label(root, floor, "목표", -3.75f, h + 2.31f, z, 90, 3.6f));
            Assign("gauges", i, Label(root, floor, "현재", -3.75f, h + 1.87f, z, 90, 3.6f));
            for (int n = 0; n < 4; n++)
                Button("Pump " + id + n, i, 1.32f, z + (1.5f - n) * .9f, Action.PumpAB + n,
                    blue, "ABCD"[n] + "→" + "BCDA"[n]);
            Button("Undo " + id, i, .68f, z + 1, Action.CanalUndo, amber, "취소");
            Button("Reset " + id, i, .68f, z, Action.CanalReset, amber, "초기화");
            Button("Open " + id, i, .68f, z - 1, Action.CanalOpen, green, i == 3 ? "고정" : "수문");
            Strip("Stand " + id, -5.27f, h + .012f, z, .18f, .02f, 1.2f, amber).transform.SetParent(root);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
