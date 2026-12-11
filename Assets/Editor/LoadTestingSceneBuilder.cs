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
        Piece("Load Testing West Wall South", -5, 1.9f, 127.60f, .25f, 3.8f, 13.0f, steel);
        Piece("Load Testing West Wall North", -5, 1.9f, 142.30f, .25f, 3.8f, 11.6f, steel);
        Piece("Return Alcove Floor", -5.88f, -.15f, 135.3f, 2.22f, .30f, 2.62f, floor);
        Piece("Return Alcove West Wall", -7, 1.9f, 135.3f, .24f, 3.8f, 2.62f, steel);
        Piece("Return Alcove South Wall", -6, 1.9f, 134.1f, 2.1f, 3.8f, .24f, steel);
        Piece("Return Alcove North Wall", -6, 1.9f, 136.5f, 2.1f, 3.8f, .24f, steel);
        Piece("Return Alcove Header", -5, 3.14f, 135.3f, .25f, 1.32f, 2.4f, steel);
        var alcoveDoor = Piece("West Test Alcove Door", -5, 1.25f, 135.3f, .22f, 2.5f, 2.4f, amber);
        Piece("Load Testing East Wall", 5, 1.9f, 134.6f, .25f, 3.8f, 27, steel);
        Piece("Load Testing End Wall", 0, 1.9f, 148, 10, 3.8f, .25f, steel);

        Piece("Return Passage Partition", -3.36f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Purge Bay Partition", -1.23f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Transfer Bay Partition", 1.23f, 1.9f, 135.5f, .24f, 3.8f, 11.2f, steel);
        Piece("Purge Bay End", -2.28f, 1.9f, 141, 2.17f, 3.8f, .24f, steel);
        Piece("Transfer Bay End West", 1.70f, 1.9f, 141, .74f, 3.8f, .24f, steel);
        Piece("Transfer Bay End East", 4.64f, 1.9f, 141, .74f, 3.8f, .24f, steel);
        Piece("Transfer Bay Rear Header", 3.17f, 3.12f, 141, 2.2f, 1.36f, .24f, steel);
        var rearTransfer = Gate("Rear Transfer Door", 3.17f, 141, 2.2f, blue);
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
        Control("Return Socket", -2.30f, 142.76f, blue, WorkshopDevice.Action.ReturnSocket, "North return socket");
        Control("Return Arm Console", 4.10f, 139.85f, amber, WorkshopDevice.Action.ReturnArm, "Arm return circuit");
        Control("Return Verify Console", -6.33f, 135.3f, green, WorkshopDevice.Action.ReturnVerify, "Verify return circuit");
        Control("Load Exit Terminal", 0, 146.75f, green, WorkshopDevice.Action.LoadExit, "Complete maintenance wing");
        var accessLamp = Lamp("Purge Access Active", -1.48f, 125.51f, 1.52f);
        var exhaustLamp = Lamp("Exhaust Active", .58f, 125.51f, 1.52f);
        var transferLamp = Lamp("Transfer Active", 2.72f, 125.51f, 1.52f);
        var returnLamp = Lamp("West Passage Released", -4.19f, 129.84f, 2.41f);
        var alcoveLamp = Strip("Return Alcove Enabled", -4.82f, 2.43f, 135.3f, .09f, .14f, .45f, green);
        alcoveLamp.transform.SetParent(root, true);
        alcoveLamp.SetActive(false);
        Sign("FINAL LOAD TEST", 0, 3.01f, 121.02f, 2.7f);
        Sign($"CELL / {LoadTesting.Capacity} kW", -3.5f, 1.79f, 125.55f, 1.7f);
        Sign($"PURGE ACCESS / {LoadTesting.AccessLoad}", -1.48f, 1.79f, 125.55f, 1.96f);
        Sign($"EXHAUST / {LoadTesting.ExhaustLoad}", .58f, 1.79f, 125.55f, 1.62f);
        Sign($"TRANSFER / {LoadTesting.TransferLoad}", 2.72f, 1.79f, 125.55f, 1.76f);
        Sign("WEST PASSAGE", -4.19f, 2.71f, 129.83f, 1.57f);
        Sign("PURGE BAY", -2.28f, 2.71f, 129.83f, 1.88f);
        Sign("TRANSFER BAY", 3.10f, 2.71f, 129.83f, 2.10f);
        Sign("WING EXIT", 0, 2.89f, 143.82f, 1.80f);
        Sign("RETURN SOCKET", -2.30f, 1.77f, 142.76f, 1.85f);
        Sign("REAR TRANSFER", 3.17f, 2.80f, 141.20f, 1.94f, 180);
        Sign("RETURN ARM", 4.10f, 1.77f, 139.85f, 1.65f, 180);
        Sign("RETURN TEST", -4.82f, 2.72f, 135.3f, 1.73f, -90);
        Strip("West Passage Stripe", -4.19f, .012f, 135.2f, .24f, .02f, 14.3f, green);
        Strip("Return Test Bay Stripe", -5.15f, .012f, 135.3f, 1.9f, .02f, .24f, green);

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
        Set(testing, "returnSocket", Marker("North Return Mount", -2.30f, 1.23f, 142.47f));
        Set(testing, "rearTransferDoor", rearTransfer);
        Set(testing, "returnAlcoveDoor", alcoveDoor);
        Set(testing, "returnAlcoveLamp", alcoveLamp);
        Set(stage, "loadTesting", testing);
        Set(stage, "loadTestingGate", entry);
        Set(stage, "loadTestingStart", Marker("Load Testing Spawn", 0, .04f, 122.35f));
        var returnStart = Marker("Return Loop Spawn", -2.30f, .04f, 141.64f);
        Set(stage, "returnLoopStart", returnStart);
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
