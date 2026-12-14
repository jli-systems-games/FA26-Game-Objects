// Skybox that cross-fades between two HDRI cubemaps.
// Works in the Built-in pipeline and URP.
Shader "Skybox/Cubemap Blend"
{
    Properties
    {
        [NoScaleOffset] _TexA ("HDRI A", Cube) = "grey" {}
        [NoScaleOffset] _TexB ("HDRI B", Cube) = "grey" {}
        _Blend ("Blend", Range(0, 1)) = 0
        _Tint ("Tint", Color) = (0.5, 0.5, 0.5, 0.5)
        [Gamma] _Exposure ("Exposure", Range(0, 8)) = 1
        _Rotation ("Rotation", Range(0, 360)) = 0
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            samplerCUBE _TexA;
            half4 _TexA_HDR;
            samplerCUBE _TexB;
            half4 _TexB_HDR;
            half _Blend;
            half4 _Tint;
            half _Exposure;
            float _Rotation;

            float3 RotateAroundY(float3 v, float degrees)
            {
                float r = degrees * UNITY_PI / 180.0;
                float s, c;
                sincos(r, s, c);
                return float3(c * v.x - s * v.z, v.y, s * v.x + c * v.z);
            }

            struct appdata
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(RotateAroundY(v.vertex.xyz, _Rotation));
                o.dir = v.vertex.xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half3 a = DecodeHDR(texCUBE(_TexA, i.dir), _TexA_HDR);
                half3 b = DecodeHDR(texCUBE(_TexB, i.dir), _TexB_HDR);
                half3 col = lerp(a, b, _Blend);
                col *= _Tint.rgb * unity_ColorSpaceDouble.rgb * _Exposure;
                return half4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
