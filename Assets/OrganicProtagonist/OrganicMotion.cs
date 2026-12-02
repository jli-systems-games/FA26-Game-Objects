using System.Collections.Generic;
using UnityEngine;

// Add to a dedicated visual root, underneath your player/controller object.
[DisallowMultipleComponent]
public sealed class OrganicMotion : MonoBehaviour
{
    [Min(0)] public float hoverHeight = 0.10f;
    [Min(0)] public float hoverFrequency = 0.28f;
    [Range(0, .15f)] public float pulseAmount = .035f;
    [Min(0)] public float pulseFrequency = .65f;
    [Range(0, .4f)] public float tendrilSway = .10f;
    [Range(0, 30)] public float petalFlutterDegrees = 5f;
    public float orbitDegreesPerSecond = 12f;
    [Range(0, 1)] public float growth = 1f;
    public bool growOnEnable = true;
    [Min(.1f)] public float growthDuration = 4f;
    [Tooltip("CPU mesh bending of tendrils; disable for crowds or slower Web devices.")]
    public bool deformTendrils = true;

    sealed class Part
    {
        public Transform tr; public Vector3 pos, scale; public Quaternion rot;
        public bool petal, tendril, orbit; public float phase;
        public MeshFilter filter; public Mesh original, clone;
        public Vector3[] rest, work; public float length; public bool wasDeformed;
    }
    readonly List<Part> parts = new List<Part>();
    Vector3 restPosition, restScale; float clock, growClock; bool initialized;
    void Awake()
    {
        restPosition = transform.localPosition; restScale = transform.localScale;
        foreach (var mf in GetComponentsInChildren<MeshFilter>(true))
        {
            var t = mf.transform;
            var p = new Part { tr=t, pos=t.localPosition, scale=t.localScale, rot=t.localRotation,
                petal=t.name.StartsWith("Petal_"), tendril=t.name.StartsWith("Tendril_"),
                orbit=t.name.StartsWith("Orbit_"), phase=parts.Count*1.618f, filter=mf };
            if (p.tendril && mf.sharedMesh != null && mf.sharedMesh.isReadable)
            {
                p.original=mf.sharedMesh; p.clone=Instantiate(p.original); p.clone.MarkDynamic();
                mf.sharedMesh=p.clone; p.rest=p.clone.vertices; p.work=new Vector3[p.rest.Length];
                foreach (var v in p.rest) p.length=Mathf.Max(p.length, Mathf.Abs(v.y));
            }
            parts.Add(p);
        }
        initialized=true;
    }
    void OnEnable() { clock=0; growClock=0; }
    [ContextMenu("Replay Growth")]
    public void ReplayGrowth() { growClock=0; growOnEnable=true; }
    void LateUpdate()
    {
        clock+=Time.deltaTime; growClock+=Time.deltaTime;
        float g=growth*(growOnEnable ? Mathf.Clamp01(growClock/Mathf.Max(.1f,growthDuration)) : 1f);
        float smooth=g*g*(3-2*g);
        transform.localPosition=restPosition+Vector3.up*(Mathf.Sin(clock*hoverFrequency*Mathf.PI*2)*hoverHeight);
        transform.localScale=restScale*(Mathf.Lerp(.12f,1f,smooth)*(1+pulseAmount*Mathf.Sin(clock*pulseFrequency*Mathf.PI*2)));
        foreach (var p in parts)
        {
            p.tr.localPosition=p.pos;
            p.tr.localScale=p.scale*Mathf.Lerp(.04f,1f,smooth);
            if (p.petal)
            {
                // Rotate around the petal's own radial base: folds toward the depth axis.
                Vector3 radial=new Vector3(p.pos.x,p.pos.y,0).normalized;
                Vector3 hinge=Vector3.Cross(radial,Vector3.forward).normalized;
                float flutter=Mathf.Sin(clock*1.7f+p.phase)*petalFlutterDegrees*smooth;
                p.tr.localRotation=Quaternion.AngleAxis((1-smooth)*76f+flutter,hinge)*p.rot;
            }
            else if (p.orbit)
                p.tr.localRotation=Quaternion.AngleAxis(clock*orbitDegreesPerSecond*(p.phase%2>.9f?1:-1),Vector3.up)*p.rot;
            else p.tr.localRotation=p.rot;
            if (p.clone != null && (deformTendrils || p.wasDeformed))
            {
                for(int i=0;i<p.rest.Length;i++)
                {
                    Vector3 v=p.rest[i]; float w=Mathf.Clamp01(Mathf.Abs(v.y)/Mathf.Max(.01f,p.length)); w*=w;
                    if(deformTendrils) { v.x+=Mathf.Sin(clock*2f+p.phase+w*4)*tendrilSway*w;
                        v.z+=Mathf.Cos(clock*1.6f+p.phase+w*3)*tendrilSway*.65f*w; }
                    p.work[i]=v;
                }
                p.clone.vertices=p.work; p.clone.RecalculateNormals(); p.clone.RecalculateBounds();
                p.wasDeformed=deformTendrils;
            }
        }
    }
    void OnDisable()
    {
        if(!initialized) return;
        transform.localPosition=restPosition; transform.localScale=restScale;
        foreach(var p in parts) { p.tr.localPosition=p.pos; p.tr.localRotation=p.rot; p.tr.localScale=p.scale;
            if(p.clone!=null) { p.clone.vertices=p.rest; p.clone.RecalculateNormals(); p.clone.RecalculateBounds(); } }
    }
    void OnDestroy()
    {
        foreach(var p in parts) if(p.clone!=null) { if(p.filter!=null) p.filter.sharedMesh=p.original; Destroy(p.clone); }
    }
}
