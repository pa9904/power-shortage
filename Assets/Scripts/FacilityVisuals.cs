using System;
using System.Collections.Generic;
using UnityEngine;

// The original blocks still own collision, movement and puzzle state.
public sealed partial class FacilityVisuals : MonoBehaviour
{
    private const string Path = "Facility/Surfaces/";
    private readonly List<Material> materials = new();
    private Mesh cube, stand;

    // Hundreds of terminals share one mesh. Keep the original pivot and box collider.
    private Mesh StandMesh()
    {
        if (stand) return stand;
        CombineInstance Section(float y, float height, float width) => new CombineInstance
        {
            mesh = cube,
            transform = Matrix4x4.TRS(new Vector3(0,y,0), Quaternion.identity, new Vector3(width,height,width))
        };
        stand = new Mesh { name = "Bolted console stand" };
        stand.CombineMeshes(new[] {
            Section(-.45f,.1f,1.85f), Section(-.02f,.76f,1f), Section(.43f,.14f,1.32f)
        });
        return stand;
    }
    private Shader shader;

    internal static FacilityVisuals Install(WorkshopCell cell, Transform hand, Transform terrace)
    {
        var surface = Resources.Load<Shader>(Path + "Facility");
        if (!surface || !surface.isSupported) return null;
        var visuals = new GameObject("Facility finishes").AddComponent<FacilityVisuals>();
        visuals.shader = surface;
        visuals.cube = cell.GetComponent<MeshFilter>().sharedMesh;
        visuals.Dress(cell, hand, terrace);
        return visuals;
    }

    private Transform[] shutters;
    private Camera doorCamera;

    // The wings are separate sets. Reveal the new spawn behind two camera-mounted
    // leaves, with no colliders and no changes to the playable room geometry.
    internal void SetStageDoor(float progress)
    {
        if (shutters == null)
        {
            doorCamera = Camera.main;
            var steel = Finish("Transit shutter", 2, new Color(.31f,.46f,.56f), "metal_plate");
            var seal = Finish("Door seal", 5, new Color(.04f,.08f,.11f));
            var strip = Finish("Door indicator", 5, new Color(.28f,.95f,.9f));
            shutters = new Transform[2];
            for (int i=0; i<2; i++)
            {
                var leaf = Detail("Transit door",doorCamera.transform,Vector3.zero,Vector3.one,steel);
                shutters[i] = leaf;
                float edge = i==0 ? .48f : -.48f;
                Detail("Door seal",leaf,new Vector3(edge,0,-.55f),new Vector3(.04f,1,.12f),seal);
                Detail("Edge light",leaf,new Vector3(edge,0,-.64f),new Vector3(.008f,.78f,.1f),strip);
            }
        }
        float depth = doorCamera.nearClipPlane + .04f;
        float height = 2.04f * depth * Mathf.Tan(doorCamera.fieldOfView * Mathf.Deg2Rad * .5f);
        float width = height * doorCamera.aspect * .5f;
        float travel = Mathf.SmoothStep(0,1,progress);
        shutters[0].GetComponent<MeshRenderer>().sharedMaterial.SetFloat("_UnitScale",3f/height);
        for (int i=0; i<2; i++)
        {
            var leaf=shutters[i];
            leaf.gameObject.SetActive(progress<1);
            leaf.localScale=new Vector3(width,height,.004f);
            leaf.localPosition=new Vector3((i==0 ? -1 : 1)*width*(.499f+travel),0,depth);
        }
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

    // Power, Control and Cell also mark water, switches and puzzle pieces.
    // Identify walkable slabs by their slope or role, independently of the room.
    private static bool IsWalkway(MeshRenderer mesh, Vector3 size, float width)
    {
        if (width < .75f) return false;
        if (size.y > .7f) return mesh.name is "Cargo Hull" or "Ferry Hull" or "Frost Float";
        float up = Mathf.Abs(mesh.transform.up.y);
        if (up < .65f) return false;
        if (up < .999f) return true;
        string name = mesh.name;
        return name.Contains("Deck") || name.Contains("Span") || name.Contains("Bridge")
            || name.EndsWith(" Approach") || name.EndsWith(" Crossing") || name.EndsWith(" Half")
            || name.EndsWith(" Lift") || name.EndsWith("Lift Bed") || name.EndsWith(" Platform")
            || name.EndsWith(" Pontoon") || name.EndsWith(" Float") || name.EndsWith(" Carrier")
            || name.StartsWith("Exchange Plate ") || name is "Floating Walk" or "Buoy Base" or "Turbine Arm" or "East Cargo Pad";
    }

    private void Dress(WorkshopCell cell, Transform hand, Transform terrace)
    {
        var floor = Finish("Tread plate", 0, new Color(.79f, .93f, 1f), "metal_plate");
        var wall = Finish("Concrete wall", 1, new Color(.62f, .77f, .87f), "concrete_slab_wall_02");
        var door = Finish("Freight shutter", 2, new Color(.15f, .56f, .83f), "metal_plate");
        var bridge = Finish("Powered catwalk", 0, new Color(.28f, 1.1f, 1.72f), "metal_plate");
        var mintDeck = Finish("Linked catwalk", 0, new Color(.34f, 1.62f, 1.23f), "metal_plate");
        var goldDeck = Finish("Cargo platform", 0, new Color(1.95f, 1.32f, .37f), "metal_plate");
        var darkSteel = Finish("Structural steel", 0, new Color(.60f, .79f, .95f), "metal_plate");
        var gate = Finish("Shutter guard", 2, new Color(1f, .65f, .15f), "metal_plate");
        var hot = Finish("Heat shield", 2, new Color(.89f, .35f, .2f), "metal_plate");
        var steel = Finish("Steel shutter", 2, new Color(.34f, .46f, .55f), "metal_plate");
        var sign = Finish("Backlit sign", 6, new Color(.75f, .85f, .88f));
        var roof = Finish("Overhead service lights", 4, Color.white);
        var turbineWall = Finish("Generator lining", 7, new Color(.54f,.66f,.74f), "concrete_slab_wall_02");
        var housing = Finish("Machined housing", 9, new Color(.32f,.45f,.54f), "metal_plate");
        var fin = Finish("Cooling fins", 10, new Color(.28f,.76f,.99f));
        var hub = Finish("Fan bearing", 11, new Color(1f,.68f,.17f));
        var bus = Finish("Live bus", 8, new Color(1f,.6f,.12f));
        var terminals = new Dictionary<Material, Material>();
        foreach (var mesh in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            var source = mesh.sharedMaterial;
            if (!source) continue;
            var size = mesh.transform.lossyScale;
            bool powerStation = mesh.transform.position.z >= 1400;
            // Both the plate and the lettering must clear the vertical feed above the ring.
            if (mesh.name is "터빈 고리 Panel" or "터빈 고리 Sign" or "발전기 고리 Panel" or "발전기 고리 Sign")
                mesh.transform.position -= Vector3.forward * .38f;
            if (mesh.name == "Hub" && source.name == "Cell" && mesh.transform.parent &&
                mesh.transform.parent.name.EndsWith(" Rotor"))
            {
                mesh.sharedMaterial = hub;
                continue;
            }
            if (mesh.name == "Blade" && source.name == "Power")
            {
                mesh.sharedMaterial = fin;
                continue;
            }
            if (mesh.name == "Fan Rim" || (mesh.name == "Housing" && source.name == "Steel"))
            {
                mesh.sharedMaterial = housing;
                continue;
            }
            if (source.name == "Steel" && (mesh.name.EndsWith(" Stand") || mesh.name.EndsWith(" Post")) &&
                size.x <= .32f && size.z <= .32f && size.y >= .5f)
            {
                mesh.sharedMaterial = housing;
                if (mesh.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh == cube)
                    filter.sharedMesh = StandMesh();
                continue;
            }
            if (powerStation && source.name == "Steel" &&
                ((mesh.name == "RT Trim" && size.y > 1) ||
                 (size.y > 1 && size.x < .8f && size.z < .8f)))
            {
                mesh.sharedMaterial = housing;
                continue;
            }
            if (mesh.name == "RT Side Deck")
            {
                mesh.sharedMaterial = darkSteel;
                continue;
            }
            if (mesh.name == "GH Trim" && mesh.transform.parent && mesh.transform.parent.name == "GH Live")
            {
                mesh.sharedMaterial = bus;
                continue;
            }
            if (powerStation && source.name == "Steel" && size.x >= 20 && size.z >= 20 &&
                (mesh.name is "Roof" or "Ceiling" || mesh.name.EndsWith(" Roof") || mesh.name.EndsWith(" Ceiling")))
            {
                mesh.sharedMaterial = roof;
                continue;
            }
            if (!mesh.TryGetComponent<BoxCollider>(out _))
            {
                if (source.name == "Concrete" && mesh.name.EndsWith(" Panel", StringComparison.Ordinal)
                    && size.z < .09f && size.x > .9f && size.y >= .26f)
                    mesh.sharedMaterial = sign;
                else if (mesh.name == "Lift Dock") mesh.sharedMaterial = darkSteel;
                continue;
            }
            // Also cover sideways and moving panels. Exclude large puzzle pieces and map tiles.
            bool standard = Mathf.Abs(size.x - .64f) < .01f && Mathf.Abs(size.y - .43f) < .01f
                && Mathf.Abs(size.z - .4f) < .01f;
            bool console = powerStation && size.y >= .29f && size.y <= .8f &&
                Mathf.Max(size.x,size.z) <= 1.1f && Mathf.Min(size.x,size.z) >= .14f &&
                source.name is "Control" or "Cell" or "Power";
            if ((standard || console) && mesh.TryGetComponent<WorkshopDevice>(out _))
            {
                if (!terminals.TryGetValue(source, out var face))
                    terminals[source] = face = Finish("Terminal " + source.name, 3, source.color);
                mesh.sharedMaterial = face;
                continue;
            }
            if (mesh.name is "Annex East Panel" or "Wiring East Panel")
            {
                mesh.sharedMaterial = wall;
                continue;
            }
            if (!IsStructure(mesh.name) && mesh.name != "Boarding Rail") continue;
            float shortSide = Mathf.Min(size.x, size.z);
            float longSide = Mathf.Max(size.x, size.z);
            bool shutter = mesh.name.EndsWith(" Gate", StringComparison.Ordinal)
                || mesh.name.EndsWith(" Door", StringComparison.Ordinal)
                || mesh.name.EndsWith(" Shutter", StringComparison.Ordinal)
                || (powerStation && (mesh.name.EndsWith(" Barrier") ||
                    mesh.name is "GH GateLow" or "GH GateHigh" or "GH GateExit"));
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
            else if (source.name == "Concrete" && shortSide >= .75f &&
                (size.y <= .65f || mesh.name.EndsWith(" Deck") || mesh.name is "Arrival" or "Transfer" or "Loading"))
                mesh.sharedMaterial = floor;
            else if (source.name == "Steel" && size.y >= 2 && longSide >= 2 && shortSide <= .6f)
                mesh.sharedMaterial = powerStation && size.y >= 10 ? turbineWall : wall;
            else if (source.name == "Steel" && longSide >= 1.2f &&
                ((shortSide <= .6f && size.y >= .65f) || mesh.name.Contains("Pit") || mesh.name.EndsWith(" Floor")
                || mesh.name.Contains("Header") || mesh.name is "Low Span" or "East Ramp Return"))
                mesh.sharedMaterial = darkSteel;
            else if (IsWalkway(mesh, size, shortSide))
                mesh.sharedMaterial = source.name switch
                {
                    "Power" => bridge,
                    "Control" => mintDeck,
                    "Cell" => goldDeck,
                    "Steel" => darkSteel,
                    _ => source
                };
        }

        DressHub(wall, roof);
        InstallAtmosphere(wall, turbineWall);
        DressConsoles(housing, sign);
        InstallStationWiring(cell.transform,hand);
        InstallHardware(housing);
        // The arrival caption replaces the suspended board in the skyline shot.
        foreach (Transform part in terrace)
            if (part.name is "지상  ·  전력 복구 Panel" or "지상  ·  전력 복구 Sign" or "Sign bracket")
                part.gameObject.SetActive(false);
        for (int i=-2;i<=2;i++)
            Detail("Lookout post",terrace,new Vector3(-8.4f+i*2,24.1f,24),new Vector3(.09f,1,.09f),darkSteel);
        foreach (float height in new[]{23.8f,24.2f,24.6f})
            Detail("Lookout rail",terrace,new Vector3(-8.4f,height,24),new Vector3(8,.065f,.1f),darkSteel);
        // Leave the surface lift shaft clear as the cabin rises above the facility.
        Detail("Emergency roof", transform, new Vector3(0,11,1426.5f), new Vector3(38,.2f,43), roof);
        Detail("Generator north", transform, new Vector3(0,16,2121), new Vector3(40,.2f,28), roof);
        Detail("Generator south", transform, new Vector3(0,16,2083.5f), new Vector3(40,.2f,37), roof);
        Detail("Generator left", transform, new Vector3(-15.5f,16,2104.5f), new Vector3(9,.2f,5), roof);
        Detail("Generator right", transform, new Vector3(7.1f,16,2104.5f), new Vector3(25.8f,.2f,5), roof);
        cell.SetModel(DressCell(cell.transform), hand);
    }

    private void DressHub(Material wall, Material roof)
    {
        var camera = Camera.main;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.04f, .077f, .11f);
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

    private Transform Detail(string label, Transform parent, Vector3 pos, Vector3 dimensions, Material finish)
    {
        var part = new GameObject(label).transform;
        part.SetParent(parent, false);
        part.localPosition = pos;
        part.localScale = dimensions;
        part.gameObject.AddComponent<MeshFilter>().sharedMesh = cube;
        part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = finish;
        return part;
    }

    private void OnDestroy()
    {
        Shader.SetGlobalVector(AtmosphereId, Vector4.zero);
        if (maintenanceHub) maintenanceHub.StateApplied -= RefreshWorkshop;
        if (stand) Destroy(stand);
        foreach (var mesh in controlMeshes) Destroy(mesh);
        foreach (var material in materials) Destroy(material);
    }
}
