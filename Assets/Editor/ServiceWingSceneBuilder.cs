using UnityEngine;
using static WorkshopSceneBuilder;

internal static class ServiceWingSceneBuilder
{
    internal static void AddWing(WorkshopStage stage, Transform finish, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var room = new GameObject("Wiring Service Wing").transform;
        var oldWall = GameObject.Find("Inspection End Wall").transform;
        oldWall.name = "Wiring Entry West Wall";
        oldWall.position = new Vector3(-3.15f, 1.9f, 34.2f);
        oldWall.localScale = new Vector3(3.7f, 3.8f, .25f);
        Piece("Wiring Entry East Wall", 3.15f, 1.9f, 34.2f, 3.7f, 3.8f, .25f, steel);
        Piece("Wiring Entry Header", 0, 3.13f, 34.2f, 2.6f, 1.34f, .26f, steel);
        var entry = Piece("Wiring Wing Gate", 0, 1.25f, 34.2f, 2.6f, 2.5f, .23f, steel);

        Piece("Wiring Controls Floor", 0, -.15f, 39.2f, 10, .3f, 10, floor);
        Piece("Bridge Far Landing", 0, -.15f, 54.6f, 10, .3f, 10, floor);
        Piece("Bridge Pit Bottom", 0, -3.65f, 46.9f, 10, .3f, 5.4f, steel);
        Piece("Wiring West South", -5, 1.9f, 34.6f, .25f, 3.8f, .8f, steel);
        Piece("Wiring West Pier", -5, 1.9f, 38.75f, .25f, 3.8f, 1.5f, steel);
        Piece("Wiring West North", -5, 1.9f, 51.05f, .25f, 3.8f, 17.1f, steel);
        Piece("Wiring West Header", -5, 3.2f, 41, .25f, 1.2f, 3, steel);
        Piece("Wiring East Wall", 5, 1.9f, 43.85f, .25f, 3.8f, 19.3f, steel);
        Piece("Wiring East Corner", 5, 1.9f, 58.05f, .25f, 3.8f, 3.1f, steel);
        Piece("Wiring East Panel", 5, 1.9f, 55, .25f, 3.8f, 3, steel);
        Piece("Wiring End Wall", 0, 1.9f, 59.6f, 10, 3.8f, .25f, steel);
        Piece("Service Inner Wall", 2.15f, 1.55f, 42.07f, .24f, 3.1f, 3.66f, steel);
        Piece("Service Rear Wall", 3.575f, 1.55f, 43.9f, 2.85f, 3.1f, .24f, steel);
        Piece("Service Door Header", 3.55f, 2.82f, 40.25f, 2.8f, .56f, .24f, steel);
        var door = Piece("Wiring Service Door", 3.55f, 1.27f, 40.25f, 2.8f, 2.54f, .24f, blue);
        Piece("Near West Rail", -3.12f, .58f, 44.07f, 3.76f, 1.16f, .20f, steel);
        Piece("Near East Rail", 3.12f, .58f, 44.07f, 3.76f, 1.16f, .20f, steel);
        Piece("Far West Rail", -3.12f, .58f, 49.73f, 3.76f, 1.16f, .20f, steel);
        Piece("Far East Rail", 3.12f, .58f, 49.73f, 3.76f, 1.16f, .20f, steel);

        var deck = Marker("Extending Bridge", 0, 0, 44.2f);
        deck.SetParent(room, true);
        Piece("Steel Bridge Deck", 0, -.12f, 46.9f, 2.46f, .24f, 5.44f, steel).transform.SetParent(deck, true);
        Piece("Bridge Left Rail", -1.17f, .48f, 46.9f, .12f, .96f, 5.35f, blue).transform.SetParent(deck, true);
        Piece("Bridge Right Rail", 1.17f, .48f, 46.9f, .12f, .96f, 5.35f, blue).transform.SetParent(deck, true);
        deck.localScale = new Vector3(1, 1, .04f);

        var feed = Control("Wiring Feed Socket", -1.62f, 1.27f, 37.55f, blue, WorkshopDevice.Action.WingSocket, "배선 전원 소켓");
        Control("Wiring Feed Selector", 1.62f, 1.25f, 37.55f, green, WorkshopDevice.Action.WingRoute, "점검실과 교량 전력 전환");
        Control("Wiring Bridge Relay", 3.88f, 1.25f, 42.80f, amber, WorkshopDevice.Action.WingRelay, "교량 릴레이 연결");
        Control("Wiring Bridge Catch", -2.64f, 1.26f, 51.20f, green, WorkshopDevice.Action.WingCatch, "교량 고정");
        Control("Wiring Exit Terminal", 0, 1.26f, 58.60f, green, WorkshopDevice.Action.WingExit, "화물 정비장 열기");
        var socket = Marker("Wiring Cell Mount", -1.62f, 1.27f, 37.25f);
        socket.SetParent(feed.transform, true);
        var inputLamp = Lamp("Wiring Input Live", -1.62f, 1.76f, 37.55f, green);
        var serviceLamp = Lamp("Wiring Service Live", 2.19f, 1.76f, 37.55f, amber);
        var bridgeLamp = Lamp("Wiring Bridge Live", 1.05f, 1.76f, 37.55f, blue);
        var relayLamp = Lamp("Wiring Relay Armed", 3.88f, 1.76f, 42.80f, green);
        var catchLamp = Lamp("Wiring Catch Locked", -2.64f, 1.76f, 51.20f, green);
        var serviceLine = Strip("Service Feed Trace", 3.52f, .02f, 39.45f, .28f, .03f, 2.55f, amber);
        serviceLine.transform.SetParent(serviceLamp.transform, true);
        var bridgeLine = Strip("Bridge Feed Trace", 0, .02f, 41.33f, .28f, .03f, 5.65f, blue);
        bridgeLine.transform.SetParent(bridgeLamp.transform, true);

        var wing = room.gameObject.AddComponent<ServiceWing>();
        Set(wing, "socket", socket);
        Set(wing, "serviceDoor", door);
        Set(wing, "bridge", deck);
        Set(wing, "inputLamp", inputLamp);
        Set(wing, "serviceLamp", serviceLamp);
        Set(wing, "bridgeLamp", bridgeLamp);
        Set(wing, "relayLamp", relayLamp);
        Set(wing, "catchLamp", catchLamp);
        SwingBridgeBuilder.Add(wing, floor, steel, blue, green, amber);
        Set(stage, "serviceWing", wing);
        Set(stage, "wiringGate", entry);
        Set(stage, "wiringStart", Marker("Wiring Spawn", 0, .04f, 35.25f));
        finish.name = "Wiring Finish";
        finish.position = new Vector3(0, .04f, 57.20f);

        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        GameObject Control(string name, float x, float y, float z, Material material, WorkshopDevice.Action action, string label)
        {
            var control = CreateDevice(name, x, y, z, material, steel, action, label);
            control.transform.SetParent(room, true);
            return control.gameObject;
        }

        GameObject Lamp(string name, float x, float y, float z, Material material)
        {
            var lamp = Strip(name, x, y, z, .33f, .15f, .14f, material);
            lamp.transform.SetParent(room, true);
            lamp.SetActive(false);
            return lamp;
        }
    }
}
