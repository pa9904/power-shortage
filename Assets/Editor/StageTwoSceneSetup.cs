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
        Block("End Wall", 0, 3.2f, 11.5f, 8, 6.4f, 0.3f, steel);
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

        void Sign(string label, Vector3 position, float width, bool doubleSided = false)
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
            }
        }

        PowerSocket Socket(string name, string label, float x, float z)
        {
            var source = Child(room, name, new Vector3(x, 4.48f, z)).gameObject.AddComponent<PowerSocket>();
            Block(name + " Housing", x, 4.48f, z, 0.69f, 0.51f, 0.28f, blue).transform.SetParent(source.transform, true);
            Block(name + " Post", x, 3.73f, z, 0.23f, 1.06f, 0.23f, steel);
            var cradle = Block(name + " Cradle", x, 4.25f, z - 0.30f, 0.58f, 0.10f, 0.42f, blue);
            cradle.transform.SetParent(source.transform, true);
            var hitArea = cradle.GetComponent<BoxCollider>();
            hitArea.center = new Vector3(0, 2.1f, 0);
            hitArea.size = new Vector3(1, 5.2f, 1);
            Assign(source, "mount", Child(source.transform, "Mount", new Vector3(0, 0, -0.30f)));
            LabelControl(source, label + " socket");
            Sign(label.ToUpperInvariant(), new Vector3(x, 4.91f, z), label == "Pump" ? 0.80f : 1.50f, doubleSided: true);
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

        var exit = Block("Relay Exit Terminal", 0, 4.55f, 11.25f, 0.76f, 0.48f, 0.18f, green).AddComponent<MaintenanceExit>();
        Assign(exit, "machine", conveyor);
        Assign(exit, "requiredMachine", pump);
        AssignText(exit, "incompleteMessage", "Lock the dry route, send the cell, and bring it here.");
        AssignText(exit, "completedMessage", "Relay station complete.");
        LabelControl(exit, "Exit terminal");
        var entry = Child(room, "Relay Entry", new Vector3(-0.8f, 3.22f, -3.42f));
        var finish = Child(room, "Relay Arrival", new Vector3(0, 3.22f, 10.1f));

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
        Assign(session, "finish", finish);
        Assign(session, "exit", exit);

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
