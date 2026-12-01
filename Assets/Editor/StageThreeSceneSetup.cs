using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static MaintenanceSceneSetup;

public static class StageThreeSceneSetup
{
    public static void Create()
    {
        const string path = "Assets/Scenes/StageThree.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var floor = CreateMaterial("Concrete", new Color(.31f, .34f, .37f));
        var steel = CreateMaterial("Steel", new Color(.18f, .22f, .25f));
        var amber = CreateMaterial("CellAmber", new Color(1f, .69f, .12f));
        var blue = CreateMaterial("SocketBlue", new Color(.14f, .59f, .87f));
        var green = CreateMaterial("ManualGreen", new Color(.24f, .80f, .37f));
        var cyan = CreateMaterial("Coolant", new Color(.08f, .58f, .67f));
        var room = new GameObject("Generator Complex").transform;

        GameObject Block(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var block = Box(name, new Vector3(x, y, z), new Vector3(w, h, d), material);
            block.transform.SetParent(room, true);
            return block;
        }

        PowerSocket Socket(string name, string label, float x, float z) =>
            PuzzleSceneControls.Socket(room, blue, steel, floor, name, label, new Vector3(x, 0, z));

        Transform Sign(string label, Vector3 position, float width) => PuzzleSceneControls.Sign(room, floor, label, position, width);

        ManualLatch Latch(string name, Vector3 position, GameObject gate, string label, string feedback)
        {
            var latch = AddLatch(name, position, gate, steel, green);
            latch.transform.SetParent(room, true);
            PuzzleSceneControls.Label(latch, label);
            AssignText(latch, "openedMessage", feedback);
            return latch;
        }

        MaintenanceExit Terminal(string name, Vector3 position, string label, string incomplete, string complete)
        {
            var terminal = Block(name, position.x, position.y, position.z, .88f, .48f, .22f, green)
                .AddComponent<MaintenanceExit>();
            PuzzleSceneControls.Label(terminal, label);
            AssignText(terminal, "incompleteMessage", incomplete);
            AssignText(terminal, "completedMessage", complete);
            return terminal;
        }

        Block("Service Floor", 0, -.15f, 20f, 12f, .30f, 44f, floor);
        Block("West Exterior", -6f, 3.45f, 20f, .3f, 6.9f, 44f, steel);
        Block("East Exterior", 6f, 3.45f, 20f, .3f, 6.9f, 44f, steel);
        Block("Entry Wall", 0, 3.45f, -2f, 12f, 6.9f, .3f, steel);
        Block("Generator End Wall", 0, 3.45f, 41.9f, 12f, 6.9f, .3f, steel);
        Block("West Wing Divider", -2, 2f, 9.2f, .25f, 4f, 8.4f, steel);
        Block("East Wing Divider", 2, 2f, 9.2f, .25f, 4f, 8.4f, steel);
        Block("West Wing End", -4, 2f, 13.35f, 4f, 4f, .28f, steel);
        Block("East Wing End", 4, 2f, 13.35f, 4f, 4f, .28f, steel);
        var firstGate = Block("Center West Lock", 0, 1.26f, 7.25f, 3.78f, 2.52f, .24f, steel);
        var secondGate = Block("Center East Lock", 0, 1.26f, 11f, 3.78f, 2.52f, .24f, steel);
        Sign("SERVICE CORRIDOR", new Vector3(0, 2.85f, 7.05f), 2.9f);

        var westSocket = Socket("West Wing Socket", "West", -3.95f, 3.45f);
        var eastSocket = Socket("East Wing Socket", "East", 3.95f, 3.45f);
        var westLatch = Wing(-3.95f, "West", westSocket, firstGate);
        var eastLatch = Wing(3.95f, "East", eastSocket, secondGate);
        ManualLatch Wing(float x, string wing, PowerSocket socket, GameObject gate)
        {
            var panel = Block(wing + " Wing Panel", x, 1.2f, 5.8f, 3.88f, 2.4f, .25f, blue);
            var sliding = Child(room, wing + " Wing Door", Vector3.zero).gameObject.AddComponent<SlidingDoor>();
            panel.transform.SetParent(sliding.transform, true);
            Assign(sliding, "panel", panel.transform);
            Assign(socket, "door", sliding);
            return Latch(wing + " Wing Release", new Vector3(x, 1.22f, 11.5f), gate, "Release " + wing.ToLowerInvariant() + " lock",
                wing + " corridor lock released. Recover the cell from this wing's socket.");
        }

        Block("Hoist Bulkhead West", -3.92f, 2.6f, 18.2f, 4.16f, 5.2f, .25f, steel);
        Block("Hoist Bulkhead East", 3.92f, 2.6f, 18.2f, 4.16f, 5.2f, .25f, steel);
        var hoistGate = Block("Hoist Bay Gate", 0, 1.22f, 18.2f, 3.7f, 2.44f, .25f, steel);
        var junctionExit = Terminal("Junction Terminal", new Vector3(-1.3f, 1.28f, 17.5f), "Service checkpoint",
            "Release both corridor locks and bring the cell.", "Service corridor secured. Enter the hoist bay.");
        Assign(junctionExit, "inspectionLatch", westLatch);
        Assign(junctionExit, "accessLatch", eastLatch);
        Assign(junctionExit, "onwardGate", hoistGate);

        Block("Personnel Upper Deck", -3.45f, 3.45f, 26.625f, 5.1f, .30f, 4.15f, floor);
        Block("Stair Upper Deck", 3.575f, 3.45f, 27.85f, 4.85f, .30f, 1.7f, floor);
        Block("Generator Deck", 0, 3.45f, 35.3f, 12f, .30f, 13.2f, floor);
        Block("Upper Deck West Guard", -5.05f, 4.18f, 24.55f, 1.9f, 1.16f, .12f, steel);
        Block("Upper Deck East Guard", -1.2f, 4.18f, 24.55f, .8f, 1.16f, .12f, steel);
        Block("Shaft West Guard", -.90f, 4.15f, 26.55f, .12f, 1.1f, 4.0f, steel);
        Block("Shaft East Guard", 1.15f, 4.15f, 27.85f, .12f, 1.1f, 1.7f, steel);
        Block("Stair Divider", 1.37f, 2.25f, 24.3f, .24f, 4.5f, 5.4f, steel);
        var stairGate = Block("Personnel Stair Gate", 3.72f, 4.8f, 27f, 4.48f, 2.4f, .24f, steel);
        for (int i = 0; i < 18; i++)
        {
            float top = (i + 1) * .2f;
            Block($"Personnel Stair {i + 1}", 3.725f, top / 2f - .15f, 21.75f + i * .30f,
                4.55f, top + .30f, .30f, floor);
        }

        var platform = Child(room, "Personnel Lift Platform", new Vector3(-2.9f, 0, 23.25f));
        var liftStop = Child(room, "Personnel Lift Stop", new Vector3(-2.9f, 3.6f, 23.25f));
        GameObject Fixture(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var block = Block(name, platform.position.x + x, y, platform.position.z + z, w, h, d, material);
            block.transform.SetParent(platform, true);
            return block;
        }

        var deck = Fixture("Personnel Lift Deck", 0, -.15f, 0, 2.6f, .3f, 2.6f, steel);
        Fixture("Personnel Lift West Rail", -1.25f, .58f, 0, .1f, 1.16f, 2.6f, steel);
        Fixture("Personnel Lift East Rail", 1.25f, .58f, 0, .1f, 1.16f, 2.6f, steel);
        var boardGate = Fixture("Personnel Lift Boarding Gate", 0, .58f, -1.25f, 2.6f, 1.16f, .1f, steel);
        var liftSocket = Socket("Personnel Lift Socket", "Lift", -3.72f, 23.60f);
        liftSocket.transform.SetParent(platform, true);
        var lift = Fixture("Personnel Lift Button", .82f, 1.2f, .40f, .44f, .35f, .28f, green)
            .AddComponent<MaintenanceLift>();
        Assign(lift, "platform", platform);
        Assign(lift, "deck", deck.GetComponent<BoxCollider>());
        Assign(lift, "upperStop", liftStop);
        Assign(lift, "boardingGate", boardGate);
        Assign(lift, "socket", liftSocket);
        PuzzleSceneControls.Label(lift, "Operate personnel lift");

        var stairLatch = Latch("Personnel Stair Release", new Vector3(4.8f, 4.82f, 30.3f), stairGate,
            "Release personnel stairs", "Stairs released. Bring the lift back down to free the cell for the freight hoist.");
        Sign("PERSONNEL STAIRS", new Vector3(3.65f, 2.35f, 21.45f), 2.6f);

        var hoist = Child(room, "Freight Hoist", Vector3.zero).gameObject.AddComponent<CellConveyor>();
        var launch = Child(room, "Freight Launch", new Vector3(.12f, 1.31f, 24.55f));
        var receiver = Child(room, "Freight Receiver", new Vector3(.12f, 4.48f, 28.52f));
        var belt = Child(room, "Freight Rail", (launch.position + receiver.position) / 2f);
        Vector3 railDirection = receiver.position - launch.position;
        var rail = Block("Freight Rail Deck", belt.position.x, belt.position.y - .26f, belt.position.z,
            .76f, .13f, railDirection.magnitude, steel);
        rail.transform.rotation = Quaternion.LookRotation(railDirection);
        rail.transform.SetParent(belt, true);
        var receiverGuard = Block("Freight Receiver Guard", .12f, 4.75f, 28.92f, 1f, 2.3f, .14f, steel);
        Block("Receiver Rest", .12f, 3.88f, 28.5f, .82f, .6f, .55f, steel);
        Assign(hoist, "socket", Socket("Freight Hoist Socket", "Hoist", -.45f, 20.63f));
        Assign(hoist, "belt", belt);
        Assign(hoist, "launch", launch);
        Assign(hoist, "receiver", receiver);
        Assign(hoist, "carrier", Child(room, "Freight Carrier", launch.position));
        Assign(hoist, "personnelGate", receiverGuard);
        AssignText(hoist, "deliveryMessage", "Cell sent up the freight rail. Take the personnel stairs. Press R if they are still locked.");

        var align = Block("Freight Hoist Button", -.60f, 1.18f, 22.2f, .45f, .36f, .26f, green)
            .AddComponent<ConveyorControl>();
        var tray = Block("Freight Loading Tray", .12f, 1.03f, 24.35f, .82f, .24f, .48f, green)
            .AddComponent<ConveyorControl>();
        Assign(align, "conveyor", hoist);
        Assign(tray, "conveyor", hoist);
        var serializedTray = new SerializedObject(tray);
        serializedTray.FindProperty("loadingTray").boolValue = true;
        serializedTray.ApplyModifiedPropertiesWithoutUndo();
        PuzzleSceneControls.Label(align, "Align freight rail");
        PuzzleSceneControls.Label(tray, "Send cell to upper deck");

        var finalExit = Terminal("Generator Terminal", new Vector3(0, 4.9f, 39.8f), "Restore facility power",
            "Release the stairs, park the lift below, and deliver the cell via the freight hoist.", "The facility is back online.");
        Assign(finalExit, "machine", hoist);
        Assign(finalExit, "accessLatch", stairLatch);
        Assign(finalExit, "requiredParkedLift", lift);
        var statusCover = Block("Generator Offline Cover", 0, 5.4f, 41.36f, 3.7f, 2.8f, .2f, steel);
        Sign("GENERATOR OFFLINE", new Vector3(0, 5.5f, 41.22f), 3f).SetParent(statusCover.transform, true);
        Block("Generator Status Panel", 0, 5.4f, 41.65f, 3.5f, 2.6f, .2f, cyan);
        Sign("FACILITY ONLINE", new Vector3(0, 5.5f, 41.49f), 2.8f);
        Assign(finalExit, "onwardGate", statusCover);

        var entry = Child(room, "Generator Entry", new Vector3(0, .02f, -.75f));
        var hoistEntry = Child(room, "Freight Entry", new Vector3(0, .02f, 19f));
        var finish = Child(room, "Generator Arrival", new Vector3(0, 3.62f, 38.75f));
        var actor = new GameObject("Player");
        actor.transform.position = entry.position;
        var character = actor.AddComponent<CharacterController>();
        character.center = new Vector3(0, .90f, 0);
        character.height = 1.8f;
        character.radius = .3f;
        var camera = Child(actor.transform, "Camera", new Vector3(0, 1.58f, 0)).gameObject.AddComponent<Camera>();
        camera.nearClipPlane = .05f;
        camera.gameObject.tag = "MainCamera";
        var hand = Child(camera.transform, "Hand", new Vector3(.35f, -.29f, .68f));
        Assign(actor.AddComponent<PrototypeWalk>(), "view", camera);
        var interaction = actor.AddComponent<PlayerInteraction>();
        Assign(interaction, "view", camera);
        Assign(interaction, "hand", hand);
        var cell = new GameObject("Cell");
        cell.transform.position = entry.position;
        var body = Box("Power Cell", entry.position, Vector3.one * .4f, amber);
        body.transform.SetParent(cell.transform, true);
        Object.DestroyImmediate(body.GetComponent<Collider>());
        cell.AddComponent<BoxCollider>().size = Vector3.one * .4f;
        var session = actor.AddComponent<StageThreeSession>();
        Assign(session, "cell", cell.AddComponent<PowerCell>());
        Assign(session, "hand", hand);
        Assign(session, "entry", entry);
        Assign(session, "hoistEntry", hoistEntry);
        Assign(session, "finish", finish);
        Assign(session, "junctionExit", junctionExit);
        Assign(session, "finalExit", finalExit);
        Assign(session, "westSocket", westSocket);
        Assign(session, "eastSocket", eastSocket);
        Assign(session, "lift", lift);

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -25, 0);
        light.intensity = 1.25f;
        RenderSettings.ambientLight = new Color(.55f, .55f, .55f);
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MaintenanceDemo.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/StageTwo.unity", true),
            new EditorBuildSettingsScene(path, true)
        };
        AssetDatabase.SaveAssets();
    }
}
