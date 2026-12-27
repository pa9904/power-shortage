using UnityEditor;
using UnityEngine;

// Decorative hardware only. All dimensions are in the hall's local frame.
internal static class TransformerScenery
{
    internal static void Add(Transform root, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        var copper = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Return.mat") ?? amber;
        var ceramic = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Ice.mat") ?? floor;

        Transform Part(Transform parent, PrimitiveType kind, string name, Vector3 point, Vector3 size, Material material)
        {
            var obj = GameObject.CreatePrimitive(kind);
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = point;
            obj.transform.localScale = size;
            obj.GetComponent<MeshRenderer>().sharedMaterial = material;
            return obj.transform;
        }

        void Beam(string name, float x, float y, float z, float w, float h, float d, Material material) =>
            Part(root, PrimitiveType.Cube, name, new Vector3(x, y, z), new Vector3(w, h, d), material);

        void BuildCoil(int side)
        {
            var tower = new GameObject(side < 0 ? "Transformer left coil" : "Transformer right coil").transform;
            tower.SetParent(root, false);
            tower.localPosition = new Vector3(side * 10, 0, -6.4f);

            // Unity's primitive cylinder has unit diameter and a height of two.
            void Ring(string name, float y, float diameter, float height, Material mat, float x = 0, float z = 0) =>
                Part(tower, PrimitiveType.Cylinder, name, new Vector3(x, y, z),
                    new Vector3(diameter, height * .5f, diameter), mat);

            Ring("Core", 1.3f, 3.76f, 10.6f, steel);
            Ring("Foot", -1.18f, 4.78f, .42f, floor);
            for (int turn = 0; turn < 12; turn++)
                Ring("Copper winding", -.63f + .6f * turn, 4.14f, .52f, copper);
            Ring("Head", 6.51f, 4.78f, .52f, steel);
            var accent = side < 0 ? blue : amber;
            Ring("Voltage band", 6.48f, 4.8f, .19f, accent);

            // A pair of ribbed bushings and insulated leads on the front face.
            foreach (int pole in new[] { -1, 1 })
            {
                float x = pole * 1.15f;
                Ring("Bushing", 7.67f, .46f, 1.84f, ceramic, x);
                for (int rib = 0; rib < 4; rib++)
                    Ring("Shed", 7.06f + rib * .38f, .96f, .16f, ceramic, x);
                Ring("Terminal", 8.65f, .58f, .32f, copper, x);
                var wire = pole < 0 ? accent : steel;
                Ring("Downlead", 3.74f, .23f, 10.04f, wire, x, -1.91f);
                var link = Part(tower, PrimitiveType.Cylinder, "Lead", new Vector3(x, 8.69f, -.955f),
                    new Vector3(.23f, .96f, .23f), wire);
                link.localRotation = Quaternion.Euler(90, 0, 0);
                Ring("Cable clamp", 4.1f, .31f, .24f, accent, x, -1.91f);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            BuildCoil(side);
            Beam("High bus", side * 24.72f, 15.5f, 10, .28f, .48f, 59.8f, steel);
            Beam("Bus light", side * 24.55f, 15.5f, 10, .08f, .095f, 59.8f, mint);
        }
        for (int z = -12; z <= 33; z += 15)
        {
            Beam("Roof girder", 0, 18.4f, z, 49.8f, .94f, .62f, steel);
            Beam("Work light", 0, 17.84f, z, 36, .16f, .35f, ceramic);
            foreach (int side in new[] { -1, 1 })
                Beam("Wall post", side * 24.74f, 7.5f, z, .48f, 23, .95f, floor);
        }
    }
}
