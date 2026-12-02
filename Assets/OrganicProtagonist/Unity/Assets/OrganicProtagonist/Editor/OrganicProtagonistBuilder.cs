using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class OrganicProtagonistBuilder
{
    // These fields are populated by JsonUtility rather than direct C# assignments.
#pragma warning disable 0649
    [Serializable] class Data { public Part[] parts; public Mat[] materials; }
    [Serializable] class Part { public string name; public int material; public float[] pivot, positions, normals, uv; public int[] triangles; }
    [Serializable] class Mat { public string name; public float[] color, emission; public bool texture; }
#pragma warning restore 0649
    const string Base="Assets/OrganicProtagonist";
    static Vector3 V(float[] a,int i) { return new Vector3(a[i],a[i+1],-a[i+2]); }
    static Color C(float[] a) { return new Color(a[0],a[1],a[2],1); }
    [MenuItem("Tools/Organic Protagonist/Build Prefab")]
    public static void Build()
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) { Debug.LogError("URP Lit shader missing. Open a URP project first."); return; }
        string source=Base+"/OrganismMesh.json";
        if(!File.Exists(source)) { Debug.LogError("Copy OrganicProtagonist folder directly into Assets first."); return; }
        var data=JsonUtility.FromJson<Data>(File.ReadAllText(source));
        string gen=Base+"/Generated";
        if(!AssetDatabase.IsValidFolder(gen)) AssetDatabase.CreateFolder(Base,"Generated");
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Base+"/Textures/Membrane.png");
        var mats=new Material[data.materials.Length];
        for(int i=0;i<mats.Length;i++)
        {
            var s=data.materials[i]; string dest=gen+"/"+s.name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(dest);
            bool fresh=m==null; if(fresh) m=new Material(shader);
            m.name=s.name; m.SetColor("_BaseColor",C(s.color));
            m.SetFloat("_Smoothness",.65f); m.SetFloat("_Metallic",.15f);
            m.SetColor("_EmissionColor",C(s.emission)*1.7f); m.EnableKeyword("_EMISSION");
            if(s.texture) m.SetTexture("_BaseMap",tex);
            if(fresh) AssetDatabase.CreateAsset(m,dest); else EditorUtility.SetDirty(m);
            mats[i]=m;
        }
        var root=new GameObject("OrganicProtagonist");
        try
        {
            foreach(var p in data.parts)
            {
                var obj=new GameObject(p.name); obj.transform.SetParent(root.transform,false);
                obj.transform.localPosition=V(p.pivot,0);
                var vertices=new Vector3[p.positions.Length/3]; var normals=new Vector3[vertices.Length];
                var uv=new Vector2[vertices.Length];
                for(int i=0;i<vertices.Length;i++) { vertices[i]=V(p.positions,i*3); normals[i]=V(p.normals,i*3); uv[i]=new Vector2(p.uv[i*2],p.uv[i*2+1]); }
                var indices=(int[])p.triangles.Clone();
                for(int i=0;i<indices.Length;i+=3) { int x=indices[i+1]; indices[i+1]=indices[i+2]; indices[i+2]=x; }
                string dest=gen+"/"+p.name+".asset";
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(dest); bool fresh=mesh==null;
                if(fresh) mesh=new Mesh(); else mesh.Clear();
                mesh.name=p.name; mesh.vertices=vertices; mesh.triangles=indices; mesh.normals=normals; mesh.uv=uv;
                mesh.RecalculateBounds(); mesh.RecalculateTangents();
                if(fresh) AssetDatabase.CreateAsset(mesh,dest); else EditorUtility.SetDirty(mesh);
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterial=mats[p.material];
            }
            root.AddComponent<OrganicMotion>();
            PrefabUtility.SaveAsPrefabAsset(root,gen+"/OrganicProtagonist.prefab");
            AssetDatabase.SaveAssets();
            Selection.activeObject=AssetDatabase.LoadAssetAtPath<GameObject>(gen+"/OrganicProtagonist.prefab");
            Debug.Log("Organic protagonist prefab created: "+gen+". Drag it into your scene, then press Play.");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}
