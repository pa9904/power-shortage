using UnityEngine;
using static MaintenanceSceneSetup;

internal static class PuzzleSceneControls
{
    internal static void Label(Component control, string label)
    {
        var prompt = control.gameObject.AddComponent<PuzzleControlLabel>();
        AssignText(prompt, "label", label);
        if (control is PowerSocket socket)
            Assign(prompt, "socket", socket);
    }

    internal static Transform Sign(Transform room, Material material, string label, Vector3 position, float width,
        bool doubleSided = false)
    {
        var backing = Box(label + " Sign", position, new Vector3(width, 0.32f, 0.08f), material);
        backing.transform.rotation = room.rotation;
        backing.transform.SetParent(room, true);
        Object.DestroyImmediate(backing.GetComponent<Collider>());
        AddFace(-0.05f, 0f);
        if (doubleSided)
            AddFace(0.05f, 180f);
        return backing.transform;

        void AddFace(float offset, float angle)
        {
            var face = Child(room, label + " Text", room.InverseTransformPoint(position) + Vector3.forward * offset);
            face.localRotation = Quaternion.Euler(0, angle, 0);
            var text = face.gameObject.AddComponent<TextMesh>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.text = label;
            text.anchor = TextAnchor.MiddleCenter;
            text.fontSize = 48;
            text.characterSize = 0.023f;
            text.color = Color.white;
            Assign(face.gameObject.AddComponent<PuzzleSign>(), "textShader", Shader.Find("Unlit/Transparent"));
            face.SetParent(backing.transform, true);
        }
    }

    internal static PowerSocket Socket(Transform room, Material blue, Material steel, Material signMaterial,
        string name, string label, Vector3 floor)
    {
        Vector3 center = floor + Vector3.up * 1.28f;
        var source = Child(room, name, center).gameObject.AddComponent<PowerSocket>();
        Box(name + " Housing", center, new Vector3(.69f, .51f, .28f), blue).transform.SetParent(source.transform, true);
        Box(name + " Post", floor + Vector3.up * .53f, new Vector3(.23f, 1.06f, .23f), steel)
            .transform.SetParent(source.transform, true);
        var cradle = Box(name + " Cradle", floor + new Vector3(0f, 1.05f, -.30f), new Vector3(.58f, .10f, .42f), blue);
        cradle.transform.SetParent(source.transform, true);
        var hitArea = cradle.GetComponent<BoxCollider>();
        hitArea.center = new Vector3(0, 2.1f, 0);
        hitArea.size = new Vector3(1, 5.2f, 1);
        Assign(source, "mount", Child(source.transform, "Mount", new Vector3(0, 0, -.30f)));
        Label(source, label + " socket");
        float width = Mathf.Clamp(label.Length * .145f + .22f, .8f, 1.55f);
        Sign(room, signMaterial, label.ToUpperInvariant(), floor + Vector3.up * 1.71f, width, doubleSided: true)
            .SetParent(source.transform, true);
        return source;
    }
}
