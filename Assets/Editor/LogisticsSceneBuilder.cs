using UnityEngine;
using static WorkshopSceneBuilder;

internal static class LogisticsSceneBuilder
{
    internal static void AddRoom(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var root = new GameObject("Logistics Transfer Hall").transform;
        var wall = GameObject.Find("Load Testing End Wall").transform;
        wall.name = "Logistics Entry West";
        wall.position = new Vector3(-3.2f, 1.9f, 148);
        wall.localScale = new Vector3(3.6f, 3.8f, .25f);
        Piece("Logistics Entry East", 3.2f, 1.9f, 148, 3.6f, 3.8f, .25f, steel);
        Piece("Logistics Entry Header", 0, 3.1f, 148, 2.8f, 1.4f, .25f, steel);
        var gate = Piece("Logistics Gate", 0, 1.25f, 148, 2.8f, 2.5f, .24f, steel);
        Piece("Logistics Loading Floor", 0, -.15f, 152, 10, .3f, 8, floor);
        Piece("Logistics Receiving Floor", 0, -.15f, 170.5f, 10, .3f, 9, floor);
        Piece("Logistics Pit Floor", 0, -3.55f, 161, 10, .3f, 10, steel);
        Piece("Logistics West Wall", -5, 1.9f, 161.5f, .25f, 3.8f, 27, steel);
        Piece("Logistics East Wall", 5, 1.9f, 161.5f, .25f, 3.8f, 27, steel);
        Piece("Sorting West Jamb", -3.25f, 1.9f, 175, 3.5f, 3.8f, .25f, steel);
        Piece("Sorting East Jamb", 3.25f, 1.9f, 175, 3.5f, 3.8f, .25f, steel);
        Piece("Sorting Header", 0, 3.15f, 175, 3, 1.3f, .25f, steel);
        Set(stage, "sortingGate", Piece("Sorting Gate", 0, 1.25f, 175, 3, 2.5f, .25f, steel));
        Piece("Logistics Catwalk", 3.70f, -.15f, 161, 2.60f, .3f, 10.1f, floor);
        Piece("Logistics Catwalk Wall", 2.42f, .50f, 161, .14f, 1, 10.1f, steel);
        Piece("Loading Pit Wall", -1.3f, .55f, 155.92f, 7.4f, 1.1f, .16f, steel);
        Piece("Receiving Pit Wall", -1.3f, .55f, 166.08f, 7.4f, 1.1f, .16f, steel);
        Strip("Logistics Walking Stripe", 3.92f, .012f, 161, .15f, .02f, 13, green);
        Strip("Logistics Rail Beam", -2.32f, .41f, 160.98f, .55f, .15f, 14.9f, blue);
        Strip("Logistics Scanner Frame", -2.32f, .42f, 160.65f, 1.45f, .20f, 1.35f, amber);

        var loading = Marker("Shuttle Loading Stop", -2.32f, 0, 153.75f);
        var inspection = Marker("Shuttle Inspection Stop", -2.32f, 0, 160.65f);
        var delivery = Marker("Shuttle Delivery Stop", -2.32f, 0, 168.25f);
        var shuttle = Marker("Logistics Shuttle", -2.32f, 0, 153.75f);
        shuttle.SetParent(root, true);
        Strip("Shuttle Deck", -2.32f, .70f, 153.75f, 1.10f, .16f, .82f, blue).transform.SetParent(shuttle, true);
        var socket = Marker("Logistics Cell Mount", -2.32f, .98f, 153.75f);
        socket.SetParent(shuttle, true);

        Control("Logistics Tray Control", -2.32f, 152.73f, blue, WorkshopDevice.Action.LogisticsLoad, "셀 싣기");
        Control("Logistics Direct Send", -.24f, 152.73f, green, WorkshopDevice.Action.LogisticsSend, "인도대로 발송");
        Control("Logistics Call Shuttle", 4.50f, 159.45f, blue, WorkshopDevice.Action.LogisticsRecall, "검사대로 호출");
        Control("Logistics Scan Control", 4.50f, 160.65f, amber, WorkshopDevice.Action.LogisticsInspect, "셀 검사");
        Control("Logistics Forward Control", 4.50f, 161.85f, green, WorkshopDevice.Action.LogisticsSend, "인도대로 발송");
        Control("Logistics Release Control", -2.32f, 169.34f, green, WorkshopDevice.Action.LogisticsReceive, "검사한 셀 회수");
        Control("Logistics Terminal", .4f, 173.45f, green, WorkshopDevice.Action.LogisticsExit, "화물 분류장 열기");
        var lamp = Strip("Inspection Accepted Lamp", -2.32f, 1.02f, 161.31f, .46f, .15f, .14f, green);
        lamp.SetActive(false);
        Sign("물류 구역", 0, 3.02f, 147.82f, 2.1f);
        Sign("적재대", -2.32f, 1.77f, 152.73f, 1.12f);
        Sign("발송", -.24f, 1.77f, 152.73f, .85f);
        Sign("호출", 4.50f, 1.74f, 159.45f, .70f, 60);
        Sign("검사", 4.50f, 1.74f, 160.65f, .70f, 60);
        Sign("발송", 4.50f, 1.74f, 161.85f, .70f, 60);
        Sign("인도대", -2.32f, 1.77f, 169.34f, 1.12f);

        var rail = root.gameObject.AddComponent<LogisticsRail>();
        Set(rail, "shuttle", shuttle);
        Set(rail, "socket", socket);
        Set(rail, "loading", loading);
        Set(rail, "inspection", inspection);
        Set(rail, "delivery", delivery);
        Set(rail, "inspectionLamp", lamp);
        Set(stage, "logisticsRail", rail);
        Set(stage, "logisticsGate", gate);
        Set(stage, "logisticsStart", Marker("Logistics Spawn", 0, .04f, 149.3f));
        var yard = new GameObject("Sorting Yard").AddComponent<SortingYard>();
        root = yard.transform;
        Piece("Sorting Entry Floor", 0, -.15f, 179, 10, .3f, 8, floor);
        Piece("Sorting Pit", 0, -3.6f, 190, 10, .3f, 14, steel);
        Piece("Sorting West Wall", -5, 1.9f, 188, .25f, 3.8f, 26, steel);
        Piece("Sorting East Wall", 5, 1.9f, 188, .25f, 3.8f, 26, steel);
        Piece("Cross Entry West", -3.2f, 1.9f, 201, 3.6f, 3.8f, .25f, steel);
        Piece("Cross Entry East", 3.2f, 1.9f, 201, 3.6f, 3.8f, .25f, steel);
        Piece("Cross Header", 0, 3.1f, 201, 2.8f, 1.4f, .25f, steel);
        Set(stage, "crossGate", Piece("Cross Gate", 0, 1.25f, 201, 2.8f, 2.5f, .25f, steel));
        Piece("Sorting West Platform", -3.2f, -.15f, 193.5f, 3.6f, .3f, 7, floor);
        Piece("Sorting East Platform", 3.2f, -.15f, 193.5f, 3.6f, .3f, 7, floor);
        Piece("Sorting West End", -3.2f, 1.9f, 197, 3.6f, 3.8f, .25f, steel);
        Piece("Sorting Exit Floor", 0, -.15f, 199, 10, .3f, 4, floor);
        Piece("Sorting Center Guard", 0, .5f, 197, 2.8f, 1, .18f, steel);
        Piece("Sorting Entry Guard", 0, .5f, 182.92f, 5.4f, 1, .15f, steel);
        Set(yard, "westBridge", Piece("Sorting West Bridge", -3.8f, -.14f, 186.5f, 2.2f, .28f, 7.04f, blue));
        Set(yard, "eastBridge", Piece("Sorting East Bridge", 3.8f, -.14f, 186.5f, 2.2f, .28f, 7.04f, blue));
        Set(yard, "crossing", Piece("Sorting Crosswalk", 0, -.14f, 194, 2.84f, .28f, 2, green));
        Set(yard, "exitGate", Piece("Sorting Exit Gate", 3.2f, 1.25f, 197, 3.6f, 2.5f, .24f, amber));
        Control("Sort West", -2.1f, 180, blue, WorkshopDevice.Action.SortWest, "서쪽으로 셀 발송");
        Control("Sort East", 2.1f, 180, blue, WorkshopDevice.Action.SortEast, "동쪽으로 셀 발송");
        Control("Sort Recall", 0, 180, amber, WorkshopDevice.Action.SortRecall, "셀 반송");
        Control("Sort Link", -3.85f, 195.58f, amber, WorkshopDevice.Action.SortLink, "연결교 고정");
        Control("Sort Release", 3.85f, 195.58f, green, WorkshopDevice.Action.SortRelease, "출고 셀 회수");
        Control("Sort Terminal", 1, 199.9f, green, WorkshopDevice.Action.SortExit, "교차 이송실 열기");
        Sign("화물 분류장", 0, 3, 174.81f, 2.2f);
        Sign("서쪽 발송", -2.1f, 1.75f, 180, 1.48f);
        Sign("반송", 0, 1.75f, 180, .95f);
        Sign("동쪽 발송", 2.1f, 1.75f, 180, 1.48f);
        Sign("서쪽 연결기", -3.85f, 1.75f, 195.58f, 1.65f);
        Sign("동쪽 출고대", 3.85f, 1.75f, 195.58f, 1.65f);
        var origin = Marker("Sort Origin", 0, 1.22f, 181.42f);
        var carrier = Marker("Sort Carrier", 0, 1.22f, 181.42f);
        Strip("Sorting Tray", 0, .95f, 181.42f, .85f, .12f, .75f, amber).transform.SetParent(carrier, true);
        Set(yard, "carrier", carrier);
        Set(yard, "origin", origin);
        foreach (int side in new[] { -1, 1 })
        {
            string field = side < 0 ? "west" : "east";
            var dock = Marker(field + " dock", side * 2.05f, 1.22f, 191.68f);
            Set(yard, field, dock);
            var delta = dock.position - origin.position;
            var beam = Strip(field + " rail", side * 1.025f, .8f, 186.55f, .25f, .14f, delta.magnitude, steel);
            beam.transform.rotation = Quaternion.LookRotation(delta);
        }
        Set(stage, "sortingYard", yard);
        Set(stage, "sortingStart", Marker("Sorting Spawn", 0, .04f, 176.35f));
        var transfer = new GameObject("Cross Transfer").AddComponent<CrossTransfer>();
        root = transfer.transform;
        Piece("Cross Entry Floor", 0, -.15f, 205, 10, .3f, 8, floor);
        Piece("Cross Pit", 0, -3.55f, 218, 10, .3f, 18, steel);
        Piece("Cross West Wall", -5, 1.9f, 217, .25f, 3.8f, 32, steel);
        Piece("Cross East Wall", 5, 1.9f, 217, .25f, 3.8f, 32, steel);
        Piece("Cross North Wall", 0, 1.9f, 233, 10, 3.8f, .25f, steel);
        Piece("Cross Receiving Floor", 0, -.15f, 230, 10, .3f, 6, floor);
        Piece("Cross South Barrier", 0, .48f, 208.9f, 5.4f, .96f, .15f, steel);
        Piece("Cross North Barrier", -1.15f, .48f, 227.1f, 7.7f, .96f, .15f, steel);
        Set(transfer, "link", Piece("Cross Center Span", 0, -.13f, 218, 3.42f, .26f, 2.2f, green));
        Set(transfer, "outbound", Piece("Cross Exit Span", 3.75f, -.13f, 224, 2.1f, .26f, 6.02f, green));
        var hub = Marker("Cross Origin", 0, 1.12f, 208);
        var tray = Marker("Cross Carrier", 0, 1.12f, 208);
        Strip("Cross Tray", 0, .85f, 208, .86f, .14f, .76f, amber).transform.SetParent(tray, true);
        Set(transfer, "hub", hub);
        Set(transfer, "tray", tray);
        Set(transfer, "receiver", Marker("Cross Receiver", 0, 1.12f, 228.55f));
        foreach (int side in new[] { -1, 1 })
        {
            bool left = side < 0;
            string key = left ? "west" : "east";
            string direction = left ? "서쪽" : "동쪽";
            Piece(key + " Inspection Island", side * 3.35f, -.15f, 218, 3.3f, .3f, 6, floor);
            Set(transfer, key + "Bridge", Piece(key + " Approach", side * 3.75f, -.13f, 212, 2.1f, .26f, 6.02f, blue));
            var stop = Marker(key + " Cross Stop", side * 1.12f, 1.12f, 215.55f);
            Set(transfer, key, stop);
            var beam = Strip(key + " Branch", side * .56f, .69f, 211.775f, .18f, .14f, (stop.position - hub.position).magnitude, steel);
            beam.transform.rotation = Quaternion.LookRotation(stop.position - hub.position);
            Control(key + " Dispatch", side * 1.58f, 206, blue,
                left ? WorkshopDevice.Action.CrossWest : WorkshopDevice.Action.CrossEast, direction + "으로 이송");
            Control(key + " Switch", side * 4.42f, 216.45f, blue,
                left ? WorkshopDevice.Action.CrossSwapWest : WorkshopDevice.Action.CrossSwapEast,
                left ? "입구와 동쪽 사이 이송" : "입구와 서쪽 사이 이송");
            Control(key + " Verify", side * 4.42f, 219.48f, amber,
                left ? WorkshopDevice.Action.CrossCheckWest : WorkshopDevice.Action.CrossCheckEast, direction + " 검수");
            var checkLamp = Strip(key + " Verification Lamp", side * 4.42f, 1.54f, 219.48f, .48f, .13f, .16f, green);
            Set(transfer, key + "Lamp", checkLamp);
            Sign(direction + " 발송", side * 1.58f, 1.76f, 206, 1.6f);
            Sign(left ? "입구 ↔ 동쪽" : "입구 ↔ 서쪽", side * 4.42f, 1.76f, 216.45f, 1.7f, side * 55);
            Sign(direction + " 검수", side * 4.42f, 1.8f, 219.48f, 1.52f, side * 55);
        }
        Sign("교차 이송실", 0, 3, 200.82f, 2.1f);
        Sign("셀이 없는 두 곳만 연결", 0, 2.42f, 208.8f, 3.4f);
        Control("Cross Out", 2.22f, 220.37f, green, WorkshopDevice.Action.CrossDispatch, "출고대로 이송");
        Sign("출고", 2.22f, 1.76f, 220.37f, .96f);
        Control("Cross Collect", 0, 229.37f, blue, WorkshopDevice.Action.CrossCollect, "출고 셀 회수");
        Control("Cross Terminal", 2.3f, 231.87f, green, WorkshopDevice.Action.CrossExit, "교차 이송실 완료");
        Set(stage, "crossTransfer", transfer);
        Set(stage, "crossStart", Marker("Cross Spawn", 0, .04f, 202.55f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 2.3f, .04f, 230.82f));

        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(root, true);
            return piece;
        }
        void Control(string name, float x, float z, Material material, WorkshopDevice.Action action, string label)
        {
            CreateDevice(name, x, 1.23f, z, material, steel, action, label).transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
        }
        void Sign(string text, float x, float y, float z, float width, float yaw = 0)
        {
            var plate = Strip(text + " Panel", x, y, z, width, .27f, .07f, floor);
            plate.transform.SetParent(root, true);
            plate.transform.rotation = Quaternion.Euler(0, yaw, 0);
            var label = new GameObject(text + " Sign");
            label.transform.SetPositionAndRotation(plate.transform.position - plate.transform.forward * .045f,
                plate.transform.rotation);
            label.transform.SetParent(root, true);
            var mesh = label.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.fontSize = 48;
            mesh.characterSize = .023f;
            Set(label.AddComponent<WorkshopSign>(), "shader", Shader.Find("Unlit/Transparent"));
        }
    }
}
