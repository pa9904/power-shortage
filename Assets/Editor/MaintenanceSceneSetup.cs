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

        Box("Floor", new Vector3(0, -0.15f, 0), new Vector3(8, 0.3f, 14), concrete);
        Box("Left Wall", new Vector3(-4, 1.6f, 0), new Vector3(0.3f, 3.2f, 14), steel);
        Box("Right Wall", new Vector3(4, 1.6f, 0), new Vector3(0.3f, 3.2f, 14), steel);
        Box("Back Wall", new Vector3(0, 1.6f, -7), new Vector3(8, 3.2f, 0.3f), steel);
        Box("Exit Wall", new Vector3(0, 1.6f, 7), new Vector3(8, 3.2f, 0.3f), steel);
        AddInspectionPassage(concrete, steel, manualGreen);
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

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(45, -25, 0);
        light.intensity = 1.2f;
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    internal static void AddInspectionPassage(Material concrete, Material steel, Material manualGreen)
    {
        Box("Outer Partition", new Vector3(-3.675f, 1.6f, 3.5f), new Vector3(0.65f, 3.2f, 0.3f), concrete);
        Box("Center Partition", new Vector3(-1.535f, 1.6f, 3.5f), new Vector3(0.83f, 3.2f, 0.3f), concrete);
        Box("Inspection Header", new Vector3(-2.65f, 2.8f, 3.5f), new Vector3(1.4f, 0.8f, 0.3f), concrete);

        var gate = Box("Inspection Gate", new Vector3(-2.65f, 1.2f, 3.5f), new Vector3(1.4f, 2.4f, 0.3f), steel);
        var latch = new GameObject("Inspection Latch").AddComponent<ManualLatch>();
        latch.transform.position = new Vector3(-2.12f, 1.27f, 3.82f);
        var plate = Box("Latch Plate", latch.transform.position, new Vector3(0.28f, 0.48f, 0.12f), steel);
        plate.transform.SetParent(latch.transform, true);
        var handle = Box("Handle", latch.transform.position + Vector3.forward * 0.09f,
            new Vector3(0.12f, 0.3f, 0.14f), manualGreen);
        handle.transform.SetParent(latch.transform, true);
        Assign(latch, "gate", gate);
        Assign(latch, "handle", handle.transform);

        var exit = Box("Exit Panel", new Vector3(1.55f, 1.35f, 6.77f), new Vector3(0.62f, 0.47f, 0.16f), manualGreen);
        Assign(exit.AddComponent<MaintenanceExit>(), "inspectionLatch", latch);
    }

    private static Material CreateMaterial(string name, Color color)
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

    private static GameObject Box(string name, Vector3 position, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetPositionAndRotation(position, Quaternion.identity);
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = material;
        return box;
    }

    private static Transform Child(Transform parent, string name, Vector3 position)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = position;
        return child;
    }

    private static void Assign(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
