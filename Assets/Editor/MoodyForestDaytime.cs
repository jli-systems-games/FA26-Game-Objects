// Put this file inside your "Editor" folder (next to MoodyForestVolumeSetup.cs).
// Menu: Tools > Moody Forest > Make It Daytime
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class MoodyForestDaytime
{
    [MenuItem("Tools/Moody Forest/Make It Daytime")]
    static void MakeDaytime()
    {
        // ---------- Find the global volume ----------
        Volume volume = null;
        foreach (var v in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            if (v.isGlobal && v.sharedProfile != null && (volume == null || v.priority > volume.priority))
                volume = v;

        if (volume == null)
        {
            Debug.LogWarning("No Global Volume found. Run Tools > Moody Forest > Create Global Volume first.");
            return;
        }

        var p = volume.sharedProfile;

        // ---------- Exposure & tone ----------
        if (p.TryGet(out Tonemapping tone))
        {
            Undo.RecordObject(tone, "Daytime");
            tone.mode.Override(TonemappingMode.Neutral);   // ACES crushes darks; Neutral keeps daylight bright
        }

        if (p.TryGet(out ColorAdjustments color))
        {
            Undo.RecordObject(color, "Daytime");
            color.postExposure.Override(0.5f);
            color.contrast.Override(8f);
            color.saturation.Override(18f);
            color.colorFilter.Override(new Color(1f, 0.98f, 0.92f));  // sunny warmth
        }

        // ---------- Softer grading: no more dark teal ----------
        if (p.TryGet(out SplitToning split))
        {
            Undo.RecordObject(split, "Daytime");
            split.shadows.Override(new Color(0.45f, 0.55f, 0.6f));     // soft sky-blue shade
            split.highlights.Override(new Color(0.95f, 0.85f, 0.6f));  // golden sunlight
            split.balance.Override(25f);                               // favour the highlights
        }

        if (p.TryGet(out ShadowsMidtonesHighlights smh))
        {
            Undo.RecordObject(smh, "Daytime");
            smh.shadows.Override(new Vector4(1f, 1f, 1.03f, 0.06f));     // lift the shadows
            smh.midtones.Override(new Vector4(1.02f, 1.03f, 0.98f, 0.04f));
            smh.highlights.Override(new Vector4(1.05f, 1.02f, 0.95f, 0.02f));
        }

        // ---------- Lighter lens effects ----------
        if (p.TryGet(out Vignette vig))
        {
            Undo.RecordObject(vig, "Daytime");
            vig.intensity.Override(0.18f);
            vig.color.Override(Color.black);
        }

        if (p.TryGet(out Bloom bloom))
        {
            Undo.RecordObject(bloom, "Daytime");
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.45f);
        }

        if (p.TryGet(out FilmGrain grain))
        {
            Undo.RecordObject(grain, "Daytime");
            grain.intensity.Override(0.12f);
        }

        EditorUtility.SetDirty(p);

        // ---------- Sun ----------
        Light sun = RenderSettings.sun;
        if (sun == null)
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) { sun = l; break; }

        if (sun == null)
        {
            var go = new GameObject("Sun");
            Undo.RegisterCreatedObjectUndo(go, "Daytime");
            sun = go.AddComponent<Light>();
            sun.type = LightType.Directional;
        }

        Undo.RecordObject(sun, "Daytime");
        Undo.RecordObject(sun.transform, "Daytime");
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.intensity = 2f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f); // high sun so light reaches the valley floor
        RenderSettings.sun = sun;

        // ---------- Ambient sky light (fills the shadows) ----------
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor     = new Color(0.62f, 0.75f, 0.90f);
        RenderSettings.ambientEquatorColor = new Color(0.50f, 0.58f, 0.50f);
        RenderSettings.ambientGroundColor  = new Color(0.28f, 0.32f, 0.22f);

        // ---------- Light daytime haze instead of dark fog ----------
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.68f, 0.78f, 0.82f);
        RenderSettings.fogDensity = 0.012f;

        Debug.Log("Daytime look applied. Tweak Sun intensity and Color Adjustments > Post Exposure to taste.");
    }
}
