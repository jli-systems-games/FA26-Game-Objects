using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;

// Add this to your URP Renderer asset (e.g. "PC_Renderer"): Add Renderer Feature > Pixelate Renderer Feature
public class PixelateRendererFeature : ScriptableRendererFeature
{
    [Tooltip("Drag Pixelate.shader here so it's included in builds.")]
    [SerializeField] Shader shader;

    [Tooltip("After post-processing = depth of field / bloom happen first, then the image is pixelated (crisp pixels).")]
    [SerializeField] RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;

    Material material;
    PixelatePass pass;

    public override void Create()
    {
        if (shader == null) shader = Shader.Find("Hidden/Custom/Pixelate");
        if (shader == null) return;

        material = CoreUtils.CreateEngineMaterial(shader);
        pass = new PixelatePass(material) { renderPassEvent = passEvent };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (pass == null) return;

        var camType = renderingData.cameraData.cameraType;
        if (camType == CameraType.Preview || camType == CameraType.Reflection) return;

        var settings = VolumeManager.instance.stack.GetComponent<PixelateVolume>();
        if (settings == null || !settings.IsActive()) return;

        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
    }

    class PixelatePass : ScriptableRenderPass
    {
        static readonly int PixelResId   = Shader.PropertyToID("_PixelRes");
        static readonly int IntensityId  = Shader.PropertyToID("_Intensity");
        static readonly int StepsId      = Shader.PropertyToID("_ColorSteps");
        static readonly int DitherId     = Shader.PropertyToID("_Dither");
        static readonly int SharpenId    = Shader.PropertyToID("_Sharpen");

        readonly Material material;

        public PixelatePass(Material material)
        {
            this.material = material;
            requiresIntermediateTexture = true; // we read & write the camera color
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resourceData = frameData.Get<UniversalResourceData>();
            if (resourceData.isActiveTargetBackBuffer) return;

            var s = VolumeManager.instance.stack.GetComponent<PixelateVolume>();

            TextureHandle source = resourceData.activeColorTexture;
            TextureDesc desc = renderGraph.GetTextureDesc(source);
            desc.name = "_PixelateTarget";
            desc.clearBuffer = false;
            TextureHandle destination = renderGraph.CreateTexture(desc);

            // Build a pixel grid that keeps the screen's aspect ratio.
            int h = Mathf.Max(1, s.pixelHeight.value);
            int w = Mathf.Max(1, Mathf.RoundToInt(h * (float)desc.width / desc.height));

            material.SetVector(PixelResId, new Vector4(w, h, 1f / w, 1f / h));
            material.SetFloat(IntensityId, s.intensity.value);
            material.SetFloat(StepsId, s.colorSteps.value);
            material.SetFloat(DitherId, s.ditherStrength.value);
            material.SetFloat(SharpenId, s.sharpen.value);

            var blit = new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0);
            renderGraph.AddBlitPass(blit, "Pixelate");

            resourceData.cameraColor = destination;
        }
    }
}
