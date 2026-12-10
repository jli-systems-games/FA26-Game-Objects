// Put this file inside a folder named "Editor".
// Menu: Tools > Moody Forest > Create Global Volume
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class MoodyForestVolumeSetup
{
    const string ProfilePath = "Assets/Settings/MoodyForestProfile.asset";

    [MenuItem("Tools/Moody Forest/Create Global Volume")]
    static void CreateVolume()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Settings"))
            AssetDatabase.CreateFolder("Assets", "Settings");

        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, AssetDatabase.GenerateUniqueAssetPath(ProfilePath));

        // ---------- Depth of Field (cinematic bokeh) ----------
        var dof = Add<DepthOfField>(profile);
        dof.mode.Override(DepthOfFieldMode.Bokeh);
        dof.focusDistance.Override(10f);   // distance (m) to the sharp area: set to your tree/pot distance
        dof.focalLength.Override(60f);     // higher = stronger blur
        dof.aperture.Override(4f);         // lower = shallower focus
        dof.bladeCount.Override(6);
        dof.bladeCurvature.Override(0.8f);

        // ---------- Tonemapping ----------
        var tone = Add<Tonemapping>(profile);
        tone.mode.Override(TonemappingMode.ACES);

        // ---------- Color Adjustments ----------
        var color = Add<ColorAdjustments>(profile);
        color.postExposure.Override(0.45f);                  // ACES darkens, so lift it back
        color.contrast.Override(14f);
        color.saturation.Override(12f);
        color.colorFilter.Override(new Color(1f, 0.98f, 0.94f)); // faint warm wash

        // ---------- Split Toning: teal shadows, golden highlights ----------
        var split = Add<SplitToning>(profile);
        split.shadows.Override(new Color(0.25f, 0.45f, 0.55f));
        split.highlights.Override(new Color(0.85f, 0.75f, 0.45f));
        split.balance.Override(-15f);

        // ---------- Shadows / Midtones / Highlights ----------
        var smh = Add<ShadowsMidtonesHighlights>(profile);
        smh.shadows.Override(new Vector4(0.95f, 1.0f, 1.08f, -0.02f));
        smh.midtones.Override(new Vector4(1.0f, 1.03f, 0.98f, 0.0f)); // slight green push for the moss
        smh.highlights.Override(new Vector4(1.06f, 1.03f, 0.95f, 0.02f));

        // ---------- Bloom (soft glow on the bright foliage) ----------
        var bloom = Add<Bloom>(profile);
        bloom.threshold.Override(0.85f);
        bloom.intensity.Override(0.7f);
        bloom.scatter.Override(0.72f);
        bloom.tint.Override(new Color(1f, 0.95f, 0.8f));
        bloom.highQualityFiltering.Override(true);

        // ---------- Vignette ----------
        var vig = Add<Vignette>(profile);
        vig.intensity.Override(0.32f);
        vig.smoothness.Override(0.45f);
        vig.color.Override(new Color(0.02f, 0.04f, 0.03f));

        // ---------- Subtle lens character ----------
        var ca = Add<ChromaticAberration>(profile);
        ca.intensity.Override(0.08f);

        var grain = Add<FilmGrain>(profile);
        grain.type.Override(FilmGrainLookup.Thin1);
        grain.intensity.Override(0.22f);
        grain.response.Override(0.8f);

        // ---------- Custom Pixelate ----------
        var pix = Add<PixelateVolume>(profile);
        pix.intensity.Override(1f);
        pix.pixelHeight.Override(360);
        pix.colorSteps.Override(48);
        pix.ditherStrength.Override(0.4f);
        pix.sharpen.Override(0.2f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();

        // ---------- Global Volume in the scene ----------
        var go = new GameObject("Global Volume (Moody Forest)");
        var volume = go.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10;
        volume.sharedProfile = profile;
        Undo.RegisterCreatedObjectUndo(go, "Create Moody Forest Volume");

        // ---------- Atmospheric fog (adds a lot of depth) ----------
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.16f, 0.22f, 0.20f);
        RenderSettings.fogDensity = 0.03f;

        // ---------- Make sure the camera renders post-processing ----------
        var cam = Camera.main;
        if (cam != null)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            Undo.RecordObject(data, "Enable Post Processing");
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            EditorUtility.SetDirty(data);
        }

        Selection.activeGameObject = go;
        Debug.Log("Moody Forest volume created. Remember to add 'Pixelate Renderer Feature' (and SSAO) to your URP Renderer asset.");
    }

    static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        var c = profile.Add<T>(true);
        c.name = typeof(T).Name;
        c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(c, profile);
        return c;
    }
}
