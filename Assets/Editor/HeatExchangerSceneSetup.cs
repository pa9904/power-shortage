using UnityEditor;
using UnityEngine;
using static MaintenanceSceneSetup;

internal static class HeatExchangerSceneSetup
{
    internal static void AddRoom(GameObject player, Material floor, Material steel, Material blue, Material green, Material coolant)
    {
        var room = new GameObject("Heat Exchanger Room").transform;
        room.SetPositionAndRotation(new Vector3(4f, 0f, 61.8f), Quaternion.Euler(0, 90, 0));
        var coolingRoom = GameObject.Find("Cooling Pump Room").transform;
        var eastWall = coolingRoom.Find("Cooling East Wall");
        eastWall.position = new Vector3(4f, 3.2f, 54.825f);
        eastWall.localScale = new Vector3(.3f, 6.4f, 11.65f);
        Block("Cooling East Wall North", -2.375f, 3.2f, 0f, 2.45f, 6.4f, .3f, steel).transform.SetParent(coolingRoom, true);
        Block("Heat Exchanger Entrance Header", 0, 4.4f, 0, 2.3f, 4f, .3f, steel);
        var entranceGate = Block("Heat Exchanger Entrance Gate", 0, 1.2f, 0, 2.3f, 2.4f, .28f, blue);
        var coolingExit = coolingRoom.Find("Cooling Exit Panel").GetComponent<MaintenanceExit>();
        Assign(coolingExit, "onwardGate", entranceGate);
        AssignText(coolingExit, "completedMessage", "Cooling passage secured. The heat exchanger door on the east wall is open.");
        Sign("HEAT EXCHANGER", 0, 2.65f, -.18f, 2.25f);

        Block("Exchanger Entry Floor", 0, -.15f, 2.25f, 8f, .3f, 4.5f, floor);
        Block("Exchanger Basin Floor", 0, -1.75f, 8.55f, 8f, .3f, 8.1f, floor);
        Block("Exchanger West Wall", -4f, 1.8f, 9.75f, .3f, 6.8f, 19.5f, steel);
        Block("Exchanger East Wall", 4f, 1.8f, 9.75f, .3f, 6.8f, 19.5f, steel);
        Block("Exchanger Back Wall", 0, 1.8f, 19.5f, 8f, 6.8f, .3f, steel);
        Block("Exchanger Upper Landing", 0, 1.45f, 16.05f, 8f, .3f, 6.9f, floor);
        Block("Exchanger West Landing Rail", -1.67f, 2.15f, 12.65f, .66f, 1.1f, .12f, steel);
        Block("Exchanger East Landing Rail", 2.67f, 2.15f, 12.65f, 2.66f, 1.1f, .12f, steel);
        Block("Exchanger Return Catwalk", -2.92f, 1.45f, 7.85f, 1.86f, .3f, 9.6f, floor);
        Block("Exchanger Catwalk Rail", -2f, 2.15f, 7.85f, .12f, 1.1f, 9.6f, steel);
        Sign("RETURN TO CENTRAL CONTROL", -2.94f, 2.95f, 12.95f, 1.85f);

        for (int step = 0; step < 8; step++)
        {
            float top = -(step + 1) * .2f;
            Block($"Exchanger Access Step {step + 1}", 0, (top - 1.75f) / 2f, 4.65f + step * .3f,
                2.6f, top + 1.75f, .3f, floor);
        }

        var lowerGate = Block("Exchanger Lower Gate", 0, -.21f, 6.93f, 8f, 2.78f, .22f, blue);
        var water = Block("Exchanger Water", 0, -.13f, 9.82f, 7.7f, 2.94f, 5.55f, coolant);
        Object.DestroyImmediate(water.GetComponent<Collider>());
        Sign("BASIN ACCESS", 0, 1.56f, 6.74f, 2f);

        var platform = Child(room, "Floating Platform", new Vector3(0, 1.6f, 11.25f));
        var lowStop = Child(room, "Floating Platform Low Stop", new Vector3(0, -1.6f, 11.25f));
        var deck = Block("Float Deck", 0, 1.45f, 11.25f, 2.68f, .3f, 2.7f, steel, platform);
        Block("Float West Rail", -1.29f, 2.18f, 11.25f, .1f, 1.16f, 2.7f, steel, platform);
        Block("Float East Rail", 1.29f, 2.18f, 11.25f, .1f, 1.16f, 2.7f, steel, platform);
        var pumpSocket = Socket("Exchanger Pump Socket", "DRAIN PUMP", 1.65f, 0, 2.75f);
        var floatSocket = Socket("Exchanger Float Socket", "CELL DOCK", -.85f, 1.6f, 11.62f, platform);
        var exchanger = Child(room, "Heat Exchanger", Vector3.zero).gameObject.AddComponent<HeatExchanger>();
        Assign(exchanger, "pumpSocket", pumpSocket);
        Assign(exchanger, "platformSocket", floatSocket);
        Assign(exchanger, "platform", platform);
        Assign(exchanger, "deck", deck.GetComponent<BoxCollider>());
        Assign(exchanger, "lowStop", lowStop);
        Assign(exchanger, "water", water.transform);
        Assign(exchanger, "lowerGate", lowerGate);
        Control("Exchanger Drain Control", 2.72f, 1.22f, 3.86f);
        Control("Exchanger Refill Control", .85f, 2.82f, 11.62f, platform);
        Sign("DRAIN", 2.72f, 1.63f, 3.86f, .78f);
        Sign("REFILL", .85f, 3.23f, 11.62f, .82f).SetParent(platform, true);

        var exit = Block("Heat Exchanger Exit", -.85f, 2.91f, 17.7f, .78f, .48f, .22f, green)
            .AddComponent<MaintenanceExit>();
        Assign(exit, "machine", exchanger);
        Assign(exit, "onwardGate", coolingRoom.Find("Central Control Gate").gameObject);
        AssignText(exit, "incompleteMessage", "Refill the tank from the platform, then bring the cell here.");
        AssignText(exit, "completedMessage", "Central control unlocked. Follow the upper return catwalk.");
        Sign("CENTRAL CONTROL RELEASE", -.85f, 3.35f, 17.7f, 2.9f);
        AddHeatExchangerCheckpoint(player, room.TransformPoint(new Vector3(0, .02f, .85f)), room.rotation);
        Assign(player.GetComponent<MaintenanceReset>(), "exchanger", exchanger);

        GameObject Block(string name, float x, float y, float z, float w, float h, float d, Material material, Transform parent = null)
        {
            var piece = Box(name, room.TransformPoint(new Vector3(x, y, z)), new Vector3(w, h, d), material);
            piece.transform.rotation = room.rotation;
            piece.transform.SetParent(parent != null ? parent : room, true);
            return piece;
        }

        Transform Sign(string label, float x, float y, float z, float width) =>
            PuzzleSceneControls.Sign(room, floor, label, room.TransformPoint(new Vector3(x, y, z)), width);

        PowerSocket Socket(string name, string label, float x, float y, float z, Transform parent = null)
        {
            var socket = Child(room, name, new Vector3(x, y + 1.28f, z)).gameObject.AddComponent<PowerSocket>();
            Block(name + " Housing", x, y + 1.28f, z, .69f, .51f, .28f, blue, socket.transform);
            Block(name + " Post", x, y + .53f, z, .23f, 1.06f, .23f, steel, socket.transform);
            var cradle = Block(name + " Cradle", x, y + 1.05f, z - .30f, .58f, .10f, .42f, blue, socket.transform)
                .GetComponent<BoxCollider>();
            cradle.center = new Vector3(0, 2.1f, 0);
            cradle.size = new Vector3(1, 5.2f, 1);
            Assign(socket, "mount", Child(socket.transform, "Mount", new Vector3(0, 0, -.3f)));
            Sign(label, x, y + 1.71f, z, 1.32f).SetParent(socket.transform, true);
            if (parent != null)
                socket.transform.SetParent(parent, true);
            return socket;
        }

        void Control(string name, float x, float y, float z, Transform platformParent = null)
        {
            var control = Block(name, x, y, z, .44f, .36f, .28f, green, platformParent).AddComponent<HeatExchangerControl>();
            Assign(control, "exchanger", exchanger);
            if (platformParent == null)
                return;
            var serialized = new SerializedObject(control);
            serialized.FindProperty("refill").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
