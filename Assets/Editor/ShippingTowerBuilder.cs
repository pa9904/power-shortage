using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class ShippingTowerBuilder
{
    internal static void Add(ShippingControl shipping, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float top = ShippingHydraulics.TrackHeight;
        var pump = new GameObject("Shipping Hydraulics").AddComponent<ShippingHydraulics>();
        var root = pump.transform;
        root.SetParent(shipping.transform);
        Set(shipping, "hydraulics", pump);

        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, h, d, mat);
            obj.transform.SetParent(root, true);
            return obj;
        }
        void Button(string name, float x, float z, Action action, string label, Material mat)
        {
            var button = CreateDevice(name, x, top + 1.05f, z, mat, steel, action, label, top);
            button.transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
        }

        Part("Shipping East South", 5, 1.9f, 241.9f, .25f, 3.8f, 17.8f, steel);
        Part("Shipping East Center", 5, 1.9f, 258, .25f, 3.8f, 9.6f, steel);
        Part("Shipping East North", 5, 1.9f, 266.1f, .25f, 3.8f, 1.8f, steel);
        Part("Island Guard", 3.2f, .5f, 254.95f, 3.6f, 1, .1f, steel);
        Set(shipping, "gate", Part("Shipping Pump Gate", 5, 1.3f, 252, .24f, 2.6f, 2.4f, blue));
        Set(shipping, "descentGate", Part("Shipping Delivery Gate", 5, 1.3f, 264, .24f, 2.6f, 2.4f, blue));
        Label(root, floor, "수조 제어실 ↑", 4.85f, 2.88f, 252, 90, 2);
        Part("Pump Deck", 9.8f, top - .15f, 258, 14.4f, .3f, 9.6f, floor);
        Part("Pump West Guard", 2.64f, top + .5f, 258, .1f, 1, 9.6f, steel);
        Part("Tower Wall", 17, 3.5f, 258, .2f, 7, 14.5f, steel);
        foreach (int side in new[] { -1, 1 })
        {
            float z = 258 + side * 6;
            var ramp = Part("Pump Ramp", 9, top / 2, z, Mathf.Sqrt(64 + top * top), .2f, 2.4f, blue).transform;
            ramp.rotation = Quaternion.Euler(0, 0, Mathf.Atan(top / 8) * Mathf.Rad2Deg);
            ramp.position -= ramp.up * .1f;
            Part("Pump Landing", 15, top - .15f, z, 4, .3f, 2.4f, floor);
            Part("Ramp Wall", 11, 3.3f, z + side * 1.24f, 12, 6.6f, .16f, steel);
            Part("Ramp Guard", 9, 2.35f, z - side * 1.24f, 8, 4.7f, .16f, steel);
            Part("Pump Guard", 3.8f, top + .5f, z - side * 1.24f, 2.4f, 1, .16f, steel);
        }
        Label(root, floor, "셀 회수 하행로", 15, top + 1.9f, 265, 0);
        Strip("Descent Mark", 15.9f, top + .012f, 261, .16f, .02f, 6.2f, green).transform.SetParent(root);
        Button("Ship Forward", 3.45f, 258, Action.ShipForward, "고가 선로로 출하", green);
        Label(root, floor, "출하", 3.45f, top + 1.74f, 258, -90, 1);
        Button("Tank Reset", 5.7f, 257.7f, Action.TankReset, "수조 초기화", amber);
        Label(root, floor, "수조 초기화", 5.7f, top + 1.74f, 257.7f, 0, 1.8f);
        Set(pump, "status", Label(root, floor, "수조 제어", 11.5f, top + 3.98f, 260, 0, 8));

        var data = new SerializedObject(pump);
        void Assign(string field, int index, Object value)
        {
            var array = data.FindProperty(field);
            array.arraySize = index + 1;
            array.GetArrayElementAtIndex(index).objectReferenceValue = value;
        }
        for (int i = 0; i < 3; i++)
        {
            float x = 8.5f + 3 * i;
            string id = ((char)('A' + i)).ToString();
            Button("Tank " + id, x, 257.7f, Action.TankA + i, id + " 수조 선택", blue);
            Label(root, floor, id, x, top + .64f, 257.45f, 0, .64f);
            Assign("lights", i, Strip("Selected " + id, x, top + 1.31f, 257.7f, .6f, .08f, .38f, green));
            GameObject.Find("Selected " + id).transform.SetParent(root);
            Part("Tank Base " + id, x, top + .1f, 260, 2, .2f, 1, steel);
            Part("Tank Back " + id, x, top + 1.6f, 260.45f, 2, 3.2f, .1f, steel);
            Assign("water", i, Part("Water " + id, x, top + .2f, 260, 1.8f, .01f, .8f, blue).transform);
            Assign("gauges", i, Label(root, floor, id, x, top + 3.42f, 260, 0, 2.84f));
            if (i == 2) continue;
            Part("Target " + id, x, top + 1.64f, 259.55f, 2, .045f, .06f, amber);
            var span = Strip("High Rail " + id, 0, top - .4f, 255.35f + i * 3.9f, 1.3f, .22f, 3.9f, amber);
            span.transform.SetParent(root);
            Assign("spans", i, span.transform);
            float stop = i == 0 ? 252 : 262.6f;
            Strip("Lift Guide", -1.52f, 1.9f, stop + 1.46f, .16f, 4.4f, .16f, steel).transform.SetParent(root);
            Strip("Lift Dock", 0, top - .4f, stop, 1.3f, .22f, 2.8f, steel).transform.SetParent(root);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
