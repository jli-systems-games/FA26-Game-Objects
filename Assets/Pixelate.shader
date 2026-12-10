Shader "Hidden/Custom/Pixelate"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "Pixelate"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _PixelRes;   // x = grid width, y = grid height, z = 1/w, w = 1/h
            float  _Intensity;
            float  _ColorSteps;
            float  _Dither;
            float  _Sharpen;

            // 4x4 Bayer matrix for ordered dithering
            static const float kBayer[16] =
            {
                 0,  8,  2, 10,
                12,  4, 14,  6,
                 3, 11,  1,  9,
                15,  7, 13,  5
            };

            float Bayer(uint2 p)
            {
                return (kBayer[(p.y & 3) * 4 + (p.x & 3)] + 0.5) / 16.0 - 0.5; // -0.5..0.5
            }

            half3 SampleCell(float2 cell)
            {
                float2 uv = (cell + 0.5) * _PixelRes.zw;
                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, uv).rgb;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;

                half3 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;

                // 1. Snap to the low-res grid
                float2 cell = floor(uv * _PixelRes.xy);
                half3 col = SampleCell(cell);

                // 2. Light sharpen against neighbouring cells (keeps blocks readable)
                half3 nb = SampleCell(cell + float2( 1, 0)) + SampleCell(cell + float2(-1, 0))
                         + SampleCell(cell + float2( 0, 1)) + SampleCell(cell + float2( 0,-1));
                col = max(0, col + (col - nb * 0.25) * _Sharpen * 0.5);

                // 3. Quantize colors in perceptual (sRGB) space with ordered dithering
                half3 c = LinearToSRGB(saturate(col));
                float d = Bayer((uint2)cell) * _Dither;
                c = floor(c * _ColorSteps + 0.5 + d) / _ColorSteps;
                col = SRGBToLinear(saturate(c));

                // 4. Blend with the original for a "slight" effect
                return half4(lerp(original, col, _Intensity), 1);
            }
            ENDHLSL
        }
    }
}
