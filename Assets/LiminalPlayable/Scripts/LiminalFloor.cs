using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Shared Blender tile mesh: one instanced draw, colliders only in a moving 7x7 neighbourhood.
public sealed class LiminalFloor : MonoBehaviour
{
    public Transform environment,follow;
    public Material concrete;
    public bool instanceRendering=true;
    public float quake;
    public int TileCount {get{return records.Count;}}
    public float TileThickness {get;private set;}
    sealed class Tile {public Mesh mesh;public Matrix4x4 matrix;public Vector3 center,size;public float delta,previous;public Renderer renderer;}
    readonly List<Tile> records=new List<Tile>();
    readonly Dictionary<Vector2Int,int> grid=new Dictionary<Vector2Int,int>();
    Matrix4x4[] matrices;
    BoxCollider[] colliders;
    LiminalTileCollider[] ids;
    float minX,minZ,pitch=4,opening,birthOpening;
    Vector3 mechanism,birth;
    bool initialized;
    public void Initialize()
    {
        if(initialized&&(!Application.isPlaying||colliders!=null))return;
        records.Clear();grid.Clear();initialized=true;
        if(Application.isPlaying)instanceRendering=false; // Stable persistent renderers isolate one-frame submission/culling issues.
        minX=minZ=float.MaxValue;
        foreach(var mf in environment.GetComponentsInChildren<MeshFilter>(true))
        {
            if(!mf.name.StartsWith("Slab_"))continue;
            var r=mf.GetComponent<MeshRenderer>();if(!r||!mf.sharedMesh)continue;
            var rec=new Tile{mesh=mf.sharedMesh,matrix=mf.transform.localToWorldMatrix,center=r.bounds.center,size=r.bounds.size,renderer=r};records.Add(rec);
            minX=Mathf.Min(minX,rec.center.x);minZ=Mathf.Min(minZ,rec.center.z);
            if(Application.isPlaying&&instanceRendering)r.enabled=false;
        }
        if(records.Count==0){Debug.LogError("No Blender floor tiles imported.");return;}
        TileThickness=records[0].size.y;
        foreach(var rec in records){var key=new Vector2Int(Mathf.RoundToInt((rec.center.x-minX)/pitch),Mathf.RoundToInt((rec.center.z-minZ)/pitch));grid[key]=records.IndexOf(rec);}
        matrices=new Matrix4x4[records.Count];
        if(Application.isPlaying)
        {
            concrete.enableInstancing=true;colliders=new BoxCollider[49];ids=new LiminalTileCollider[49];
            for(int i=0;i<49;i++){var g=new GameObject("LocalFloorCollider_"+i);g.transform.SetParent(transform,false);colliders[i]=g.AddComponent<BoxCollider>();ids[i]=g.AddComponent<LiminalTileCollider>();}
            Step(0);
        }
    }
    public Vector3 NearestGap(Vector3 point)
    {return new Vector3(minX+(Mathf.Round((point.x-minX)/pitch-.5f)+.5f)*pitch,0,minZ+(Mathf.Round((point.z-minZ)/pitch-.5f)+.5f)*pitch);}
    public void SetMaterial(Material material){concrete=material;foreach(var tile in records)if(tile.renderer)tile.renderer.sharedMaterial=material;}
    public void SetOpening(Vector3 point,float p){mechanism=point;opening=Mathf.Clamp01(p);}
    public void SetBirthOpening(Vector3 point,float p){birth=point;birthOpening=Mathf.Clamp01(p);}
    Vector3 Offset(Tile rec,float t)
    {
        Vector3 off=Vector3.up*(Mathf.Sin(t*.55f+rec.center.x*.21f+rec.center.z*.34f)*.025f+Mathf.Sin(t*14+rec.center.x*.3f+rec.center.z*.5f)*.045f*quake);
        AddSplit(rec.center,mechanism,opening,ref off);AddSplit(rec.center,birth,birthOpening,ref off);return off;
    }
    static void AddSplit(Vector3 c,Vector3 point,float p,ref Vector3 off)
    {
        float x=c.x-point.x,z=c.z-point.z;
        if(p>0&&Mathf.Abs(x)<2.3f&&Mathf.Abs(z)<2.3f){Vector3 d=new Vector3(x,0,z).normalized;off+=d*p*1.0f+Vector3.up*Mathf.Sin(p*Mathf.PI)*.10f;}
    }
    public void Step(float time)
    {
        if(!initialized)Initialize();if(records.Count==0)return;
        for(int i=0;i<records.Count;i++)
        {
            var rec=records[i];Vector3 o=Offset(rec,time);rec.previous=rec.delta;rec.delta=o.y;
            matrices[i]=Matrix4x4.Translate(o)*rec.matrix;
            if(Application.isPlaying&&!instanceRendering){rec.renderer.enabled=true;rec.renderer.transform.position=(Vector3)rec.matrix.GetColumn(3)+o; }
        }
        if(colliders==null)return;
        Vector3 f=follow?follow.position:Vector3.zero;
        int cx=Mathf.RoundToInt((f.x-minX)/pitch),cz=Mathf.RoundToInt((f.z-minZ)/pitch),n=0;
        for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++)
        {
            var c=colliders[n];
            if(grid.TryGetValue(new Vector2Int(cx+x,cz+z),out int idx))
            {
                var rec=records[idx];c.enabled=true;c.transform.position=rec.center+Offset(rec,time);c.size=rec.size;ids[n].index=idx;
            }else {c.enabled=false;ids[n].index=-1;}n++;
        }
        Physics.SyncTransforms();
    }
    public float SurfaceAt(Vector3 point,bool lower)
    {
        if(!initialized)Initialize();if(records.Count==0)return lower?-2.7f:0;
        int x=Mathf.RoundToInt((point.x-minX)/pitch),z=Mathf.RoundToInt((point.z-minZ)/pitch);
        if(!grid.TryGetValue(new Vector2Int(x,z),out int idx))idx=0;
        var rec=records[idx];return rec.center.y+rec.delta+(lower?-1:1)*rec.size.y*.5f;
    }
    public float HeightDelta(int i){return i>=0&&i<records.Count?records[i].delta-records[i].previous:0;}
    void LateUpdate()
    {
        if(!Application.isPlaying||!instanceRendering||records.Count==0)return;
        Graphics.DrawMeshInstanced(records[0].mesh,0,concrete,matrices,records.Count,null,ShadowCastingMode.On,true,0,null,LightProbeUsage.Off);
    }
}
