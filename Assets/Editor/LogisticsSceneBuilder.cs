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
        Piece("Logistics West Wall", -5, 1.5f, 161.5f, .25f, 3, 27, steel);
        Piece("Sorting West Jamb", -3.25f, 1.9f, 175, 3.5f, 3.8f, .25f, steel);
        Piece("Sorting East Jamb", 3.25f, 1.9f, 175, 3.5f, 3.8f, .25f, steel);
        Piece("Sorting Header", 0, 3.15f, 175, 3, 1.3f, .25f, steel);
        Set(stage, "sortingGate", Piece("Sorting Gate", 0, 1.25f, 175, 3, 2.5f, .25f, steel));
        Piece("Loading Pit Wall", 0, .55f, 155.92f, 10, 1.1f, .16f, steel);
        Piece("Receiving Pit Wall", 0, .55f, 166.08f, 10, 1.1f, .16f, steel);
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
        Control("Logistics Release Control", -2.32f, 169.34f, green, WorkshopDevice.Action.LogisticsReceive, "검사한 셀 회수");
        Control("Logistics Terminal", .4f, 173.45f, green, WorkshopDevice.Action.LogisticsExit, "화물 분류장 열기");
        var lamp = Strip("Inspection Accepted Lamp", -2.32f, 1.02f, 161.31f, .46f, .15f, .14f, green);
        lamp.SetActive(false);
        Sign("물류 구역", 0, 3.02f, 147.82f, 2.1f);
        Sign("적재대", -2.32f, 1.77f, 152.73f, 1.12f);
        Sign("인도대", -2.32f, 1.77f, 169.34f, 1.12f);

        var rail = root.gameObject.AddComponent<LogisticsRail>();
        Set(rail, "shuttle", shuttle);
        Set(rail, "socket", socket);
        Set(rail, "loading", loading);
        Set(rail, "inspection", inspection);
        Set(rail, "delivery", delivery);
        Set(rail, "inspectionLamp", lamp);
        AddScannerGallery(rail, floor, steel, blue, green, amber);
        Set(stage, "logisticsRail", rail);
        Set(stage, "logisticsGate", gate);
        Set(stage, "logisticsStart", Marker("Logistics Spawn", 0, .04f, 149.3f));
        var yard = new GameObject("Sorting Yard").AddComponent<SortingYard>();
        root = yard.transform;
        Piece("Sorting Entry Floor", 0, -.15f, 179, 10, .3f, 8, floor);
        Piece("Sorting Pit", 0, -3.6f, 190, 10, .3f, 14, steel);
        SortingCraneBuilder.Add(yard, floor, steel, blue, green, amber);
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
        foreach (int side in new[] { -1, 1 })
            Piece("Sorting Dock Inner Rail", side * 1.46f, .47f, 193.5f, .12f, .94f, 7, steel);
        Set(yard, "exitGate", Piece("Sorting Exit Gate", 3.2f, 1.25f, 197, 3.6f, 2.5f, .24f, amber));
        Control("Sort West", -2.1f, 180, blue, WorkshopDevice.Action.SortWest, "서쪽으로 셀 발송");
        Control("Sort East", 2.1f, 180, blue, WorkshopDevice.Action.SortEast, "동쪽으로 셀 발송");
        Control("Sort Recall", 0, 180, amber, WorkshopDevice.Action.SortRecall, "셀 반송");
        Control("Sort Link", -3.85f, 195.58f, amber, WorkshopDevice.Action.SortLink, "서쪽 다리 고정 및 크레인 가동");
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
        Piece("Shipping Entry West", -3.2f, 1.9f, 233, 3.6f, 3.8f, .25f, steel);
        Piece("Shipping Entry East", 3.2f, 1.9f, 233, 3.6f, 3.8f, .25f, steel);
        Piece("Shipping Header", 0, 3.1f, 233, 2.8f, 1.4f, .25f, steel);
        Set(stage, "shippingGate", Piece("Shipping Gate", 0, 1.25f, 233, 2.8f, 2.5f, .25f, steel));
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
        Control("Cross Terminal", 2.3f, 231.87f, green, WorkshopDevice.Action.CrossExit, "출하 제어실 열기");
        Set(stage, "crossTransfer", transfer);
        Set(stage, "crossStart", Marker("Cross Spawn", 0, .04f, 202.55f));
        AddShipping();
        AddLinkedBridges();

        void AddLinkedBridges()
        {
            var room = new GameObject("Linked Bridges").AddComponent<LinkedBridges>();
            room.transform.SetParent(root, true);
            Set(stage, "linked", room);
            Set(stage, "linkedStart", Marker("Linked Spawn", 0, .04f, 268.25f));
            Set(stage, "logisticsFinish", Marker("Logistics Finish", 3, .04f, 306.6f));
            Piece("Linked Header", 0, 3.1f, 267, 2.8f, 1.4f, .25f, steel);
            Set(stage, "linkedGate", Piece("Linked Gate", 0, 1.25f, 267, 2.8f, 2.5f, .25f, steel));
            Sign("연동 교량실", 0, 3, 266.82f, 2);
            Piece("Linked Entry", 0, -.15f, 270, 10, .3f, 6, floor);
            Piece("Linked Pit", 0, -3.6f, 291, 10, .3f, 36, steel);
            Piece("Linked End", 0, 1.9f, 309, 10, 3.8f, .25f, steel);
            Piece("Linked Gap Guard", 0, .49f, 272.95f, 2.85f, .98f, .1f, steel);
            Control("Link Socket", 0, 271.55f, blue, WorkshopDevice.Action.LinkSocket, "교량 전원 소켓");
            Set(room, "socket", Marker("Link Mount", 0, 1.23f, 271.26f));
            Sign("교량 전원", 0, 1.84f, 271.55f, 1.65f);
            Control("Link Entry", -4.25f, 271, blue, WorkshopDevice.Action.Link23, "2번과 3번 전환");
            Sign("2 + 3", -4.25f, 1.83f, 271, 1.1f, -48);
            Control("Link Lock", 4.25f, 271, amber, WorkshopDevice.Action.LinkLock, "동쪽 교량 일괄 고정");
            Sign("동쪽 고정", 4.25f, 1.83f, 271, 1.65f, 48);
            Set(room, "lockLamp", Strip("Linked Lock Lamp", 4.25f, 1.55f, 271, .5f, .14f, .15f, green));
            foreach (int side in new[] { -1, 1 })
            {
                string key = side < 0 ? "West" : "East";
                Piece("Linked Entry " + key, side * 3.2f, 1.9f, 267, 3.6f, 3.8f, .25f, steel);
                Piece("Linked Wall " + key, side * 5, 1.9f, 288, .25f, 3.8f, 42, steel);
                var spans = new GameObject[3];
                for (int i = 0; i < spans.Length; i++)
                {
                    float z = 276 + 12 * i;
                    string id = key + " " + (i + 1);
                    Piece("Linked Island " + id, side * 3.25f, -.15f, z + 6, 3.5f, .3f, 6, floor);
                    spans[i] = Piece("Linked Span " + id, side * 3, -.14f, z, 2.9f, .28f, 6.04f, blue);
                    Sign((i + 1) + (side < 0 ? " 서" : " 동"), side * 4.62f, 1.64f, z, 1.15f, side * 68);
                    if (i == 2) continue;
                    bool pair12 = i == 0;
                    var action = pair12 ? WorkshopDevice.Action.Link12 :
                        side < 0 ? WorkshopDevice.Action.Link23 : WorkshopDevice.Action.Link13;
                    string pair = pair12 ? "1 + 2" : side < 0 ? "2 + 3" : "1 + 3";
                    Control("Link " + id, side * 4.28f, z + 6, blue, action, pair + " 교량 전환");
                    Sign(pair, side * 4.28f, 1.83f, z + 6, 1.1f, side * 60);
                }
                var serialized = new UnityEditor.SerializedObject(room);
                var row = serialized.FindProperty(side < 0 ? "west" : "east");
                row.arraySize = spans.Length;
                for (int i = 0; i < spans.Length; i++)
                    row.GetArrayElementAtIndex(i).objectReferenceValue = spans[i];
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            Set(room, "crosswalk", Piece("Linked Walk", 0, -.14f, 294, 3.04f, .28f, 2.7f, green));
            Control("Link Authorize", -3, 307.75f, amber, WorkshopDevice.Action.LinkAuthorize, "정비 통로 개방 승인");
            Sign("서쪽 승인", -3, 2, 307.75f, 1.9f);
            Set(room, "exitGate", Piece("Linked Exit Gate", 3.25f, 1.2f, 304, 3.5f, 2.4f, .2f, blue));
            Control("Link Terminal", 3, 307.75f, green, WorkshopDevice.Action.LinkExit, "연동 교량실 완료");
            Sign("동쪽 출구", 3, 2.87f, 304, 1.9f);
        }
        void AddShipping()
        {
            var shipping = new GameObject("Shipping Control").AddComponent<ShippingControl>();
            root = shipping.transform;
            Piece("Shipping Floor", 0, -.15f, 238, 10, .3f, 10, floor);
            Piece("Shipping Pit", 0, -3.6f, 252, 10, .3f, 18, steel);
            Piece("Shipping West Wall", -5, 1.9f, 250, .25f, 3.8f, 34, steel);
            Piece("Shipping East Wall", 5, 1.9f, 250, .25f, 3.8f, 34, steel);

            Piece("Shipping Landing", 0, -.15f, 264, 10, .3f, 6, floor);
            Piece("Shipping West Island", -3.2f, -.15f, 252, 3.6f, .3f, 6, floor);
            Piece("Shipping East Island", 3.2f, -.15f, 252, 3.6f, .3f, 6, floor);
            Piece("Shipping East Path", 3.75f, -.15f, 258, 2.5f, .3f, 6.04f, floor);
            Piece("Shipping Path Rail", 2.55f, .5f, 258, .1f, 1, 6, steel);
            Piece("Shipping West Stop", -3.2f, .5f, 254.95f, 3.6f, 1, .1f, steel);
            Piece("Shipping East Stop", 3.2f, .5f, 249.05f, 3.6f, 1, .1f, steel);
            Set(shipping, "bridge", Piece("Shipping Bridge", -3.75f, -.14f, 246, 2.5f, .28f, 6.04f, blue));
            Set(shipping, "gate", Piece("Shipping Personnel Gate", 3.75f, 1.2f, 255.5f, 2.5f, 2.4f, .2f, blue));
            Strip("Shipping Route", 3.72f, .014f, 258, .18f, .02f, 7.8f, green);
            Strip("Shipping Rail", 0, -.48f, 251.5f, .58f, .22f, 21, steel);
            var deck = Marker("Shipping Deck", 0, 0, 241);
            deck.SetParent(root, true);
            Piece("Shipping Carrier", 0, -.14f, 241, 2.86f, .28f, 2.8f, blue).transform.SetParent(deck, true);
            Piece("Shipping Front Beam", 0, .37f, 239.69f, 2.86f, .74f, .12f, blue).transform.SetParent(deck, true);
            Piece("Shipping Rear Beam", 0, .37f, 242.31f, 2.86f, .74f, .12f, blue).transform.SetParent(deck, true);
            Control("Ship Socket", -.62f, 241.76f, blue, WorkshopDevice.Action.ShipSocket, "셔틀 전원 소켓");
            GameObject.Find("Ship Socket").transform.SetParent(deck, true);
            GameObject.Find("Ship Socket Stand").transform.SetParent(deck, true);
            var mount = Marker("Shipping Mount", -.62f, 1.23f, 241.47f);
            mount.SetParent(deck, true);
            Set(shipping, "tray", deck);
            Set(shipping, "mount", mount);
            Set(shipping, "loading", Marker("Shipping Origin", 0, 0, 241));
            Set(shipping, "middle", Marker("Shipping Middle", 0, 0, 252));
            Set(shipping, "delivery", Marker("Shipping Destination", 0, 0, 262.6f));
            Control("Ship Bridge", -3.6f, 237.6f, blue, WorkshopDevice.Action.ShipBridge, "교량 전력 전환");
            Control("Ship Lock Power", -1.45f, 237.6f, amber, WorkshopDevice.Action.ShipLockPower, "고정 장치 전력 전환");
            Control("Ship Rail", 1.45f, 237.6f, blue, WorkshopDevice.Action.ShipRail, "선로 전력 전환");
            Control("Ship Send", 4.36f, 240, green, WorkshopDevice.Action.ShipSend, "중앙으로 발송");
            Control("Ship Recall", 4.36f, 242, blue, WorkshopDevice.Action.ShipRecall, "입구로 반송");
            Control("Ship Latch", -4.28f, 253.74f, amber, WorkshopDevice.Action.ShipLock, "교량 고정");
            Control("Ship Inspect", 4.36f, 250.32f, amber, WorkshopDevice.Action.ShipInspect, "출하 검사");
            Control("Ship Forward", 4.36f, 253.53f, green, WorkshopDevice.Action.ShipForward, "북쪽으로 출하");
            Control("Ship Collect", -2.2f, 263.35f, blue, WorkshopDevice.Action.ShipCollect, "출하 셀 회수");
            Control("Ship Terminal", 1.95f, 265.78f, green, WorkshopDevice.Action.ShipExit, "연동 교량실 열기");
            Sign("출하 제어실", 0, 3, 232.82f, 2);
            Sign("교량 3 kW", -3.6f, 1.83f, 237.6f, 1.66f);
            Sign("고정 2 kW", -1.45f, 1.83f, 237.6f, 1.66f);
            Sign("선로 4 kW", 1.45f, 1.83f, 237.6f, 1.66f);
            Sign("전력 한도 5 kW", 0, 2.47f, 238.3f, 2.3f);
            Sign("발송", 4.36f, 1.77f, 240, .92f, 55);
            Sign("반송", 4.36f, 1.77f, 242, .92f, 55);
            Sign("교량 고정", -4.28f, 1.87f, 253.74f, 1.45f, -45);
            Sign("검사", 4.36f, 1.77f, 250.32f, 1, 70);
            Sign("출하", 4.36f, 1.77f, 253.53f, 1, 55);
            Sign("셀 회수", -2.2f, 1.77f, 263.35f, 1.35f);
            Set(shipping, "bridgeLight", Lamp("Shipping Bridge Lamp", -3.6f, 237.6f));
            Set(shipping, "lockLight", Lamp("Shipping Lock Lamp", -1.45f, 237.6f));
            Set(shipping, "railLight", Lamp("Shipping Rail Lamp", 1.45f, 237.6f));
            Set(shipping, "latchLight", Lamp("Shipping Latch Lamp", -4.28f, 253.74f));
            Set(stage, "shipping", shipping);
            Set(stage, "shippingStart", Marker("Shipping Spawn", 0, .04f, 234.35f));


            GameObject Lamp(string name, float x, float z)
            {
                var light = Strip(name, x, 1.55f, z, .45f, .12f, .14f, green);
                light.transform.SetParent(root, true);
                return light;
            }
        }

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

    private static void AddScannerGallery(LogisticsRail rail, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float top = 3.4f;
        var root = rail.transform;
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var piece = Block(name, x, y, z, w, h, d, mat);
            piece.transform.SetParent(root, true);
            return piece;
        }
        void Station(string name, float x, float z, Material mat, WorkshopDevice.Action action, string text, float yaw = 0)
        {
            var device = CreateDevice(name, x, top + 1.2f, z, mat, steel, action, text, top);
            device.transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
            Label(root, floor, text, x, top + 1.85f, z, yaw, 1.75f);
        }

        // The two ramps meet separate upper landings. Only the west gallery joins them.
        Part("East Ramp Outside", 10, 3.3f, 161.5f, .25f, 6.6f, 25, steel);
        Part("East Ramp Inside", 5, 1.53f, 162.5f, .25f, 3.06f, 19, steel);
        Part("East South End", 5, 1.9f, 148.5f, .25f, 3.8f, 1, steel);
        Part("East North End", 5, 1.9f, 174.5f, .25f, 3.8f, 1, steel);
        Part("Ramp Divider", 7.5f, 3.4f, 162.5f, 5, 6.8f, .18f, steel);
        Label(root, floor, "검사교 상행", 5, 2.3f, 151, 90);
        for (int i = 0; i < 2; i++)
        {
            bool first = i == 0;
            string key = first ? "Inspection" : "Delivery";
            float z = first ? 160.5f : 164.5f;
            Part(key + " Ramp Foot", 7.5f, -.15f, first ? 151 : 173, 5, .3f, first ? 4 : 2, floor);
            Part(key + " Ramp End", 7.5f, 1.9f, first ? 149 : 174, 5, 3.8f, .2f, steel);
            var ramp = Part(key + " Ramp", 7.5f, top / 2, first ? 156 : 169, 5, .2f,
                Mathf.Sqrt(36 + top * top), blue).transform;
            ramp.rotation = Quaternion.Euler((first ? -1 : 1) * Mathf.Atan(top / 6) * Mathf.Rad2Deg, 0, 0);
            ramp.position -= ramp.up * .1f;
            Part(key + " Ramp Rail", 5, 3.55f, first ? 156 : 169, .18f, 2, 6, steel);
            Part(key + " Landing", 7.5f, top - .15f, first ? 160.75f : 164.25f, 5, .3f, 3.5f, floor);
            var span = Part(key + " High Bridge", 0, top - .14f, z, 10, .28f, 3, first ? blue : green);
            var barrier = new GameObject(key + " Stops").transform;
            barrier.SetParent(root, false);
            foreach (int side in new[] { -1, 1 })
            {
                Part(key + " Span Rail", 0, top + .48f, z + side * 1.44f, 10, .96f, .12f, steel)
                    .transform.SetParent(span.transform, true);
                Part(key + " Edge Guard", side * 5, top + .55f, z, .18f, 1.1f, 3, amber)
                    .transform.SetParent(barrier, true);
            }
            Set(rail, first ? "inspectionBridge" : "deliveryBridge", span);
            Set(rail, first ? "inspectionBarrier" : "deliveryBarrier", barrier.gameObject);
            span.SetActive(false);
        }

        Part("Scanner Gallery", -9.5f, top - .15f, 164, 9, .3f, 10, floor);
        Part("Gallery West", -14, 4.95f, 164, .22f, 3.5f, 10, steel);
        Part("Gallery South", -9.5f, 4.95f, 159, 9, 3.5f, .2f, steel);
        Part("Scanner Backboard", -9.5f, 5.4f, 169, 9, 4.2f, .2f, steel);
        Part("Gallery Mid Rail", -5, 3.95f, 162.5f, .18f, 1.1f, 1, steel);
        Part("Gallery End Rail", -5, 3.95f, 167.5f, .18f, 1.1f, 3, steel);
        Part("Inspection Landing Rail", 5, 3.95f, 162.25f, .18f, 1.1f, .5f, steel);
        Part("Delivery Landing Rail", 5, 3.95f, 162.75f, .18f, 1.1f, .5f, steel);
        Station("Logistics Call Shuttle", 9.25f, 160.5f, blue, WorkshopDevice.Action.LogisticsRecall, "검사교 호출", 90);
        Label(root, floor, "검사교", 5, 5.9f, 160.5f, -90);
        Label(root, floor, "인도교", -5, 5.9f, 164.5f, 90);
        Station("Scan Together", -12.5f, 167.6f, blue, WorkshopDevice.Action.ScanTogether, "A +1   B +1");
        Station("Scan Opposite", -10.5f, 167.6f, blue, WorkshopDevice.Action.ScanOpposite, "A +1   B -1");
        Station("Logistics Scan Control", -8.5f, 167.6f, amber, WorkshopDevice.Action.LogisticsInspect, "셀 검사");
        Station("Logistics Forward Control", -6.5f, 167.6f, green, WorkshopDevice.Action.LogisticsSend, "발송 / 반송");
        var display = Label(root, floor, "감지기", -9.5f, 7.02f, 168.78f, 0, 5.8f);
        Set(rail, "readout", display);
        for (int row = 0; row < 2; row++)
        {
            string channel = row == 0 ? "A" : "B";
            float y = row == 0 ? 6.42f : 5.85f;
            var line = Marker("Detector " + channel, -9.5f, y, 168.61f);
            line.SetParent(root, true);
            for (int i = 0; i < LogisticsRail.Positions; i++)
                Part(channel + " Track", -9.5f + (i - 2) * .72f, y, 168.77f, .63f, .45f, .08f,
                    i == (row == 0 ? LogisticsRail.TargetA : LogisticsRail.TargetB) ? amber : floor);
            var head = Part(channel + " Detector", -10.94f, y, 168.61f, .32f, .32f, .14f, blue).transform;
            head.SetParent(line, true);
            Set(rail, "head" + channel, head);
        }
    }
}
