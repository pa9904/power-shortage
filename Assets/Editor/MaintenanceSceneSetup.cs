using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MaintenanceSceneSetup
{
    private const string ScenePath = "Assets/Scenes/MaintenanceDemo.unity";

    [MenuItem("Tools/Power Shortage/Create Maintenance Demo")]
    private static void CreateFromMenu()
    {
        if (File.Exists(ScenePath))
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            EditorGUIUtility.PingObject(Selection.activeObject);
            return;
        }

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Create();
        }
    }

    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.Refresh();
        var concrete = CreateMaterial("Concrete", new Color(0.31f, 0.34f, 0.37f));
        var steel = CreateMaterial("Steel", new Color(0.18f, 0.22f, 0.25f));
        var amber = CreateMaterial("CellAmber", new Color(1f, 0.69f, 0.12f));
        var socketBlue = CreateMaterial("SocketBlue", new Color(0.14f, 0.59f, 0.87f));
        var manualGreen = CreateMaterial("ManualGreen", new Color(0.24f, 0.8f, 0.37f));
        var coolant = CreateMaterial("Coolant", new Color(0.08f, 0.58f, 0.67f));

        Box("Floor", new Vector3(0, -0.15f, 0), new Vector3(8, 0.3f, 14), concrete);
        Box("Left Wall", new Vector3(-4, 1.6f, 0), new Vector3(0.3f, 3.2f, 14), steel);
        Box("Right Wall", new Vector3(4, 1.6f, 0), new Vector3(0.3f, 3.2f, 14), steel);
        Box("Back Wall", new Vector3(0, 1.6f, -7), new Vector3(8, 3.2f, 0.3f), steel);
        var shutterExit = AddInspectionPassage(concrete, steel, manualGreen);
        var liftExit = AddLiftRoom(shutterExit, concrete, steel, amber, socketBlue, manualGreen);
        AddLogisticsRoom(liftExit, concrete, steel, socketBlue, manualGreen);
        ConfigureMaintenanceReturn(concrete, steel);
        AddConveyorRoom(concrete, steel, amber, socketBlue, manualGreen);
        ConfigureReceivingDispatch(concrete, steel, socketBlue, manualGreen);
        AddCoolingRoom(concrete, steel, amber, socketBlue, manualGreen, coolant);
        AddCentralRoom(concrete, steel, amber, socketBlue, manualGreen);
        AddEmergencyRoom(concrete, steel, amber, socketBlue, manualGreen);
        Box("Right Partition", new Vector3(2.56f, 1.6f, 3.5f), new Vector3(2.88f, 3.2f, 0.3f), concrete);
        Box("Cell Pedestal", new Vector3(-1.2f, 0.55f, -2), new Vector3(0.7f, 1.1f, 0.7f), steel);

        var cellBody = Box("Power Cell", new Vector3(-1.2f, 1.3f, -2), Vector3.one * 0.4f, amber);
        // Keep attachment anchors at scale one and scale the mesh through its child.
        var cell = new GameObject("Cell");
        cell.transform.position = cellBody.transform.position;
        cellBody.transform.SetParent(cell.transform, true);
        Object.DestroyImmediate(cellBody.GetComponent<Collider>());
        cell.AddComponent<BoxCollider>().size = Vector3.one * 0.4f;
        cell.AddComponent<PowerCell>();

        var door = new GameObject("Door").AddComponent<SlidingDoor>();
        var panel = Box("Panel", new Vector3(0, 1.2f, 3.5f), new Vector3(2.24f, 2.4f, 0.35f), steel);
        panel.transform.SetParent(door.transform, true);
        Assign(door, "panel", panel.transform);

        var socket = new GameObject("Socket").AddComponent<PowerSocket>();
        socket.transform.position = new Vector3(1.2f, 1.3f, 0);
        var housing = Box("Housing", socket.transform.position, new Vector3(0.85f, 0.64f, 0.32f), socketBlue);
        housing.transform.SetParent(socket.transform, true);
        Box("Socket Pedestal", new Vector3(1.2f, 0.49f, 0), new Vector3(0.4f, 0.98f, 0.32f), steel);
        Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.32f)));
        Assign(socket, "door", door);

        var player = new GameObject("Player");
        player.transform.position = new Vector3(0, 0.02f, -4);
        var controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.height = 1.8f;
        controller.radius = 0.3f;
        var camera = Child(player.transform, "Camera", new Vector3(0, 1.58f, 0)).gameObject.AddComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        camera.gameObject.tag = "MainCamera";
        var hand = Child(camera.transform, "Hand", new Vector3(0.35f, -0.29f, 0.68f));
        var walk = player.AddComponent<PrototypeWalk>();
        Assign(walk, "view", camera);
        var interaction = player.AddComponent<PlayerInteraction>();
        Assign(interaction, "view", camera);
        Assign(interaction, "hand", hand);
        AddPuzzleReset(player, cell.GetComponent<PowerCell>(), hand);
        AddConveyorCheckpoint(player);
        AddCoolingCheckpoint(player);
        AddCentralCheckpoint(player);
        AddEscapeCheckpoint(player);
        player.AddComponent<MaintenanceCheckpointSession>();

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -25, 0);
        light.intensity = 1.2f;
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        StageTwoSceneSetup.Create();
        StageThreeSceneSetup.Create();
        EditorSceneManager.OpenScene(ScenePath);
        AssetDatabase.SaveAssets();
    }

    internal static void AddConveyorCheckpoint(GameObject player)
    {
        Transform entryPoints = GameObject.Find("Puzzle Entry Points").transform;
        Transform receiving = entryPoints.Find("receiving bay");
        if (receiving == null)
        {
            receiving = Child(entryPoints, "receiving bay", new Vector3(0, 3.22f, 30.65f));
        }
        Transform cooling = Child(entryPoints, "cooling entrance", new Vector3(0, 3.22f, 46.65f));
        AppendStage(player, receiving, cooling, "Conveyor Socket", "Conveyor Exit");
    }

    internal static void AddCoolingCheckpoint(GameObject player)
    {
        Transform entryPoints = GameObject.Find("Puzzle Entry Points").transform;
        Transform cooling = entryPoints.Find("cooling entrance");
        Transform central = Child(entryPoints, "central entrance", new Vector3(0, 0.02f, 64.35f));
        AppendStage(player, cooling, central, "Pump Socket", "Cooling Exit Panel");
    }

    internal static void AddCentralCheckpoint(GameObject player)
    {
        var entries = GameObject.Find("Puzzle Entry Points").transform;
        var finish = Child(entries, "emergency exit entrance", new Vector3(0, 0.02f, 83.7f));
        AppendStage(player, entries.Find("central entrance"), finish, "Central Door Socket", "Central Exit Panel");
        Assign(player.GetComponent<MaintenanceReset>(), "centralLift", GameObject.Find("Central Lift Button").GetComponent<MaintenanceLift>());
    }

    internal static void AddEscapeCheckpoint(GameObject player)
    {
        var entries = GameObject.Find("Puzzle Entry Points").transform;
        var surface = Child(entries, "surface arrival", new Vector3(0, 4.42f, 98.8f));
        AppendStage(player, entries.Find("emergency exit entrance"), surface, "Emergency Lift Socket", "Surface Exit Terminal");
        Assign(player.GetComponent<MaintenanceReset>(), "emergencyLift", GameObject.Find("Emergency Lift Button").GetComponent<MaintenanceLift>());
    }

    private static void AppendStage(GameObject player, Transform entry, Transform finish, string socket, string exit)
    {
        var reset = player.GetComponent<MaintenanceReset>();
        var serialized = new SerializedObject(reset);
        var stages = serialized.FindProperty("stages");
        int index = stages.arraySize;
        stages.arraySize++;
        SetStage(stages.GetArrayElementAtIndex(index), entry, socket, exit);
        serialized.FindProperty("completionEntry").objectReferenceValue = finish;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void AddPuzzleReset(GameObject player, PowerCell cell, Transform hand)
    {
        var entries = new GameObject("Puzzle Entry Points").transform;
        var stageData = new[]
        {
            (Name: "shutter entrance", Position: player.transform.position, Socket: "Socket", Exit: "Exit Panel"),
            (Name: "lift entrance", Position: new Vector3(0, 0.02f, 8f), Socket: "Lift Socket", Exit: "Upper Exit Panel"),
            (Name: "logistics entrance", Position: new Vector3(0, 3.22f, 18.65f), Socket: "Logistics Socket", Exit: "Logistics Exit Panel")
        };

        var reset = player.AddComponent<MaintenanceReset>();
        Assign(reset, "cell", cell);
        Assign(reset, "hand", hand);
        Assign(reset, "lift", GameObject.Find("Lift Control").GetComponent<MaintenanceLift>());
        var serialized = new SerializedObject(reset);
        var stages = serialized.FindProperty("stages");
        stages.arraySize = stageData.Length;
        for (int i = 0; i < stageData.Length; i++)
        {
            var data = stageData[i];
            var stage = stages.GetArrayElementAtIndex(i);
            SetStage(stage, Child(entries, data.Name, data.Position), data.Socket, data.Exit);
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetStage(SerializedProperty stage, Transform entry, string socketName, string exitName)
    {
        stage.FindPropertyRelative("entry").objectReferenceValue = entry;
        stage.FindPropertyRelative("socket").objectReferenceValue = GameObject.Find(socketName).GetComponent<PowerSocket>();
        stage.FindPropertyRelative("exit").objectReferenceValue = GameObject.Find(exitName).GetComponent<MaintenanceExit>();
    }

    private static MaintenanceExit AddInspectionPassage(Material concrete, Material steel, Material manualGreen)
    {
        Box("Outer Partition", new Vector3(-3.675f, 1.6f, 3.5f), new Vector3(0.65f, 3.2f, 0.3f), concrete);
        Box("Center Partition", new Vector3(-1.535f, 1.6f, 3.5f), new Vector3(0.83f, 3.2f, 0.3f), concrete);
        Box("Inspection Header", new Vector3(-2.65f, 2.8f, 3.5f), new Vector3(1.4f, 0.8f, 0.3f), concrete);

        var gate = Box("Inspection Gate", new Vector3(-2.65f, 1.2f, 3.5f), new Vector3(1.4f, 2.4f, 0.3f), steel);
        var latch = AddLatch("Inspection Latch", new Vector3(-2.12f, 1.27f, 3.82f), gate, steel, manualGreen);
        var exit = Box("Exit Panel", new Vector3(1.55f, 1.35f, 6.77f), new Vector3(0.62f, 0.47f, 0.16f), manualGreen);
        var check = exit.AddComponent<MaintenanceExit>();
        Assign(check, "inspectionLatch", latch);
        return check;
    }

    private static MaintenanceExit AddLiftRoom(MaintenanceExit shutterExit, Material concrete, Material steel,
        Material amber, Material socketBlue, Material manualGreen)
    {
        var bay = new GameObject("Lift Bay").transform;
        GameObject Structure(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(bay, true);
            return piece;
        }

        Structure("Lift Entrance Left", new Vector3(-2.56f, 1.6f, 7), new Vector3(2.88f, 3.2f, 0.3f), steel);
        Structure("Lift Entrance Right", new Vector3(2.56f, 1.6f, 7), new Vector3(2.88f, 3.2f, 0.3f), steel);
        Structure("Lift Entrance Header", new Vector3(0, 2.8f, 7), new Vector3(2.24f, 0.8f, 0.3f), steel);
        var entranceGate = Structure("Lift Entrance Gate", new Vector3(0, 1.2f, 7),
            new Vector3(2.24f, 2.4f, 0.28f), concrete);
        Assign(shutterExit, "onwardGate", entranceGate);
        AssignText(shutterExit, "completedMessage", "Shutter puzzle complete. Take the cell to the lift.");

        Structure("Lift Pit Floor", new Vector3(0, -0.38f, 12), new Vector3(2.4f, 0.3f, 2.75f), concrete);
        Structure("Lower Entrance Floor", new Vector3(0, -0.15f, 8.8125f), new Vector3(8, 0.3f, 3.625f), concrete);
        Structure("Lower West Floor", new Vector3(-2.6f, -0.15f, 12), new Vector3(2.8f, 0.3f, 2.75f), concrete);
        Structure("Lower East Floor", new Vector3(2.6f, -0.15f, 12), new Vector3(2.8f, 0.3f, 2.75f), concrete);
        Structure("Lower Back Floor", new Vector3(0, -0.15f, 15.6875f), new Vector3(8, 0.3f, 4.625f), concrete);
        Structure("West Bay Wall", new Vector3(-4, 3, 12.5f), new Vector3(0.3f, 6, 11), steel);
        Structure("East Bay Wall", new Vector3(4, 3, 12.5f), new Vector3(0.3f, 6, 11), steel);
        Structure("Upper Landing", new Vector3(0, 3.05f, 15.6875f), new Vector3(8, 0.3f, 4.625f), concrete);
        Structure("Upper West Guard", new Vector3(-2.6f, 3.75f, 13.43f), new Vector3(2.8f, 1.1f, 0.12f), steel);
        Structure("Upper East Guard", new Vector3(1.51f, 3.75f, 13.43f), new Vector3(0.62f, 1.1f, 0.12f), steel);

        var platform = Child(bay, "Lift Platform", new Vector3(0, 0, 12));
        var upperStop = Child(bay, "Upper Stop", new Vector3(0, 3.2f, 12));
        GameObject Fixture(string name, Vector3 offset, Vector3 size, Material material)
        {
            var piece = Box(name, platform.position + offset, size, material);
            piece.transform.SetParent(platform, true);
            return piece;
        }

        var deck = Fixture("Deck", new Vector3(0, -0.15f, 0), new Vector3(2.4f, 0.3f, 2.75f), steel);
        Fixture("West Lift Rail", new Vector3(-1.16f, 0.6f, 0), new Vector3(0.08f, 1.2f, 2.75f), concrete);
        Fixture("East Lift Rail", new Vector3(1.16f, 0.6f, 0), new Vector3(0.08f, 1.2f, 2.75f), concrete);
        var boardingGate = Fixture("Lift Boarding Gate", new Vector3(0, 0.6f, -1.32f),
            new Vector3(2.4f, 1.2f, 0.1f), concrete);
        boardingGate.SetActive(false);
        var liftSocket = Child(platform, "Lift Socket", new Vector3(-0.9f, 1.18f, 0.36f)).gameObject.AddComponent<PowerSocket>();
        var housing = Fixture("Lift Socket Housing", liftSocket.transform.localPosition,
            new Vector3(0.42f, 0.46f, 0.30f), socketBlue);
        housing.transform.SetParent(liftSocket.transform, true);
        Fixture("Lift Socket Post", new Vector3(-0.9f, 0.49f, 0.36f), new Vector3(0.16f, 0.98f, 0.16f), steel);
        Assign(liftSocket, "mount", Child(liftSocket.transform, "Mount", new Vector3(0, 0, -0.29f)));
        var control = Fixture("Lift Control", new Vector3(0.96f, 1.12f, 0.35f), new Vector3(0.36f, 0.33f, 0.28f), amber);
        Fixture("Lift Control Post", new Vector3(0.96f, 0.49f, 0.35f), new Vector3(0.14f, 0.98f, 0.14f), steel);
        var lift = control.AddComponent<MaintenanceLift>();
        Assign(lift, "deck", deck.GetComponent<BoxCollider>());
        Assign(lift, "platform", platform);
        Assign(lift, "upperStop", upperStop);
        Assign(lift, "socket", liftSocket);
        Assign(lift, "boardingGate", boardingGate);

        Structure("Stair Divider", new Vector3(1.75f, 2.7f, 11.0625f), new Vector3(0.24f, 5.4f, 4.975f), steel);
        const int stepCount = 16;
        for (int step = 0; step < stepCount; step++)
        {
            float stepHeight = (step + 1) * 0.20f;
            Structure($"Emergency Step {step + 1:00}", new Vector3(2.86f, stepHeight / 2f - 0.1f, 8.725f + step * 0.30f),
                new Vector3(1.98f, stepHeight + 0.20f, 0.30f), concrete);
        }

        var stairGate = Structure("Emergency Stair Gate", new Vector3(2.86f, 4.2f, 13.42f),
            new Vector3(1.98f, 2f, 0.12f), steel);
        var stairLatch = AddLatch("Emergency Stair Latch", new Vector3(3.68f, 4.47f, 13.7f), stairGate, steel, manualGreen);
        stairLatch.transform.SetParent(bay, true);
        AssignText(stairLatch, "openedMessage", "Emergency stairs open. Reach the upper panel with the cell.");
        var upperExit = Structure("Upper Exit Panel", new Vector3(-1f, 4.55f, 17.77f),
            new Vector3(0.62f, 0.47f, 0.16f), manualGreen).AddComponent<MaintenanceExit>();
        Assign(upperExit, "inspectionLatch", stairLatch);
        return upperExit;
    }

    internal static void AddLogisticsRoom(MaintenanceExit liftExit, Material concrete, Material steel,
        Material socketBlue, Material manualGreen)
    {
        var room = new GameObject("Logistics Approach").transform;
        GameObject Structure(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        Structure("Lift Back Wall Lower Left", new Vector3(-3.675f, 1.6f, 18), new Vector3(0.65f, 3.2f, 0.3f), steel);
        Structure("Lift Back Wall Lower Right", new Vector3(1.025f, 1.6f, 18), new Vector3(5.95f, 3.2f, 0.3f), steel);
        Structure("Return Corridor Header", new Vector3(-2.65f, 2.8f, 18), new Vector3(1.4f, 0.8f, 0.3f), steel);

        GameObject UpperPartition(string label, float z)
        {
            Structure($"{label} Left", new Vector3(-2.56f, 4.8f, z), new Vector3(2.88f, 3.2f, 0.3f), steel);
            Structure($"{label} Right", new Vector3(2.56f, 4.8f, z), new Vector3(2.88f, 3.2f, 0.3f), steel);
            Structure($"{label} Header", new Vector3(0, 6f, z), new Vector3(2.24f, 0.8f, 0.3f), steel);
            return Structure(label, new Vector3(0, 4.4f, z), new Vector3(2.24f, 2.4f, 0.28f), concrete);
        }

        var upperGate = UpperPartition("Logistics Approach Gate", 18f);
        Assign(liftExit, "onwardGate", upperGate);
        AssignText(liftExit, "completedMessage", "Lift puzzle complete. Bring the cell to the logistics door.");

        Structure("Logistics Upper Floor", new Vector3(0, 3.05f, 25.5f), new Vector3(8, 0.3f, 15), concrete);
        Structure("Logistics East Wall", new Vector3(4, 4.8f, 25.5f), new Vector3(0.3f, 3.2f, 15), steel);
        Structure("Logistics West Wall South", new Vector3(-4, 4.8f, 21.5f), new Vector3(0.3f, 3.2f, 7), steel);
        Structure("Logistics West Wall North", new Vector3(-4, 4.8f, 30f), new Vector3(0.3f, 3.2f, 6), steel);
        Structure("Return Landing Header", new Vector3(-4, 6f, 26f), new Vector3(0.3f, 0.8f, 2), steel);

        var poweredPanel = UpperPartition("Logistics Powered Door", 22.2f);
        var poweredDoor = Child(room, "Logistics Door Control", Vector3.zero).gameObject.AddComponent<SlidingDoor>();
        poweredPanel.transform.SetParent(poweredDoor.transform, true);
        Assign(poweredDoor, "panel", poweredPanel.transform);
        var socket = Child(room, "Logistics Socket", new Vector3(1.55f, 4.48f, 19.25f)).gameObject.AddComponent<PowerSocket>();
        var housing = Structure("Logistics Socket Housing", socket.transform.position, new Vector3(0.76f, 0.58f, 0.32f), socketBlue);
        housing.transform.SetParent(socket.transform, true);
        Structure("Logistics Socket Post", new Vector3(1.55f, 3.73f, 19.25f), new Vector3(0.32f, 1.06f, 0.32f), steel);
        Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.33f)));
        Assign(socket, "door", poweredDoor);

        Structure("Return Corridor Floor", new Vector3(-4.075f, -0.15f, 19f), new Vector3(4.25f, 0.3f, 2), concrete);
        Structure("Return Corridor South", new Vector3(-5.1f, 1.6f, 18f), new Vector3(2.2f, 3.2f, 0.3f), steel);
        Structure("Return Corridor East", new Vector3(-1.95f, 1.6f, 19f), new Vector3(0.12f, 3.2f, 2), steel);
        Structure("Return Corridor Turn", new Vector3(-3.1f, 1.6f, 20f), new Vector3(2.3f, 3.2f, 0.16f), steel);
        Structure("Stairwell West Wall", new Vector3(-6.2f, 3f, 22.575f), new Vector3(0.3f, 6, 9.15f), steel);
        Structure("Stairwell East Wall", new Vector3(-4.12f, 1.6f, 22.4f), new Vector3(0.24f, 3.2f, 4.8f), steel);
        Structure("Return Upper Landing", new Vector3(-5.1f, 3.05f, 25.9f), new Vector3(2.2f, 0.3f, 2.2f), concrete);
        Structure("Return Landing Back Wall", new Vector3(-5.1f, 4.8f, 27f), new Vector3(2.2f, 3.2f, 0.3f), steel);

        for (int step = 0; step < 16; step++)
        {
            float height = (step + 1) * 0.20f;
            Structure($"Return Step {step + 1:00}", new Vector3(-5.15f, height / 2f - 0.1f, 20.15f + step * 0.30f),
                new Vector3(1.9f, height + 0.20f, 0.30f), concrete);
        }

        var returnGate = Structure("Logistics Return Gate", new Vector3(-4f, 4.4f, 26f), new Vector3(0.22f, 2.4f, 2), concrete);
        var returnLatch = AddLatch("Logistics Return Latch", new Vector3(-3.7f, 4.48f, 25.28f), returnGate, steel, manualGreen);
        returnLatch.transform.SetParent(room, true);
        returnLatch.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        AssignText(returnLatch, "openedMessage", "Return stairs open. Go back for the cell, then come up through the lower lift bay.");

        var receivingGate = UpperPartition("Logistics Receiving Gate", 29.4f);
        var exit = Structure("Logistics Exit Panel", new Vector3(1.55f, 4.55f, 29.18f),
            new Vector3(0.62f, 0.47f, 0.16f), manualGreen).AddComponent<MaintenanceExit>();
        Assign(exit, "inspectionLatch", returnLatch);
        Assign(exit, "onwardGate", receivingGate);
        AssignText(exit, "completedMessage", "Maintenance complete. You reached logistics with the cell.");
        AddLowerReturnCatch(exit, returnLatch, steel, manualGreen);
        Structure("Receiving Crate Left", new Vector3(-2.2f, 3.75f, 31.65f), new Vector3(1.3f, 1.1f, 1.2f), concrete);
        Structure("Receiving Crate Right", new Vector3(2.45f, 3.65f, 31.8f), new Vector3(1.5f, 0.9f, 1.4f), concrete);
    }

    internal static void AddLowerReturnCatch(MaintenanceExit exit, ManualLatch upperLatch, Material steel, Material green)
    {
        var room = exit.transform.parent;
        var gate = Box("Lower Return Gate", new Vector3(-5.15f, 1.2f, 20.08f),
            new Vector3(2f, 2.4f, 0.24f), steel);
        gate.transform.SetParent(room, true);
        var catchLatch = AddLatch("Lower Return Catch", new Vector3(-5.75f, 1.52f, 20.47f), gate, steel, green);
        catchLatch.transform.SetParent(room, true);
        Assign(exit, "accessLatch", catchLatch);
        AssignText(upperLatch, "openedMessage", "Upper hatch open. Check the other end of these stairs.");
        AssignText(catchLatch, "openedMessage", "Lower catch released. You can now return with the cell.");
    }

    internal static void ConfigureMaintenanceReturn(Material concrete, Material steel)
    {
        var bay = GameObject.Find("Lift Bay").transform;
        var room = GameObject.Find("Logistics Approach").transform;
        var lift = bay.Find("Lift Platform/Lift Control").GetComponent<MaintenanceLift>();
        var terminal = bay.Find("Upper Exit Panel").GetComponent<MaintenanceExit>();
        Assign(terminal, "requiredParkedLift", lift);
        AssignText(terminal, "incompleteMessage", "Open the emergency stairs, park the lift below, and bring the cell up the stairs.");
        AssignText(bay.Find("Emergency Stair Latch").GetComponent<ManualLatch>(), "openedMessage",
            "Emergency stairs open. Park the lift below, recover the cell, then take these stairs.");

        Resize(bay.Find("West Bay Wall"), new Vector3(-4, 3, 14.2f), new Vector3(.3f, 6f, 7.6f));
        Add("West Bay Wall South", bay, new Vector3(-4, 3, 7.65f), new Vector3(.3f, 6f, 1.3f), steel);
        Add("Service Hatch Header", bay, new Vector3(-4, 4.24f, 9.35f), new Vector3(.3f, 3.52f, 2.1f), steel);
        Resize(room.Find("Return Corridor South"), new Vector3(-3.92f, 1.6f, 19f), new Vector3(.24f, 3.2f, 2.1f));
        Add("Old Return Bulkhead", room, new Vector3(-2.65f, 1.2f, 18), new Vector3(1.4f, 2.4f, .28f), steel);
        Add("West Service Floor", room, new Vector3(-5.1f, -.15f, 13.15f), new Vector3(2.2f, .3f, 10.3f), concrete);
        Add("West Service Wall", room, new Vector3(-6.2f, 1.6f, 13.15f), new Vector3(.3f, 3.2f, 10.3f), steel);
        Add("West Service End", room, new Vector3(-5.1f, 1.6f, 8), new Vector3(2.2f, 3.2f, .26f), steel);
        var serviceSign = PuzzleSceneControls.Sign(bay, concrete, "WEST RETURN", new Vector3(-3.79f, 2.25f, 9.35f),
            2f, doubleSided: true);
        serviceSign.Rotate(0, 90, 0);
        PuzzleSceneControls.Sign(bay, concrete, "EMERGENCY STAIRS", new Vector3(2.86f, 2.35f, 8.45f), 2f);
        PuzzleSceneControls.Sign(bay, concrete, "PARK LIFT BELOW", new Vector3(-1f, 5.12f, 17.78f), 2.1f);
        PuzzleSceneControls.Sign(room, concrete, "WEST RETURN", new Vector3(-3.81f, 5.35f, 25.97f), 2f,
            doubleSided: true).Rotate(0, 90, 0);
        AssignText(room.Find("Logistics Return Latch").GetComponent<ManualLatch>(), "openedMessage",
            "West return open. Release its lower catch and follow the passage back to the lift entrance.");
        AssignText(room.Find("Lower Return Catch").GetComponent<ManualLatch>(), "openedMessage",
            "Return passage open. Follow it to the lift entrance, then use the emergency stairs to get back to the socket.");

        static void Resize(Transform block, Vector3 position, Vector3 size)
        {
            block.position = position;
            block.localScale = size;
        }

        static void Add(string name, Transform parent, Vector3 position, Vector3 size, Material material) =>
            Box(name, position, size, material).transform.SetParent(parent, true);
    }

    internal static void AddConveyorRoom(Material concrete, Material steel, Material amber, Material socketBlue,
        Material manualGreen)
    {
        var room = new GameObject("Logistics Conveyor Room").transform;
        GameObject Structure(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        void BuildPartition(string name, float z)
        {
            Structure($"{name} Left", new Vector3(-2.56f, 4.8f, z), new Vector3(2.88f, 3.2f, 0.3f), steel);
            Structure($"{name} Right", new Vector3(2.56f, 4.8f, z), new Vector3(2.88f, 3.2f, 0.3f), steel);
            Structure($"{name} Header", new Vector3(0, 6f, z), new Vector3(2.24f, 0.8f, 0.3f), steel);
        }

        BuildPartition("Conveyor Entrance", 33f);
        Structure("Conveyor Floor", new Vector3(0, 3.05f, 41f), new Vector3(8, 0.3f, 16), concrete);
        Structure("Conveyor West Wall", new Vector3(-4, 4.8f, 41), new Vector3(0.3f, 3.2f, 16), steel);
        Structure("Conveyor East Wall", new Vector3(4, 4.8f, 41), new Vector3(0.3f, 3.2f, 16), steel);

        const float PartitionZ = 39.6f;
        Structure("Chute Wall Left", new Vector3(-3.54f, 4.8f, PartitionZ), new Vector3(0.92f, 3.2f, 0.3f), steel);
        Structure("Chute Wall Center", new Vector3(0.08f, 4.8f, PartitionZ), new Vector3(3.04f, 3.2f, 0.3f), steel);
        Structure("Chute Wall Right", new Vector3(3.875f, 4.8f, PartitionZ), new Vector3(0.25f, 3.2f, 0.3f), steel);
        Structure("Chute Lower Guard", new Vector3(-2.26f, 3.49f, PartitionZ), new Vector3(1.64f, 0.58f, 0.3f), steel);
        Structure("Chute Upper Guard", new Vector3(-2.26f, 5.61f, PartitionZ), new Vector3(1.64f, 1.58f, 0.3f), steel);
        Structure("Personnel Gate Header", new Vector3(2.675f, 6f, PartitionZ), new Vector3(2.15f, 0.8f, 0.3f), steel);
        var gate = Structure("Conveyor Personnel Gate", new Vector3(2.675f, 4.4f, PartitionZ),
            new Vector3(2.15f, 2.4f, 0.28f), concrete);

        var conveyor = Child(room, "Cell Conveyor", Vector3.zero).gameObject.AddComponent<CellConveyor>();
        var belt = Child(room, "Conveyor Belt", new Vector3(-2.25f, 4.2f, 39.25f));
        Structure("Belt Deck", belt.position, new Vector3(1.08f, 0.14f, 4.78f), concrete).transform.SetParent(belt, true);
        for (int roller = 0; roller < 8; roller++)
        {
            var stripe = Box($"Roller {roller + 1}", belt.position + new Vector3(0, 0.073f, -2.1f + roller * 0.6f),
                new Vector3(1.04f, 0.014f, 0.11f), steel);
            stripe.transform.SetParent(belt, true);
            Object.DestroyImmediate(stripe.GetComponent<Collider>());
        }
        var launch = Child(room, "Conveyor Launch", new Vector3(-2.25f, 4.78f, 36.88f));
        var receiver = Child(room, "Conveyor Receiver", new Vector3(-2.25f, 4.15f, 41.84f));
        Structure("Receiver Cradle", new Vector3(-2.25f, 3.575f, 41.84f),
            new Vector3(0.8f, 0.75f, 0.7f), steel);
        Assign(conveyor, "belt", belt);
        Assign(conveyor, "launch", launch);
        Assign(conveyor, "receiver", receiver);
        Assign(conveyor, "carrier", Child(room, "Cell Carrier", launch.position));
        Assign(conveyor, "personnelGate", gate);

        var socket = Child(room, "Conveyor Socket", new Vector3(1.55f, 4.48f, 35.15f)).gameObject.AddComponent<PowerSocket>();
        var housing = Structure("Conveyor Socket Housing", socket.transform.position, new Vector3(0.75f, 0.56f, 0.32f), socketBlue);
        housing.transform.SetParent(socket.transform, true);
        Structure("Conveyor Socket Post", new Vector3(1.55f, 3.73f, 35.15f), new Vector3(0.32f, 1.06f, 0.32f), steel);
        Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.33f)));
        Assign(conveyor, "socket", socket);

        var button = Structure("Conveyor Button", new Vector3(0.55f, 4.32f, 36.05f),
            new Vector3(0.45f, 0.34f, 0.32f), amber).AddComponent<ConveyorControl>();
        Structure("Conveyor Button Post", new Vector3(0.55f, 3.67f, 36.05f), new Vector3(0.24f, 0.94f, 0.24f), steel);
        Assign(button, "conveyor", conveyor);
        var tray = Structure("Conveyor Loading Tray", new Vector3(-2.25f, 4.42f, 36.62f),
            new Vector3(0.9f, 0.26f, 0.4f), manualGreen).AddComponent<ConveyorControl>();
        Assign(tray, "conveyor", conveyor);
        var traySettings = new SerializedObject(tray);
        traySettings.FindProperty("loadingTray").boolValue = true;
        traySettings.ApplyModifiedPropertiesWithoutUndo();

        BuildPartition("Cooling Entrance", 45.4f);
        var coolingGate = Structure("Cooling Entrance Gate", new Vector3(0, 4.4f, 45.4f),
            new Vector3(2.24f, 2.4f, 0.28f), concrete);
        var exit = Structure("Conveyor Exit", new Vector3(1.55f, 4.55f, 45.18f),
            new Vector3(0.62f, 0.47f, 0.16f), manualGreen).AddComponent<MaintenanceExit>();
        Assign(exit, "machine", conveyor);
        Assign(exit, "onwardGate", coolingGate);
        AssignText(exit, "incompleteMessage", "Send the cell through the conveyor and bring it to this panel.");
        AssignText(exit, "completedMessage", "Logistics complete. Cooling entrance unlocked.");
    }

    internal static void ConfigureReceivingDispatch(Material concrete, Material steel, Material blue, Material green)
    {
        var receiving = GameObject.Find("Logistics Conveyor Room").transform;
        var approach = GameObject.Find("Logistics Approach").transform;
        var conveyor = receiving.Find("Cell Conveyor").GetComponent<CellConveyor>();
        var socket = receiving.Find("Conveyor Socket").GetComponent<PowerSocket>();
        var exit = receiving.Find("Conveyor Exit").GetComponent<MaintenanceExit>();
        var retiredDoor = receiving.Find("Conveyor Personnel Gate");
        retiredDoor.name = "Conveyor Bulkhead";
        Assign(conveyor, "personnelGate", null);
        AssignText(conveyor, "deliveryMessage", "Cell sent. Take West Return to the receiver. If the walkway is locked, press R.");
        AssignText(conveyor, "deliveredMessage", "Cell at receiver. Take West Return, or press R if the walkway is locked.");

        var alcove = Child(receiving, "Dispatch Service", Vector3.zero);
        Structure("Dispatch Side Wall", alcove, new Vector3(1.55f, 4.8f, 38.325f), new Vector3(.24f, 3.2f, 2.55f), steel);
        Structure("Dispatch Door Header", alcove, new Vector3(2.7f, 6f, 37.05f), new Vector3(2.3f, .8f, .25f), steel);
        var door = Child(alcove, "Dispatch Door", Vector3.zero).gameObject.AddComponent<SlidingDoor>();
        var doorPanel = Structure("Dispatch Door Panel", door.transform, new Vector3(2.7f, 4.4f, 37.05f),
            new Vector3(2.3f, 2.4f, .25f), blue);
        Assign(door, "panel", doorPanel.transform);
        Assign(socket, "door", door);
        PuzzleSceneControls.Sign(receiving, concrete, "DISPATCH + CONVEYOR", new Vector3(1.55f, 5f, 35.15f), 2.18f);
        PuzzleSceneControls.Sign(alcove, concrete, "DISPATCH RELEASE", new Vector3(2.7f, 5.93f, 36.87f), 2.15f);

        var walkwayGate = approach.Find("Return Landing Back Wall").gameObject;
        walkwayGate.name = "Receiver Walkway Gate";
        var release = AddLatch("Receiver Walkway Release", new Vector3(3.33f, 4.48f, 38.83f), walkwayGate, steel, green);
        release.transform.SetParent(alcove, true);
        AssignText(release, "openedMessage", "Receiver walkway released. Send the cell, then take West Return to the receiver.");
        Assign(exit, "accessLatch", release);
        AssignText(exit, "incompleteMessage", "Release the receiver walkway, send the cell, and bring it here.");

        var walkway = Child(receiving, "Receiver Walkway", Vector3.zero);
        Structure("Receiver Walkway Deck", walkway, new Vector3(-5.1f, 3.05f, 35.5f), new Vector3(2.2f, .3f, 17f), concrete);
        Structure("Receiver Walkway Wall", walkway, new Vector3(-6.2f, 4.8f, 35.5f), new Vector3(.3f, 3.2f, 17f), steel);
        Structure("Receiver Walkway End", walkway, new Vector3(-5.1f, 4.8f, 44f), new Vector3(2.2f, 3.2f, .3f), steel);
        var oldWall = receiving.Find("Conveyor West Wall");
        oldWall.position = new Vector3(-4f, 4.8f, 37.4f);
        oldWall.localScale = new Vector3(.3f, 3.2f, 8.8f);
        Structure("Conveyor West Wall North", receiving, new Vector3(-4f, 4.8f, 46.5f), new Vector3(.3f, 3.2f, 5f), steel);
        Structure("Receiver Walkway Header", walkway, new Vector3(-4f, 6f, 42.9f), new Vector3(.3f, .8f, 2.2f), steel);
        PuzzleSceneControls.Sign(approach, concrete, "RECEIVER WALKWAY", new Vector3(-5.1f, 5.75f, 26.82f), 1.86f);
        PuzzleSceneControls.Sign(receiving, concrete, "RECEIVER", new Vector3(-2.25f, 5.1f, 41.3f), 1.4f);

        static GameObject Structure(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(parent, true);
            return piece;
        }
    }

    internal static void AddCoolingRoom(Material concrete, Material steel, Material amber, Material socketBlue,
        Material manualGreen, Material coolant)
    {
        var room = new GameObject("Cooling Pump Room").transform;
        GameObject Structure(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        Structure("Cooling Vestibule Left", new Vector3(-2.56f, 4.8f, 49), new Vector3(2.88f, 3.2f, 0.3f), steel);
        Structure("Cooling Vestibule Right", new Vector3(2.56f, 4.8f, 49), new Vector3(2.88f, 3.2f, 0.3f), steel);
        Structure("Cooling Vestibule Header", new Vector3(0, 6f, 49), new Vector3(2.24f, 0.8f, 0.3f), steel);
        Structure("Cooling Catwalk", new Vector3(0, 3.05f, 50.5f), new Vector3(8, 0.3f, 3), concrete);
        Structure("Cooling Lower Floor", new Vector3(0, -0.15f, 57.2f), new Vector3(8, 0.3f, 16.4f), concrete);
        Structure("Cooling Lower Back Guard", new Vector3(0, 1.6f, 49), new Vector3(8, 3.2f, 0.3f), steel);
        Structure("Cooling West Wall", new Vector3(-4, 3.2f, 57.2f), new Vector3(0.3f, 6.4f, 16.4f), steel);
        Structure("Cooling East Wall", new Vector3(4, 3.2f, 57.2f), new Vector3(0.3f, 6.4f, 16.4f), steel);
        Structure("Catwalk Guard", new Vector3(1.15f, 4.8f, 52), new Vector3(5.7f, 3.2f, 0.2f), steel);
        Structure("Stair West Guard", new Vector3(-3.8f, 4.8f, 52), new Vector3(0.4f, 3.2f, 0.2f), steel);
        Structure("Cooling Stair Divider", new Vector3(-1.63f, 3.2f, 54.4f), new Vector3(0.14f, 6.4f, 4.8f), steel);
        for (int step = 0; step < 16; step++)
        {
            float top = (15 - step) * 0.20f;
            Structure($"Cooling Step {step + 1:00}", new Vector3(-2.65f, top / 2f - 0.15f, 52.15f + step * 0.30f),
                new Vector3(1.9f, top + 0.30f, 0.30f), concrete);
        }

        const float FloodWallZ = 57.95f;
        Structure("Flood Wall Left", new Vector3(-3.8f, 3.2f, FloodWallZ), new Vector3(0.4f, 6.4f, 0.3f), steel);
        Structure("Flood Wall Right", new Vector3(1.15f, 3.2f, FloodWallZ), new Vector3(5.7f, 6.4f, 0.3f), steel);
        Structure("Flood Wall Header", new Vector3(-2.65f, 4.3f, FloodWallZ), new Vector3(1.9f, 4.2f, 0.3f), steel);
        var floodGate = Structure("Cooling Flood Gate", new Vector3(-2.65f, 1.1f, FloodWallZ),
            new Vector3(1.9f, 2.2f, 0.28f), concrete);
        var water = Structure("Cooling Water", new Vector3(0, 0.9f, 60.25f),
            new Vector3(7.68f, 1.8f, 4.6f), coolant);
        Object.DestroyImmediate(water.GetComponent<Collider>());
        Structure("Water Gauge Back", new Vector3(-0.72f, 4.0f, 51.85f), new Vector3(0.48f, 1.34f, 0.16f), concrete);
        var gauge = Structure("Cooling Water Gauge", new Vector3(-0.72f, 4.0f, 51.745f),
            new Vector3(0.32f, 1.18f, 0.06f), coolant);
        Object.DestroyImmediate(gauge.GetComponent<Collider>());

        var pump = Child(room, "Cooling Pump", Vector3.zero).gameObject.AddComponent<CoolingPump>();
        Assign(pump, "water", water.transform);
        Assign(pump, "gauge", gauge.transform);
        Assign(pump, "floodGate", floodGate);
        var socket = Child(room, "Pump Socket", new Vector3(1.65f, 4.48f, 50.1f)).gameObject.AddComponent<PowerSocket>();
        var housing = Structure("Pump Socket Housing", socket.transform.position, new Vector3(0.75f, 0.56f, 0.32f), socketBlue);
        housing.transform.SetParent(socket.transform, true);
        Structure("Pump Socket Post", new Vector3(1.65f, 3.73f, 50.1f), new Vector3(0.32f, 1.06f, 0.32f), steel);
        Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.33f)));
        Assign(pump, "socket", socket);

        var button = Structure("Pump Button", new Vector3(0.42f, 4.32f, 51.45f),
            new Vector3(0.5f, 0.36f, 0.35f), amber).AddComponent<PumpControl>();
        Structure("Pump Button Post", new Vector3(0.42f, 3.67f, 51.45f), new Vector3(0.24f, 0.94f, 0.24f), steel);
        Assign(button, "pump", pump);
        var valve = Structure("Drain Isolation Valve", new Vector3(-2.65f, 1.31f, 60.15f),
            new Vector3(0.56f, 0.44f, 0.29f), manualGreen).AddComponent<PumpControl>();
        Structure("Drain Valve Post", new Vector3(-2.65f, 0.56f, 60.15f), new Vector3(0.28f, 1.12f, 0.24f), steel);
        Assign(valve, "pump", pump);
        var valveSettings = new SerializedObject(valve);
        valveSettings.FindProperty("drainValve").boolValue = true;
        valveSettings.ApplyModifiedPropertiesWithoutUndo();

        Structure("Central Gate Left", new Vector3(-2.56f, 3.2f, 63.4f), new Vector3(2.88f, 6.4f, 0.3f), steel);
        Structure("Central Gate Right", new Vector3(2.56f, 3.2f, 63.4f), new Vector3(2.88f, 6.4f, 0.3f), steel);
        Structure("Central Gate Header", new Vector3(0, 4.4f, 63.4f), new Vector3(2.24f, 4f, 0.3f), steel);
        var centralGate = Structure("Central Control Gate", new Vector3(0, 1.2f, 63.4f),
            new Vector3(2.24f, 2.4f, 0.28f), concrete);
        var exit = Structure("Cooling Exit Panel", new Vector3(1.55f, 1.35f, 63.18f),
            new Vector3(0.62f, 0.47f, 0.16f), manualGreen).AddComponent<MaintenanceExit>();
        Assign(exit, "machine", pump);
        Assign(exit, "onwardGate", centralGate);
        AssignText(exit, "incompleteMessage", "Lock the drain valve and bring the cell to this panel.");
        AssignText(exit, "completedMessage", "Cooling complete. Central control entrance unlocked.");
    }

    internal static void AddCentralRoom(Material concrete, Material steel, Material amber, Material blue, Material green)
    {
        var room = new GameObject("Central Control Room").transform;
        GameObject Block(string name, float x, float y, float z, float width, float height, float depth, Material material)
        {
            var block = Box(name, new Vector3(x, y, z), new Vector3(width, height, depth), material);
            block.transform.SetParent(room, true);
            return block;
        }

        void Partition(string name, float z, bool hasBypass = false)
        {
            if (hasBypass)
            {
                Block("Central Bypass Outer Wall", -3.675f, 1.6f, z, 0.65f, 3.2f, 0.3f, steel);
                Block("Central Bypass Inner Wall", -1.535f, 1.6f, z, 0.83f, 3.2f, 0.3f, steel);
                Block("Central Bypass Header", -2.65f, 2.8f, z, 1.4f, 0.8f, 0.3f, steel);
            }
            else
            {
                Block(name + " Left", -2.56f, 1.6f, z, 2.88f, 3.2f, 0.3f, steel);
            }
            Block(name + " Right", 2.56f, 1.6f, z, 2.88f, 3.2f, 0.3f, steel);
            Block(name + " Header", 0f, 2.8f, z, 2.24f, 0.8f, 0.3f, steel);
        }

        Partition("Central Entry", 65.4f);
        Block("Central Floor", 0, -0.15f, 75.7f, 8, 0.3f, 20.6f, concrete);
        Block("Central West Wall", -4, 3, 75.7f, 0.3f, 6, 20.6f, steel);
        Block("Central East Wall", 4, 3, 75.7f, 0.3f, 6, 20.6f, steel);

        var platform = Child(room, "Central Lift Platform", new Vector3(-2.25f, 0.08f, 70f));
        var stop = Child(room, "Central Lift Upper Stop", new Vector3(-2.25f, 3.2f, 70f));
        GameObject Fixture(string name, float x, float y, float z, float width, float height, float depth, Material material)
        {
            var part = Block(name, platform.position.x + x, platform.position.y + y, platform.position.z + z,
                width, height, depth, material);
            part.transform.SetParent(platform, true);
            return part;
        }

        PowerSocket AddSocket(string name, Transform parent, Vector3 position)
        {
            var socket = Child(parent, name, parent.InverseTransformPoint(position)).gameObject.AddComponent<PowerSocket>();
            var housing = Block(name + " Housing", position.x, position.y, position.z, 0.42f, 0.46f, 0.30f, blue);
            housing.transform.SetParent(socket.transform, true);
            Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.29f)));
            return socket;
        }

        var deck = Fixture("Central Lift Deck", 0, -0.15f, 0, 2.2f, 0.3f, 2.4f, steel);
        Fixture("Central Lift West Rail", -1.06f, 0.6f, 0, 0.08f, 1.2f, 2.4f, concrete);
        Fixture("Central Lift East Rail", 1.06f, 0.6f, 0, 0.08f, 1.2f, 2.4f, concrete);
        var boardingGate = Fixture("Central Lift Boarding Gate", 0, 0.6f, -1.15f, 2.2f, 1.2f, 0.1f, concrete);
        boardingGate.SetActive(false);
        var liftSocket = AddSocket("Central Lift Socket", platform, platform.position + new Vector3(-0.81f, 1.18f, 0.25f));
        Fixture("Central Lift Socket Post", -0.81f, 0.49f, 0.25f, 0.16f, 0.98f, 0.16f, steel);
        var control = Fixture("Central Lift Button", 0.81f, 1.12f, 0.35f, 0.36f, 0.33f, 0.28f, amber).AddComponent<MaintenanceLift>();
        Fixture("Central Lift Button Post", 0.81f, 0.49f, 0.35f, 0.14f, 0.98f, 0.14f, steel);
        Assign(control, "deck", deck.GetComponent<BoxCollider>());
        Assign(control, "platform", platform);
        Assign(control, "upperStop", stop);
        Assign(control, "boardingGate", boardingGate);
        Assign(control, "socket", liftSocket);

        Block("Central Upper Landing", -2.25f, 3.05f, 72.4f, 2.2f, 0.3f, 2.4f, concrete);
        Block("Central Landing West Rail", -3.31f, 3.8f, 72.4f, 0.08f, 1.2f, 2.4f, steel);
        Block("Central Landing East Rail", -1.19f, 3.8f, 72.4f, 0.08f, 1.2f, 2.4f, steel);
        Block("Central Relay Back", -2.25f, 4.4f, 73.6f, 2.2f, 2.4f, 0.2f, steel);
        Partition("Central Interlock", 74f);
        var interlock = Block("Central Interlock Gate", 0, 1.2f, 74, 2.24f, 2.4f, 0.28f, concrete);
        var relay = AddLatch("Central Upper Relay", new Vector3(-2.25f, 4.46f, 73.38f), interlock, steel, green);
        relay.transform.SetParent(room, true);
        relay.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        AssignText(relay, "openedMessage", "Ground interlock open. Take the lift down and recover the cell.");

        Partition("Central Powered Partition", 78.2f, true);
        var poweredPanel = Block("Central Powered Door", 0, 1.2f, 78.2f, 2.24f, 2.4f, 0.28f, concrete);
        var door = Child(room, "Central Door Drive", Vector3.zero).gameObject.AddComponent<SlidingDoor>();
        poweredPanel.transform.SetParent(door.transform, true);
        Assign(door, "panel", poweredPanel.transform);
        var doorSocket = AddSocket("Central Door Socket", room, new Vector3(1.55f, 1.28f, 75.05f));
        Block("Central Door Socket Post", 1.55f, 0.53f, 75.05f, 0.32f, 1.06f, 0.32f, steel);
        Assign(doorSocket, "door", door);
        var bypass = Block("Central Bypass Gate", -2.65f, 1.2f, 78.2f, 1.4f, 2.4f, 0.28f, concrete);
        var latch = AddLatch("Central Bypass Latch", new Vector3(-2.12f, 1.27f, 78.52f), bypass, steel, green);
        latch.transform.SetParent(room, true);

        Partition("Emergency Vestibule Entry", 82.6f);
        var exitGate = Block("Emergency Vestibule Gate", 0, 1.2f, 82.6f, 2.24f, 2.4f, 0.28f, concrete);
        var exit = Block("Central Exit Panel", 1.55f, 1.35f, 82.37f, 0.62f, 0.47f, 0.16f, green).AddComponent<MaintenanceExit>();
        Assign(exit, "accessLatch", relay);
        Assign(exit, "inspectionLatch", latch);
        Assign(exit, "onwardGate", exitGate);
        AssignText(exit, "completedMessage", "Central control online. Emergency exit entrance unlocked.");
    }

    internal static void AddEmergencyRoom(Material concrete, Material steel, Material amber, Material blue, Material green)
    {
        var room = new GameObject("Emergency Exit Room").transform;
        GameObject Block(string name, float x, float y, float z, float width, float height, float depth, Material material)
        {
            var block = Box(name, new Vector3(x, y, z), new Vector3(width, height, depth), material);
            block.transform.SetParent(room, true);
            return block;
        }

        Block("Escape Entry Left", -2.56f, 1.6f, 86, 2.88f, 3.2f, 0.3f, steel);
        Block("Escape Entry Right", 2.56f, 1.6f, 86, 2.88f, 3.2f, 0.3f, steel);
        Block("Escape Lower Floor", 0, -0.15f, 91.2f, 8, 0.3f, 10.4f, concrete);
        Block("Escape Shaft Back Wall", 0, 2.2f, 96.4f, 8, 4.4f, 0.3f, steel);
        Block("Escape Shaft Front Wall", 0, 5.4f, 86, 8, 4.4f, 0.3f, steel);
        Block("Escape Shaft West", -4, 3.8f, 91.2f, 0.3f, 7.6f, 10.4f, steel);
        Block("Escape Shaft East", 4, 3.8f, 91.2f, 0.3f, 7.6f, 10.4f, steel);

        var platform = Child(room, "Emergency Lift Platform", new Vector3(0, 0.08f, 89.6f));
        var stop = Child(room, "Emergency Lift Upper Stop", new Vector3(0, 4.4f, 89.6f));
        GameObject Fixture(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y + 0.08f, z + 89.6f, w, h, d, material);
            piece.transform.SetParent(platform, true);
            return piece;
        }

        var deck = Fixture("Emergency Lift Deck", 0, -0.15f, 0, 2.4f, 0.3f, 2.6f, steel);
        Fixture("Emergency Lift Left Rail", -1.16f, 0.6f, 0, 0.08f, 1.2f, 2.6f, concrete);
        Fixture("Emergency Lift Right Rail", 1.16f, 0.6f, 0, 0.08f, 1.2f, 2.6f, concrete);
        var boardingGate = Fixture("Emergency Lift Boarding Gate", 0, 0.6f, -1.24f, 2.4f, 1.2f, 0.1f, concrete);
        boardingGate.SetActive(false);

        var socket = Child(platform, "Emergency Lift Socket", new Vector3(-0.87f, 1.18f, 0.32f)).gameObject.AddComponent<PowerSocket>();
        Fixture("Emergency Socket Housing", -0.87f, 1.18f, 0.32f, 0.42f, 0.46f, 0.3f, blue).transform.SetParent(socket.transform, true);
        Fixture("Emergency Socket Post", -0.87f, 0.49f, 0.32f, 0.16f, 0.98f, 0.16f, steel);
        Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -0.29f)));
        var button = Fixture("Emergency Lift Button", 0.87f, 1.12f, 0.35f, 0.36f, 0.33f, 0.28f, amber).AddComponent<MaintenanceLift>();
        Fixture("Emergency Lift Button Post", 0.87f, 0.49f, 0.35f, 0.14f, 0.98f, 0.14f, steel);
        Assign(button, "platform", platform);
        Assign(button, "deck", deck.GetComponent<BoxCollider>());
        Assign(button, "upperStop", stop);
        Assign(button, "boardingGate", boardingGate);
        Assign(button, "socket", socket);

        Block("Surface Landing", 0, 4.25f, 96.35f, 8, 0.3f, 10.9f, concrete);
        Block("Landing Left Guard", -2.6f, 5f, 90.95f, 2.8f, 1.2f, 0.1f, steel);
        Block("Landing Right Guard", 2.6f, 5f, 90.95f, 2.8f, 1.2f, 0.1f, steel);
        Block("Surface Left Guard", -3.88f, 5f, 99, 0.24f, 1.2f, 5.2f, steel);
        Block("Surface Right Guard", 3.88f, 5f, 99, 0.24f, 1.2f, 5.2f, steel);
        Block("Surface End Guard", 0, 5f, 101.8f, 8, 1.2f, 0.24f, steel);
        Block("Surface Hatch Left", -2.56f, 6f, 96.05f, 2.88f, 3.2f, 0.3f, steel);
        Block("Surface Hatch Right", 2.56f, 6f, 96.05f, 2.88f, 3.2f, 0.3f, steel);
        Block("Surface Hatch Header", 0, 7.2f, 96.05f, 2.24f, 0.8f, 0.3f, steel);
        var hatch = Block("Surface Hatch", 0, 5.6f, 96.05f, 2.24f, 2.4f, 0.28f, concrete);
        var latch = AddLatch("Surface Hatch Lever", new Vector3(1.55f, 5.66f, 95.82f), hatch, steel, green);
        latch.transform.SetParent(room, true);
        latch.transform.rotation = Quaternion.Euler(0, 180, 0);
        AssignText(latch, "openedMessage", "Surface hatch open. Take the cell to the terminal outside.");

        Block("Surface Terminal Stand", 0, 4.9f, 100.15f, 0.55f, 1f, 0.55f, steel);
        var exit = Block("Surface Exit Terminal", 0, 5.62f, 100.15f, 0.78f, 0.46f, 0.28f, green).AddComponent<MaintenanceExit>();
        Assign(exit, "inspectionLatch", latch);
        AssignText(exit, "incompleteMessage", "Bring the power cell to the terminal to finish.");
        AssignText(exit, "completedMessage", "You reached the surface with the power cell.");

        var lamp = Child(room, "Surface Light", new Vector3(0, 7.1f, 99)).gameObject.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = new Color(1f, 0.85f, 0.61f);
        lamp.range = 7f;
        lamp.intensity = 2f;
    }

    internal static ManualLatch AddLatch(string name, Vector3 position, GameObject gate, Material steel,
        Material manualGreen)
    {
        var latch = new GameObject(name).AddComponent<ManualLatch>();
        latch.transform.position = position;
        var plate = Box("Latch Plate", latch.transform.position, new Vector3(0.28f, 0.48f, 0.12f), steel);
        plate.transform.SetParent(latch.transform, true);
        var handle = Box("Handle", latch.transform.position + Vector3.forward * 0.09f,
            new Vector3(0.12f, 0.3f, 0.14f), manualGreen);
        handle.transform.SetParent(latch.transform, true);
        Assign(latch, "gate", gate);
        Assign(latch, "handle", handle.transform);

        return latch;
    }

    internal static Material CreateMaterial(string name, Color color)
    {
        var path = $"Assets/Materials/{name}.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            return existing;
        }

        var material = new Material(Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    internal static GameObject Box(string name, Vector3 position, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetPositionAndRotation(position, Quaternion.identity);
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = material;
        return box;
    }

    internal static Transform Child(Transform parent, string name, Vector3 position)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = position;
        return child;
    }

    internal static void Assign(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void AssignText(Object target, string field, string value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).stringValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
