using UnityEngine;

/// <summary>
/// Switches between HDRI skyboxes based on how high the target is,
/// cross-fading between neighbours. Needs a material using the
/// "Skybox/Cubemap Blend" shader (SkyboxCubemapBlend.shader).
/// </summary>
[ExecuteAlways]
public class HeightSkyboxBlender : MonoBehaviour
{
    [Header("Who to track")]
    [Tooltip("The player's body (e.g. the pot), or the camera.")]
    public Transform target;

    [Header("Skybox")]
    [Tooltip("Material using the Skybox/Cubemap Blend shader.")]
    public Material blendedSkybox;

    [Tooltip("HDRIs from bottom of the map to the top. Import each with Texture Shape = Cube.")]
    public Cubemap[] hdris = new Cubemap[3];

    [Header("Where it switches")]
    [Tooltip("World Y heights where it switches to the next HDRI. One fewer than the number of HDRIs (2 for 3 HDRIs), low to high.")]
    public float[] switchHeights = { 20f, 40f };

    [Tooltip("Optional: drag empty GameObjects here instead of typing heights. Their Y position is used.")]
    public Transform[] switchMarkers;

    [Tooltip("How many units of height the cross-fade takes, centred on each switch height.")]
    [Min(0.01f)] public float blendRange = 10f;

    [Tooltip("How quickly the sky catches up when the player moves fast (e.g. falling). 0 = instant.")]
    [Range(0f, 10f)] public float smoothing = 3f;

    [Header("Lighting")]
    [Tooltip("Refresh ambient lighting from the sky as it changes. Lighting window > Environment Lighting Source must be Skybox.")]
    public bool updateAmbientLighting = true;
    [Tooltip("Seconds between ambient refreshes (it's a bit expensive).")]
    public float ambientUpdateInterval = 0.25f;

    static readonly int TexA = Shader.PropertyToID("_TexA");
    static readonly int TexB = Shader.PropertyToID("_TexB");
    static readonly int Blend = Shader.PropertyToID("_Blend");

    float currentPos;      // 0 = first HDRI, 1 = second, 2 = third, in-between = blending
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
        if (RenderSettings.skybox != blendedSkybox) return; // material check failed; see Console

        float goal = TargetPos();

        if (smoothing <= 0f || !Application.isPlaying)
            currentPos = goal;
        else
            currentPos = Mathf.Lerp(currentPos, goal, 1f - Mathf.Exp(-smoothing * Time.deltaTime));

        Apply();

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

    // Warns in the Console if the material can't do the blending, instead of silently going grey.
    bool CheckMaterial()
    {
        if (blendedSkybox == null)
        {
            Debug.LogWarning("HeightSkyboxBlender: no material in Blended Skybox.", this);
            return false;
        }
        Shader s = blendedSkybox.shader;
        if (s == null || s.name != "Skybox/Cubemap Blend")
        {
            Debug.LogError("HeightSkyboxBlender: '" + blendedSkybox.name + "' uses the shader '" +
                (s != null ? s.name : "none") + "'. Select the material and set its Shader to Skybox > Cubemap Blend " +
                "(add SkyboxCubemapBlend.shader to your Assets if it isn't in the list).", this);
            return false;
        }
        if (!s.isSupported)
        {
            Debug.LogError("HeightSkyboxBlender: the Skybox/Cubemap Blend shader failed to compile. Click SkyboxCubemapBlend.shader in the Project window to see the error.", this);
            return false;
        }
        return true;
    }

    float GetSwitchHeight(int i)
    {
        if (switchMarkers != null && i < switchMarkers.Length && switchMarkers[i] != null)
            return switchMarkers[i].position.y;
        return switchHeights[i];
    }

    // Turns the player's height into a position along the HDRI list (e.g. 1.4 = 40% from HDRI 2 to HDRI 3).
    float TargetPos()
    {
        float y = target.position.y;
        float pos = 0f;
        int switches = Mathf.Min(hdris.Length - 1, switchHeights.Length);

        for (int i = 0; i < switches; i++)
        {
            float h = GetSwitchHeight(i);
            pos += Mathf.InverseLerp(h - blendRange * 0.5f, h + blendRange * 0.5f, y);
        }
        return pos;
    }

    void Apply()
    {
        if (blendedSkybox == null || hdris == null || hdris.Length == 0) return;

        int last = hdris.Length - 1;
        int a = Mathf.Clamp(Mathf.FloorToInt(currentPos), 0, last);
        int b = Mathf.Min(a + 1, last);
        float t = Mathf.Clamp01(currentPos - a);

        blendedSkybox.SetTexture(TexA, hdris[a]);
        blendedSkybox.SetTexture(TexB, hdris[b]);
        blendedSkybox.SetFloat(Blend, t);
    }

    void OnValidate()
    {
        // Keep the switch list one shorter than the HDRI list.
        if (hdris != null && hdris.Length > 0 && switchHeights.Length != hdris.Length - 1)
            System.Array.Resize(ref switchHeights, hdris.Length - 1);
    }

    // Draws the switch heights in the Scene view so you can see them on the map.
    void OnDrawGizmosSelected()
    {
        if (switchHeights == null) return;
        Vector3 c = target != null ? target.position : transform.position;
        for (int i = 0; i < switchHeights.Length; i++)
        {
            float h = GetSwitchHeight(i);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(new Vector3(c.x, h, c.z), new Vector3(30f, 0.01f, 30f));
            Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
            Gizmos.DrawWireCube(new Vector3(c.x, h, c.z), new Vector3(30f, blendRange, 30f));
        }
    }
}