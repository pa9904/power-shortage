using UnityEngine;
using UnityEditor;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class TransferYardBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float h = TransferYard.Deck;
        var yard = new GameObject("Transfer Yard").AddComponent<TransferYard>();
        var root = yard.transform;
        Set(stage, "yard", yard);
        Set(stage, "yardStart", Marker("Yard Spawn", 0, .04f, 310.45f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 0, h + .04f, 341));

        GameObject Part(string name, float x, float y, float z, float w, float height, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, height, d, mat);
            obj.transform.SetParent(root);
            return obj;
        }
        void Button(string name, float x, float z, Material mat, Action action, string label)
        {
            CreateDevice(name, x, h + 1.1f, z, mat, steel, action, label, h).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root, floor, label, x, h + 1.81f, z, 0, 1.68f);
        }
        Part("Yard Entry", 0, -.15f, 310.5f, 9, .3f, 3, floor);
        var ramp = Part("Yard Ramp", 0, h / 2, 316, 9, .2f, Mathf.Sqrt(64 + h*h), blue).transform;
        ramp.rotation = Quaternion.Euler(-Mathf.Atan(h / 8) * Mathf.Rad2Deg, 0, 0);
        ramp.position -= ramp.up * .1f;
        Part("Yard Station", 0, h - .15f, 323.5f, 9, .3f, 7, floor);
        Part("Yard Dock", 0, h - .15f, 340, 9, .3f, 8, floor);
        Part("Yard Pit", 0, -3.4f, 331.5f, 9, .25f, 9, steel);
        Part("Yard Back", 0, h + 2, 344, 9, 4, .25f, steel);
        Label(root, floor, "화물 재배치장", 0, h + 3.5f, 324, 0, 3.2f);
        foreach (int side in new[] { -1, 1 })
        {
            bool a = side < 0;
            Part("Yard Side", side * 4.6f, 2.5f, 326.5f, .2f, 10, 35, steel);
            var gate = new GameObject(a ? "Yard Gate A" : "Yard Gate B").transform;
            gate.SetParent(root);
            Set(yard, a ? "gateA" : "gateB", gate.gameObject);
            foreach (float z in new[] { 327f, 336f })
                Part("Dock Barrier", side * 3, h + .58f, z, 3, 1.16f, .16f, steel).transform.SetParent(gate);
            Set(yard, a ? "guardA" : "guardB", Part("Lane Guard", side * 1.5f, h + .52f, 331.5f, .12f, 1.04f, 9.2f, steel));
            Label(root, floor, a ? "A 정비선" : "B 출하선", side * 3, h + 2.45f, 327, 0, 2);
        }
        foreach (float z in new[] { 327f, 336f })
            Part("Center Divider", 0, h + .58f, z, 3, 1.16f, .16f, steel);
        Button("Yard Socket", 1.84f, 324, blue, Action.YardFeed, "셀 장착");
        Button("Yard Release", -1.84f, 324, green, Action.YardRelease, "B 전환");
        Button("Yard Approve", -3, 338.5f, amber, Action.YardApprove, "출하 승인");
        Set(yard, "approvalLight", Part("Approval Lamp", -3, h + 1.39f, 338.5f, .55f, .1f, .25f, green));
        Button("Yard Collect", 3, 338.5f, blue, Action.YardCollect, "셀 회수");
        Button("Yard Terminal", 0, 342.7f, green, Action.YardExit, "물류 출구");

        Part("Yard Panel", 0, h + 1.37f, 324.24f, 2.9f, 2.74f, .24f, steel);
        Set(yard, "status", Label(root, floor, "목표", 0, h + 2.51f, 324, 0, 3.6f));
        Label(root, floor, "빈칸 옆 화물을 선택", 0, h + 2.94f, 324, 0, 2.8f);
        Strip("Yard Mark", 0, h + .01f, 322.55f, 1, .02f, .13f, amber).transform.SetParent(root);
        GameObject Key(string name, float x, float y, Action action, string text, int slot, Material mat)
        {
            var button = Part(name, x, h + y, 324, .58f, .42f, .18f, mat);
            var data = new SerializedObject(button.AddComponent<WorkshopDevice>());
            data.FindProperty("action").intValue = (int)action;
            data.FindProperty("tile").intValue = slot;
            data.FindProperty("label").stringValue = text;
            data.ApplyModifiedPropertiesWithoutUndo();
            return button;
        }
        Key("Yard Undo", -.62f, .33f, Action.YardUndo, "한 수 취소", -1, amber);
        Key("Yard Reset", .62f, .33f, Action.YardReset, "현재 선 초기화", -1, blue);
        Label(root, floor, "취소", -.62f, h + .33f, 323.85f, 0, .6f);
        Label(root, floor, "초기화", .62f, h + .33f, 323.85f, 0, .62f);

        var initial = TransferYard.Initial();
        var serialized = new SerializedObject(yard);
        void Assign(string field, int size, int i, Object obj)
        {
            var array = serialized.FindProperty(field);
            array.arraySize = size;
            array.GetArrayElementAtIndex(i).objectReferenceValue = obj;
        }
        for (int i = 0; i < 9; i++)
        {
            float x = (i % 3 - 1) * .67f, y = 1.98f - i / 3 * .49f;
            var key = Key("Yard Key " + i, x, y, Action.YardSlide, "빈칸으로 밀기", i, blue);
            Assign("keys", 9, i, key.GetComponent<MeshRenderer>());
            var label = Label(root, floor, "칸", x, h + y, 323.92f, 0, .52f);
            Object.DestroyImmediate(root.Find("칸 Panel").gameObject);
            Assign("labels", 9, i, label);
            int id = initial[i];
            if (id == 0) continue;
            var load = new GameObject("Pallet " + id).transform;
            load.SetParent(root);
            load.position = TransferYard.Slot(i);
            Assign("loads", 8, id - 1, load);
            Vector3 p = load.position;
            Part("Pallet Deck", p.x, h - .19f, p.z, 2.99f, .38f, 2.99f, id == 1 ? amber : blue).transform.SetParent(load);
            if (id > 3)
                Part("Freight Case", p.x, h + .68f, p.z, 2.76f, 1.36f, 2.76f, steel).transform.SetParent(load);
            else
            {
                Part("Number Post", p.x + .9f, h + .42f, p.z, .12f, .84f, .12f, steel).transform.SetParent(load);
                Label(load, floor, id.ToString(), p.x + .9f, h + .95f, p.z, 0, .52f);
            }
            if (id == 1)
            {
                var mount = Marker("Yard Mount", p.x - .9f, h + .94f, p.z);
                mount.SetParent(load);
                Part("Cell Pedestal", p.x - .9f, h + .32f, p.z, .4f, .64f, .4f, blue).transform.SetParent(load);
                serialized.FindProperty("mount").objectReferenceValue = mount;
            }
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        Set(yard, "empty", green);
        Set(yard, "freight", floor);
        Set(yard, "platform", blue);
        Set(yard, "power", amber);
    }
}
