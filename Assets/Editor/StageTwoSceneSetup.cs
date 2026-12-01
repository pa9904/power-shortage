using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static MaintenanceSceneSetup;

public static class StageTwoSceneSetup
{
    public static void Create()
    {
        const string path = "Assets/Scenes/StageTwo.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.Refresh();
        var floor = CreateMaterial("Concrete", new Color(0.31f, 0.34f, 0.37f));
        var steel = CreateMaterial("Steel", new Color(0.18f, 0.22f, 0.25f));
        var amber = CreateMaterial("CellAmber", new Color(1f, 0.69f, 0.12f));
        var blue = CreateMaterial("SocketBlue", new Color(0.14f, 0.59f, 0.87f));
        var green = CreateMaterial("ManualGreen", new Color(0.24f, 0.8f, 0.37f));
        var cyan = CreateMaterial("Coolant", new Color(0.08f, 0.58f, 0.67f));
        var room = new GameObject("Relay Station").transform;

        GameObject Block(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var block = Box(name, new Vector3(x, y, z), new Vector3(w, h, d), material);
            block.transform.SetParent(room, true);
            return block;
        }

        Block("Forward Entry Deck", 0, 3.05f, -2.75f, 8, 0.3f, 2.5f, floor);
        Block("Forward Machine Deck", -1.175f, 3.05f, 1.25f, 5.65f, 0.3f, 5.5f, floor);
        Block("Far Machine Deck", -1.175f, 3.05f, 6.725f, 5.65f, 0.3f, 5.45f, floor);
        Block("Far Landing", 0, 3.05f, 10.475f, 8, 0.3f, 2.05f, floor);
        Block("Utility Floor", 0, -0.15f, 3.75f, 8, 0.3f, 15.5f, floor);
        Block("West Wall", -4, 3.2f, 3.75f, 0.3f, 6.4f, 15.5f, steel);
        Block("East Wall", 4, 3.2f, 3.75f, 0.3f, 6.4f, 15.5f, steel);
        Block("Front Wall", 0, 3.2f, -4, 8, 6.4f, 0.3f, steel);
        Block("Relay Wall Left", -2.75f, 3.5f, 11.5f, 2.5f, 7f, 0.3f, steel);
        Block("Relay Wall Right", 2.75f, 3.5f, 11.5f, 2.5f, 7f, 0.3f, steel);
        var relayGate = Block("Relay Onward Gate", 0, 4.35f, 11.5f, 3f, 2.3f, 0.25f, steel);
        Block("Front Stair Divider", 1.62f, 3.2f, 1.25f, 0.15f, 6.4f, 5.5f, steel);
        Block("Far Stair Divider", 1.62f, 3.2f, 6.725f, 0.15f, 6.4f, 5.45f, steel);
        for (int i = 0; i < 16; i++)
        {
            AddStep($"Down Stair {i + 1}", -1.35f + i * 0.30f, (15 - i) * 0.20f);
            AddStep($"Up Stair {i + 1}", 4.8f + i * 0.30f, (i + 1) * 0.20f);
        }

        void AddStep(string name, float z, float top) =>
            Block(name, 2.75f, top / 2f - 0.15f, z, 2.2f, top + 0.30f, 0.30f, floor);

        Block("Bulkhead Left", -3.525f, 3.2f, 4, 0.95f, 6.4f, 0.3f, steel);
        Block("Bulkhead Center", 0.10f, 3.2f, 4, 3.1f, 6.4f, 0.3f, steel);
        Block("Cell Slot Sill", -2.25f, 1.89f, 4, 1.6f, 3.78f, 0.3f, steel);
        Block("Cell Slot Head", -2.25f, 5.61f, 4, 1.6f, 1.58f, 0.3f, steel);
        Block("Floodway Head", 2.8f, 4.3f, 4, 2.3f, 4.2f, 0.3f, steel);
        var flood = Block("Relay Flood Gate", 2.75f, 1.1f, 4, 2.25f, 2.2f, 0.24f, steel);
        var water = Block("Utility Water", 2.75f, 0.82f, 4, 2.12f, 1.64f, 1.3f, cyan);
        Object.DestroyImmediate(water.GetComponent<Collider>());
        var gauge = Block("Pump Gauge", 2.5f, 4.14f, -2.08f, 0.34f, 1.35f, 0.12f, cyan);
        Object.DestroyImmediate(gauge.GetComponent<Collider>());

        void LabelControl(Component control, string label)
        {
            var prompt = control.gameObject.AddComponent<StageTwoControlLabel>();
            AssignText(prompt, "label", label);
            if (control is PowerSocket socket)
                Assign(prompt, "socket", socket);
        }

        Transform Sign(string label, Vector3 position, float width, bool doubleSided = false)
        {
            var backing = Block(label + " Sign", position.x, position.y, position.z, width, 0.32f, 0.08f, floor);
            Object.DestroyImmediate(backing.GetComponent<Collider>());
            AddFace(-0.05f, 0f);
            if (doubleSided)
                AddFace(0.05f, 180f);

            void AddFace(float offset, float angle)
            {
                var sign = Child(room, label + " Text", position + Vector3.forward * offset);
                sign.localRotation = Quaternion.Euler(0, angle, 0);
                var text = sign.gameObject.AddComponent<TextMesh>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
                text.text = label;
                text.anchor = TextAnchor.MiddleCenter;
                text.fontSize = 48;
                text.characterSize = 0.023f;
                text.color = Color.white;
                Assign(sign.gameObject.AddComponent<StageTwoSign>(), "textShader", Shader.Find("Unlit/Transparent"));
                sign.SetParent(backing.transform, true);
            }
            return backing.transform;
        }

        PowerSocket Socket(string name, string label, float x, float z, float height = 3.2f)
        {
            var source = Child(room, name, new Vector3(x, height + 1.28f, z)).gameObject.AddComponent<PowerSocket>();
            Block(name + " Housing", x, height + 1.28f, z, 0.69f, 0.51f, 0.28f, blue).transform.SetParent(source.transform, true);
            Block(name + " Post", x, height + 0.53f, z, 0.23f, 1.06f, 0.23f, steel).transform.SetParent(source.transform, true);
            var cradle = Block(name + " Cradle", x, height + 1.05f, z - 0.30f, 0.58f, 0.10f, 0.42f, blue);
            cradle.transform.SetParent(source.transform, true);
            var hitArea = cradle.GetComponent<BoxCollider>();
            hitArea.center = new Vector3(0, 2.1f, 0);
            hitArea.size = new Vector3(1, 5.2f, 1);
            Assign(source, "mount", Child(source.transform, "Mount", new Vector3(0, 0, -0.30f)));
            LabelControl(source, label + " socket");
            float signWidth = Mathf.Clamp(label.Length * .145f + .22f, .8f, 1.55f);
            var sign = Sign(label.ToUpperInvariant(), new Vector3(x, height + 1.71f, z), signWidth, doubleSided: true);
            sign.SetParent(source.transform, true);
            return source;
        }

        var pump = Child(room, "Relay Pump", Vector3.zero).gameObject.AddComponent<CoolingPump>();
        Assign(pump, "socket", Socket("Relay Pump Socket", "Pump", 0.40f, -2.62f));
        Assign(pump, "water", water.transform);
        Assign(pump, "gauge", gauge.transform);
        Assign(pump, "floodGate", flood);
        AssignText(pump, "isolatedMessage", "Valve locked. Retrieve the cell upstairs and use the conveyor to send it through the bulkhead.");
        var button = Block("Relay Pump Button", 1.22f, 4.37f, -2.02f, 0.5f, 0.37f, 0.32f, green).AddComponent<PumpControl>();
        var valve = Block("Relay Isolation Valve", 3.50f, 1.40f, 3.24f, 0.45f, 0.44f, 0.27f, green).AddComponent<PumpControl>();
        Assign(button, "pump", pump);
        Assign(valve, "pump", pump);
        LabelControl(button, "Start pump");
        LabelControl(valve, "Isolation valve");
        SetFlag(valve, "drainValve");
        Sign("LOWER PASSAGE", new Vector3(2.75f, 5.15f, -1.36f), 2.08f);

        var conveyor = Child(room, "Relay Conveyor", Vector3.zero).gameObject.AddComponent<CellConveyor>();
        var belt = Child(room, "Relay Belt", new Vector3(-2.25f, 4.22f, 3.85f));
        Block("Conveyor Deck", -2.25f, 4.22f, 3.85f, 1.1f, 0.14f, 4.75f, steel).transform.SetParent(belt, true);
        var launch = Child(room, "Relay Launch", new Vector3(-2.25f, 4.78f, 1.48f));
        var receiver = Child(room, "Relay Receiver", new Vector3(-2.25f, 4.16f, 6.35f));
        var guard = Block("Receiver Guard", -2.25f, 4.35f, 6.82f, 1.10f, 2.3f, 0.18f, steel);
        Block("Receiver Cradle", -2.25f, 3.58f, 6.35f, 0.76f, 0.76f, 0.66f, steel);
        Assign(conveyor, "socket", Socket("Relay Conveyor Socket", "Conveyor", -0.65f, 0.22f));
        Assign(conveyor, "belt", belt);
        Assign(conveyor, "launch", launch);
        Assign(conveyor, "receiver", receiver);
        Assign(conveyor, "carrier", Child(room, "Relay Carrier", launch.position));
        Assign(conveyor, "personnelGate", guard);
        AssignText(conveyor, "deliveryMessage", "Cell sent. If the utility route is flooded, press R to retry.");
        var tilt = Block("Relay Tilt Button", -0.70f, 4.37f, 1.14f, 0.48f, 0.36f, 0.31f, green).AddComponent<ConveyorControl>();
        var tray = Block("Relay Loading Tray", -2.25f, 4.42f, 1.24f, 0.9f, 0.26f, 0.4f, green).AddComponent<ConveyorControl>();
        Assign(tilt, "conveyor", conveyor);
        Assign(tray, "conveyor", conveyor);
        LabelControl(tilt, "Tilt conveyor");
        LabelControl(tray, "Load conveyor");
        SetFlag(tray, "loadingTray");

        var relayExit = Block("Relay Exit Terminal", -2.25f, 4.55f, 11.25f, 0.76f, 0.48f, 0.18f, green).AddComponent<MaintenanceExit>();
        Assign(relayExit, "machine", conveyor);
        Assign(relayExit, "requiredMachine", pump);
        Assign(relayExit, "onwardGate", relayGate);
        AssignText(relayExit, "incompleteMessage", "Lock the dry route, send the cell, and bring it here.");
        AssignText(relayExit, "completedMessage", "Relay station online. Continue to the lift bay.");
        LabelControl(relayExit, "Relay checkpoint");
        var entry = Child(room, "Relay Entry", new Vector3(-0.8f, 3.22f, -3.42f));

        Block("Lift Bay Lower Floor", 0, 3.05f, 16.75f, 8, 0.3f, 10.5f, floor);
        Block("Lift Bay West", -4, 5.6f, 16.75f, 0.3f, 4.8f, 10.5f, steel);
        Block("Lift Bay East", 4, 5.6f, 16.75f, 0.3f, 4.8f, 10.5f, steel);
        Block("Lift Stair Divider", 1.38f, 5.6f, 15, 0.16f, 4.8f, 4.8f, steel);
        Block("Lift Upper Left Deck", -1.28f, 6.25f, 16.65f, 5.44f, 0.3f, 1.50f, floor);
        Block("Lift Upper Landing", 0, 6.25f, 19.7f, 8, 0.3f, 4.6f, floor);
        Block("Lift Landing Guard", -2.60f, 6.96f, 15.9f, 2.8f, 1.12f, 0.12f, steel);
        Block("Lift Bay Lower End Wall", 0, 4.78f, 22, 8, 3.16f, 0.30f, steel);
        Block("Lift Bay Upper End Left", -2.76f, 7.55f, 22, 2.48f, 2.3f, 0.28f, steel);
        Block("Lift Bay Upper End Right", 2.76f, 7.55f, 22, 2.48f, 2.3f, 0.28f, steel);
        var liftGate = Block("Lift Onward Gate", 0, 7.55f, 22, 3.04f, 2.3f, 0.28f, steel);
        var stairGate = Block("Lift Stair Gate", 2.7f, 7.36f, 17.4f, 2.6f, 1.92f, 0.24f, steel);
        for (int i = 0; i < 16; i++)
        {
            float top = (i + 1) * 0.2f;
            Block($"Lift Stair {i + 1}", 2.7f, 3.05f + top / 2f, 12.75f + i * 0.30f,
                2.63f, top + 0.30f, 0.30f, floor);
        }

        var platform = Child(room, "Relay Lift Platform", new Vector3(0, 3.2f, 14.6f));
        var upperStop = Child(room, "Relay Lift Upper Stop", new Vector3(0, 6.4f, 14.6f));

        GameObject Fixture(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, 3.2f + y, 14.6f + z, w, h, d, material);
            piece.transform.SetParent(platform, true);
            return piece;
        }

        var deck = Fixture("Relay Lift Deck", 0, -0.15f, 0, 2.6f, 0.3f, 2.6f, steel);
        Fixture("Relay Lift Left Rail", -1.25f, 0.58f, 0, 0.1f, 1.16f, 2.6f, steel);
        Fixture("Relay Lift Right Rail", 1.25f, 0.58f, 0, 0.1f, 1.16f, 2.6f, steel);
        var boardingGate = Fixture("Relay Lift Boarding Gate", 0, 0.58f, -1.25f, 2.6f, 1.16f, 0.1f, floor);
        var liftSocket = Socket("Relay Lift Socket", "Lift", -.82f, 14.95f);
        liftSocket.transform.SetParent(platform, true);
        var lift = Fixture("Relay Lift Button", .82f, 1.2f, .40f, .44f, .35f, .28f, green).AddComponent<MaintenanceLift>();
        Fixture("Relay Lift Button Post", .82f, .51f, .40f, .16f, 1.02f, .16f, steel);
        Assign(lift, "platform", platform);
        Assign(lift, "deck", deck.GetComponent<BoxCollider>());
        Assign(lift, "upperStop", upperStop);
        Assign(lift, "boardingGate", boardingGate);
        Assign(lift, "socket", liftSocket);
        LabelControl(lift, "Operate lift");
        var stairLatch = AddLatch("Lift Stair Release", new Vector3(3.6f, 7.6f, 18.55f), stairGate, steel, green);
        stairLatch.transform.SetParent(room, true);
        AssignText(stairLatch, "openedMessage", "Stairs open. Park the lift below, then carry the cell back upstairs.");
        LabelControl(stairLatch, "Release stairs");
        var liftExit = Block("Lift Exit Terminal", -2.25f, 7.65f, 21.7f, 0.76f, 0.48f, 0.18f, green).AddComponent<MaintenanceExit>();
        Assign(liftExit, "inspectionLatch", stairLatch);
        Assign(liftExit, "requiredParkedLift", lift);
        Assign(liftExit, "onwardGate", liftGate);
        AssignText(liftExit, "incompleteMessage", "Release the stairs, park the lift below, and carry the cell here.");
        AssignText(liftExit, "completedMessage", "Lift bay secured. Continue to the interlock.");
        LabelControl(liftExit, "Lift checkpoint");
        var liftEntry = Child(room, "Relay Lift Entry", new Vector3(0, 3.22f, 12.25f));

        Block("Interlock Floor", 0, 6.25f, 29, 8, 0.3f, 14f, floor);
        Block("Interlock West", -4, 7.9f, 29, 0.3f, 3f, 14f, steel);
        Block("Interlock East", 4, 7.9f, 29, 0.3f, 3f, 14f, steel);
        Block("Interlock End", 0, 7.9f, 36, 8, 3f, .3f, steel);
        Block("Interlock Divider", 0, 7.9f, 28.4f, 1.65f, 3f, 5f, steel);
        var interlockSocket = Socket("Interlock Socket", "Interlock", -2.15f, 24.9f, 6.4f);
        var outboundDoor = Door("Outbound Door", -2.35f, 28f);
        var returnDoor = Door("Return Door", 2.35f, 28f);
        Assign(interlockSocket, "door", outboundDoor);
        Assign(interlockSocket, "inverseDoor", returnDoor);
        Sign("POWERED ROUTE", new Vector3(-2.35f, 8.91f, 27.82f), 2.34f);
        Sign("UNPOWERED ROUTE", new Vector3(2.35f, 8.91f, 27.82f), 2.65f);
        var returnGate = Block("Interlock Manual Gate", 2.35f, 7.53f, 29.5f, 3.05f, 2.3f, .22f, steel);
        var interlockLatch = AddLatch("Interlock Release", new Vector3(3.58f, 7.63f, 31.25f), returnGate, steel, green);
        interlockLatch.transform.SetParent(room, true);
        AssignText(interlockLatch, "openedMessage", "Bypass released. Backtrack through the powered door to take the cell.");
        LabelControl(interlockLatch, "Release bypass");
        var exit = Block("Interlock Exit Terminal", 0, 7.65f, 35.55f, .78f, .48f, .22f, green).AddComponent<MaintenanceExit>();
        Assign(exit, "inspectionLatch", interlockLatch);
        AssignText(exit, "incompleteMessage", "Release the bypass and bring the cell to extraction.");
        AssignText(exit, "completedMessage", "Stage 2 complete. Cell recovered at extraction.");
        LabelControl(exit, "Extraction terminal");
        var interlockEntry = Child(room, "Interlock Entry", new Vector3(0, 6.42f, 22.8f));
        var finish = Child(room, "Relay Arrival", new Vector3(0, 6.42f, 34.5f));

        SlidingDoor Door(string name, float x, float z)
        {
            var panel = Block(name + " Panel", x, 7.55f, z, 3.05f, 2.3f, .22f, blue);
            var door = Child(room, name, Vector3.zero).gameObject.AddComponent<SlidingDoor>();
            panel.transform.SetParent(door.transform, true);
            Assign(door, "panel", panel.transform);
            return door;
        }

        var actor = new GameObject("Player");
        actor.transform.position = entry.position;
        var character = actor.AddComponent<CharacterController>();
        character.center = new Vector3(0, 0.90f, 0);
        character.height = 1.8f;
        character.radius = 0.3f;
        var camera = Child(actor.transform, "Camera", new Vector3(0, 1.58f, 0)).gameObject.AddComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        camera.gameObject.tag = "MainCamera";
        var hand = Child(camera.transform, "Hand", new Vector3(0.35f, -0.29f, 0.68f));
        Assign(actor.AddComponent<PrototypeWalk>(), "view", camera);
        var interaction = actor.AddComponent<PlayerInteraction>();
        Assign(interaction, "view", camera);
        Assign(interaction, "hand", hand);

        var cell = new GameObject("Cell");
        cell.transform.position = entry.position;
        var body = Box("Power Cell", entry.position, Vector3.one * 0.4f, amber);
        body.transform.SetParent(cell.transform, true);
        Object.DestroyImmediate(body.GetComponent<Collider>());
        cell.AddComponent<BoxCollider>().size = Vector3.one * 0.4f;
        var session = actor.AddComponent<StageTwoSession>();
        Assign(session, "cell", cell.AddComponent<PowerCell>());
        Assign(session, "hand", hand);
        Assign(session, "entry", entry);
        Assign(session, "liftEntry", liftEntry);
        Assign(session, "interlockEntry", interlockEntry);
        Assign(session, "finish", finish);
        Assign(session, "relayExit", relayExit);
        Assign(session, "liftExit", liftExit);
        Assign(session, "exit", exit);
        Assign(session, "lift", lift);
        Assign(session, "interlockSocket", interlockSocket);

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -25, 0);
        light.intensity = 1.25f;
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MaintenanceDemo.unity", true),
            new EditorBuildSettingsScene(path, true)
        };
        AssetDatabase.SaveAssets();
    }

    private static void SetFlag(Object target, string field)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
