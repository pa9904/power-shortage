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
        Piece("Logistics End Wall", 0, 1.9f, 175, 10, 3.8f, .25f, steel);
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

        Control("Logistics Tray Control", -2.32f, 152.73f, blue, WorkshopDevice.Action.LogisticsLoad, "Load the cell");
        Control("Logistics Direct Send", -.24f, 152.73f, green, WorkshopDevice.Action.LogisticsSend, "Send to delivery");
        Control("Logistics Call Shuttle", 4.50f, 159.45f, blue, WorkshopDevice.Action.LogisticsRecall, "Call to inspection");
        Control("Logistics Scan Control", 4.50f, 160.65f, amber, WorkshopDevice.Action.LogisticsInspect, "Scan the cell");
        Control("Logistics Forward Control", 4.50f, 161.85f, green, WorkshopDevice.Action.LogisticsSend, "Send to delivery");
        Control("Logistics Release Control", -2.32f, 169.34f, green, WorkshopDevice.Action.LogisticsReceive, "Release inspected cell");
        Control("Logistics Terminal", .4f, 173.45f, green, WorkshopDevice.Action.LogisticsExit, "Complete logistics intro");
        var lamp = Strip("Inspection Accepted Lamp", -2.32f, 1.02f, 161.31f, .46f, .15f, .14f, green);
        lamp.SetActive(false);
        Sign("LOGISTICS", 0, 3.02f, 147.82f, 2.1f);
        Sign("LOADING", -2.32f, 1.77f, 152.73f, 1.12f);
        Sign("SEND", -.24f, 1.77f, 152.73f, .85f);
        Sign("CALL", 4.50f, 1.74f, 159.45f, .70f, 60);
        Sign("SCAN", 4.50f, 1.74f, 160.65f, .70f, 60);
        Sign("SEND", 4.50f, 1.74f, 161.85f, .70f, 60);
        Sign("DELIVERY", -2.32f, 1.77f, 169.34f, 1.12f);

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
        Set(stage, "logisticsFinish", Marker("Logistics Finish", .4f, .04f, 172.35f));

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
