using UnityEngine;
using static WorkshopSceneBuilder;

internal static class LoadTestingSceneBuilder
{
    internal static void AddRoom(WorkshopStage stage, Transform finish, Material floor, Material steel, Material blue,
        Material green, Material amber)
    {
        var root = new GameObject("Final Load Testing").transform;
        var endWall = GameObject.Find("Isolation End Wall").transform;
        endWall.name = "Load Testing Entrance West";
        endWall.position = new Vector3(-3.2f, 1.9f, 121.2f);
        endWall.localScale = new Vector3(3.6f, 3.8f, .25f);
        Piece("Load Testing Entrance East", 3.2f, 1.9f, 121.2f, 3.6f, 3.8f, .25f, steel);
        Piece("Load Testing Entrance Header", 0, 3.12f, 121.2f, 2.8f, 1.36f, .25f, steel);
        var entry = Gate("Load Testing Entry", 0, 121.2f, 2.8f, steel);
        Piece("Load Testing Floor", 0, -.15f, 134.6f, 10, .3f, 27, floor);
        Piece("Load Testing West Wall", -5, 1.9f, 134.6f, .25f, 3.8f, 27, steel);
        Piece("Load Testing East Wall", 5, 1.9f, 134.6f, .25f, 3.8f, 27, steel);
        Piece("Load Testing End Wall", 0, 1.9f, 148, 10, 3.8f, .25f, steel);

        Piece("Return Passage Partition", -3.36f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Purge Bay Partition", -1.23f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Transfer Bay Partition", 1.23f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Purge Bay End", -2.28f, 1.9f, 141, 2.17f, 3.8f, .24f, steel);
        Piece("Transfer Bay End", 3.1f, 1.9f, 141, 3.8f, 3.8f, .24f, steel);
        Piece("Viewing Wall", 0, .59f, 130, 2.25f, 1.18f, .20f, steel);
        var access = Gate("Purge Access Door", -2.28f, 130, 2.13f, blue);
        var transfer = Gate("Transfer Access Door", 3.10f, 130, 3.80f, blue);
        var passage = Gate("West Return Gate", -4.19f, 130, 1.66f, amber);
        Piece("Exit Partition West", -3.22f, 1.9f, 144, 3.56f, 3.8f, .24f, steel);
        Piece("Exit Partition East", 3.22f, 1.9f, 144, 3.56f, 3.8f, .24f, steel);
        Piece("Exit Partition Header", 0, 3.12f, 144, 2.88f, 1.36f, .24f, steel);
        var exit = Gate("Load Testing Exit Gate", 0, 144, 2.88f, amber);

        Control("Load Socket", -3.5f, 125.55f, blue, WorkshopDevice.Action.LoadSocket, "Load board socket");
        Control("Load Access", -1.48f, 125.55f, blue, WorkshopDevice.Action.LoadAccess, "Toggle purge access");
        Control("Load Exhaust", .58f, 125.55f, amber, WorkshopDevice.Action.LoadExhaust, "Toggle exhaust");
        Control("Load Transfer", 2.72f, 125.55f, blue, WorkshopDevice.Action.LoadTransfer, "Toggle transfer access");
        Control("Load Purge Console", -2.29f, 138.9f, green, WorkshopDevice.Action.LoadPurge, "Verify exhaust purge");
        Control("Load Clearance Console", 3.17f, 138.9f, green, WorkshopDevice.Action.LoadClearance, "Verify transfer clearance");
        Control("Load Exit Terminal", 0, 146.75f, green, WorkshopDevice.Action.LoadExit, "Complete maintenance wing");
        var accessLamp = Lamp("Purge Access Active", -1.48f, 125.51f, 1.52f);
        var exhaustLamp = Lamp("Exhaust Active", .58f, 125.51f, 1.52f);
        var transferLamp = Lamp("Transfer Active", 2.72f, 125.51f, 1.52f);
        var returnLamp = Lamp("West Passage Released", -4.19f, 129.84f, 2.41f);
        Sign("FINAL LOAD TEST", 0, 3.01f, 121.02f, 2.7f);
        Sign($"CELL / {LoadTesting.Capacity} kW", -3.5f, 1.79f, 125.55f, 1.7f);
        Sign($"PURGE ACCESS / {LoadTesting.AccessLoad}", -1.48f, 1.79f, 125.55f, 1.96f);
        Sign($"EXHAUST / {LoadTesting.ExhaustLoad}", .58f, 1.79f, 125.55f, 1.62f);
        Sign($"TRANSFER / {LoadTesting.TransferLoad}", 2.72f, 1.79f, 125.55f, 1.76f);
        Sign("WEST PASSAGE", -4.19f, 2.71f, 129.83f, 1.57f);
        Sign("PURGE BAY", -2.28f, 2.71f, 129.83f, 1.88f);
        Sign("TRANSFER BAY", 3.10f, 2.71f, 129.83f, 2.10f);
        Sign("WING EXIT", 0, 2.89f, 143.82f, 1.80f);
        Strip("West Passage Stripe", -4.19f, .012f, 135.2f, .24f, .02f, 14.3f, green);

        var testing = root.gameObject.AddComponent<LoadTesting>();
        Set(testing, "socket", Marker("Load Socket Mount", -3.5f, 1.23f, 125.26f));
        Set(testing, "accessDoor", access);
        Set(testing, "transferDoor", transfer);
        Set(testing, "returnGate", passage);
        Set(testing, "exitGate", exit);
        Set(testing, "accessLamp", accessLamp);
        Set(testing, "exhaustLamp", exhaustLamp);
        Set(testing, "transferLamp", transferLamp);
        Set(testing, "returnLamp", returnLamp);
        Set(stage, "loadTesting", testing);
        Set(stage, "loadTestingGate", entry);
        Set(stage, "loadTestingStart", Marker("Load Testing Spawn", 0, .04f, 122.35f));
        finish.name = "Maintenance Finish";
        finish.position = new Vector3(0, .04f, 145.5f);

        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(root, true);
            return piece;
        }
        GameObject Gate(string name, float x, float z, float width, Material material) =>
            Piece(name, x, 1.25f, z, width, 2.5f, .24f, material);
        GameObject Lamp(string name, float x, float z, float y)
        {
            var lamp = Strip(name, x, y, z, .36f, .10f, .14f, green);
            lamp.transform.SetParent(root, true);
            lamp.SetActive(false);
            return lamp;
        }
        void Control(string name, float x, float z, Material material, WorkshopDevice.Action action, string label)
        {
            CreateDevice(name, x, 1.23f, z, material, steel, action, label).transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
        }
        void Sign(string text, float x, float y, float z, float width)
        {
            var plate = Strip(text + " Panel", x, y, z, width, .27f, .07f, floor);
            plate.transform.SetParent(root, true);
            var label = new GameObject(text + " Sign");
            label.transform.position = new Vector3(x, y, z - .045f);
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
