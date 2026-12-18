using UnityEngine;

// switches the sky hdri depending on how high she is, with a short blend between them
// needs a material using Skybox/Cubemap Blend
[ExecuteAlways]
public class HeightSkyboxBlender : MonoBehaviour
{
    public Transform target;
    public Material blendedSkybox;
    public Cubemap[] hdris = new Cubemap[3];     // bottom to top

    public float[] switchHeights = { 20f, 40f }; // one less than the hdris
    public Transform[] switchMarkers;            // optional, uses their y instead
    [Min(0.01f)] public float blendRange = 3f;
    public bool fadeEndsAtMarker = true;         // fully the next sky at the marker
    [Range(0f, 10f)] public float smoothing = 3f;

    public bool updateAmbientLighting = true;
    public float ambientUpdateInterval = 0.25f;

    static readonly int TexA = Shader.PropertyToID("_TexA");
    static readonly int TexB = Shader.PropertyToID("_TexB");
    static readonly int Blend = Shader.PropertyToID("_Blend");

    float currentPos;   // 0 = first hdri, 1 = second...
    float lastAppliedPos = -1f;
    float ambientTimer;

    void OnEnable()
    {
        if (!CheckMaterial()) return;
        RenderSettings.skybox = blendedSkybox;
        if (target != null) currentPos = TargetPos();
        Apply();
    }

    void Update()
    {
        if (target == null || blendedSkybox == null || hdris == null || hdris.Length == 0) return;
        if (RenderSettings.skybox != blendedSkybox) return;

        float goal = TargetPos();
        if (smoothing <= 0f || !Application.isPlaying) currentPos = goal;
        else currentPos = Mathf.Lerp(currentPos, goal, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        Apply();

        // ambient light follows the sky (not every frame, its slow)
        if (updateAmbientLighting && Application.isPlaying)
        {
            ambientTimer -= Time.deltaTime;
            if (ambientTimer <= 0f && !Mathf.Approximately(currentPos, lastAppliedPos))
            {
                DynamicGI.UpdateEnvironment();
                lastAppliedPos = currentPos;
                ambientTimer = ambientUpdateInterval;
            }
        }
    }

    bool CheckMaterial()
    {
        if (blendedSkybox == null) { Debug.LogWarning("HeightSkyboxBlender: no skybox material", this); return false; }
        Shader s = blendedSkybox.shader;
        if (s == null || s.name != "Skybox/Cubemap Blend") { Debug.LogError("HeightSkyboxBlender: material needs the Skybox/Cubemap Blend shader", this); return false; }
        if (!s.isSupported) { Debug.LogError("HeightSkyboxBlender: blend shader didn't compile", this); return false; }
        return true;
    }

    float GetSwitchHeight(int i)
    {
        if (switchMarkers != null && i < switchMarkers.Length && switchMarkers[i] != null) return switchMarkers[i].position.y;
        return switchHeights[i];
    }

    float TargetPos()
    {
        float y = target.position.y, pos = 0f;
        int switches = Mathf.Min(hdris.Length - 1, switchHeights.Length);
        for (int i = 0; i < switches; i++)
        {
            float h = GetSwitchHeight(i);
            float lo = fadeEndsAtMarker ? h - blendRange : h - blendRange * 0.5f;
            pos += Mathf.InverseLerp(lo, lo + blendRange, y);
        }
        return pos;
    }

    void Apply()
    {
        if (blendedSkybox == null || hdris == null || hdris.Length == 0) return;
        int last = hdris.Length - 1;
        int a = Mathf.Clamp(Mathf.FloorToInt(currentPos), 0, last);
        int b = Mathf.Min(a + 1, last);
        blendedSkybox.SetTexture(TexA, hdris[a]);
        blendedSkybox.SetTexture(TexB, hdris[b]);
        blendedSkybox.SetFloat(Blend, Mathf.Clamp01(currentPos - a));
    }

    void OnValidate()
    {
        if (hdris != null && hdris.Length > 0 && switchHeights.Length != hdris.Length - 1)
            System.Array.Resize(ref switchHeights, hdris.Length - 1);
    }

    void OnDrawGizmosSelected()
    {
        if (switchHeights == null) return;
        Vector3 c = target != null ? target.position : transform.position;
        for (int i = 0; i < switchHeights.Length; i++)
        {
            float h = GetSwitchHeight(i);
            float mid = fadeEndsAtMarker ? h - blendRange * 0.5f : h;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(new Vector3(c.x, h, c.z), new Vector3(30f, 0.01f, 30f));
            Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
            Gizmos.DrawWireCube(new Vector3(c.x, mid, c.z), new Vector3(30f, blendRange, 30f));
        }
    }
}
