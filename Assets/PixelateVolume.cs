using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Shows up in any Volume as: Add Override > Custom > Pixelate
[System.Serializable, VolumeComponentMenu("Custom/Pixelate")]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public sealed class PixelateVolume : VolumeComponent, IPostProcessComponent
{
    [Tooltip("0 = off, 1 = fully pixelated. Blend for a subtle look.")]
    public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

    [Tooltip("Vertical resolution of the pixel grid. Lower = chunkier. 360-480 is 'slightly' pixelated.")]
    public ClampedIntParameter pixelHeight = new ClampedIntParameter(360, 64, 1080);

    [Tooltip("Color levels per channel. 256 = no banding, 24-48 = soft retro banding.")]
    public ClampedIntParameter colorSteps = new ClampedIntParameter(48, 2, 256);

    [Tooltip("Ordered (Bayer) dithering that smooths the color banding.")]
    public ClampedFloatParameter ditherStrength = new ClampedFloatParameter(0.4f, 0f, 1f);

    [Tooltip("Slight sharpening of each pixel block so edges read crisply.")]
    public ClampedFloatParameter sharpen = new ClampedFloatParameter(0.2f, 0f, 1f);

    public bool IsActive() => intensity.value > 0f;
}
