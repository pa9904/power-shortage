using UnityEngine;
using static WorkshopSceneBuilder;

internal static class FreightMaintenanceSceneBuilder
{
    internal static void AddAnnex(WorkshopStage stage, Transform finish, Material floor, Material steel, Material blue,
        Material green, Material amber)
    {
        var root = new GameObject("Freight Maintenance Annex").transform;
        var wall = GameObject.Find("Wiring End Wall").transform;
        wall.name = "Annex Entrance West";
        wall.position = new Vector3(-3.15f, 1.9f, 59.6f);
        wall.localScale = new Vector3(3.7f, 3.8f, .25f);
        Piece("Annex Entrance East", 3.15f, 1.9f, 59.6f, 3.7f, 3.8f, .25f, steel);
        Piece("Annex Entrance Header", 0, 3.13f, 59.6f, 2.6f, 1.34f, .25f, steel);
        var gate = Piece("Annex Entry Gate", 0, 1.25f, 59.6f, 2.6f, 2.5f, .24f, steel);

        Piece("Annex Loading Floor", 0, -.15f, 63.25f, 10f, .3f, 7.3f, floor);
        Piece("Annex East Walk", 3.175f, -.15f, 70.6f, 3.65f, .3f, 7.4f, floor);
        Piece("Annex West Service Floor", -3.175f, -.15f, 72.70f, 3.65f, .3f, 4.05f, floor);
        Piece("Annex West Walkway", -3.86f, -.15f, 78.275f, 2.28f, .3f, 7.10f, floor);
        Piece("Annex Exit Floor", 0, -.15f, 85.4f, 10f, .3f, 7.2f, floor);
        Piece("Annex Pit Floor", 0, -3.65f, 74.1f, 10f, .3f, 29f, steel);
        Piece("Annex West Wall", -5f, 1.9f, 74.1f, .25f, 3.8f, 29f, steel);
        Piece("Annex East Lower", 5, 1.9f, 60.45f, .25f, 3.8f, 1.7f, steel);
        Piece("Annex East Pier", 5, 1.9f, 65.9f, .25f, 3.8f, 3.2f, steel);
        Piece("Annex East Upper", 5, 1.9f, 77, .25f, 3.8f, 13, steel);
        Piece("Relay Entry Corner", 5, 1.9f, 87.75f, .25f, 3.8f, 2.5f, steel);
        Piece("Annex East Panel", 5, 1.9f, 85, .25f, 3.8f, 3, steel);
        Piece("Annex Return Header", 5, 3.2f, 69, .25f, 1.2f, 3, steel);
        Piece("Annex Back Wall", 0, 1.9f, 89f, 10f, 3.8f, .25f, steel);
        Piece("Loading Pit Guard", -2.10f, .59f, 66.85f, 5.8f, 1.18f, .12f, steel);
        Piece("East Walk Inner Rail", 1.38f, .59f, 68.8f, .12f, 1.18f, 3.9f, steel);
        Piece("East Walk North Rail", 1.38f, .59f, 73.94f, .12f, 1.18f, .72f, steel);
        Piece("East Walk End Rail", 3.17f, .59f, 74.28f, 3.65f, 1.18f, .12f, steel);
        Piece("West Service Front Rail", -3.17f, .59f, 70.73f, 3.65f, 1.18f, .12f, steel);
        Piece("West Service Inner Rail", -1.38f, .59f, 74.01f, .12f, 1.18f, 1.26f, steel);
        Piece("West Service Exit Rail", -2.03f, .59f, 74.65f, 1.32f, 1.18f, .14f, steel);
        Piece("West Walk Inner Rail", -2.73f, .59f, 78.28f, .12f, 1.18f, 7.1f, steel);
        var pedestrianGate = Piece("West Personnel Gate", -3.86f, 1.22f, 75.25f, 2.28f, 2.44f, .22f, blue);
        Strip("Personnel Portal West Post", -4.94f, 1.24f, 75.25f, .12f, 2.48f, .30f, steel);
        Strip("Personnel Portal East Post", -2.78f, 1.24f, 75.25f, .12f, 2.48f, .30f, steel);
        Strip("Personnel Portal Header", -3.86f, 2.60f, 75.25f, 2.28f, .24f, .30f, steel);
        var walkwayLamp = Strip("Personnel Walkway Open Lamp", -3.86f, 2.49f, 75.05f, .62f, .10f, .08f, green);
        walkwayLamp.SetActive(false);
        Strip("Personnel Route Centerline", -3.49f, .014f, 77.25f, .10f, .018f, 10.8f, green);
        foreach (float z in new[] { 74.55f, 77.05f, 80.55f })
        {
            Strip("Personnel Arrow Left", -3.60f, .022f, z, .10f, .018f, .35f, green)
                .transform.rotation = Quaternion.Euler(0, 42, 0);
            Strip("Personnel Arrow Right", -3.38f, .022f, z, .10f, .018f, .35f, green)
                .transform.rotation = Quaternion.Euler(0, -42, 0);
        }
        Piece("Landing West Wall", -1.94f, .59f, 81.86f, .96f, 1.18f, .16f, steel);
        Piece("Landing Center Curb", 0, .24f, 81.86f, 2.96f, .48f, .16f, steel);
        Piece("Landing East Wall", 3.24f, .59f, 81.86f, 3.52f, 1.18f, .16f, steel);

        var entry = Marker("Annex Entry Dock", 0, 0, 65.20f);
        var middle = Marker("Annex Middle Dock", 0, 0, 72.08f);
        var far = Marker("Annex Exit Dock", 0, 0, 83.15f);
        var platform = Marker("Annex Freight Deck", 0, 0, 65.20f);
        platform.SetParent(root, true);
        var deck = Piece("Freight Transfer Platform", 0, -.13f, 65.20f, 2.84f, .26f, 2.74f, steel);
        deck.transform.SetParent(platform, true);
        Piece("Transfer Front Curb", 0, .215f, 63.99f, 2.84f, .43f, .10f, blue).transform.SetParent(platform, true);
        Piece("Transfer Rear Guard", 0, .44f, 66.52f, 2.84f, .88f, .10f, blue).transform.SetParent(platform, true);
        var socket = Control("Annex Cell Dock", -.65f, 1.22f, 65.89f, blue, WorkshopDevice.Action.AnnexSocket, "화물대 셀 소켓");
        socket.transform.SetParent(platform, true);
        GameObject.Find("Annex Cell Dock Stand").transform.SetParent(platform, true);
        var socketMarker = Marker("Annex Cell Mount", -.65f, 1.22f, 65.59f);
        socketMarker.SetParent(platform, true);

        Control("Annex Send Middle", 2.95f, 1.25f, 65.25f, green, WorkshopDevice.Action.AnnexToMiddle, "중앙으로 보내기");
        Control("Annex East Walkway Release", 4.28f, 1.26f, 73.33f, amber, WorkshopDevice.Action.AnnexWalkway, "인원 통로 열기");
        Control("Annex Track Release", -4.10f, 1.24f, 71.30f, amber, WorkshopDevice.Action.AnnexTrack, "마지막 선로 열기");
        Control("Annex Send Exit", -4.14f, 1.25f, 72.70f, green, WorkshopDevice.Action.AnnexToExit, "출구로 보내기");
        Control("Annex Recall", -4.10f, 1.25f, 73.92f, blue, WorkshopDevice.Action.AnnexRecall, "중앙으로 다시 부르기");
        Control("Annex Exit Terminal", 1.72f, 1.25f, 87.25f, green, WorkshopDevice.Action.AnnexExit, "회로 시험실 열기");
        var lamp = Strip("Last Rail Released Lamp", -4.1f, 1.94f, 71.30f, .36f, .14f, .12f, green);
        lamp.SetActive(false);
        Sign("화물 정비장", new Vector3(0, 3.01f, 59.39f), 2.5f);
        Sign("중앙 정차점", new Vector3(2.95f, 1.7f, 65.25f), 1.85f);
        Sign("인원 통로 개방", new Vector3(4.28f, 1.74f, 73.33f), 1.85f);
        Sign("선로", new Vector3(-4.1f, 1.55f, 71.30f), .56f, -60, .016f);
        Sign("발송", new Vector3(-4.14f, 1.55f, 72.70f), .72f, -60, .016f);
        Sign("호출", new Vector3(-4.1f, 1.55f, 73.92f), .60f, -60, .016f);
        Sign("인원 통로", new Vector3(-3.86f, 2.69f, 75.06f), 2.12f);

        var annex = root.gameObject.AddComponent<FreightMaintenance>();
        Set(annex, "platform", platform);
        Set(annex, "deck", deck.GetComponent<BoxCollider>());
        Set(annex, "entryStop", entry);
        Set(annex, "middleStop", middle);
        Set(annex, "exitStop", far);
        Set(annex, "cellSocket", socketMarker);
        Set(annex, "personnelGate", pedestrianGate);
        Set(annex, "walkwayLamp", walkwayLamp);
        Set(annex, "trackLamp", lamp);
        BalanceBayBuilder.Add(annex, floor, steel, blue, green, amber);
        Set(stage, "freightMaintenance", annex);
        Set(stage, "annexGate", gate);
        Set(stage, "annexStart", Marker("Annex Spawn", 0, .04f, 60.65f));
        finish.name = "Annex Finish";
        finish.position = new Vector3(1.72f, .04f, 86.25f);

        GameObject Piece(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var piece = Block(name, x, y, z, w, h, d, material);
            piece.transform.SetParent(root, true);
            return piece;
        }
        GameObject Control(string name, float x, float y, float z, Material material, WorkshopDevice.Action action, string label)
        {
            var control = CreateDevice(name, x, y, z, material, steel, action, label);
            control.transform.SetParent(root, true);
            GameObject.Find(name + " Stand").transform.SetParent(root, true);
            return control.gameObject;
        }
        void Sign(string text, Vector3 position, float width, float yaw = 0, float characterSize = .024f)
        {
            var plate = Strip(text + " Panel", position.x, position.y, position.z, width, .29f, .07f, floor);
            plate.transform.SetParent(root, true);
            plate.transform.rotation = Quaternion.Euler(0, yaw, 0);
            var label = new GameObject(text + " Sign");
            label.transform.SetPositionAndRotation(position - plate.transform.forward * .045f, plate.transform.rotation);
            label.transform.SetParent(root, true);
            var mesh = label.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.fontSize = 48;
            mesh.characterSize = characterSize;
            Set(label.AddComponent<WorkshopSign>(), "shader", Shader.Find("Unlit/Transparent"));
        }
    }
}
