using UnityEngine;
using static WorkshopSceneBuilder;

internal static class MaintenanceTestingSceneBuilder
{
    internal static void AddRooms(WorkshopStage stage, Material floor, Material steel, Material blue,
        Material green, Material amber)
    {
        var root = new GameObject("Maintenance Testing and Isolation").transform;
        var annexWall = GameObject.Find("Annex Back Wall");
        annexWall.name = "Testing Entrance West";
        annexWall.transform.position = new Vector3(-3.2f, 1.9f, 89);
        annexWall.transform.localScale = new Vector3(3.6f, 3.8f, .25f);
        Piece("Testing Entrance East", 3.2f, 1.9f, 89, 3.6f, 3.8f, .25f, steel);
        Piece("Testing Entrance Header", 0, 3.12f, 89, 2.8f, 1.36f, .25f, steel);
        var entry = Gate("Testing Entry Gate", 0, 89, 2.8f, steel);

        Piece("Circuit Testing Floor", 0, -.15f, 96.95f, 10, .3f, 16.1f, floor);
        Piece("Isolation South", 0, -.15f, 107.5f, 10, .3f, 5, floor);
        Piece("Isolation North", 0, -.15f, 117.6f, 10, .3f, 7.2f, floor);
        Piece("Isolation Chamber", 1.45f, -.15f, 112, 7.1f, .3f, 4, floor);
        Piece("Isolation Pit", -3.55f, -3.6f, 112, 2.9f, .3f, 4, steel);
        Piece("Testing West Wall", -5, 1.9f, 102.75f, .25f, 3.8f, 27.5f, steel);
        Piece("Testing East Wall", 5, 1.9f, 91, .25f, 3.8f, 4, steel);
        Piece("Testing East Pier", 5, 1.9f, 97.75f, .25f, 3.8f, 3.5f, steel);
        Piece("Isolation South Wall", 0, 1.9f, 106.5f, 10, 3.8f, .16f, steel);
        Piece("Isolation East Wall", 5, 1.9f, 109.5f, .25f, 3.8f, 14, steel);
        foreach (int side in new[] { -1, 1 })
        {
            Piece("Ramp Corner", side * 5, 1.9f, 120.35f, .25f, 3.8f, 1.7f, steel);
            Piece("Ramp Header", side * 5, 3.2f, 118, .25f, 1.2f, 3, steel);
        }
        Piece("Relay Exit Header", 5, 3.2f, 101, .25f, 1.2f, 3, steel);
        Piece("Isolation End Wall", 0, 1.9f, 121.2f, 10, 3.8f, .25f, steel);
        Piece("West Reference Partition", -1.35f, 1.9f, 101.45f, .24f, 3.8f, 7.1f, steel);
        Piece("East Load Partition", 1.35f, 1.9f, 101.45f, .24f, 3.8f, 7.1f, steel);
        var west = Gate("West Reference Door", -3.18f, 98, 3.4f, blue);
        var east = Gate("East Load Door", 3.18f, 98, 3.4f, blue);
        Piece("West Bay End", -3.2f, 1.9f, 105, 3.6f, 3.8f, .24f, steel);
        Piece("East Bay End", 3.2f, 1.9f, 105, 3.6f, 3.8f, .24f, steel);
        var clearance = Gate("Clearance Door", 0, 105, 2.6f, amber);

        Control("Test Feed Socket", -.95f, 1.23f, 93, blue, WorkshopDevice.Action.TestFeed, "시험반 소켓");
        Control("Test Feed Selector", .95f, 1.23f, 93, amber, WorkshopDevice.Action.TestSelect, "서쪽과 동쪽 전력 전환");
        Control("West Reference Tester", -3.25f, 1.23f, 103.55f, green, WorkshopDevice.Action.TestWest, "기준값 기록");
        Control("East Load Tester", 3.25f, 1.23f, 103.55f, green, WorkshopDevice.Action.TestEast, "부하 시험");
        Control("Test Clearance Desk", .84f, 1.23f, 106.0f, green, WorkshopDevice.Action.TestExit, "격리 반출실 진입");
        var westLamp = Strip("Reference Logged", -3.18f, 2.82f, 97.81f, .46f, .18f, .10f, green);
        var eastLamp = Strip("Load Logged", 3.18f, 2.82f, 97.81f, .46f, .18f, .10f, green);
        Sign("회로 시험실", 0, 3.02f, 88.82f, 2.65f);
        Sign("서쪽 기준 시험", -3.18f, 3.10f, 97.8f, 2.25f);
        Sign("동쪽 부하 시험", 3.18f, 3.10f, 97.8f, 2.1f);
        Sign("통과 승인", 0, 2.80f, 104.81f, 1.55f);
        Strip("West Test Lane", -3.18f, .012f, 97, .24f, .02f, 1.45f, blue);
        Strip("East Test Lane", 3.18f, .012f, 97, .24f, .02f, 1.45f, blue);

        Piece("Airlock West Partition", -2.1f, 1.9f, 112, .24f, 3.8f, 6.24f, steel);
        Piece("Airlock East Fill", 3.55f, 1.9f, 112, 2.9f, 3.8f, 6.24f, steel);
        var inner = Gate("Airlock Entry Door", 0, 109, 4.1f, blue);
        var outer = Gate("Airlock Exit Door", 0, 115, 4.1f, blue);
        var southBypass = Gate("Isolation Bypass South", -3.55f, 109, 2.9f, amber);
        var northBypass = Gate("Isolation Bypass North", -3.55f, 115, 2.9f, amber);
        Control("Airlock Cell Socket", -1.12f, 1.23f, 112.03f, blue, WorkshopDevice.Action.IsolationSocket, "에어록 소켓");
        Control("Airlock Cycle Control", 1.12f, 1.23f, 112.03f, amber, WorkshopDevice.Action.IsolationCycle, "에어록 전환");
        Control("Isolation Bypass Release", -4.53f, 1.23f, 114.46f, amber,
            WorkshopDevice.Action.IsolationRelease, "하층 발판 고정");
        Control("Maintenance Exit Terminal", 1.65f, 1.23f, 119.92f, green,
            WorkshopDevice.Action.MaintenanceExit, "부하 검수실 열기");
        Sign("격리 에어록", 0, 2.80f, 108.8f, 2.65f);
        Sign("정비 우회로", -3.55f, 2.80f, 108.8f, 2.35f);
        Sign("발판 고정", -4.15f, 1.95f, 114.46f, 1.5f);
        Sign("부하 검수실", 1.65f, 1.77f, 119.92f, 1.45f);
        Strip("Bypass Entry Line", -3.55f, .012f, 108.55f, .28f, .02f, 2.9f, amber);
        Strip("Bypass Exit Line", -3.55f, .012f, 116, .28f, .02f, 4, amber);

        var testing = root.gameObject.AddComponent<MaintenanceTesting>();
        Set(testing, "testSocket", Marker("Test Feed Mount", -.95f, 1.23f, 92.72f));
        Set(testing, "westDoor", west);
        Set(testing, "eastDoor", east);
        Set(testing, "westLamp", westLamp);
        Set(testing, "eastLamp", eastLamp);
        Set(testing, "clearanceDoor", clearance);
        Set(testing, "isolationSocket", Marker("Airlock Cell Mount", -1.12f, 1.23f, 111.75f));
        Set(testing, "innerDoor", inner);
        Set(testing, "outerDoor", outer);
        BypassDeckBuilder.Add(testing, southBypass, northBypass, floor, steel, blue, green, amber);

        CircuitRelayBuilder.Add(testing, floor, steel, blue, green);
        Set(stage, "maintenanceTesting", testing);
        Set(stage, "testingGate", entry);
        Set(stage, "testingStart", Marker("Circuit Testing Spawn", 0, .04f, 90.6f));
        Set(stage, "isolationStart", Marker("Isolation Spawn", 0, .04f, 107.12f));

        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(root, true);
            return piece;
        }
        GameObject Gate(string name, float x, float z, float width, Material material) =>
            Piece(name, x, 1.25f, z, width, 2.5f, .24f, material);
        void Control(string name, float x, float y, float z, Material material, WorkshopDevice.Action action, string label)
        {
            CreateDevice(name, x, y, z, material, steel, action, label).transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
        }
        void Sign(string text, float x, float y, float z, float width)
        {
            var plate = Strip(text + " Panel", x, y, z, width, .29f, .07f, floor);
            plate.transform.SetParent(root, true);
            var label = new GameObject(text + " Sign");
            label.transform.position = new Vector3(x, y, z - .045f);
            label.transform.SetParent(root, true);
            var mesh = label.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.fontSize = 48;
            mesh.characterSize = .024f;
            Set(label.AddComponent<WorkshopSign>(), "shader", Shader.Find("Unlit/Transparent"));
        }
    }
}
