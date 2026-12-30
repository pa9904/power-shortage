using UnityEngine;

public sealed partial class FacilityVisuals
{
    private const string HardwarePath = "Facility/Hardware/";

    // Reuse imported meshes, not the OBJ hierarchy, materials or authoring pivots.
    private void InstallHardware(Material backing)
    {
        var finish = Resources.Load<Shader>(HardwarePath+"Equipment");
        if (!finish || !finish.isSupported) return;
        (Mesh mesh, Material material) Load(string id)
        {
            var source = Resources.Load<GameObject>(HardwarePath+id);
            var color = Resources.Load<Texture2D>(HardwarePath+id+"Color");
            if (!source || !color) return default;
            var mat = new Material(finish) { name = id, mainTexture = color };
            materials.Add(mat);
            return (source.GetComponentInChildren<MeshFilter>().sharedMesh, mat);
        }

        var cabinet = Load("Distribution");
        var wires = Load("Wiring");
        var riser = Load("Riser");
        if (!cabinet.mesh || !wires.mesh || !riser.mesh) return;

        void Place(Transform anchor, (Mesh mesh, Material material) part, Vector3 center, Vector3 size)
        {
            var obj = new GameObject(part.material.name);
            var t = obj.transform;
            t.SetParent(anchor,false);
            var bounds = part.mesh.bounds;
            var span = bounds.size;
            t.localScale = new Vector3(size.x/span.x,size.y/span.y,size.z/span.z);
            t.localPosition = center - Vector3.Scale(bounds.center,t.localScale);
            obj.AddComponent<MeshFilter>().sharedMesh = part.mesh;
            var renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = part.material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // Anchor is the bottom of the wall face. Local +Z points into the room.
        void Bay(float x,float y,float z,float yaw,float height, bool panel=true)
        {
            var t = new GameObject("Service bay").transform;
            t.SetParent(transform,false);
            t.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
            if (panel)
            {
                Detail("Backplate",t,new Vector3(0,1.61f,.025f),new Vector3(.98f,1.4f,.075f),backing);
                Place(t,cabinet,new Vector3(0,1.61f,.16f),new Vector3(.83f,1.2f,.22f));
                foreach (float side in new[]{-1f,1f})
                {
                    Place(t,wires,new Vector3(side*.19f,.515f,.09f),new Vector3(.18f,1.04f,.055f));
                    Place(t,wires,new Vector3(side*.19f,(height+2.2f)*.5f,.09f),new Vector3(.18f,height-2.2f,.055f));
                }
            }
            float offset = panel ? .76f : .21f;
            foreach (float side in new[]{-1f,1f})
            {
                float width = side<0 ? .29f : .22f;
                int runs = Mathf.CeilToInt(height / 3.2f);
                float length = height / runs;
                for(int i=0;i<runs;i++)
                    Place(t,riser,new Vector3(side*offset,(i+.5f)*length,width*.47f),new Vector3(width,length,width));
            }
        }

        // Fixed jambs only. The moving shutters and route controls keep their clearance.
        Bay(-3.9f,0,13.675f,180,3.8f);
        Bay(3.85f,0,13.675f,180,3.8f,false);
        Bay(-4.875f,0,153.5f,90,3);
        Bay(3.55f,0,174.875f,180,3.8f);
        Bay(4.875f,0,181, -90,3.8f);
        Bay(-4.875f,0,181,90,3.6f,false);
        Bay(3.5f,4,718.85f,180,4);
        Bay(-3.85f,4,718.85f,180,4,false);
        Bay(-3.6f,4,730.85f,180,4);
        Bay(3.6f,4,730.85f,180,4,false);
        // Feed pipes on the pump gallery and front of the emergency lift columns.
        foreach (float side in new[]{-1f,1f})
        {
            Bay(side*9,4,1020.5f,180,4,false);
            Bay(side*8,0,1418.5f,180,8.5f,false);
            Bay(side*2.5f,0,1447.8f,180,10,false);
        }
        Bay(12.75f,0,1411.85f,180,3.3f,false);
        Bay(17.6f,0,1411.85f,180,3.3f);
        Bay(-3,0,1405.2f,0,5);
        Bay(3,0,1405.2f,0,5,false);
        Bay(14,0,1427.85f,180,3.3f);
        Bay(-10,0,2134.75f,180,16,false);
        Bay(10,0,2134.75f,180,16,false);
    }
}
