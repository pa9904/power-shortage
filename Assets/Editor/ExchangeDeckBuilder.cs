using UnityEditor;
using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class ExchangeDeckBuilder
{
    internal static void Add(CrossTransfer transfer, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float top = 3.8f;
        var deck = new GameObject("Exchange Deck").AddComponent<ExchangeDeck>();
        var root = deck.transform;
        root.SetParent(transfer.transform);
        root.position = new Vector3(0, top - .16f, 213.4f);
        Set(transfer, "deck", deck);

        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, h, d, mat);
            obj.transform.SetParent(root, true);
            return obj;
        }
        void Button(string name, float x, float z, Action action, string label, Material mat)
        {
            var button = CreateDevice(name, x, top + .66f, z, mat, steel, action, label, top);
            button.transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
            Label(root, floor, label, x, top + .28f, z - .19f, 0, 1.62f);
        }

        var stops = new GameObject("Exchange Barriers").transform;
        stops.SetParent(root, false);
        Set(deck, "barriers", stops.gameObject);
        foreach (int side in new[] { -1, 1 })
        {
            bool west = side < 0;
            Part("Cross Side South", side * 5, 1.8f, 208.9f, .25f, 3.6f, 15.8f, steel);
            Part("Cross Side North", side * 5, 1.9f, 226.1f, .25f, 3.8f, 13.8f, steel);
            var gate = Part(west ? "Exchange Up Gate" : "Exchange Down Gate",
                side * 5, 1.35f, 218, .24f, 2.7f, 2.4f, blue);
            Set(transfer, west ? "upperGate" : "descentGate", gate);
            Label(root, floor, west ? "발판 조작실 상행" : "출고 전용 하행", side * 4.85f, 2.98f, 218, side * 90);
            var ramp = Part("Exchange Ramp", side * 9, top / 2, 218, Mathf.Sqrt(64 + top * top), .2f, 2.4f, blue).transform;
            ramp.rotation = Quaternion.Euler(0, 0, side * Mathf.Atan(top / 8) * Mathf.Rad2Deg);
            ramp.position -= ramp.up * .1f;
            Part("Ramp Outer Wall", side * 10.5f, 3.25f, 219.24f, 11, 6.5f, .18f, steel);
            Part("Ramp Inner Wall", side * 9, 2.37f, 216.74f, 8, 4.74f, .16f, steel);
            Part("Exchange Landing", side * 14.5f, top - .15f, 217.35f, 3, .3f, 3.7f, floor);
            Part("Exchange Corner", side * 10, top + .51f, 215.51f, 6, 1.02f, .15f, steel);
            Part("Landing Rail", side * 12.96f, top + .51f, 216.1f, .14f, 1.02f, 1.2f, steel);
            Part("Exchange Approach", side * 11.5f, top - .15f, 213.4f, 9, .3f, 4.2f, floor);
            Part("Exchange End Wall", side * 16, top + 1.6f, 215.25f, .2f, 3.2f, 8, steel);
            Part("Exchange Stop", side * 7, top + .56f, 213.4f, .16f, 1.12f, 4.2f, amber)
                .transform.SetParent(stops, true);
            Part("Exchange Edge", side * 7, top + .5f, 211.6f, .14f, 1, .6f, steel);
            Part("Exchange Back Edge", side * 7, top + .5f, 215.2f, .14f, 1, .6f, steel);
        }

        Part("Exchange Control Floor", -4.5f, top - .15f, 205, 23, .3f, 7, floor);
        Part("Exchange Access", -11.5f, top - .15f, 209.9f, 9, .3f, 2.8f, floor);
        Part("Exchange Control Wall", -4.5f, top + 1.55f, 201.5f, 23, 3.1f, .2f, steel);
        Part("Exchange West Wall", -16, top + 1.55f, 206.4f, .2f, 3.1f, 9.8f, steel);
        Part("Exchange East Wall", 7, top + 1.55f, 205, .2f, 3.1f, 7, steel);
        Part("Exchange Access Rail", -7, top + .5f, 209.9f, .14f, 1, 2.8f, steel);
        Part("Exchange Console Rail", 0, top + .24f, 208.42f, 14, .48f, .14f, steel);
        Part("Outbound Stop", 11.5f, top + 1.45f, 211.31f, 9, 2.9f, .16f, steel);
        Label(root, floor, "발판 조작대", -7.32f, top + 2.2f, 206, -90);
        Label(root, floor, "동쪽 출고대", -7.32f, top + 2.35f, 213.4f, -90);
        Label(root, floor, "하행", 14.4f, top + 2.2f, 216.5f, 0);
        Button("Cross Out", 11.5f, 214.78f, Action.CrossDispatch, "출고 이송", green);

        var serialized = new SerializedObject(deck);
        var tiles = serialized.FindProperty("tiles");
        tiles.arraySize = 6;
        for (int i = 0; i < 6; i++)
        {
            bool right = i < 3;
            float x = 2 * (right ? i - 3 : i - 2);
            var tile = Part("Exchange Plate " + i, x, top - .16f, 213.4f, 1.99f, .32f, 3, right ? blue : amber);
            var seam = Strip("Plate Edge", x - .96f, top + .01f, 213.4f, .064f, .016f, 2.98f, steel);
            seam.transform.SetParent(tile.transform, true);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var mark = Strip("Direction", x, top + .012f, 213.4f + sign * .23f, .86f, .018f, .14f, steel);
                mark.transform.rotation = Quaternion.Euler(0, (right ? 1 : -1) * sign * 35, 0);
                mark.transform.SetParent(tile.transform, true);
            }
            tiles.GetArrayElementAtIndex(i).objectReferenceValue = tile.transform;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        var center = Part("Exchange Center Lock", 0, top - .16f, 213.4f, 2, .32f, 3, green);
        center.SetActive(false);
        Set(deck, "center", center);
        Part("Exchange Rear Rail", 0, top + .49f, 214.96f, 14, .98f, .12f, steel);
        var handrail = Part("Exchange Front Rail", 0, top + .88f, 211.84f, 14, .12f, .12f, steel);
        for (int i = -3; i <= 3; i++)
            Part("Rail Post", i * 2, top + .42f, 211.84f, .085f, .84f, .1f, steel).transform.SetParent(handrail.transform, true);
        handrail.SetActive(false);
        Set(deck, "handrail", handrail);
        Part("Exchange Board", 0, top + 1.68f, 215.42f, 14, 3.65f, .18f, steel);
        var status = Label(root, floor, "노랑 3개   |   빈칸   |   파랑 3개", 0, top + 2.56f, 215.24f, 0, 8.5f);
        status.characterSize = .054f;
        Set(deck, "status", status);
        Label(root, floor, "빈칸으로 한 칸 또는 다른 색 하나 넘기", 0, top + 1.73f, 215.24f, 0, 9.4f).characterSize = .05f;
        Button("Blue Step", -3.6f, 207.5f, Action.DeckBlueStep, "파랑 → 1", blue);
        Button("Blue Jump", -1.8f, 207.5f, Action.DeckBlueJump, "파랑 → 2", blue);
        Button("Deck Undo", 0, 207.5f, Action.DeckUndo, "되돌리기", green);
        Button("Gold Jump", 1.8f, 207.5f, Action.DeckGoldJump, "노랑 ← 2", amber);
        Button("Gold Step", 3.6f, 207.5f, Action.DeckGoldStep, "노랑 ← 1", amber);
    }
}
