using UnityEditor;
using UnityEngine;
using static MaintenanceSceneSetup;

internal static class CentralPowerSceneSetup
{
    internal static void Configure(Material concrete, Material steel, Material blue, Material green)
    {
        var room = GameObject.Find("Central Control Room").transform;
        var platform = room.Find("Central Lift Platform");
        var lift = platform.Find("Central Lift Button").GetComponent<MaintenanceLift>();
        var relay = room.Find("Central Upper Relay").GetComponent<ManualLatch>();
        var door = room.Find("Central Door Drive").GetComponent<SlidingDoor>();
        var exit = room.Find("Central Exit Panel").GetComponent<MaintenanceExit>();
        Object.DestroyImmediate(platform.Find("Central Lift Socket").gameObject);
        Object.DestroyImmediate(platform.Find("Central Lift Socket Post").gameObject);
        Object.DestroyImmediate(room.Find("Central Door Socket").gameObject);
        Object.DestroyImmediate(room.Find("Central Door Socket Post").gameObject);

        var input = PuzzleSceneControls.Socket(room, blue, steel, concrete, "Central Feed Socket", "INPUT",
            new Vector3(.25f, 0, 67.75f));
        var distribution = Child(room, "Central Distribution", Vector3.zero).gameObject.AddComponent<CentralPowerDistribution>();
        Assign(distribution, "input", input);
        Assign(distribution, "lift", lift);
        Assign(distribution, "door", door);
        Assign(distribution, "upperRelay", relay);
        Assign(lift, "socket", input);
        Assign(lift, "distribution", distribution);
        Assign(exit, "requiredMachine", distribution);
        AssignText(exit, "incompleteMessage", "Route power to the exit door, unlock the bypass, and bring the cell here.");

        var selector = Piece("Central Load Selector", new Vector3(2.72f, 1.24f, 67.65f), new Vector3(.55f, .44f, .28f), green)
            .AddComponent<CentralPowerControl>();
        Piece("Central Selector Post", new Vector3(2.72f, .52f, 67.65f), new Vector3(.23f, 1.04f, .23f), steel);
        Assign(selector, "distribution", distribution);
        var relaySwitch = relay.gameObject.AddComponent<CentralPowerControl>();
        Assign(relaySwitch, "distribution", distribution);
        var serialized = new SerializedObject(relaySwitch);
        serialized.FindProperty("doorRelay").boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        Sign("LOAD SELECT", new Vector3(2.72f, 1.63f, 67.65f), 1.55f);
        Sign("DOOR RELAY", new Vector3(-2.25f, 5.02f, 73.44f), 1.62f);
        Sign("DISTRIBUTION PANEL", new Vector3(1.78f, 3.37f, 67.9f), 2.6f);

        var board = Piece("Central Circuit Board", new Vector3(1.82f, 2.64f, 68.02f), new Vector3(3.55f, 1.12f, .13f), steel);
        Object.DestroyImmediate(board.GetComponent<Collider>());
        var inputTrace = Circuit("INPUT", .76f, 2.29f, new Vector3(.76f, 2.17f, 67.87f), new Vector3(.8f, .068f, .04f));
        var liftTrace = Circuit("LIFT", 1.82f, 2.62f, new Vector3(1.08f, 2.5f, 67.87f), new Vector3(1.56f, .068f, .04f));
        var doorTrace = Circuit("DOOR", 2.92f, 2.95f, new Vector3(1.65f, 2.82f, 67.87f), new Vector3(2.61f, .068f, .04f));
        Assign(distribution, "inputIndicator", inputTrace);
        Assign(distribution, "liftIndicator", liftTrace);
        Assign(distribution, "doorIndicator", doorTrace);

        GameObject Circuit(string label, float x, float y, Vector3 tracePosition, Vector3 traceSize)
        {
            Sign(label, new Vector3(x, y, 67.82f), .69f);
            var path = Child(room, "Central " + label + " Indicator", Vector3.zero);
            var darkTrace = Piece(label + " Trace Base", tracePosition + Vector3.forward * .025f, traceSize, concrete);
            Object.DestroyImmediate(darkTrace.GetComponent<Collider>());
            var litTrace = Piece(label + " Live Trace", tracePosition, traceSize, green);
            litTrace.transform.SetParent(path, true);
            Object.DestroyImmediate(litTrace.GetComponent<Collider>());
            path.gameObject.SetActive(false);
            return path.gameObject;
        }

        GameObject Piece(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        void Sign(string label, Vector3 position, float width) => PuzzleSceneControls.Sign(room, concrete, label, position, width);
    }
}
