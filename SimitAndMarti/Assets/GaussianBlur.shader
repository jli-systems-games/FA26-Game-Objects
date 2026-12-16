Shader "Custom/GaussianBlur"
{
    Properties
    {
        _BaseMap ("Video Texture", 2D) = "white" {}
        _BlurSize ("Blur Strength", Range(0, 30)) = 8
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            float4 _BaseMap_TexelSize;
            float _BlurSize;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 color = 0;
                float totalWeight = 0;

                for (int x = -3; x <= 3; x++)
                {
                    for (int y = -3; y <= 3; y++)
                    {
                        float weight = exp(-(x*x + y*y) / 8.0);

                        float2 offset = float2(x, y) *
                            _BaseMap_TexelSize.xy * _BlurSize;

                        color += SAMPLE_TEXTURE2D(
                            _BaseMap, sampler_BaseMap,
                            saturate(input.uv + offset)
                        ) * weight;

                        totalWeight += weight;
                    }
                }

                return color / totalWeight;
            }
            ENDHLSL
        }
    }
}