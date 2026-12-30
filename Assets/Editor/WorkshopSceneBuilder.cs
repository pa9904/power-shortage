using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class WorkshopSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Workshop.unity";

    [MenuItem("Tools/Power Shortage/Open Stage 1")]
    public static void Open()
    {
        if (File.Exists(ScenePath))
            EditorSceneManager.OpenScene(ScenePath);
        else
            Create();
    }

    public static void Create()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var concrete = Material("Concrete", new Color(.30f, .37f, .40f));
        var steel = Material("Steel", new Color(.11f, .17f, .20f));
        var blue = Material("Power", new Color(.12f, .49f, .75f));
        var amber = Material("Cell", new Color(.98f, .64f, .13f));
        var mint = Material("Control", new Color(.28f, .82f, .59f));
        var clay = Material("Return", new Color(.56f, .23f, .13f));

        Block("Workshop Floor", 0, -.15f, 9.65f, 10, .3f, 8.3f, concrete);
        Block("Freight Loading Floor", 0, -.15f, 17.65f, 10, .3f, 7.7f, concrete);
        Block("Freight Inspection Floor", 0, -.15f, 30.1f, 10, .3f, 8.2f, concrete);
        Block("Pit Floor", 0, -3.55f, 23.75f, 10, .3f, 4.5f, steel);
        Block("Hub South Wall", 0, 1.9f, 5.5f, 10, 3.8f, .25f, steel);
        Block("Inspection End Wall", 0, 1.9f, 34.2f, 10, 3.8f, .25f, steel);
        Device("Workshop Terminal", 1.92f, 1.27f, 12.25f, mint, WorkshopDevice.Action.WorkshopExit, "화물 검사실 열기");
        Block("Freight Entrance West", -3.2f, 1.9f, 13.8f, 3.6f, 3.8f, .25f, steel);
        Block("Freight Entrance East", 3.2f, 1.9f, 13.8f, 3.6f, 3.8f, .25f, steel);
        Block("Inspection South Wall", 0, 1.9f, 14, 2.8f, 3.8f, .18f, steel);
        var freightGate = Block("Freight Hall Gate", 0, .46f, 13.55f, 2.8f, .92f, .16f, amber);
        Strip("Freight Entrance Arrow", 0, .02f, 13, .40f, .03f, 1.3f, mint);

        Block("Personnel Catwalk", 3.45f, -.12f, 23.75f, 2.06f, .24f, 4.6f, concrete);
        Block("Catwalk West Rail", 2.48f, .5f, 23.75f, .12f, 1, 4.6f, steel);
        Block("Catwalk East Rail", 4.42f, .5f, 22.75f, .12f, 1, 2.65f, steel);
        Block("Near Pit Barrier", -.97f, .62f, 21.48f, 6.1f, 1.24f, .16f, steel);
        Block("Far Pit Barrier", -.97f, .62f, 26.02f, 6.1f, 1.24f, .16f, steel);
        Device("Rail Switch", .15f, 1.25f, 17.1f, mint, WorkshopDevice.Action.Route, "레일 목적지 전환");
        Device("Loading Tray", -2.4f, .9f, 18.5f, blue, WorkshopDevice.Action.Send, "레일에 셀 싣기");
        Device("Inspection Terminal", .2f, 1.26f, 32.45f, mint, WorkshopDevice.Action.CargoExit, "검사 완료");
        var launch = Marker("Cargo Launch", -2.4f, 1.12f, 19.0f);
        var carrier = Marker("Cargo Carrier", -2.4f, 1.12f, 19.0f);
        var near = Marker("Return Receiver", -4.0f, 1.07f, 20.0f);
        var far = Marker("Inspection Receiver", -2.4f, 1.07f, 28.25f);
        Block("Return Cradle", -4.0f, .42f, 20.0f, .82f, .84f, .64f, clay);
        Block("Inspection Cradle", -2.4f, .42f, 28.25f, .82f, .84f, .64f, blue);
        var nearRail = Rail("Return Rail", launch.position, near.position, clay);
        var farRail = Rail("Inspection Rail", launch.position, far.position, mint);
        var routeNear = Strip("Return Route Lamp", -.31f, 1.68f, 17.10f, .40f, .13f, .12f, amber);
        var routeFar = Strip("Inspection Route Lamp", .61f, 1.68f, 17.10f, .40f, .13f, .12f, mint);
        nearRail.transform.SetParent(routeNear.transform, true);
        farRail.transform.SetParent(routeFar.transform, true);
        routeFar.SetActive(false);

        var start = Marker("Workshop Spawn", 0, .04f, 6.6f);
        var cargo = Marker("Freight Spawn", 0, .04f, 14.9f);
        var finish = Marker("Inspection Finish", 0, .04f, 31.1f);
        var player = new GameObject("Player");
        player.transform.position = start.position;
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = .3f;
        controller.center = Vector3.up * .9f;
        var view = new GameObject("Camera").AddComponent<Camera>();
        view.tag = "MainCamera";
        view.transform.SetParent(player.transform, false);
        view.transform.localPosition = Vector3.up * 1.58f;
        view.nearClipPlane = .05f;
        var hand = new GameObject("Hand").transform;
        hand.SetParent(view.transform, false);
        hand.localPosition = new Vector3(.34f, -.29f, .67f);
        var cell = Block("Cell", 0, 0, 0, .4f, .4f, .4f, amber).AddComponent<WorkshopCell>();
        cell.Attach(hand);
        var walk = player.AddComponent<WorkshopPlayer>();
        var stage = player.AddComponent<WorkshopStage>();
        Set(walk, "view", view);
        Set(walk, "stage", stage);
        foreach (var (name, value) in new (string, Object)[]
        {
            ("player", walk), ("cell", cell), ("hand", hand),
            ("cargoGate", freightGate), ("launch", launch),
            ("carrier", carrier), ("returnReceiver", near), ("farReceiver", far), ("returnRouteIndicator", routeNear),
            ("farRouteIndicator", routeFar), ("workshopStart", start), ("cargoStart", cargo), ("finish", finish)
        })
            Set(stage, name, value);

        WorkshopHubBuilder.Add(stage, concrete, steel, blue, mint, amber);
        InspectionWingBuilder.Add(stage, concrete, steel, blue, mint, amber);
        ServiceWingSceneBuilder.AddWing(stage, finish, concrete, steel, blue, mint, amber);
        FreightMaintenanceSceneBuilder.AddAnnex(stage, finish, concrete, steel, blue, mint, amber);
        MaintenanceTestingSceneBuilder.AddRooms(stage, concrete, steel, blue, mint, amber);
        LoadTestingSceneBuilder.AddRoom(stage, finish, concrete, steel, blue, mint, amber);
        LogisticsSceneBuilder.AddRoom(stage, concrete, steel, blue, mint, amber);
        CoolingStationBuilder.Add(stage, concrete, steel, blue, mint, amber, clay);

        PurificationHallBuilder.Add(stage, concrete, steel, blue, mint, amber, clay);
        BlowerHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        SteamHallBuilder.Add(stage, concrete, steel, blue, mint, amber, clay);
        FrostHallBuilder.Add(stage, concrete, steel, blue, mint, amber,
            Material("Ice", new Color(.68f,.93f,1f)), Material("ChilledWater", new Color(.07f,.29f,.43f)));
        ThawHallBuilder.Add(stage, concrete, steel, blue, mint, amber,
            Material("Ice", new Color(.68f,.93f,1f)), Material("ChilledWater", new Color(.07f,.29f,.43f)));
        ManifoldHallBuilder.Add(stage, concrete, steel, blue, mint, amber,
            Material("Ice", new Color(.68f,.93f,1f)), Material("ChilledWater", new Color(.07f,.29f,.43f)));
        CascadeHallBuilder.Add(stage, concrete, steel, blue, mint, amber,
            Material("Ice", new Color(.68f,.93f,1f)), Material("ChilledWater", new Color(.07f,.29f,.43f)));
        EmergencyHallBuilder.Add(stage, concrete, steel, blue, mint, amber, Material("ChilledWater", new Color(.07f,.29f,.43f)));
        TransformerHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        MainBreakerBuilder.Add(stage, concrete, steel, blue, mint, amber);
        StarterCableBuilder.Add(stage, concrete, steel, blue, mint, amber);
        OpticalHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        TransmissionHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        DualFeedHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        RotorHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        InductionHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        GeneratorHallBuilder.Add(stage, concrete, steel, blue, mint, amber);
        var sun = new GameObject("Directional Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(49, -32, 0);
        sun.intensity = 1.3f;
        RenderSettings.ambientLight = new Color(.58f, .62f, .66f);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.companyName = "PowerShortage";
        PlayerSettings.productName = "Power Shortage Rebuild";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        AssetDatabase.SaveAssets();

        WorkshopDevice Device(string name, float x, float height, float z, Material material, WorkshopDevice.Action action, string label) =>
            CreateDevice(name, x, height, z, material, steel, action, label);
    }

    [MenuItem("Tools/Power Shortage/Build Windows")]
    public static void BuildWindows()
    {
        if (!File.Exists(ScenePath))
            Create();
        const string option = "--workshop-output=";
        var argument = Array.Find(Environment.GetCommandLineArgs(), item => item.StartsWith(option, StringComparison.Ordinal));
        var path = Path.GetFullPath(argument != null ? argument.Substring(option.Length) : "Builds/Windows/PowerShortage.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, path, BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new IOException("Windows build failed: " + report.summary.result);
        Debug.Log("WORKSHOP_WINDOWS_BUILD_READY");
    }

    internal static WorkshopDevice CreateDevice(string name, float x, float height, float z, Material material, Material steel,
        WorkshopDevice.Action action, string label, float baseY = 0)
    {
        float standHeight = height - baseY - .2f;
        Block(name + " Stand", x, baseY + standHeight / 2, z, .22f, standHeight, .22f, steel);
        var device = Block(name, x, height, z, .64f, .43f, .40f, material).AddComponent<WorkshopDevice>();
        var serialized = new SerializedObject(device);
        serialized.FindProperty("action").intValue = (int)action;
        serialized.FindProperty("label").stringValue = label;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return device;
    }

    internal static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static TextMesh Label(Transform root, Material floor, string text, float x, float y, float z, float yaw, float width = 2.4f)
    {
        var plate = Strip(text + " Panel", x, y, z, width, .38f, .06f, floor);
        plate.transform.SetParent(root);
        plate.transform.rotation = Quaternion.Euler(0, yaw, 0);
        var label = new GameObject(text + " Sign");
        label.transform.SetPositionAndRotation(plate.transform.position - plate.transform.forward * .04f, plate.transform.rotation);
        label.transform.SetParent(root);
        var mesh = label.AddComponent<TextMesh>();
        mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        mesh.text = text;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.fontSize = 48;
        mesh.characterSize = .025f;
        Set(label.AddComponent<WorkshopSign>(), "shader", Shader.Find("Unlit/Transparent"));
        return mesh;
    }

    internal static Transform Marker(string name, float x, float y, float z)
    {
        var marker = new GameObject(name).transform;
        marker.position = new Vector3(x, y, z);
        return marker;
    }

    private static GameObject Rail(string name, Vector3 start, Vector3 end, Material material)
    {
        var middle = (start + end) / 2 + Vector3.down * .29f;
        var rail = Strip(name, middle.x, middle.y, middle.z, .56f, .10f, (end - start).magnitude, material);
        rail.transform.rotation = Quaternion.LookRotation(end - start);
        return rail;
    }

    internal static GameObject Strip(string name, float x, float y, float z, float width, float height, float depth, Material material)
    {
        var strip = Block(name, x, y, z, width, height, depth, material);
        Object.DestroyImmediate(strip.GetComponent<Collider>());
        return strip;
    }

    internal static GameObject Block(string name, float x, float y, float z, float width, float height, float depth, Material material)
    {
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = new Vector3(x, y, z);
        block.transform.localScale = new Vector3(width, height, depth);
        block.GetComponent<MeshRenderer>().sharedMaterial = material;
        return block;
    }

    private static Material Material(string name, Color color)
    {
        var path = $"Assets/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
            return material;
        material = new Material(Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
