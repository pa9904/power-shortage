using System;
using System.Collections.Generic;
using UnityEngine;

// The original blocks still own collision, movement and puzzle state.
public sealed class FacilityVisuals : MonoBehaviour
{
    private const string Path = "Facility/Surfaces/";
    private readonly List<Material> materials = new();
    private Mesh cube;
    private Shader shader;

    internal static void Install(WorkshopCell cell, Transform hand)
    {
        var surface = Resources.Load<Shader>(Path + "Facility");
        if (!surface || !surface.isSupported) return;
        var visuals = new GameObject("Facility finishes").AddComponent<FacilityVisuals>();
        visuals.shader = surface;
        visuals.cube = cell.GetComponent<MeshFilter>().sharedMesh;
        visuals.Dress(cell, hand);
    }

    private Material Finish(string name, int style, Color tint, string texture = null)
    {
        var mat = new Material(shader) { name = name };
        mat.SetFloat("_Style", style);
        mat.SetColor("_Color", tint);
        if (texture != null)
        {
            mat.mainTexture = Resources.Load<Texture2D>(Path + texture + "_diff_1k");
            mat.SetTexture("_BumpMap", Resources.Load<Texture2D>(Path + texture + "_nor_gl_1k"));
        }
        materials.Add(mat);
        return mat;
    }

    private static bool IsStructure(string name)
    {
        return !name.StartsWith("Track ", StringComparison.Ordinal)
            && !name.Contains("Panel", StringComparison.OrdinalIgnoreCase)
            && !name.Contains("Board", StringComparison.OrdinalIgnoreCase)
            && !name.Contains("Desk", StringComparison.OrdinalIgnoreCase);
    }

    private void Dress(WorkshopCell cell, Transform hand)
    {
        var floor = Finish("Tread plate", 0, new Color(.79f, .93f, 1f), "metal_plate");
        var wall = Finish("Concrete wall", 1, new Color(.62f, .77f, .87f), "concrete_slab_wall_02");
        var door = Finish("Freight shutter", 2, new Color(.15f, .56f, .83f), "metal_plate");
        var bridge = Finish("Powered catwalk", 0, new Color(.28f, 1.1f, 1.72f), "metal_plate");
        var gate = Finish("Shutter guard", 2, new Color(1f, .65f, .15f), "metal_plate");
        var hot = Finish("Heat shield", 2, new Color(.89f, .35f, .2f), "metal_plate");
        var steel = Finish("Steel shutter", 2, new Color(.34f, .46f, .55f), "metal_plate");
        var sign = Finish("Backlit sign", 6, new Color(.75f, .85f, .88f));
        var terminals = new Dictionary<Material, Material>();
        foreach (var mesh in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            var source = mesh.sharedMaterial;
            if (!source) continue;
            var size = mesh.transform.lossyScale;
            if (!mesh.TryGetComponent<BoxCollider>(out _))
            {
                if (source.name == "Concrete" && mesh.name.EndsWith(" Panel", StringComparison.Ordinal)
                    && size.z < .09f && size.x > .9f && size.y >= .26f)
                    mesh.sharedMaterial = sign;
                continue;
            }
            if (mesh.TryGetComponent<WorkshopDevice>(out _) && Mathf.Abs(size.x - .64f) < .01f
                && Mathf.Abs(size.y - .43f) < .01f && Mathf.Abs(size.z - .4f) < .01f)
            {
                if (!terminals.TryGetValue(source, out var face))
                    terminals[source] = face = Finish("Terminal " + source.name, 3, source.color);
                mesh.sharedMaterial = face;
                continue;
            }
            if (!IsStructure(mesh.name)) continue;
            float shortSide = Mathf.Min(size.x, size.z);
            float longSide = Mathf.Max(size.x, size.z);
            bool shutter = mesh.name.EndsWith(" Gate", StringComparison.Ordinal)
                || mesh.name.EndsWith(" Door", StringComparison.Ordinal)
                || mesh.name.EndsWith(" Shutter", StringComparison.Ordinal);
            if (shutter && shortSide < .6f && longSide > 1.4f && size.y > .8f)
            {
                mesh.sharedMaterial = source.name switch
                {
                    "Power" => door,
                    "Cell" => gate,
                    "Return" => hot,
                    "Steel" => steel,
                    _ => source
                };
            }
            else if (source.name == "Concrete" && size.y <= .65f && shortSide >= .8f)
                mesh.sharedMaterial = floor;
            else if (source.name == "Steel" && size.y >= 2 && longSide >= 2 && shortSide <= .6f)
                mesh.sharedMaterial = wall;
            else if (source.name == "Power" && mesh.name is "Hub Deck" or "West Ramp" or "East Ramp" or "Car Deck A" or "Car Deck B")
                mesh.sharedMaterial = bridge;
        }

        DressHub(wall);
        cell.SetModel(DressCell(cell.transform), hand);
    }

    private void DressHub(Material wall)
    {
        var camera = Camera.main;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.04f, .077f, .11f);
        var roof = Finish("Overhead service lights", 4, Color.white);
        Detail("Maintenance ceiling", transform, new Vector3(0, 11, 81), new Vector3(80, .2f, 180), roof);
        Detail("High bay ceiling", transform, new Vector3(0, 22, 800), new Vector3(100, .2f, 1450), roof);

        var frame = Finish("Gunmetal", 5, new Color(.09f, .135f, .17f));
        var lamp = Finish("Light strip", 5, new Color(.72f, .94f, 1f));
        Detail("Upper south wall", transform, new Vector3(0, 7.35f, 5.5f), new Vector3(10, 7.1f, .25f), wall);

        // Recessed work lights and a shutter surround at the first decision point.
        for (int side = -1; side <= 1; side += 2)
        {
            Detail("Upper wing", transform, new Vector3(side * 10.5f, 8.95f, 6), new Vector3(11, 3.9f, .25f), wall);
            Detail("Upper gallery", transform, new Vector3(side * 16, 8.95f, 15), new Vector3(.25f, 3.9f, 18), wall);
            Detail("Door jamb", transform, new Vector3(side * 1.49f, 1.29f, 13.59f), new Vector3(.18f, 2.58f, .22f), frame);
            Detail("Door light", transform, new Vector3(side * 1.49f, 1.68f, 13.47f), new Vector3(.048f, 1.33f, .03f), lamp);
            Detail("Cable tray", transform, new Vector3(side * 3.6f, 6.85f, 9.6f), new Vector3(.54f, .24f, 8.2f), frame);
            Detail("Work light", transform, new Vector3(side * 3.6f, 6.71f, 9.6f), new Vector3(.3f, .08f, 4.2f), lamp);
        }
        Detail("Shutter casing", transform, new Vector3(0, 2.59f, 13.6f), new Vector3(3.18f, .2f, .28f), frame);
    }

    private Transform DressCell(Transform cell)
    {
        var frame = Finish("Battery frame", 5, new Color(.09f, .135f, .17f));
        var amber = Finish("Cell casing", 5, new Color(.99f, .61f, .08f));
        var core = Finish("Charge indicator", 5, new Color(1f, .92f, .55f));
        // Inset the model inside the original pickup box. The hand and every mount keep their old transforms.
        var casing = new GameObject("Battery").transform;
        casing.SetParent(cell, false);
        casing.localRotation = Quaternion.Euler(0, -12, 0);
        Detail("Housing", casing, Vector3.zero, new Vector3(.7f, .8f, .67f), amber);
        foreach (int side in new[] { -1, 1 })
        {
            Detail("End cap", casing, new Vector3(0, side * .39f, 0), new Vector3(.8f, .14f, .74f), frame);
            Detail("Contact", casing, new Vector3(side * .2f, .49f, 0), new Vector3(.13f, .08f, .21f), core);
            Detail("Gauge", casing, new Vector3(0, 0, side * .34f), new Vector3(.4f, .54f, .05f), frame);
            for (int bar = -1; bar <= 1; bar++)
                Detail("Charge", casing, new Vector3(0, bar * .14f, side * .37f), new Vector3(.27f, .08f, .02f), core);
            Detail("Spine", casing, new Vector3(side * .35f, 0, 0), new Vector3(.06f, .72f, .32f), frame);
            Detail("Band", casing, new Vector3(side * .38f, 0, 0), new Vector3(.02f, .47f, .07f), core);
        }
        return casing;
    }

    private void Detail(string label, Transform parent, Vector3 pos, Vector3 dimensions, Material finish)
    {
        var part = new GameObject(label).transform;
        part.SetParent(parent, false);
        part.localPosition = pos;
        part.localScale = dimensions;
        part.gameObject.AddComponent<MeshFilter>().sharedMesh = cube;
        part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = finish;
    }

    private void OnDestroy()
    {
        foreach (var material in materials) Destroy(material);
    }
}
