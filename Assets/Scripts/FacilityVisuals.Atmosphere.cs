using System.Collections.Generic;
using UnityEngine;

public sealed partial class FacilityVisuals
{
    private static readonly int AtmosphereId = Shader.PropertyToID("_FacilityAtmosphere");
    private readonly GameObject[] effects = new GameObject[4];
    private Vector4 atmosphere;

    internal void ResetAtmosphere(int wing)
    {
        for (int i=0;i<effects.Length;i++)
            if (effects[i]) effects[i].SetActive(i+1==wing);
        atmosphere = new Vector4(0,0,0,wing);
        Shader.SetGlobalVector(AtmosphereId,atmosphere);
    }

    internal void TickAtmosphere(float dt,bool moving,float supply)
    {
        atmosphere.x += dt;
        atmosphere.y = Mathf.MoveTowards(atmosphere.y,moving ? 1 : 0,dt*(moving ? 4 : 1.5f));
        atmosphere.z = supply;
        Shader.SetGlobalVector(AtmosphereId,atmosphere);
    }

    // A single batch per wing. Animated vertices share the same clock as the
    // recessed wall fixtures. No colliders, extra cameras or per-particle objects.
    private void InstallAtmosphere(Material wall, Material lining)
    {
        var fx = Resources.Load<Shader>(Path+"Atmosphere");
        if (!fx || !fx.isSupported) return;
        var emitters = new List<(Vector3 point,Vector3 normal)>[4];
        for (int i=0;i<4;i++) emitters[i] = new();
        foreach (var panel in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            if (panel.sharedMaterial!=wall && panel.sharedMaterial!=lining) continue;
            var b=panel.bounds;
            bool alongX=b.size.x>b.size.z;
            float half=alongX ? b.extents.x : b.extents.z;
            if (half<1.35f || b.size.y<3.6f) continue;
            var axis=alongX ? Vector3.right : Vector3.forward;
            var normal=alongX ? Vector3.forward : Vector3.right;
            float depth=alongX ? b.extents.z : b.extents.x;
            int count=Mathf.FloorToInt((half-1)/8);
            for (int k=-count;k<=count;k++)
            {
                var at=b.center+axis*(8*k);
                int wing=at.z<148 ? 0 : at.z<710 ? 1 : at.z<1400 ? 2 : 3;
                if (wing==0) continue;
                // Cooling platforms run at y=4 even when the wall extends into a drained tank.
                at.y=wing==1 ? b.max.y-1.34f : wing==2
                    ? Mathf.Clamp(4.57f,b.min.y+.57f,b.max.y-1.75f)
                    : panel.sharedMaterial==lining ? 3.02f : b.min.y+3.02f;
                foreach (int side in new[]{-1,1})
                    emitters[wing].Add((at+normal*(side*(depth+.045f)),normal*side));
            }
        }

        for (int wing=0;wing<4;wing++)
        {
            string title=new[]{"Workshop dust","Freight beacons","Cold vents","Switchgear sparks"}[wing];
            int particles=wing==0 ? 640 : wing==1 ? 1 : wing==2 ? 5 : 7;
            int count=wing==0 ? particles : emitters[wing].Count*particles;
            if (count==0) continue;
            var vertices=new Vector3[count*4];
            var normals=new Vector3[count*4];
            var uv=new Vector2[count*4];
            var seeds=new Vector2[count*4];
            var indices=new int[count*6];
            for (int i=0;i<count;i++)
            {
                int v=i*4;
                var (pos,dir)=wing==0 ? (Vector3.zero,Vector3.up) : emitters[wing][i/particles];
                for(int j=0;j<4;j++)
                {
                    vertices[v+j]=pos;
                    normals[v+j]=dir;
                    uv[v+j]=new Vector2((j&1)*2-1,(j>>1)*2-1);
                    seeds[v+j]=new Vector2(i+1,(i%particles)/(float)particles);
                }
                indices[6*i]=v; indices[6*i+1]=v+1; indices[6*i+2]=v+2;
                indices[6*i+3]=v+1; indices[6*i+4]=v+3; indices[6*i+5]=v+2;
            }
            var mesh=new Mesh {name=title};
            if(vertices.Length>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices=vertices; mesh.normals=normals; mesh.uv=uv; mesh.uv2=seeds;
            mesh.triangles=indices;
            var bounds=mesh.bounds;
            bounds.Expand(12);
            mesh.bounds=wing==0 ? new Bounds(new Vector3(0,6,75),new Vector3(150,60,210)) : bounds;
            controlMeshes.Add(mesh);
            var material=new Material(fx) {name=title};
            material.SetFloat("_Wing",wing+1);
            materials.Add(material);
            var layer=effects[wing]=new GameObject(title);
            layer.transform.SetParent(transform,false);
            layer.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=layer.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            layer.SetActive(false);
        }
    }
}
