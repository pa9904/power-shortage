using UnityEngine;
using static MaintenanceSceneSetup;

internal static class StageTwoBridgeSceneSetup
{
    internal static void AddZone(Transform station, StageTwoSession session, MaintenanceExit interlockExit, Transform finish,
        Material floor, Material steel, Material blue, Material green)
    {
        var room = Child(station, "Rotating Bridge Bay", Vector3.zero);
        var endWall = station.Find("Interlock End");
        endWall.name = "Bridge Entrance West Wall";
        endWall.position = new Vector3(-2.75f, 7.9f, 36f);
        endWall.localScale = new Vector3(2.5f, 3f, .3f);
        Block("Bridge Entrance East Wall", 2.75f, 7.9f, 36f, 2.5f, 3f, .3f, steel);
        Block("Bridge Entrance Header", 0, 9.05f, 36f, 3f, .7f, .3f, steel);
        var entryGate = Block("Bridge Entry Gate", 0, 7.55f, 36f, 3f, 2.3f, .28f, steel);
        interlockExit.transform.position = new Vector3(-2.25f, 7.65f, 35.55f);
        Assign(interlockExit, "onwardGate", entryGate);
        AssignText(interlockExit, "incompleteMessage", "Release the bypass and bring the cell to the checkpoint.");
        AssignText(interlockExit, "completedMessage", "Interlock cleared. Enter the rotating bridge bay.");
        AssignText(interlockExit.GetComponent<PuzzleControlLabel>(), "label", "Bridge checkpoint");

        Block("Bridge South Deck", 0, 6.25f, 39f, 8f, .3f, 6f, floor);
        Block("Bridge North Deck", 0, 6.25f, 56.2f, 8f, .3f, 8.4f, floor);
        Block("Bridge East Deck", 6.7f, 6.25f, 47f, 3.4f, .3f, 4.1f, floor);
        Block("Bridge Pit Floor", 0, -3.65f, 48.2f, 16.8f, .30f, 24.4f, steel);
        Block("Bridge Exterior West", -8.4f, 2.95f, 48.15f, .3f, 13.1f, 24.3f, steel);
        Block("Bridge Exterior East", 8.4f, 2.95f, 48.15f, .3f, 13.1f, 24.3f, steel);
        Block("Bridge North End", 0f, 7.9f, 60.4f, 8f, 3f, .28f, steel);
        Block("South West Guard", -3.93f, 6.95f, 39f, .14f, 1.1f, 6f, steel);
        Block("South East Guard", 3.93f, 6.95f, 39f, .14f, 1.1f, 6f, steel);
        Block("North West Guard", -3.93f, 6.95f, 56.2f, .14f, 1.1f, 8.4f, steel);
        Block("North East Guard", 3.93f, 6.95f, 56.2f, .14f, 1.1f, 8.4f, steel);
        Block("South West Pit Rail", -2.65f, 6.95f, 41.93f, 2.7f, 1.1f, .14f, steel);
        Block("South East Pit Rail", 2.65f, 6.95f, 41.93f, 2.7f, 1.1f, .14f, steel);
        Block("North West Pit Rail", -2.65f, 6.95f, 52.07f, 2.7f, 1.1f, .14f, steel);
        Block("North East Pit Rail", 2.65f, 6.95f, 52.07f, 2.7f, 1.1f, .14f, steel);
        Block("East Deck South Guard", 6.7f, 6.95f, 45f, 3.4f, 1.1f, .14f, steel);
        Block("East Deck North Guard", 6.7f, 6.95f, 49f, 3.4f, 1.1f, .14f, steel);

        var platform = Child(room, "Bridge Turntable", new Vector3(0, 6.4f, 47f));
        var deck = Fixture("Turntable Deck", 0, 6.25f, 47f, 2.6f, .3f, 10.04f, steel);
        Fixture("Turntable West Rail", -1.23f, 6.96f, 47f, .12f, 1.12f, 9.7f, steel);
        Fixture("Turntable East Rail", 1.23f, 6.96f, 47f, .12f, 1.12f, 9.7f, steel);
        var socket = PuzzleSceneControls.Socket(room, blue, steel, floor, "Bridge Socket", "Bridge", new Vector3(-.84f, 6.4f, 47.24f));
        socket.transform.SetParent(platform, true);
        var button = Fixture("Bridge Turn Control", .82f, 7.63f, 47.24f, .42f, .34f, .28f, green)
            .AddComponent<RotatingBridge>();
        Fixture("Turn Control Post", .82f, 6.94f, 47.24f, .18f, 1.08f, .18f, steel);
        Assign(button, "platform", platform);
        Assign(button, "deck", deck.GetComponent<BoxCollider>());
        Assign(button, "socket", socket);
        PuzzleSceneControls.Label(button, "Turn bridge");

        Block("North Door Left", -2.75f, 7.9f, 55.3f, 2.5f, 3f, .28f, steel);
        Block("North Door Right", 2.75f, 7.9f, 55.3f, 2.5f, 3f, .28f, steel);
        Block("North Door Header", 0, 9.05f, 55.3f, 3f, .7f, .28f, steel);
        var exitGate = Block("Bridge North Gate", 0, 7.55f, 55.3f, 3f, 2.3f, .28f, steel);
        var latch = AddLatch("East Deck Release", new Vector3(7.7f, 7.67f, 47f), exitGate, steel, green);
        latch.transform.SetParent(room, true);
        latch.transform.rotation = Quaternion.Euler(0, -90, 0);
        AssignText(latch, "openedMessage", "North gate released. Return to the bridge and turn it north before taking the cell.");
        PuzzleSceneControls.Label(latch, "Release north gate");
        PuzzleSceneControls.Sign(room, floor, "EAST RELEASE", new Vector3(7.75f, 8.55f, 47f), 1.72f)
            .Rotate(0, 90, 0);
        PuzzleSceneControls.Sign(room, floor, "NORTH EXIT", new Vector3(0, 8.85f, 55.11f), 1.68f);
        PuzzleSceneControls.Sign(room, floor, "ROTATING BRIDGE", new Vector3(0, 8.62f, 41.75f), 2.38f);

        var exit = Block("Bridge Exit Terminal", 0, 7.65f, 59.85f, .8f, .48f, .22f, green).AddComponent<MaintenanceExit>();
        Assign(exit, "machine", button);
        Assign(exit, "accessLatch", latch);
        AssignText(exit, "incompleteMessage", "Release the north gate, align the bridge north, and bring the cell.");
        AssignText(exit, "completedMessage", "Stage 2 complete. You crossed the bridge with the cell.");
        PuzzleSceneControls.Label(exit, "Stage 2 exit");
        finish.name = "Bridge Arrival";
        finish.position = new Vector3(0, 6.42f, 58.8f);

        Assign(session, "bridgeEntry", Child(room, "Bridge Entry", new Vector3(0, 6.42f, 37.1f)));
        Assign(session, "interlockExit", interlockExit);
        Assign(session, "exit", exit);
        Assign(session, "bridge", button);

        GameObject Block(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Box(name, new Vector3(x, y, z), new Vector3(w, h, d), material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        GameObject Fixture(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(platform, true);
            return piece;
        }
    }
}
